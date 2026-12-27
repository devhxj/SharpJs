using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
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
public static partial class BindingManifestGenerator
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
    /// <remarks>两份输出使用同一组去重、排序后的行。已有实现仅在骨架中留下签名注释。</remarks>
    public static ImmutableArray<EmittedFile> Generate(
        AssemblySet set,
        IReadOnlyList<string> typeNames,
        TypeNameFormatter formatter,
        BindingTable activeBindings,
        List<Diagnostic> diagnostics,
        string scaffoldNamespace = "SharpJs.Bindings.Core")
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
            var typeGenericParams = ReadGenericParameterNames(metadata, typeDef.GetGenericParameters());
            var typeArgs = GenericArguments(typeGenericParams, TypeSource.GenericParameter);
            var displayTypeName = Naming.TypeWithArgs(assembly.TypeName(typeHandle), typeArgs);

            var uniqueRows = ReadRows(metadata, typeDef, formatter, activeBindings, displayTypeName, typeArgs);
            files.Add(new EmittedFile($"doc/{moduleName}.md", RenderMarkdown(moduleName, displayTypeName, assembly.Name, uniqueRows)));
            files.Add(new EmittedFile($"module/{moduleName}.cs", RenderScaffold(scaffoldNamespace, moduleName, displayTypeName, typeGenericParams, uniqueRows)));
        }

        // A producer compiles this contract into its own assembly. Consumer projects
        // never need a reference to a public binding API or friend access to SharpJs.Web.
        if (files.Count > 0)
        {
            using var stream = typeof(BindingManifestGenerator).Assembly.GetManifestResourceStream("JazorContract.cs")!;
            using var reader = new StreamReader(stream);
            files.Add(new EmittedFile("JazorContract.cs", reader.ReadToEnd().ReplaceLineEndings("\n")));
        }
        return [.. files.OrderBy(static f => f.RelativePath, StringComparer.Ordinal)];
    }

    private static List<ManifestRow> ReadRows(MetadataReader metadata, TypeDefinition typeDef,
        TypeNameFormatter formatter, BindingTable activeBindings, string displayTypeName, ImmutableArray<TypeInfo> typeArgs)
    {
        var rows = new List<ManifestRow>();
        foreach (var methodHandle in typeDef.GetMethods())
        {
            var method = metadata.GetMethodDefinition(methodHandle);
            if (!IsConsumerAccessible(method.Attributes)) continue;
            var methodName = metadata.GetString(method.Name);
            if (methodName is ".cctor" or "Finalize") continue;

            var methodGenericParams = ReadGenericParameterNames(metadata, method.GetGenericParameters());
            var methodArgs = GenericArguments(methodGenericParams, TypeSource.GenericMethodParameter);
            var inst = new Instantiation(typeArgs, methodArgs);
            var sig = method.DecodeSignature(formatter, inst);
            if (ContainsUnsupportedPointer(sig)) continue;

            var fullSig = Naming.MethodSignatureText(sig, displayTypeName + "::" + methodName);
            var paramNames = ReadParameterNames(metadata, method, sig.ParameterTypes.Length);
            AddRow(fullSig, sig, methodName, methodGenericParams, paramNames);
        }

        foreach (var fieldHandle in typeDef.GetFields())
        {
            var field = metadata.GetFieldDefinition(fieldHandle);
            if ((field.Attributes & FieldAttributes.Literal) != 0 ||
                (field.Attributes & FieldAttributes.FieldAccessMask) is not
                    (FieldAttributes.Public or FieldAttributes.Family or FieldAttributes.FamORAssem)) continue;
            var type = field.DecodeSignature(formatter, new Instantiation(typeArgs, []));
            if (IsPointerType(type)) continue;
            var name = metadata.GetString(field.Name);
            var isStatic = (field.Attributes & FieldAttributes.Static) != 0;
            // 骨架把字段读取表示成无参方法，绑定键仍保留具体 IL 操作，避免顺带允许写入或取址。
            var operation = FieldBindings.ReadOperation(isStatic);
            var header = new SignatureHeader(SignatureKind.Method, SignatureCallingConvention.Default,
                isStatic ? SignatureAttributes.None : SignatureAttributes.Instance);
            var read = new MethodSignature<TypeInfo>(header, type, 0, 0, []);
            AddRow(FieldBindings.Signature(operation, type, displayTypeName, name), read, name, [], []);
        }

        void AddRow(string fullSig, MethodSignature<TypeInfo> sig, string methodName,
            ImmutableArray<string> methodGenericParams, string[] paramNames)
        {
            var hashName = JsNaming.HashName(fullSig);
            var isBound = activeBindings.TryGet(fullSig, out var existing);
            var status = !isBound || existing.Status == BindingStatus.Refused
                ? nameof(BindingKind.Discard)
                : existing.Kind.ToString();
            var note = isBound ? existing.FidelityNote : string.Empty;
            var diffCase = isBound ? existing.DifferentialCase : string.Empty;
            rows.Add(new ManifestRow(hashName, fullSig, status, isBound && existing.Status == BindingStatus.Bound,
                note, diffCase, sig, methodName, methodGenericParams, paramNames));
        }

        rows.Sort(static (l, r) =>
        {
            var c = string.CompareOrdinal(l.FullSignature, r.FullSignature);
            return c != 0 ? c : string.CompareOrdinal(l.HashName, r.HashName);
        });

        // 哈希名由签名确定。按完整签名去重，保留排序后的首行以及哈希碰撞时的不同签名。
        var uniqueRows = new List<ManifestRow>(rows.Count);
        foreach (var row in rows)
            if (uniqueRows.Count == 0 || uniqueRows[^1].FullSignature != row.FullSignature)
                uniqueRows.Add(row);
        return uniqueRows;
    }

    private static ImmutableArray<TypeInfo> GenericArguments(ImmutableArray<string> names, TypeSource source) =>
        names.Select((name, index) => new TypeInfo(name, source, GenericParameterIndex: index)).ToImmutableArray();

    private static bool IsConsumerAccessible(MethodAttributes attributes)
        => (attributes & MethodAttributes.MemberAccessMask) is MethodAttributes.Public or MethodAttributes.Family or MethodAttributes.FamORAssem;

    private static bool ContainsUnsupportedPointer(MethodSignature<TypeInfo> sig)
    {
        if (IsPointerType(sig.ReturnType)) return true;
        foreach (var param in sig.ParameterTypes)
            if (IsPointerType(param)) return true;
        return false;
    }

    private static bool IsPointerType(TypeInfo t)
        => TypeShapeInfo.IsPointer(t) || TypeShapeInfo.IsFunctionPointer(t) || TypeShapeInfo.IsPrimitive(t, PrimitiveTypeCode.TypedReference);

    private static ImmutableArray<string> ReadGenericParameterNames(MetadataReader metadata, GenericParameterHandleCollection handles)
    {
        if (handles.Count == 0) return [];
        var builder = ImmutableArray.CreateBuilder<string>(handles.Count);
        foreach (var handle in handles)
            builder.Add(metadata.GetString(metadata.GetGenericParameter(handle).Name));
        return builder.MoveToImmutable();
    }

    private static string[] ReadParameterNames(MetadataReader metadata, MethodDefinition method, int expectedCount)
    {
        var names = new string[expectedCount];
        foreach (var handle in method.GetParameters())
        {
            var param = metadata.GetParameter(handle);
            var idx = param.SequenceNumber - 1;
            if (idx >= 0 && idx < expectedCount)
                names[idx] = metadata.GetString(param.Name);
        }
        return names;
    }
}
