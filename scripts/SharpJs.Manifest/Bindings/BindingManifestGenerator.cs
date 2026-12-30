using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Bindings;

/// <summary>
/// Pure-metadata manifest and scaffold generator inspired by Jazor's <c>Jazor.CLR.Generator</c>
/// (<c>doc/&lt;Module&gt;.md</c> + <c>module/&lt;Module&gt;.cs</c>). Reads implementation assemblies through
/// <see cref="System.Reflection.Metadata"/> without loading assemblies or pulling in Roslyn.
/// Every consumer-accessible member gets a deterministic <c>_&lt;16-hex-sha256&gt;</c> identity via
/// <see cref="JsNaming.HashName"/>; unmapped entries default to <c>[Jazor(Op.Discard, ...)]</c> so authors
/// can implement and verify them one by one.
/// </summary>
internal static partial class BindingManifestGenerator
{
    /// <summary>
    /// Computes the Jazor-aligned module name (<c>&lt;SimpleName&gt;Module</c> or
    /// <c>&lt;SimpleName&gt;T&lt;Arity&gt;Module</c> for generic types).
    /// </summary>
    public static string GetModuleName(string metadataFullTypeName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(metadataFullTypeName);
        // A nested type can inherit its generic parameters from the enclosing
        // definition, with no arity suffix on its own metadata name.
        var path = metadataFullTypeName[(metadataFullTypeName.LastIndexOf('.') + 1)..];
        return string.Join("_", path.Split('/').Select(TypeSegment)) + "Module";
    }

    private static string TypeSegment(string leaf)
    {
        var tick = leaf.IndexOf('`');
        if (tick < 0 || tick == leaf.Length - 1)
            return leaf;
        var simple = leaf[..tick];
        var arityText = leaf[(tick + 1)..];
        return int.TryParse(arityText, NumberStyles.None, CultureInfo.InvariantCulture, out var arity) && arity > 0
            ? $"{simple}T{arity}"
            : leaf.Replace('`', '_');
    }

    /// <summary>按类型生成清单和绑定骨架。跳过无法解析或模块名冲突的类型，并记录对应诊断。</summary>
    /// <remarks>
    /// 两份输出使用同一组去重、排序后的行。已有实现仅在骨架中留下签名注释。
    /// <paramref name="includeInherited"/> 展开能解析的基类；继承行保留声明类型，并代入派生类提供的实参。
    /// </remarks>
    public static ImmutableArray<EmittedFile> Generate(
        AssemblySet set,
        IReadOnlyList<string> typeNames,
        TypeNameFormatter formatter,
        BindingTable activeBindings,
        List<Diagnostic> diagnostics,
        bool includeInherited = false,
        OptimizationIndex? optimizations = null)
    {
        var files = new List<EmittedFile>();
        var usedModuleNames = new HashSet<string>(StringComparer.Ordinal);

        foreach (var rawTypeName in typeNames.Distinct(StringComparer.Ordinal).OrderBy(static n => n, StringComparer.Ordinal))
        {
            if (!set.TryFindType(rawTypeName, out var assembly, out var typeHandle))
            {
                diagnostics.Add(new Diagnostic(
                    DiagnosticIds.UnmappedApi,
                    DiagnosticSeverity.Error,
                    $"manifest 找不到类型定义：{rawTypeName}。"));
                continue;
            }

            var moduleName = GetModuleName(rawTypeName);
            if (!usedModuleNames.Add(moduleName))
            {
                diagnostics.Add(new Diagnostic(
                    DiagnosticIds.DuplicateModulePath,
                    DiagnosticSeverity.Error,
                    $"manifest 模块名冲突：{moduleName}（类型 {rawTypeName}）。"));
                continue;
            }

            var metadata = assembly.Metadata;
            var typeDef = metadata.GetTypeDefinition(typeHandle);
            var typeGenericParams = ReadGenericParameters(metadata, typeDef.GetGenericParameters());
            var typeArgs = GenericArguments(typeGenericParams, TypeSource.GenericParameter);
            var displayTypeName = Naming.TypeWithArgs(assembly.TypeName(typeHandle), typeArgs);

            var owner = new MethodDispatch.Owner(assembly, typeHandle, new(typeArgs, []));
            var manifest = ReadManifest(set, owner, formatter, activeBindings, optimizations ?? OptimizationIndex.BuiltIns, includeInherited);
            files.Add(new EmittedFile($"doc/{moduleName}.md", RenderMarkdown(moduleName, displayTypeName, assembly.Name, manifest)));
            files.Add(new EmittedFile($"module/{moduleName}.cs", RenderScaffold(moduleName, displayTypeName, typeGenericParams, manifest)));
        }

        return [.. files.OrderBy(static f => f.RelativePath, StringComparer.Ordinal)];
    }

    private readonly record struct TypeParameter(string Name, GenericParameterAttributes Attributes);

    private static ImmutableArray<TypeInfo> GenericArguments(ImmutableArray<TypeParameter> parameters, TypeSource source) =>
        parameters.Select((p, index) => new TypeInfo(p.Name, source, GenericParameterIndex: index)).ToImmutableArray();

    private static ImmutableArray<TypeParameter> ReadGenericParameters(MetadataReader metadata, GenericParameterHandleCollection handles)
    {
        if (handles.Count == 0) return [];
        var builder = ImmutableArray.CreateBuilder<TypeParameter>(handles.Count);
        foreach (var handle in handles)
        {
            var parameter = metadata.GetGenericParameter(handle);
            builder.Add(new(metadata.GetString(parameter.Name), parameter.Attributes));
        }
        return builder.MoveToImmutable();
    }
}
