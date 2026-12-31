using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>为可安全嵌套的静态方法建立词法归属和发射名称。</summary>
/// <remarks>
/// 编译器生成名只能提供候选。只有元数据能唯一确定外层方法，且使用点和栈槽验证
/// 都允许时，发射器才能把模块级函数移入该方法，否则其他调用方可能失去对它的访问。
/// </remarks>
internal sealed partial class LocalFunctions
{
    public Dictionary<IrMethod, List<IrMethod>> Children { get; } = new(ReferenceEqualityComparer.Instance);
    public Dictionary<string, string> Names { get; } = new(StringComparer.Ordinal);
    private readonly Dictionary<IrMethod, HashSet<string>> visible = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<IrMethod, IrMethod> parents = new(ReferenceEqualityComparer.Instance);
    private Func<string, bool>? moduleReserved;

    /// <summary>同一组局部函数可相互调用，只有它们与外层函数共享这一组名称。</summary>
    internal void ReserveVisible(IrMethod method, JsNameScope scope)
    {
        if (visible.TryGetValue(method, out var names))
            foreach (var name in names) scope.Reserve(name);
        if (Projections.TryGetValue(method, out var projection))
            foreach (var name in projection.Captures.Values) scope.Reserve(name);
    }

    /// <summary>嵌套函数引用模块符号时，每一层形参都可能遮蔽导入，即使它没有被函数捕获。</summary>
    internal void ReserveEnclosingParameters(IrMethod method, JsNameScope scope)
    {
        while (parents.TryGetValue(method, out var parent))
        {
            foreach (var parameter in parent.Parameters) scope.Reserve(parameter.Name);
            method = parent;
        }
    }

    public Dictionary<IrMethod, Projection> Projections { get; } = new(ReferenceEqualityComparer.Instance);
    public HashSet<IrMethod> Forwarders { get; } = new(ReferenceEqualityComparer.Instance);

    internal sealed record Candidate(IrMethod Method, IrMethod Owner, string Name);
    internal sealed record ResumedOwner(IrMethod MoveNext, StructuredMethodIr Body);

    public static LocalFunctions Analyze(List<(IrMethod Ir, bool IsExport)> methods, IReadOnlyList<IrMethod> initializers,
        IReadOnlyDictionary<IrMethod, Candidate> potential, IReadOnlySet<string>? required,
        Func<string, bool> reserved, Func<ILAstSession> inspection,
        IReadOnlyDictionary<IrMethod, ResumedOwner> resumed)
    {
        var result = new LocalFunctions { moduleReserved = reserved };
        var candidates = Allocate(potential.Values, required, reserved);
        // Reuse the inspection pipeline's real LocalFunctionDecompiler,
        // DelegateConstruction and TransformDisplayClassUsage results. The
        // inspection session is owned by the caller; execution semantics
        // continue to use the verified CFG.
        var proofs = candidates.Count > 0 ? LocalFunctionUseSites.Prove(candidates, inspection()) : [];
        result.Build(methods, initializers, required, candidates, proofs, resumed);
        return result;
    }

    /// <summary>分配导入名称前确定潜在词法父级。能否实际嵌套仍由最终使用点和捕获证明决定。</summary>
    internal static IReadOnlyDictionary<IrMethod, Candidate> Discover(List<(IrMethod Ir, bool IsExport)> methods)
    {
        var candidates = new Dictionary<IrMethod, Candidate>(ReferenceEqualityComparer.Instance);
        var owners = new Dictionary<LoadedAssembly, Dictionary<(TypeDefinitionHandle, string), IrMethod?>>();
        foreach (var (candidate, export) in methods)
        {
            if (export || candidate.IsInstance || candidate.GenericParameterCount != 0 ||
                candidate.Assembly is not { } assembly) continue;
            var metadata = assembly.Metadata;
            var definition = metadata.GetMethodDefinition(candidate.MethodHandle);
            var raw = metadata.GetString(definition.Name);
            if (!CompilerGeneratedName.TryDecodeMethod(raw, out var generated) ||
                generated.Kind != CompilerGeneratedMethodKind.LocalFunction ||
                !definition.GetCustomAttributes().Any(a => assembly.AttributeTypeName(metadata.GetCustomAttribute(a).Constructor) ==
                    typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute).FullName!) ||
                (definition.Attributes & MethodAttributes.MemberAccessMask) is not (MethodAttributes.Private or MethodAttributes.Assembly)) continue;
            var ownerName = generated.OwnerName;

            // 生成名不带外层方法的签名。同类型的重载若无法区分，保留模块级声明。
            if (!owners.TryGetValue(assembly, out var index))
                owners.Add(assembly, index = IndexOwners(assembly));
            if (!index.TryGetValue((definition.GetDeclaringType(), ownerName), out var owner) ||
                owner is null || owner == candidate) continue;
            candidates.Add(candidate, new(candidate, owner, generated.Name));
        }
        return candidates;

        // 只为出现候选的程序集建索引。句柄仅在所属模块内唯一，重复键保留歧义标记。
        Dictionary<(TypeDefinitionHandle, string), IrMethod?> IndexOwners(LoadedAssembly assembly)
        {
            var index = new Dictionary<(TypeDefinitionHandle, string), IrMethod?>();
            var metadata = assembly.Metadata;
            foreach (var (method, _) in methods)
            {
                if (method.IsInstance || method.GenericParameterCount != 0 ||
                    method.Assembly != assembly) continue;
                var definition = metadata.GetMethodDefinition(method.MethodHandle);
                var key = (definition.GetDeclaringType(), metadata.GetString(definition.Name));
                if (!index.TryAdd(key, method)) index[key] = null;
            }
            return index;
        }
    }

    private static List<Candidate> Allocate(IEnumerable<Candidate> potential, IReadOnlySet<string>? required,
        Func<string, bool> reserved)
    {
        var candidates = new List<Candidate>();
        foreach (var group in potential.Where(c => required?.Contains(c.Method.JsName) != true).GroupBy(c => c.Owner))
        {
            var scope = new JsNameScope(reserved);
            foreach (var parameter in group.Key.Parameters) scope.Reserve(parameter.Name);
            foreach (var local in group)
                foreach (var parameter in local.Method.Parameters) scope.Reserve(parameter.Name);
            foreach (var (candidate, name) in scope.Declare(group.Select(Declaration)))
                candidates.Add(candidate with { Name = name });
        }
        return candidates;

        // 局部函数和闭包帧的生成名含有易变的源码序号，只使用外层声明、源名称和显式参数。
        static JsDeclaration<Candidate> Declaration(Candidate local)
        {
            var method = local.Method;
            var parameters = method.Parameters.Where(p => !CompilerGeneratedName.IsDisplayClass(p.Type));
            var identity = $"{method.Assembly!.Name}|{local.Owner.DisplayName}|{method.ReturnType.SignatureIdentity} {local.Name}(" +
                string.Join(",", parameters.Select(p => p.Type.SignatureIdentity)) + ")";
            return new(local, JsIdentifier.Escape(local.Name), local.Name, identity);
        }
    }
}
