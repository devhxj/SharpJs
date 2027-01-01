using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalSpanAccess
{
    private Dictionary<ILVariable, Window>? windows;
    private List<Action>? listInitializers;
    private Dictionary<Instruction, int>? copies;
    internal bool HasListWindows => windows != null;

    /// <summary>连续填充的私有列表可以和它的 Span 共用同一个定长向量。</summary>
    /// <remarks>只有所有窗口都能消除时才替换列表。任何一次容量变化、未知长度或地址逃逸
    /// 都会让列表和它派生的窗口一起保留原协议，防止部分改写后指向不同存储。</remarks>
    private void TryList(StLoc store, ILVariable slot, LocalLists.Storage list)
    {
        if (statements is not { } block || block != list.Block || store.Value is not Instruction factory) return;
        int first = block.IndexOf(store) + 1;
        if (first == 0 || factory.Children is [var capacity, _, _] && Constant(capacity) is not >= 0) return;
        int length, initialized = 0;
        if (list.Writes.Count == 1 && first < block.Count &&
            block[first] is { Variable: null, Value: Instruction { Operation.RuntimeOperation: RuntimeOp.ListSetCount,
                Children: [LdLoc receiver, var size, Instruction { Operation: BoundLoadConst }] } resize } set &&
            list.Writes.Contains(resize))
        {
            // SetCount 在打开视图前把每个新槽写成 default(T)。容量只用于验证，不是逻辑长度。
            if (Constant(size) is not { } count || count < 0) return;
            ObserveVector(receiver);
            edits.Add(() => block.Remove(set));
            length = count;
        }
        else
        {
            initialized = list.Initializers(first);
            if (initialized != list.Writes.Count) return;
            length = initialized;
        }
        vectors.Add(slot);
        (windows ??= []).Add(slot, new(list.Layout.Storage, length));
        // Add 的实参自身可能读取前一个 Span。先完成所有窗口替换，再把更新后的实参移入初始化器。
        var additions = block.GetRange(first, initialized);
        for (int i = 0; i < initialized; i++)
        {
            var append = additions[i];
            ObserveVector(append.Value.Children[0]);
        }
        (listInitializers ??= []).Add(() =>
        {
            var elements = initialized == 0 ? [Instruction.Int32(length, factory)] :
                additions.Select(static add => add.Value.Children[1]).ToArray();
            foreach (var addition in additions) block.Remove(addition);
            factory.Rewrite(new BoundNewArray(1, list.Layout, ArrayAccess.Direct, initialized), elements);
        });
    }

    private void ReadList(Instruction read)
    {
        if (read.Children is not [LdLoc load, ..] || windows?.TryGetValue(load.Variable, out var window) != true) return;
        if (read.Children is [_]) replacements[read] = Instruction.Int32(window.Length, read);
        else if (read.Children is [_, var index] && Within(index, window.Length))
        {
            var storage = window.Storage;
            var item = new BoundLoadElem(read.ResultType!.Value, false, storage.ReadCoercion(storage.LoadCoercion),
                ArrayAccess.Direct, storage);
            replacements[read] = new Instruction(item, read.ResultType, [load, Result(index)], read.Origin);
        }
        else return;
        ObserveVector(load);
    }

    protected override void Visit(Flow? flow, Scope scope)
    {
        // 普通列表保存有符号的栈值。改用 Uint32Array 或 BigUint64Array 后要在每次读回时还原。
        if (flow is ForEach { Bindings: [var item], Source: LdLoc load } &&
            windows?.TryGetValue(load.Variable, out var window) == true && window.Storage.NeedsSignedRead)
            edits.Add(() => item.IterationCoercion = window.Storage.LoadCoercion);
        base.Visit(flow, scope);
    }

    /// <summary>把完整填充、仅遍历一次的整字向量直接交给循环。未使用的初始槽仍需保留默认值。</summary>
    internal void FoldWindow(List<StLoc> block, ILVariable slot, StLoc definition, ILVariable item)
    {
        if (windows?.TryGetValue(slot, out var window) != true ||
            window.Storage is not { TruncatesInt32: true, IsNarrowInteger: false } ||
            definition.Value is not Instruction { Operation: BoundNewArray { Access: ArrayAccess.Direct } vector } array ||
            !slot.IsSingleDefinition || !slot.DeclareAtStore || item.StackType != StackType.Int32) return;
        int start = block.IndexOf(definition);
        if (start < 0) return;
        var values = slot.LoadCount == 1
            ? LoopRecovery.IterationSource(array, item, window.Storage.LoadCoercion) as ArrayValues
            : vector.InitializerCount == 0 && copies != null && window.Length is > 0 and <= VectorInitializer.MaxElements
                ? MergeCopies(block, start, slot, window) : null;
        if (values == null) return;
        item.IterationCoercion = null;
        definition.Children[0] = values;
        function.Rewrites++;
    }

    // 只合并连续、按下标递增的完整写入，源向量必须只用于这些复制。
    // 单次相邻使用允许按原序拼入元素。中间有调用或重复复制时保留源快照，不能重算实参。
    private ArrayValues? MergeCopies(List<StLoc> block, int start, ILVariable slot, Window window)
    {
        int count = slot.LoadCount - 1;
        if (count <= 0 || count > window.Length || start + count >= block.Count) return null;
        var elements = new List<ILInstruction>(count);
        StLoc? source = null;
        int offset = 0, uses = 0;
        for (int i = 1; i <= count; i++)
        {
            if (block[start + i] is not { Variable: null, Value: Instruction
                    { Children: [LdLoc target, ..] } write } || target.Variable != slot || offset >= window.Length) return null;
            if (write is { Operation: BoundStoreElem { CloneStruct: false, DirectStorage: not null },
                Children: [_, Instruction { Operation: BoundLoadConst { Value: int index } },
                    { ResultType: StackType.Int32 } value] } && index == offset)
            {
                elements.Add(Int32Representation.StoreValue(value));
                offset++;
                continue;
            }
            if (!copies!.TryGetValue(write, out int position) || position != offset ||
                write.Children[1] is not LdLoc { Variable: { IsSingleDefinition: true, DeclareAtStore: true,
                    Definitions: [{ Value: Instruction { Operation: BoundNewArray { Access: ArrayAccess.Direct,
                        InitializerCount: > 0 } input } } origin] } } from ||
                input.Layout.Storage != window.Storage || source != null && origin != source) return null;
            source = origin;
            elements.Add(new ArraySpread(from));
            offset += input.InitializerCount;
            uses++;
        }
        if (offset != window.Length || source == null || uses != source.Variable!.LoadCount ||
            !source.Value.Children.All(v => v.ResultType == StackType.Int32)) return null;
        var values = new ArrayValues(Array.ConvertAll(source.Value.Children, Int32Representation.StoreValue), source.Value.Origin);
        var originSite = block[start].Origin;
        block.RemoveRange(start + 1, count);
        if (uses == 1 && start > 0 && block[start - 1] == source &&
            elements.TakeWhile(e => e is not ArraySpread).All(e => SemanticHelper.MayReorder(values, e)))
        {
            int spread = elements.FindIndex(static e => e is ArraySpread);
            elements.RemoveAt(spread);
            elements.InsertRange(spread, values.Children);
            block.RemoveAt(start - 1);
        }
        else source.Children[0] = values;
        slot.LoadCount = 1;
        return new ArrayValues([.. elements], originSite);
    }
}
