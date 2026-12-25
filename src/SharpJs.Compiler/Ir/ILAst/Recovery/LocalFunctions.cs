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

    public Dictionary<IrMethod, Projection> Projections { get; } = new(ReferenceEqualityComparer.Instance);
    public HashSet<IrMethod> Forwarders { get; } = new(ReferenceEqualityComparer.Instance);

    internal sealed record Candidate(IrMethod Method, IrMethod Owner, string RawName, string Name, string OwnerName);

    public static LocalFunctions Analyze(List<(IrMethod Ir, bool IsExport)> methods, IrMethod? initializer,
        IReadOnlySet<string>? required, Func<string, bool> reserved, Func<ILAstSession> inspection)
    {
        var result = new LocalFunctions();
        var candidates = Discover(methods, initializer, required, reserved);
        // Reuse the inspection pipeline's real LocalFunctionDecompiler,
        // DelegateConstruction and TransformDisplayClassUsage results. The
        // inspection session is owned by the caller; execution semantics
        // continue to use the verified CFG.
        var proofs = candidates.Count > 0 ? LocalFunctionUseSites.Prove(candidates, inspection()) : null;
        Build(result, methods, initializer, required, candidates, proofs);
        return result;
    }

    private static List<Candidate> Discover(List<(IrMethod Ir, bool IsExport)> methods, IrMethod? initializer,
        IReadOnlySet<string>? required, Func<string, bool> reserved)
    {
        var candidates = new List<Candidate>();
        var owners = new Dictionary<LoadedAssembly, Dictionary<(TypeDefinitionHandle, string), IrMethod?>>();
        var names = new HashSet<(IrMethod, string)>();
        foreach (var (candidate, export) in methods)
        {
            if (export || candidate.IsInstance || candidate.GenericParameterCount != 0 ||
                candidate.Assembly is not { } assembly || required?.Contains(candidate.JsName) == true) continue;
            var metadata = assembly.Metadata;
            var definition = metadata.GetMethodDefinition(candidate.MethodHandle);
            var raw = metadata.GetString(definition.Name);
            if (!CompilerGeneratedName.TryDecodeMethod(raw, out var generated) ||
                generated.Kind != CompilerGeneratedMethodKind.LocalFunction ||
                !definition.GetCustomAttributes().Any(a => assembly.AttributeTypeName(metadata.GetCustomAttribute(a).Constructor) ==
                    "System.Runtime.CompilerServices.CompilerGeneratedAttribute") ||
                (definition.Attributes & MethodAttributes.MemberAccessMask) is not (MethodAttributes.Private or MethodAttributes.Assembly)) continue;
            var ownerName = generated.OwnerName;
            var name = generated.Name;
            if (!JsIdentifier.CanBindImport(name) || JsIdentifier.IsEmitterName(name) ||
                reserved(name)) continue;

            // 生成名不带外层方法的签名。同类型的重载若无法区分，保留模块级声明。
            if (!owners.TryGetValue(assembly, out var index))
                owners.Add(assembly, index = IndexOwners(assembly));
            if (!index.TryGetValue((definition.GetDeclaringType(), ownerName), out var owner) ||
                owner is null || owner == candidate || owner.Parameters.Any(p => p.Name == name) ||
                !names.Add((owner, name))) continue;
            candidates.Add(new Candidate(candidate, owner, raw, name, ownerName));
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
                    method.Assembly != assembly || method == initializer) continue;
                var definition = metadata.GetMethodDefinition(method.MethodHandle);
                var key = (definition.GetDeclaringType(), metadata.GetString(definition.Name));
                if (!index.TryAdd(key, method)) index[key] = null;
            }
            return index;
        }
    }
}
