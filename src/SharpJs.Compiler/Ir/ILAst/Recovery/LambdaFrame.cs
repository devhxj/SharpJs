using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>把入口处只保存形参的引用类型闭包还原为词法捕获。任何额外读取都保留整个帧。</summary>
/// <remarks>所有编辑在核对完读点后一次提交。构造回调与枚举之间的写入仍写回同一绑定，
/// 不能在创建查询时复制字段值。循环内分配的帧具有不同身份，不能共用入口参数。</remarks>
internal sealed class LambdaFrame
{
    private readonly ILVariable receiver;
    private readonly Dictionary<string, IrParameter> fields = new(StringComparer.Ordinal);
    private readonly HashSet<Instruction> initializers = [];
    private readonly HashSet<IrParameter> writes = [];
    private readonly List<Action> changes = [];
    private int uses;
    private bool projected;

    private LambdaFrame(ILVariable receiver, string key) => (this.receiver, Key) = (receiver, key);
    internal string Key { get; }

    internal static LambdaFrame? Open(StructuredMethodIr function)
    {
        var entry = function.Body;
        while (entry is Sequence sequence) entry = sequence.First;
        if (entry is not Operations { Block.Statements: [ { Variable: { IsSingleDefinition: true,
                DeclareAtStore: true } variable, Value: Instruction { Operation: BoundNewObj { Arity: 0 } create } }, .. ] stores } ||
            function.Bindings?.Lambdas.Fields(create.TypeKey) is not { } layout || stores.Count <= layout.Count) return null;

        var frame = new LambdaFrame(variable, create.TypeKey);
        for (int i = 1; i <= layout.Count; i++)
        {
            if (stores[i] is not { Variable: null, Value: Instruction { Operation: BoundStoreField { NeedsClone: false } field,
                    Children: [var target, LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter, LoadCount: 1,
                        AddressCount: 0, StoreCount: 0 } input }] } store } || !frame.IsReceiver(target) ||
                !layout.Contains(field.FieldJsName)) return null;
            var parameter = function.Method.Parameters[input.Index];
            if (!LocalFunctions.CanCapture(parameter, field.FieldMarshal) || parameter.Marshal.Kind == Emit.ValueKind.Boolean ||
                !frame.fields.TryAdd(field.FieldJsName, parameter)) return null;
            frame.initializers.Add(store);
        }
        frame.uses = layout.Count;
        frame.changes.Add(() => stores.RemoveRange(0, layout.Count + 1));
        return frame;
    }

    internal bool IsReceiver(ILInstruction value) => value is LdLoc { IsAddress: false } load && load.Variable == receiver;

    internal Instruction? Capture(BoundLoadField field, SourcePosition? origin) =>
        fields.TryGetValue(field.FieldJsName, out var parameter) && field.Type == parameter.StackType
            ? new Instruction(new BoundCapture(parameter, CaptureAccess.Load), field.Type, [], origin) : null;

    internal void Observe(Instruction node)
    {
        if (node.Children.Length == 0 || !IsReceiver(node.Children[0]) || initializers.Contains(node)) return;
        switch (node.Operation)
        {
            case BoundLoadField { NeedsClone: false } read when
                fields.TryGetValue(read.FieldJsName, out var parameter) && parameter.StackType == read.Type:
                changes.Add(() => node.Rewrite(new BoundCapture(parameter, CaptureAccess.Load)
                    { ReadOnly = !writes.Contains(parameter) }, []));
                uses++;
                break;
            case BoundStoreField { NeedsClone: false } write when
                fields.TryGetValue(write.FieldJsName, out var parameter) && parameter.Marshal.Kind == write.FieldMarshal.Kind:
                writes.Add(parameter);
                changes.Add(() => node.Rewrite(new BoundCapture(parameter, CaptureAccess.Store), [node.Children[1]]));
                uses++;
                break;
        }
    }

    internal void Replace(Instruction call, int index, ExpressionFactoryValue body)
    {
        changes.Add(() => call.Children[index] = body);
        projected = true;
        // 缓存形式还在同一接收者上读取一次委托槽。框架访问与缓存读取必须同时消失。
        uses += call.Children[index] is NullCoalescingStore ? 2 : 1;
    }

    internal bool Commit()
    {
        if (!projected || uses != receiver.LoadCount) return false;
        foreach (var change in changes) change();
        return true;
    }
}
