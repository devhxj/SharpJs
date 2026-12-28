using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>按当前编译的实际绑定行记录已验证的语义，供 ILAst 变换使用。</summary>
/// <remarks>
/// 先核对程序集和方法句柄，再把证明附到当前绑定行。消费者按行身份匹配，
/// 否则不同映像中同签名的实现可能错误地复用证明并消去一次调用。
/// </remarks>
internal sealed class BindingFacts(RuntimeReferenceReads? referenceReads = null)
{
    internal RuntimeReferenceReads? ReferenceReads { get; } = referenceReads;
    private readonly Dictionary<BindingEntry, VerifiedBindingFacts> implementations = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<(LoadedAssembly, System.Reflection.Metadata.MethodDefinitionHandle), VerifiedBindingFacts> managed = [];
    internal bool HasCandidates => implementations.Count > 0 || managed.Count > 0;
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
        if (facts.IntegerSelection != null || facts.Predicate != null)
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
        if (source.IsBuiltIn && method.ForwardedCall() is { } forwarding)
            ReferenceReads?.Observe(source, forwarding);
        var facts = method.ReadBindingFacts();
        // 直接检查实现的参数表示和已验证的操作。绑定签名只负责找到实现，不能替代行为证明。
        var strings = implementation.Parameters is [{ Type.Display: "string" }, { Type.Display: "string" }];
        var result = implementation.ReturnType.Display;
        facts = facts with
        {
            OrdinalEquality = facts.OrdinalEquality && strings && result == "bool",
            Concatenation = facts.Concatenation && strings && result == "string",
            StringLength = facts.StringLength && implementation.Parameters is [{ Type.Display: "string" }] && result == "int32",
            StringCharacter = facts.StringCharacter && implementation.Parameters is [{ Type.Display: "string" }, { Type.Display: "int32" }] &&
                result == "char"
        };
        if (facts == default) return;
        implementations[entry] = facts;
        HasConcatenation |= facts.Concatenation;
        HasOrdinalEquality |= facts.OrdinalEquality;
    }
}
