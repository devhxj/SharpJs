using SharpJs.Compiler.Bindings;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>核对局部列表的所有使用点。在列表身份、容量、版本及元素复制都不可观察时使用原生数组。</summary>
/// <remarks>先证明每个循环都不可能在枚举时改写该列表，再由枚举恢复逐个确认游标的完整生命周期。
/// 只要还有一个托管游标，就必须保留载体登记和原来的写入协议。</remarks>
internal sealed class LocalLists : LexicalFlowVisitor
{
    private readonly Dictionary<ILVariable, Storage> lists = [];

    internal static LocalLists? Analyze(StructuredMethodIr function)
    {
        LocalLists? result = null;
        Collect(function.Locals);
        Collect(function.Temporaries);
        result?.Visit(function.Body, result.Root);
        return result;

        void Collect(List<ILVariable> variables)
        {
            foreach (var slot in variables)
            {
                if (slot is not { StackType: StackType.Object, IsSingleDefinition: true, DeclareAtStore: true,
                        WrittenByCapture: false, Definitions: [{ Value: Instruction factory } definition] } ||
                    slot.Kind == VariableKind.Local && slot.Index == function.CapturedLocal ||
                    factory.Operation is not BoundCall { DispatchSlot: null, SlotArity: 0, CloneReturn: false,
                        Target: IrBoundCallTarget { Binding.SelfHosted.IsBuiltIn: true, SequenceElement: { } type } } ||
                    PrimitiveStorage.FromType(type).ViewElement == null) continue;
                // 只允许丢弃已经验证过的元数据常量。容量必须在转换时另行验证。
                if (factory is not ({ Operation.RuntimeOperation: RuntimeOp.ListCreate, Children: [_, _] } or
                    { Operation.RuntimeOperation: RuntimeOp.ListWithCapacity, Children: [_, _, _] }) ||
                    factory.Children[^2] is not Instruction { Operation: BoundLoadConst } ||
                    factory.Children[^1] is not Instruction { Operation: BoundLoadConst }) continue;
                (result ??= new()).lists.Add(slot, new(definition, new(type, null) { Storage = PrimitiveStorage.FromType(type) }));
            }
        }
    }

    protected override void VisitStores(List<StLoc> stores, Scope scope)
    {
        foreach (var store in stores)
            if (store.Variable is { } slot && lists.TryGetValue(slot, out var list)) list.Block = stores;
        base.VisitStores(stores, scope);
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        // 独立函数中的使用不能借用当前循环的版本证明。计数不相等会使整个列表留在托管路径。
        if (instruction is ExpressionFactoryValue) return;
        if (instruction is ContainerValue region) Visit(region.Body, scope);
        if (instruction is Instruction { Operation: BoundCall { DispatchSlot: null, SlotArity: 0, SpreadLast: false,
                Target: IrBoundCallTarget { Binding.SelfHosted.IsBuiltIn: true } } call,
                Children: [LdLoc { IsAddress: false } receiver, ..] } site &&
            lists.TryGetValue(receiver.Variable, out var list))
        {
            switch (call.RuntimeOperation)
            {
                case RuntimeOp.ListAdd when site.Children.Length == 2:
                case RuntimeOp.ListSetCount when site.Children.Length == 3:
                    list.Writes.Add(site);
                    break;
                case RuntimeOp.ListAsSpan when site.Children.Length == 1:
                    list.Views++;
                    break;
                case RuntimeOp.ListCount when site.Children.Length == 1:
                case RuntimeOp.ListItem when site.Children.Length == 2 && !call.CloneReturn:
                    list.Reads.Add(site);
                    break;
                case RuntimeOp.CollectionGetEnumerator when call.CreatesValueCursor && site.Children.Length == 1:
                    list.Cursors.Add(site);
                    break;
            }
        }
        foreach (var child in instruction.Children) Read(child, scope);
    }

    internal Storage? Source(Instruction open, Protected region) =>
        open.Children is [LdLoc source] && lists.TryGetValue(source.Variable, out var list) &&
        list.Closed && list.Cursors.Contains(open) &&
        !SemanticHelper.Any(region, node => node is Instruction write && list.Writes.Contains(write))
            ? list : null;

    internal Storage? Window(ILVariable slot) =>
        lists.TryGetValue(slot, out var list) && list is { Ready: true, Views: > 0 } ? list : null;

    internal bool Rewrite()
    {
        bool changed = false;
        foreach (var list in lists.Values)
            if (list is { Ready: true, Views: 0 }) changed |= list.Rewrite();
        return changed;
    }

    internal sealed class Storage(StLoc definition, IrArrayLayout layout)
    {
        private static readonly InlineTemplate Push = InlineTemplate.NativeMethod("push", 2);
        private static readonly InlineTemplate Length = InlineTemplate.Required("__arg1.length", 1);
        internal List<StLoc>? Block;
        internal readonly HashSet<Instruction> Writes = [];
        internal readonly List<Instruction> Reads = [];
        internal readonly List<Instruction> Cursors = [];
        internal readonly IrArrayLayout Layout = layout;
        internal int Recovered, Views;
        internal bool Closed => Block != null && definition.Variable!.LoadCount == Writes.Count + Reads.Count + Cursors.Count + Views;
        internal bool Ready => Closed && Recovered == Cursors.Count;

        internal int Initializers(int first)
        {
            var slot = definition.Variable!;
            // 仅合并紧邻构造、没有读回列表的 Add，不能跨过读取旧长度或可能抛错的其他语句。
            int count = 0;
            while (first + count < Block!.Count && count < VectorInitializer.MaxElements &&
                Block[first + count] is { Variable: null, Value: Instruction { Operation.RuntimeOperation: RuntimeOp.ListAdd } append } &&
                Writes.Contains(append) && !append.Children[1].Reads(slot)) count++;
            return count;
        }

        internal bool Rewrite()
        {
            if (definition.Value.Children is [var capacity, _, _] &&
                    capacity is not Instruction { Operation: BoundLoadConst { Value: int and >= 0 } } ||
                Writes.Any(static w => w.Operation.RuntimeOperation != RuntimeOp.ListAdd)) return false;
            int first = Block!.IndexOf(definition) + 1;
            if (first == 0) return false;
            int count = Initializers(first);

            // 只追加时已写入的前缀始终有效。越界必须仍由 List 抛 ArgumentOutOfRangeException。
            foreach (var read in Reads)
                if (read.Operation.RuntimeOperation == RuntimeOp.ListItem &&
                    !(Int32Range.Of(read.Children[1]) is { Min: >= 0 } range && range.Max < count))
                    return false;

            foreach (var read in Reads)
            {
                if (read.Operation.RuntimeOperation == RuntimeOp.ListItem)
                    read.Rewrite(new BoundLoadElem(read.ResultType!.Value, false, "", ArrayAccess.Direct));
                else if (count == Writes.Count)
                    read.Rewrite(new BoundLoadConst(StackType.Int32, count), []);
                else read.InlineCall(Length);
            }
            // 普通 JS 数组不会像 TypedArray 一样在写入时恢复 i4。布尔表达式也可能被用作整数。
            foreach (var write in Writes)
            {
                var value = write.Children[1];
                if (Layout.Storage.TruncatesInt32 && value.ResultType == StackType.Int32)
                    write.Children[1] = Int32Representation.StoreValue(value);
                if (count != Writes.Count) write.InlineCall(Push);
            }
            var values = new ILInstruction[count];
            for (int i = 0; i < count; i++) values[i] = Block[first + i].Value.Children[1];
            Block.RemoveRange(first, count);
            definition.Children[0] = new ArrayValues(values, definition.Value.Origin);
            return true;
        }
    }
}
