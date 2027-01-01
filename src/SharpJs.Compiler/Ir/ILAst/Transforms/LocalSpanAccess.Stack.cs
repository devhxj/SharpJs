using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalSpanAccess
{
    /// <summary>局部栈缓冲区只通过一个同宽窗口使用时，分配和有序写入可共用向量初始化器。</summary>
    /// <remarks>指针数值、部分覆盖、重新解释字节、额外别名或不确定的窗口边界都要求保留
    /// 原始内存协议。这里按验证后的字节偏移匹配，不假设某条特定 C# 源语句的 IL 形状。</remarks>
    private void TryStackWindow(Instruction view, BoundRuntimeCall memory)
    {
        if (memory.ElementTag is not { } tag || view.Children is not [..,
                Instruction { Operation: BoundLoadConst { Value: int length } }] || length < 0) return;
        var type = PrimitiveSignature.TagCode(tag);
        var storage = PrimitiveStorage.FromCode(type);
        if (storage.TypedArray == null) return;
        var layout = new IrArrayLayout(PrimitiveSignature.Decode(type), null) { Storage = storage };
        var operands = new[] { view.Children[^1] };
        int initialized = 0;
        if (memory.Operation == RuntimeOp.MemorySpanFromPointer)
        {
            if (statements is not { } block || length is <= 0 or > VectorInitializer.MaxElements ||
                view.Children is not [LdLoc { Variable: { Kind: VariableKind.StackSlot, IsSingleDefinition: true,
                    Definitions: [var allocation] } pointer }, _] ||
                allocation.Value is not Instruction { Operation.RuntimeOperation: RuntimeOp.MemoryLocAlloc,
                    Children: [var capacity] } || ByteCount(capacity) != length * storage.Width) return;
            int first = block.IndexOf(allocation);
            int used = pointer.LoadCount;
            if (first < 0 || used < 2 || used > length + 2 || first + used >= block.Count || block[first + used].Value != view) return;
            operands = new ILInstruction[length];
            int start = first + 1;
            bool copied = block[start] is { Variable: null, Value: Instruction
                { Operation.RuntimeOperation: RuntimeOp.MemoryBlockCopy, Children: [LdLoc target, var data, var size] } } &&
                target.Variable == pointer && ByteCount(size) == length * storage.Width &&
                Initialize(data, storage, operands, view);
            if (copied) start++;
            int index = 0;
            for (int next = start; next < first + used; next++, index++)
            {
                if (block[next] is not { Variable: null, Value: Instruction
                        { Operation: BoundRuntimeCall { Operation: RuntimeOp.MemoryStore, ElementTag: { } stored },
                            Children: [var position, var value] } } ||
                    !SemanticHelper.IsPure(value.Flags) || value.Reads(pointer)) return;
                // 混合初始化可能先复制常量块，再只覆盖少数元素。每次写入必须保持从左到右的求值顺序。
                while (copied && index < length && !AtOffset(position, pointer, index * storage.Width)) index++;
                if (index >= length || !AtOffset(position, pointer, index * storage.Width)) return;
                var written = PrimitiveStorage.FromTag(stored);
                // stind.i8 不区分 long 和 ulong。相同宽度、相同整数载体的写入保留相同的位。
                if (written != storage && !(written.Width == storage.Width &&
                    (written.TruncatesInt32 && storage.TruncatesInt32 || written.IsInt64 && storage.IsInt64))) return;
                // 原生整数向量使用浮点存储，只有能精确扩展的 i4 输入才允许省掉地址写入。
                if (storage.RequiresByteConversion && value is not Instruction
                    { Operation: BoundConv { SourceType: StackType.Int32, Kind: IrConvKind.I or IrConvKind.U } }) return;
                operands[index] = value;
            }
            if (!copied && index != length) return;
            // 不提前发布数组。全部实参仍在原位置按下标求值，任何一个抛出都不会留下可观察的指针。
            var removed = block.GetRange(first, used);
            edits.Add(() => block.RemoveRange(block.IndexOf(removed[0]), removed.Count));
            initialized = length;
        }
        values[view] = new(new(storage, length));
        replacements[view] = new Instruction(new BoundNewArray(1, layout, ArrayAccess.Direct, initialized),
            StackType.Object, operands, view.Origin);
    }

    private static bool Initialize(ILInstruction source, PrimitiveStorage storage, ILInstruction[] elements, Instruction view)
    {
        // cpblk 可以直接读静态数据，也可以取编译器生成的同布局只读窗口的首地址。
        // 不把不同布局或非零起点的复制推断成同一个向量。
        if (source is Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.MemoryRvaPointer,
            ElementTag: { } bytes } })
            return VectorInitializer.Decode(storage, bytes, elements, view.Origin);
        if (source is Instruction { Operation.RuntimeOperation: RuntimeOp.SpanItemRef, Children: [
            Instruction { Operation: BoundCall { RuntimeOperation: RuntimeOp.InitializeSpan,
                Target: IrBoundCallTarget { ArrayFactory: { } factory } },
                Children: [Instruction { Operation: BoundLoadConst { Value: string field } }] },
            Instruction { Operation: BoundLoadConst { Value: 0 } }] } && factory.Storage == storage &&
            field.Length > 0 && field[0] == '\0')
            return VectorInitializer.Decode(storage, field.AsSpan(1), elements, view.Origin);
        return false;
    }

    private static bool AtOffset(ILInstruction address, ILVariable pointer, int offset) => address switch
    {
        LdLoc load => offset == 0 && load.Variable == pointer,
        Instruction { Operation: BoundBinary { Op: IrBinaryOp.Add }, Children: [LdLoc start, var count] } =>
            start.Variable == pointer && ByteCount(count) == offset,
        _ => false
    };

    private static int? ByteCount(ILInstruction value) => value switch
    {
        Instruction { Operation: BoundLoadConst { Value: int n } } when n >= 0 => n,
        Instruction { Operation: BoundConv { Kind: IrConvKind.I or IrConvKind.U }, Children: [var input] } => ByteCount(input),
        Instruction { Operation: BoundBinary { Op: IrBinaryOp.Mul }, Children: [var a, var b] }
            when ByteCount(a) is { } left && ByteCount(b) is { } right && (long)left * right <= int.MaxValue => left * right,
        _ => null
    };
}
