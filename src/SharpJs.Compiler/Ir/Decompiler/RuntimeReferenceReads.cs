using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>从自举实现的 ILSpy 树证明首个参数只在入口立即解引用一次。</summary>
/// <remarks>只接受当前运行时映像中可验证的直接调用。按方法定义缓存结论，不持有树或跨编译复用句柄。</remarks>
internal sealed class RuntimeReferenceReads(ILAstSession session, AssemblySet set)
{
    private readonly Dictionary<MethodDefinitionHandle, bool> proven = [];
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), IrModuleCallTarget> forwarders = [];

    /// <summary>只登记已验证的内部生产者对当前运行时的直接转发，不再次读取生产者的方法体。</summary>
    internal void Observe(SelfHostedBinding source, IrModuleCallTarget forwarding)
    {
        if (RuntimeModuleCatalog.IsRuntimeAssembly(forwarding.Assembly))
            forwarders[(source.Assembly, source.Handle)] = forwarding;
    }

    internal bool AcceptsValue(BoundOperation operation)
    {
        if (operation is BoundCall { DispatchSlot: null, SpreadLast: false,
            Target: IrBoundCallTarget { Binding.SelfHosted: { } implementation } })
            return implementation.IsRuntime ? ReadsOnce(implementation.Assembly, implementation.Handle) :
                forwarders.TryGetValue((implementation.Assembly, implementation.Handle), out var forwarding) &&
                ReadsOnce(forwarding.Assembly, forwarding.Handle);

        return operation is BoundRuntimeCall { DispatchSlot: null, Operation: var protocol } &&
            WhiteList.Runtime.Operations.TryGetValue(protocol, out var token) &&
            set.Find(RuntimeModuleCatalog.AssemblyName) is { } runtime && RuntimeModuleCatalog.IsRuntimeAssembly(runtime) &&
            ReadsOnce(runtime, (MethodDefinitionHandle)MetadataTokens.EntityHandle(token));
    }

    private bool ReadsOnce(LoadedAssembly runtime, MethodDefinitionHandle method)
    {
        if (proven.TryGetValue(method, out var known)) return known;
        // 转发链可能成环，尚未证明的递归调用不提供任何事实。
        proven[method] = false;
        return proven[method] = Prove(runtime, method);
    }

    private bool Prove(LoadedAssembly runtime, MethodDefinitionHandle method)
    {
        if (runtime.Metadata.GetMethodDefinition(method).RelativeVirtualAddress == 0) return false;
        var function = session.BorrowInput(runtime, method).Tree.Function;
        if (function?.Body is not IL.BlockContainer body) return false;
        // 同一参数若被拆为多个生存期，单看第一个变量不能证明全方法只有这一次读取。
        IL.ILVariable? parameter = null;
        foreach (var variable in function.Variables)
        {
            if (variable is not { Kind: IL.VariableKind.Parameter, Index: 0 }) continue;
            if (parameter != null) return false;
            parameter = variable;
        }
        if (parameter is not { AddressCount: 0, StoreInstructions.Count: 0, LoadInstructions: [IL.LdLoc use] } ||
            use.Parent is not IL.Call { Method.IsStatic: true, Arguments: [var first, ..] } call ||
            first != use || call.Method.MetadataToken is not { Kind: HandleKind.MethodDefinition } token ||
            !ILSpyImageResolver.Matches(call.Method.ParentModule?.MetadataFile, runtime))
            return false;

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
            if (current == null) return false;
        }
        if (WhiteList.Runtime.Operations[RuntimeOp.Dereference] == MetadataTokens.GetToken(token)) return true;
        // 例如 TupleAddress → TupleItems → Deref。转发期间也不允许先执行其他调用。
        return call.Arguments.Skip(1).All(arg => arg is IL.LdLoc or IL.LdcI4 or IL.LdNull) &&
            ReadsOnce(runtime, (MethodDefinitionHandle)token);
    }
}
