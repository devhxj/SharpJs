using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>按当前编译的实际绑定行记录已验证的语义，供 ILAst 变换使用。</summary>
/// <remarks>
/// 先核对程序集和方法句柄，再把证明附到当前绑定行。消费者按行身份匹配，
/// 否则不同映像中同签名的实现可能错误地复用证明并消去一次调用。
/// </remarks>
internal sealed class BindingFacts(RuntimeCallFacts? runtime = null, AssemblySet? assemblies = null)
{
    internal RuntimeCallFacts? Runtime { get; } = runtime;
    internal AssemblySet? Assemblies { get; } = assemblies;
    internal LambdaBodies Lambdas { get; } = new();
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), IteratorSource> iterators = [];
    internal readonly record struct IteratorSource(AsyncIterationProtocol? Async, bool HasCleanup);

    internal void ObserveIterator(IrMethod method, StateMachineBindings body)
    {
        if (method.StateMachine?.Kind is not (StateMachineKind.Iterator or StateMachineKind.AsyncIterator) || method.IsInstance ||
            !method.Instantiation.IsEmpty || method.ReturnType.Args is not [var element] ||
            !SuspensionShape.Classify(method.ReturnType).Reusable) return;
        var code = TypeShapeInfo.PrimitiveCode(element);
        if (PrimitiveSignature.IsValue(code) || code == PrimitiveTypeCode.String)
            iterators[(method.Assembly!, method.MethodHandle)] = new(method.StateMachine?.Kind == StateMachineKind.AsyncIterator
                ? new AsyncIterationProtocol(method.Context!, element) : null, body.HasCleanup);
    }

    internal IteratorSource? Iterator(IrModuleCallTarget call) =>
        !call.IsBoundary && iterators.TryGetValue((call.Assembly, call.Handle), out var source) ? source : null;
    private readonly Dictionary<BindingEntry, VerifiedBindingFacts> implementations = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<(LoadedAssembly, System.Reflection.Metadata.MethodDefinitionHandle), VerifiedBindingFacts> managed = [];
    internal VerifiedBindingFacts Managed(IrInternalStaticCallTarget target) =>
        managed.GetValueOrDefault((target.Assembly, target.Handle));

    /// <summary>从普通托管方法提取事实。初始化器可能抛出异常，不能随调用一起省略。</summary>
    internal void ObserveManaged(IrMethod implementation)
    {
        if (implementation.Assembly is not { } assembly || !implementation.Instantiation.IsEmpty ||
            implementation.IsInstance) return;
        var reader = assembly.Metadata;
        var owner = reader.GetMethodDefinition(implementation.MethodHandle).GetDeclaringType();
        if (TypeFacts.HasPreciseInitializer(reader, reader.GetTypeDefinition(owner))) return;
        var facts = VerifiedMethodSemantics.Read(implementation).ReadBindingFacts();
        if (facts.Rewrite != ScalarRewrite.None)
            managed[(assembly, implementation.MethodHandle)] = facts;
    }
    internal VerifiedBindingFacts For(BindingEntry entry) => implementations.GetValueOrDefault(entry);
    internal bool HasConcatenation { get; private set; }
    internal bool HasOrdinalEquality { get; private set; }

    public void Observe(BindingEntry entry, IrMethod implementation)
    {
        if (entry.SelfHosted is not { } source || implementation.Assembly != source.Assembly ||
            implementation.MethodHandle != source.Handle) return;
        var method = VerifiedMethodSemantics.Read(implementation);
        var facts = method.ReadBindingFacts();
        // 直接检查实现的参数表示和已验证的操作。绑定签名只负责找到实现，不能替代行为证明。
        facts = facts with
        {
            OrdinalEquality = facts.OrdinalEquality && implementation.HasPrimitiveSignature(
                PrimitiveTypeCode.Boolean, PrimitiveTypeCode.String, PrimitiveTypeCode.String),
            StringLength = facts.StringLength && implementation.HasPrimitiveSignature(
                PrimitiveTypeCode.Int32, PrimitiveTypeCode.String),
            StringCharacter = facts.StringCharacter && implementation.HasPrimitiveSignature(
                PrimitiveTypeCode.Char, PrimitiveTypeCode.String, PrimitiveTypeCode.Int32)
        };
        // 只有完整方法体及 CLR 参数签名同时匹配，才允许当前行申请对应的字符串变换。
        if (facts.OrdinalEquality) facts = facts with { Rewrite = ScalarRewrite.StringEquality };
        else if (facts.Concatenation) facts = facts with { Rewrite = ScalarRewrite.Concatenate };
        else if (facts.StringLength) facts = facts with { Rewrite = ScalarRewrite.StringLength };
        if (facts == default) return;
        implementations[entry] = facts;
        HasConcatenation |= facts.Concatenation;
        HasOrdinalEquality |= facts.OrdinalEquality;
    }
}
