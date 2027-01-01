using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>按全部实参和正常返回点证明引用非空、i4 已有符号化或值类型结果独立。调用和初始化器仍在原位置执行。</summary>
/// <remarks>私有参数向方法内传播，确定目标的调用结果向调用方传播。二者可以互相依赖，
/// 例如 Compare(Forward(x))。只求解一次，未知的输入或自相依赖的调用环无法自行建立证明。</remarks>
internal sealed class DirectCallFacts : LexicalFlowVisitor
{
    private readonly record struct Result(LoadedAssembly Image, MethodDefinitionHandle Handle, StackType Type);
    private readonly record struct Fact(Result Result, ILVariable? Parameter = null);
    private readonly HashSet<Fact> required = [];
    private readonly FactDependencies<Fact> dependencies = new();
    private bool complete, hasReturn;
    private StackType resultType;
    private Int32Representation integers;

    /// <summary>由 DirectArguments 核准所有直接调用点后登记。任意一处实参未知就保留该形参的转换。</summary>
    internal void ObserveInput(ILVariable parameter, IEnumerable<(StructuredMethodIr Caller, bool Export, ILInstruction Value)> sites)
    {
        required.Clear();
        foreach (var (caller, export, value) in sites)
            if (!Integers(caller, export).IsSignedValue(value)) return;
        dependencies.Add(new(default, parameter), required);
    }

    private Int32Representation Integers(StructuredMethodIr tree, bool export) =>
        new(tree, export, requires: Require, returnsSigned: Require);

    /// <summary>参数可以来自另一处调用的返回值。与返回点共用依赖图，避免以递归转发自身证明非空。</summary>
    internal void ObserveReferences(ILVariable parameter, int index, List<ILInstruction[]> sites)
    {
        if (sites.Count == 0) return;
        required.Clear();
        foreach (var arguments in sites)
            if (index >= arguments.Length || !NonNull(arguments[index])) return;
        dependencies.Add(new(default, parameter), required);
    }

    private bool NonNull(ILInstruction value) =>
        ReferenceFacts.NonNull(value, returnsNonNull: Require, requiresNonNull: Require);

    /// <summary>所有方法完成变换后运行一次。参数事实写入所属变量，发射时只查询带栈类型的调用结果。</summary>
    internal Func<BoundCall, bool> Analyze(IEnumerable<(IrMethod Method, StructuredMethodIr Body)> methods)
    {
        List<StructuredMethodIr>? valueCallers = null;
        foreach (var (method, tree) in methods)
        {
            if (tree.HasValueCalls) (valueCallers ??= []).Add(tree);
            if (method is not { Assembly: { } image, GenericParameterCount: 0,
                Instantiation.IsEmpty: true, StateMachine: null, AsyncResult: null } || method.ReturnType == TypeInfo.Void)
                continue;
            tree.Cancellation.ThrowIfCancellationRequested();
            required.Clear();
            hasReturn = false;
            complete = true;
            // 实例调用仅参与值复制分析。引用和整数事实仍限于原来的静态入口。
            resultType = method.IsInstance ? StackType.ValueType :
                method.ReturnMarshal.Kind is Emit.ValueKind.Int32 or Emit.ValueKind.UInt32
                ? StackType.Int32 : StackType.Object;
            integers = Integers(tree, export: false);
            Visit(tree.Body, Root);
            if (!complete || !hasReturn) continue;
            dependencies.Add(new(new Result(image, method.MethodHandle, resultType)), required);
        }

        var proven = new HashSet<Result>();
        foreach (var fact in dependencies.Resolve())
            if (fact.Parameter is { StackType: StackType.Object } reference) reference.NonNullInput = true;
            else if (fact.Parameter is { } input) input.SignedInput = true;
            else proven.Add(fact.Result);
        bool Known(BoundCall call) => Target(call) is { } method && proven.Contains(method);
        if (valueCallers != null && proven.Any(static result => result.Type == StackType.ValueType))
            foreach (var tree in valueCallers)
            {
                tree.Cancellation.ThrowIfCancellationRequested();
                new CopyFacts.CallResults(tree, Known).Run();
            }
        // 独立的值类型结果也可能是空 Nullable，不能把存储证明解释为非空证明。
        return call => call.ResultType != StackType.ValueType && Known(call);
    }

    private static Result? Target(BoundCall call) => call is
        { DispatchSlot: null, ResultType: StackType.Object or StackType.Int32, CloneReturn: false } or
        { DispatchSlot: null, ResultType: StackType.ValueType } ? call.Target switch
        {
            IrModuleCallTarget { IsBoundary: false } target => new(target.Assembly, target.Handle, call.ResultType.Value),
            IrInternalStaticCallTarget { Instance.IsEmpty: true } target => new(target.Assembly, target.Handle, call.ResultType.Value),
            IrInstanceCallTarget { HasManagedOwner: true, FixedImplementation: true, NativeReceiver: false,
                ConstrainedNeedsBox: false } target when call.ResultType == StackType.ValueType =>
                new(target.Assembly, target.Handle, StackType.ValueType),
            _ => null
        } : null;

    protected override void Visit(Flow? flow, Scope scope)
    {
        if (!complete) return;
        if (flow is ReturnValue result) Observe(result.Value);
        else base.Visit(flow, scope);
    }

    // 表达式内部的 lambda、局部函数和容器有独立的返回语义，只检查当前方法的出口。
    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is Transfer { End: MethodReturn, Children: [var result] }) Observe(result);
    }

    private void Observe(ILInstruction result)
    {
        if (!hasReturn && result.ResultType == StackType.ValueType) resultType = StackType.ValueType;
        hasReturn = true;
        complete &= result.ResultType == resultType && resultType switch
        {
            StackType.Int32 => integers.IsSignedValue(result),
            StackType.ValueType => CopyFacts.IndependentResult(result, Require),
            _ => NonNull(result)
        };
    }

    private bool Require(BoundCall call)
    {
        if (Target(call) is not { } target) return false;
        required.Add(new(target));
        return true;
    }

    private bool Require(ILVariable parameter)
    {
        required.Add(new(default, parameter));
        return true;
    }
}
