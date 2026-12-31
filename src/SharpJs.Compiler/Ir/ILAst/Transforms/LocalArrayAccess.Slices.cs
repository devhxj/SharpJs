using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalArrayAccess
{
    private readonly record struct Slice(Instruction Source, int Size, int Start, int End);
    private Dictionary<Instruction, Slice>? _slices;
    private static readonly InlineTemplate[] SliceMethods =
        [InlineTemplate.NativeMethod("slice", 1), InlineTemplate.NativeMethod("slice", 2), InlineTemplate.NativeMethod("slice", 3)];

    /// <summary>只展开已绑定的向量复制。JS slice 会截短越界端点，必须先证明两端合法且有序。</summary>
    /// <remarks>源必须是本方法新建的向量。参数、结构体副本和跨协变转换的结果仍走托管分配器。
    /// 只消去直接嵌套的常量构造，不重复或丢弃用户表达式的求值。</remarks>
    private Instruction? SliceOrigin(ILInstruction value)
    {
        if (value is not Instruction { Operation: BoundCall { RuntimeOperation: RuntimeOp.ArraySlice,
                DispatchSlot: null, Target: IrBoundCallTarget { ArrayFactory: { } layout } },
                Children: [LdLoc receiver, Instruction range] } call ||
            Origin(receiver) is not { Operation: BoundNewArray allocation } source || !ReferenceFacts.NonNull(receiver) ||
            function.Bindings?.Assemblies is not { } set ||
            !FrameworkTypeInfo.SameType(set, layout.Element.Owner ?? set.Main, layout.Element, allocation.Layout.Element))
            return null;
        int size = allocation.InitializerCount > 0 ? allocation.InitializerCount :
            source.Children is [Instruction { Operation: BoundLoadConst { Value: int length } }] ? length : -1;
        if (size < 0) return null;
        int start = 0, end = size;
        if (range is { Operation.RuntimeOperation: RuntimeOp.RangeCreate, Children: [var left, var right] })
        {
            if (Offset(left, size) is not { } first || Offset(right, size) is not { } last ||
                first < 0 || first > last || last > size) return null;
            start = first;
            end = last;
        }
        else if (range is not { Operation.RuntimeOperation: RuntimeOp.RangeAll, Children: [] }) return null;

        (_slices ??= []).Add(call, new(source, size, start, end));
        CountUse(receiver);
        call.NonNullResult = true;
        return call;

        static int? Offset(ILInstruction endpoint, int size) => endpoint switch
        {
            Instruction { Operation.RuntimeOperation: RuntimeOp.IndexFromStart,
                Children: [Instruction { Operation: BoundLoadConst { Value: int amount } }] } when amount >= 0 => amount,
            Instruction { Operation.RuntimeOperation: RuntimeOp.IndexCreate,
                Children: [Instruction { Operation: BoundLoadConst { Value: int amount } },
                    Instruction { Operation: BoundLoadConst { Value: int direction } }] }
                when amount >= 0 && direction is 0 or 1 => direction == 1 ? size - amount : amount,
            _ => null
        };
    }

    /// <summary>只在源和所有切片都局部使用时消去布局。空切片传出时可能观察到共享空数组身份。</summary>
    private void RequireLocalSlices(HashSet<Instruction> local)
    {
        if (_slices == null) return;
        // 每个源都是 newarr，切片之间没有传递边。先汇总每个源，再一次性决定其所有副本。
        foreach (var (call, slice) in _slices)
            if (!local.Contains(call)) local.Remove(slice.Source);
        foreach (var (call, slice) in _slices)
            if (!local.Contains(slice.Source)) local.Remove(call);
    }

    private void MaterializeSlice(Instruction call, Slice slice)
    {
        ILInstruction[] args = slice.End < slice.Size ? [call.Children[0], Number(slice.Start), Number(slice.End)]
            : slice.Start > 0 ? [call.Children[0], Number(slice.Start)] : [call.Children[0]];
        var target = new IrInlineCallTarget(SliceMethods[args.Length - 1]);
        call.Rewrite(new BoundCall(StackType.Object, target, args.Length, false), args);
        function.Rewrites++;

        Instruction Number(int value) => new(new BoundLoadConst(StackType.Int32, value), StackType.Int32, [], call.Origin);
    }
}
