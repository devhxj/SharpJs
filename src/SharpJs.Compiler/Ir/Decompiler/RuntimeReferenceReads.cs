using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>从自举实现的 ILSpy 树证明首个参数只在入口立即解引用一次。</summary>
/// <remarks>只沿当前已验证且无初始化副作用的自举方法之间的直接调用，按映像和方法定义缓存，不保留可变树。</remarks>
internal sealed class RuntimeReferenceReads(BindingTable? bindings)
{
    private readonly record struct Method(LoadedAssembly Assembly, MethodDefinitionHandle Handle);
    private readonly Dictionary<Method, bool> proven = [];
    private readonly Dictionary<Method, Method> forwarders = [];

    /// <summary>自举模块中的私有辅助方法也可能位于转发链上。等所有方法登记完再解析目标，避免依赖声明顺序。</summary>
    internal void Observe(LoadedAssembly assembly, MethodDefinitionHandle handle, ILAstMethodResult tree)
    {
        if (bindings?.Sources.GetValueOrDefault(assembly)?.IsBuiltIn == true && ImmediateRead(assembly, tree) is { } target)
            forwarders[new(assembly, handle)] = target;
    }

    internal bool AcceptsValue(BoundOperation operation)
    {
        if (operation is BoundCall { DispatchSlot: null, SpreadLast: false,
            Target: IrBoundCallTarget { Binding.SelfHosted: { } implementation } })
            return implementation.IsBuiltIn && ReadsOnce(new(implementation.Assembly, implementation.Handle));

        return operation is BoundRuntimeCall { DispatchSlot: null, Operation: var protocol } &&
            bindings?.Operations.GetValueOrDefault(protocol) is { } source &&
            ReadsOnce(new(source.Assembly, source.Handle));
    }

    private bool ReadsOnce(Method method)
    {
        if (proven.TryGetValue(method, out var known)) return known;
        if (bindings?.Operations.GetValueOrDefault(RuntimeOp.Dereference) is { } dereference &&
            method == new Method(dereference.Assembly, dereference.Handle))
            return proven[method] = true;
        // 只沿已经通过同一管线验证的调用边。转发链可能成环，递归调用本身不提供证明。
        proven[method] = false;
        return proven[method] = forwarders.TryGetValue(method, out var target) && ReadsOnce(target);
    }

    private Method? ImmediateRead(LoadedAssembly assembly, ILAstMethodResult tree)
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
            first != use || call.Method.MetadataToken is not { Kind: HandleKind.MethodDefinition } token)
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
                _ => null
            };
            if (current == null) return null;
        }
        // 例如 TupleAddress → TupleItems → Deref。转发期间也不允许先执行其他调用。
        if (!call.Arguments.Skip(1).All(arg => arg is IL.LdLoc or IL.LdcI4 or IL.LdNull or IL.LdStr)) return null;
        var image = call.Method.ParentModule?.MetadataFile;
        return ILSpyImageResolver.Matches(image, assembly) ? new(assembly, (MethodDefinitionHandle)token) : null;
    }
}
