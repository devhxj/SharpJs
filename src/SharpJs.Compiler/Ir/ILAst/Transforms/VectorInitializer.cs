using System.Buffers.Binary;
using System.Text;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>组合数值向量的连续写入和 RVA 数据，让后续内联与条件恢复看到完整初始化器。</summary>
/// <remarks>字段令牌在调用投影时已去除身份前缀，分隔符后的 Latin-1 字符逐个对应 PE 字节。
/// 只转换可以保留位模式的元素。NaN 的载荷及无法精确表示的整数交由原始内存路径处理。</remarks>
internal static class VectorInitializer
{
    internal const int MaxElements = 128;

    internal static bool Run(StructuredMethodIr function)
    {
        bool changed = false;
        foreach (var block in function.Blocks) changed |= Fold(function, block.Statements);
        return changed;
    }

    /// <summary>条件表达式恢复后，只在活动语句中合并已经证明不逃逸的分配。</summary>
    internal static bool Complete(StructuredMethodIr function, bool local = true) => new LocalInitializers(function, local).Run();

    private sealed class LocalInitializers(StructuredMethodIr function, bool local) : LexicalFlowVisitor
    {
        private bool changed;
        internal bool Run()
        {
            Visit(function.Body, Root);
            return changed;
        }

        protected override void VisitStores(List<StLoc> stores, Scope scope)
        {
            changed |= Fold(function, stores, local);
            base.VisitStores(stores, scope);
        }

        protected override void Read(ILInstruction instruction, Scope scope)
        {
            if (instruction is ContainerValue region) Visit(region.Body, scope);
            foreach (var child in instruction.Children) Read(child, scope);
        }
    }

    // TypedArray.of 的实参在向量发布前求值。只收紧邻分配、按序写入、不读目标且不抛异常的
    // 元素。限制实参数量，避免大表占用过多语法树内存或超过 JS 调用实参上限。
    private static bool Fold(StructuredMethodIr function, List<StLoc> stores, bool local = false)
    {
        bool changed = false;
        for (int start = 0; start + 1 < stores.Count; start++)
        {
            if (stores[start] is not { Variable: { IsSingleDefinition: true } target, Value: Instruction
                { Operation: BoundNewArray { Rank: 1 } allocation } array } ||
                (local ? allocation.Access != ArrayAccess.Direct : allocation.Layout.TypedArrayCtor == null)) continue;

            // 词法捕获恢复之后可能又有写入可以并入原来的 RVA 常量表。
            // 已经含有其他求值的初始化器不能重新排列或覆盖其中的表达式。
            bool existing = allocation.InitializerCount > 0;
            int length = existing ? allocation.InitializerCount :
                array.Children is [Instruction { Operation: BoundLoadConst { Value: int size } }] ? size : 0;
            if (length is <= 0 or > MaxElements ||
                existing && !array.Children.All(static c => c is Instruction { Operation: BoundLoadConst })) continue;

            // Roslyn 对混合初始化器可以先写整块 RVA 数据，再单独写入非常量值。
            // 消掉初始化调用后，该次读取不再构成数组逃逸。异常、不可表示的位模式保留原调用。
            int next = start + 1;
            var storage = allocation.Layout.Storage;
            ILInstruction[] elements = existing ? [.. array.Children] : new ILInstruction[length];
            if (!existing && !local && stores[next] is { Variable: null, Value: Instruction
                { Operation.RuntimeOperation: RuntimeOp.InitializeArray, Children: [LdLoc source,
                    Instruction { Operation: BoundLoadConst { Value: string bytes } }] } } &&
                source.Variable == target && bytes.Length != 0 && bytes[0] == '\0' &&
                Decode(storage, bytes.AsSpan(1), elements, array.Origin))
            {
                next++;
            }
            var hasData = existing || next > start + 1;
            int last = -1;
            while (next < stores.Count && stores[next] is { Variable: null, Value: Instruction
                { Operation: BoundStoreElem { CloneStruct: false }, Children: [LdLoc receiver,
                    Instruction { Operation: BoundLoadConst { Value: int offset } }, var value] } } &&
                receiver.Variable == target && offset > last && offset < length &&
                !value.Reads(target) && InitializerValue(value))
            {
                elements[offset] = value;
                last = offset;
                next++;
            }
            var count = next - start - 1;
            // 零值写入可被 C# 编译器省略。稀疏赋值保留按长度分配，避免展开大段默认值。
            if (count == 0 || !hasData && count * 2 < length) continue;
            if (!hasData && count < length) FillDefaults(storage, elements, array.Origin);
            array.Rewrite(allocation with { InitializerCount = length }, elements);
            stores.RemoveRange(start + 1, count);
            changed = true;
            function.Rewrites++;
        }
        return changed;
    }

    // 连续写入新向量期间没有任何外部调用。允许读取共享的词法捕获，
    // 但不能由此推断它跨过回调、普通写入或异常处理器后仍有同一值。
    private static bool InitializerValue(ILInstruction value) => SemanticHelper.IsPure(value.Flags) ||
        value is Instruction { Operation: BoundCapture { Access: CaptureAccess.Load } } ||
        value is Instruction { DirectFlags: InstructionFlags.None, Children.Length: > 0 } && value.Children.All(InitializerValue);

    /// <summary>ldsflda 的 RVA 直接提供字节，ldtoken 的字段载荷由调用方先去掉身份分隔符。</summary>
    internal static bool Decode(PrimitiveStorage storage, ReadOnlySpan<char> data, ILInstruction[] elements, SourcePosition? origin)
    {
        int size = storage.Width * elements.Length;
        if (data.Length < size) return false;
        var bytes = new byte[size];
        Encoding.Latin1.GetBytes(data[..size], bytes);
        for (int i = 0; i < elements.Length; i++)
        {
            var source = bytes.AsSpan(i * storage.Width, storage.Width);
            object value;
            if (storage.TruncatesInt32)
            {
                value = storage.LoadCoercion switch
                {
                    "i1" => (sbyte)source[0],
                    "u1" => source[0],
                    "i2" => BinaryPrimitives.ReadInt16LittleEndian(source),
                    "u2" => BinaryPrimitives.ReadUInt16LittleEndian(source),
                    _ => BinaryPrimitives.ReadInt32LittleEndian(source)
                };
            }
            else if (storage.RequiresByteConversion)
            {
                var number = BinaryPrimitives.ReadInt64LittleEndian(source);
                const long exactLimit = 1L << 53;
                if (number is < -exactLimit or > exactLimit) return false;
                value = number;
            }
            else
            {
                double number = storage.IsFloat32 ? BinaryPrimitives.ReadSingleLittleEndian(source)
                    : BinaryPrimitives.ReadDoubleLittleEndian(source);
                if (double.IsNaN(number)) return false;
                value = number;
            }
            elements[i] = Literal(storage, value, origin);
        }
        return true;
    }

    private static void FillDefaults(PrimitiveStorage storage, ILInstruction[] elements, SourcePosition? origin)
    {
        for (int i = 0; i < elements.Length; i++)
            elements[i] ??= storage.ViewElement != null ? Literal(storage, 0, origin)
                : storage.IsPrimitive ? new Instruction(new BoundLoadConst(StackType.Int32, false), StackType.Int32, [], origin)
                : new Instruction(new BoundLoadConst(StackType.Object, null), StackType.Object, [], origin);
    }

    private static Instruction Literal(PrimitiveStorage storage, object value, SourcePosition? origin)
    {
        var type = storage.TruncatesInt32 ? StackType.Int32 :
            storage.RequiresByteConversion ? StackType.Int64 : StackType.Float64;
        return new Instruction(new BoundLoadConst(type, value), type, [], origin);
    }
}
