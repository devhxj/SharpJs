using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>把入口处直接初始化的引用类型闭包还原为词法捕获。任何额外读取都保留整个帧。</summary>
/// <remarks>所有编辑在核对完读点后一次提交。构造回调与枚举之间的写入仍写回同一绑定，
/// 不能在创建查询时复制字段值。循环内分配的帧具有不同身份，不能共用入口参数。</remarks>
internal sealed class LambdaFrame
{
    private readonly ILVariable receiver;
    private readonly Dictionary<string, CaptureBinding> fields = new(StringComparer.Ordinal);
    private readonly HashSet<Instruction> initializers = [];
    private readonly List<Action> changes = [];
    private List<ILVariable>? temporaries;
    private int uses;
    private bool projected;

    private LambdaFrame(ILVariable receiver, string key) => (this.receiver, Key) = (receiver, key);
    internal string Key { get; }

    internal static LambdaFrame? Open(StructuredMethodIr function)
    {
        if (function.Body == null || FlowSequence.First(function.Body) is not Operations
            { Block.Statements: [ { Variable: { IsSingleDefinition: true,
                DeclareAtStore: true } variable, Value: Instruction { Operation: BoundNewObj { Arity: 0 } create } }, .. ] stores } ||
            function.Bindings?.Lambdas.Fields(create.TypeKey) is not { } layout || stores.Count <= layout.Count) return null;

        var frame = new LambdaFrame(variable, create.TypeKey);
        var removed = new HashSet<StLoc> { stores[0] };
        for (int i = 1; frame.fields.Count < layout.Count; i++)
        {
            // 入口可以在初始化字段之前执行独立语句。保留其位置和异常顺序，遇到任何
            // 借出未完成初始化的帧或提前读取字段的操作，下面的直接写入验证必须失败。
            if (i >= stores.Count) return null;
            if (!stores[i].Value.Reads(variable)) continue;
            if (stores[i] is not { Variable: null, Value: Instruction { Operation: BoundStoreField
                    { NeedsClone: false, ReceiverIsByRef: false, ReceiverIsValueType: false, AssignedType: null } field,
                    Children: [var target, var value] } store } || !frame.IsReceiver(target) ||
                !layout.Contains(field.FieldJsName) || frame.fields.ContainsKey(field.FieldJsName)) return null;
            if (value is LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter, LoadCount: 1,
                    AddressCount: 0, StoreCount: 0 } input } &&
                function.Method.Parameters[input.Index] is { Marshal.Kind: not Emit.ValueKind.Boolean } parameter &&
                LocalFunctions.CanCapture(parameter, field.FieldMarshal))
            {
                frame.fields.Add(field.FieldJsName, new(new(parameter, CaptureAccess.Load), parameter));
                removed.Add(stores[i]);
            }
            else
            {
                // 初始化器在原来的写入位置执行，既不能挪到回调中，也不能在全部声明前借出帧。
                // 外层保留自己的参数和局部，即使与帧字段同名也按声明身份区分。
                if (value.ResultType is not { } type || value.Reads(variable) ||
                    !CaptureBinding.CanDeclare(type, field.FieldMarshal)) return null;
                var local = new ILVariable(VariableKind.StackSlot, type)
                    { Name = JsIdentifier.Escape(field.FieldJsName), DeclareAtStore = true };
                var binding = CaptureBinding.Local(field.FieldJsName, type, field.FieldMarshal, value, local);
                frame.fields.Add(field.FieldJsName, binding);
                frame.changes.Add(() => (function.LambdaLocals ??= []).Add(local));
                if (!binding.AdoptInitializer(stores, stores[i], value, frame.changes))
                    frame.changes.Add(() => store.Rewrite(binding.Read with { Access = CaptureAccess.Declare }, [store.Children[1]]));
            }
            frame.initializers.Add(store);
        }
        frame.uses = layout.Count;
        frame.changes.Add(() => stores.RemoveAll(removed.Contains));
        return frame;
    }

    internal bool IsReceiver(ILInstruction value) => value is LdLoc { IsAddress: false } load && load.Variable == receiver;

    internal Instruction? Capture(BoundLoadField field, SourcePosition? origin)
    {
        if (!fields.TryGetValue(field.FieldJsName, out var binding) || field.Type != binding.Read.StackType) return null;
        // 先按可重绑定的字段安排回调里的求值顺序。等所有兄弟回调和外层写入都已核对，
        // 再共享只读和构造类型证明，否则较晚发现的一次写入可能使先前的判空被错误删除。
        var read = new Instruction(binding.Read with { ReadOnly = false, ConstructedType = null, Defined = false },
            field.Type, [], origin);
        changes.Add(() => read.Rewrite(binding.Read, []));
        return read;
    }

    /// <summary>外层和回调中的写入必须针对同一词法绑定。赋值表达式还要保留写入时的结果，
    /// 不能等后续实参执行后再读。只有检查完所有回调才能把外层读取标为只读。</summary>
    internal BoundCapture? Write(BoundStoreField field)
    {
        if (field.NeedsClone || field.ReceiverIsByRef || field.ReceiverIsValueType ||
            !fields.TryGetValue(field.FieldJsName, out var binding) || binding.Read.Marshal.Kind != field.FieldMarshal.Kind ||
            field.AssignedType is { } type && type != binding.Read.StackType) return null;
        binding.MarkWritten();
        return binding.Read with { Access = field.AssignedType == null ? CaptureAccess.Store : CaptureAccess.Assign };
    }

    internal void Observe(Instruction node)
    {
        if (node.Children.Length == 0 || !IsReceiver(node.Children[0]) || initializers.Contains(node)) return;
        switch (node.Operation)
        {
            case BoundLoadField { NeedsClone: false } read when
                fields.TryGetValue(read.FieldJsName, out var binding) && binding.Read.StackType == read.Type:
                changes.Add(() => node.Rewrite(binding.Read, []));
                uses++;
                break;
            case BoundStoreField write when Write(write) is { } capture:
                changes.Add(() => node.Rewrite(capture, [node.Children[1]]));
                uses++;
                break;
        }
    }

    internal void Replace(ILInstruction parent, int index, ExpressionFactoryValue body)
    {
        changes.Add(() => parent.Children[index] = body);
        if (body.Locals.Count != 0) (temporaries ??= []).AddRange(body.Locals);
        projected = true;
        // 缓存形式还在同一接收者上读取一次委托槽。框架访问与缓存读取必须同时消失。
        uses += parent.Children[index] is NullCoalescingStore ? 2 : 1;
    }

    /// <summary>局部函数直接以帧为接收者。与字段投影一起提交，任何遗漏读点都保留原来的调用。</summary>
    internal void ReplaceCall(Action replace)
    {
        changes.Add(replace);
        projected = true;
        uses++;
    }

    internal bool Commit(StructuredMethodIr function)
    {
        if (!projected || uses != receiver.LoadCount) return false;
        foreach (var change in changes) change();
        foreach (var binding in fields.Values)
            if (!binding.Read.ReadOnly && binding.Parameter is { } parameter)
                function.Parameters[parameter.Index].WrittenByCapture = true;
        if (temporaries != null) function.Temporaries.AddRange(temporaries);
        return true;
    }
}
