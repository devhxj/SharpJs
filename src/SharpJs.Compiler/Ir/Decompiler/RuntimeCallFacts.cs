using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>从自举实现的 ILSpy 树证明参数读取方式和返回载体的来源。</summary>
/// <remarks>只沿当前已验证且无初始化副作用的自举方法之间的直接调用，按映像和方法定义缓存，不保留可变树。</remarks>
internal sealed class RuntimeCallFacts(BindingTable? bindings)
{
    private readonly record struct Method(LoadedAssembly Assembly, MethodDefinitionHandle Handle);
    private readonly Forwarders reads = new(bindings, RuntimeOp.Dereference);
    private readonly Forwarders queries = new(bindings, RuntimeOp.CreateQuery);
    private readonly Dictionary<Method, (Method Factory, Projection Shape)> projections = [];
    private Method? captureCallback;
    // 单独预览方法时没有整个应用的可达闭包，保守保留环境捕获。
    internal bool RequiresContext { get; set; } = true;
    /// <summary>可达的地址比较需要跨方法识别同一位置。保留结构体内部指针链和字段的存储身份。</summary>
    internal bool ComparesAddresses { get; set; } = true;
    internal bool IsIdentityCapture(BoundOperation operation) => !RequiresContext && captureCallback is { } capture &&
        operation is BoundCall { DispatchSlot: null, SpreadLast: false, CloneReturn: false,
            Target: IrModuleCallTarget target } && capture == new Method(target.Assembly, target.Handle);
    internal readonly record struct Projection(bool Filter, bool Indexed);

    /// <summary>自举模块中的私有辅助方法也可能位于转发链上。等所有方法登记完再解析目标，避免依赖声明顺序。</summary>
    internal void Observe(LoadedAssembly assembly, MethodDefinitionHandle handle, ILAstMethodResult tree)
    {
        if (bindings?.Sources.GetValueOrDefault(assembly)?.IsBuiltIn != true) return;
        var method = new Method(assembly, handle);
        if (bindings.Operations.GetValueOrDefault(RuntimeOp.CaptureCallback) is { } capture &&
            capture.Assembly == assembly && capture.Handle == handle)
            captureCallback = method;
        if (ImmediateRead(assembly, tree) is { } target) reads.Add(method, target);
        if (ReturnedFactory(assembly, tree) is { } factory) queries.Add(method, factory);
        // 只有直接原样转发源与回调的入口才能复用工厂协议。带参数校验、预取、
        // 委托比较或可变选项的包装器仍须实际执行，不从成员名或签名猜测行为。
        if (tree.Function?.Body is IL.BlockContainer { Blocks: [var block] } &&
            block.Instructions is [IL.Leave { IsLeavingFunction: true, Value: IL.Call { Arguments: [
                IL.LdLoc { Variable: { Kind: IL.VariableKind.Parameter, Index: 0 } },
                IL.LdLoc { Variable: { Kind: IL.VariableKind.Parameter, Index: 1 } },
                IL.LdcI4 { Value: 0 or 1 } filter, IL.LdcI4 { Value: 0 or 1 } indexed] } call }] &&
            call.Method.IsStatic && DirectMethod(assembly, call) is { } operation)
            projections[method] = (operation, new(filter.Value != 0, indexed.Value != 0));
    }

    internal bool AcceptsValue(BoundOperation operation)
    {
        if (operation is BoundCall { DispatchSlot: null, SpreadLast: false,
            Target: IrBoundCallTarget { Binding.SelfHosted: { } implementation } })
            return implementation.IsBuiltIn && reads.Reaches(new(implementation.Assembly, implementation.Handle));

        return operation is BoundRuntimeCall { DispatchSlot: null, Operation: var protocol } &&
            bindings?.Operations.GetValueOrDefault(protocol) is { } source &&
            reads.Reaches(new(source.Assembly, source.Handle));
    }

    internal bool ReturnsQuery(BoundOperation operation) => operation is BoundCall { DispatchSlot: null, CloneReturn: false,
        Target: IrBoundCallTarget { Binding.SelfHosted: { IsBuiltIn: true } source } } &&
        queries.Reaches(new(source.Assembly, source.Handle));

    internal Projection? QueryProjection(BoundOperation operation) =>
        operation is BoundCall { DispatchSlot: null, SpreadLast: false, CloneReturn: false, Arity: 2,
            Target: IrBoundCallTarget { Binding.SelfHosted: { IsBuiltIn: true } source } } &&
        projections.TryGetValue(new(source.Assembly, source.Handle), out var projection) &&
        bindings?.Operations.GetValueOrDefault(RuntimeOp.QueryProjection) is { } factory &&
        projection.Factory == new Method(factory.Assembly, factory.Handle) && queries.Reaches(projection.Factory)
            ? projection.Shape : null;

    private sealed class Forwarders(BindingTable? table, RuntimeOp operation)
    {
        private readonly Dictionary<Method, bool> proven = [];
        private readonly Dictionary<Method, Method> targets = [];
        internal void Add(Method method, Method target) => targets[method] = target;

        internal bool Reaches(Method method)
        {
            if (proven.TryGetValue(method, out var known)) return known;
            if (table?.Operations.GetValueOrDefault(operation) is { } root &&
                method == new Method(root.Assembly, root.Handle)) return proven[method] = true;
            // 只沿已经通过同一管线验证的调用边。转发链可能成环，递归调用本身不提供证明。
            proven[method] = false;
            return proven[method] = targets.TryGetValue(method, out var target) && Reaches(target);
        }
    }

    // 返回值必须直接来自同一工厂，或来自当前基本块中该工厂唯一一次写入的局部。
    // 这里只证明返回对象支持迭代，工厂调用、参数检查和查询的惰性求值均原样保留。
    private static Method? ReturnedFactory(LoadedAssembly assembly, ILAstMethodResult tree)
    {
        if (tree.Function is not { } function) return null;
        Method? factory = null;
        foreach (var instruction in function.Descendants)
        {
            if (instruction is not IL.Leave { IsLeavingFunction: true } exit) continue;
            var value = exit.Value;
            if (value is IL.LdLoc { Variable: { AddressCount: 0, StoreInstructions: [IL.StLoc store] } } &&
                store.Parent is IL.Block block && exit.Parent == block && store.ChildIndex < exit.ChildIndex)
                value = store.Value;
            if (value is not IL.Call { Method.IsStatic: true } call || DirectMethod(assembly, call) is not { } target ||
                factory != null && target != factory) return null;
            factory = target;
        }
        return factory;
    }

    private static Method? ImmediateRead(LoadedAssembly assembly, ILAstMethodResult tree)
    {
        var function = tree.Function;
        if (function?.Body is not IL.BlockContainer body) return null;
        // 同一参数若被拆为多个生存期，单看第一个变量不能证明全方法只有这一次读取。
        IL.ILVariable? parameter = null;
        foreach (var variable in function.Variables)
        {
            if (variable is not { Kind: IL.VariableKind.Parameter, Index: 0 }) continue;
            if (parameter != null) return null;
            parameter = variable;
        }
        if (parameter is not { AddressCount: 0, StoreInstructions.Count: 0, LoadInstructions: [IL.LdLoc use] } ||
            use.Parent is not IL.Call { Method.IsStatic: true, Arguments: [var first, ..] } call ||
            first != use)
            return null;

        // 只沿入口的首个操作数下降。前面的任何副作用、短路或异常处理都可能改变取值时机。
        var current = body.EntryPoint.Instructions.FirstOrDefault(i => i is not IL.Nop);
        while (current != call)
        {
            current = current switch
            {
                IL.StLoc store => store.Value,
                IL.Leave leave => leave.Value,
                IL.Call { Arguments: [var receiver, ..] } => receiver,
                IL.Comp comparison => comparison.Left,
                IL.Conv conversion => conversion.Argument,
                IL.IfInstruction condition => condition.Condition,
                IL.NullCoalescingInstruction coalescing => coalescing.ValueInst,
                _ => null
            };
            if (current == null) return null;
        }
        // 例如 TupleAddress → TupleItems → Deref。转发期间也不允许先执行其他调用。
        if (!call.Arguments.Skip(1).All(arg => arg is IL.LdLoc or IL.LdcI4 or IL.LdNull or IL.LdStr)) return null;
        return DirectMethod(assembly, call);
    }

    private static Method? DirectMethod(LoadedAssembly assembly, IL.Call call) =>
        call.Method.MetadataToken is { Kind: HandleKind.MethodDefinition } token &&
        ILSpyImageResolver.Matches(call.Method.ParentModule?.MetadataFile, assembly)
            ? new(assembly, (MethodDefinitionHandle)token) : null;
}
