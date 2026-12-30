using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;

namespace SharpJs.Compiler.Metadata;

/// <summary>只登记从应用或引用库显式声明的 ESM 导入。声明不提供托管实现，也不注册 BCL 绑定。</summary>
internal sealed class ExternalMembers(TypeNameFormatter formatter, List<Diagnostic> diagnostics)
{
    internal HashSet<string> Files { get; } = new(ModuleOutputPath.Comparer);
    private readonly HashSet<(LoadedAssembly, TypeDefinitionHandle)> inspected = [];
    private readonly Dictionary<(LoadedAssembly, TypeDefinitionHandle), Dictionary<MethodDefinitionHandle, HostMember>> types = [];

    // AssemblySet 在解析 MemberRef 时才加载引用库。只检查已解析的声明类型，
    // 不能把库内其他 Chunk 一并加入应用入口。当前映像的 MethodDef 也复用同一个索引。
    internal bool IsExternal(LoadedAssembly image, TypeDefinitionHandle type)
    {
        if (inspected.Add((image, type)))
        {
            var declaration = AttributeDecoder.Decode(image, image.Metadata.GetTypeDefinition(type).GetCustomAttributes(),
                formatter, ContractNames.ChunkAttribute).FirstOrDefault();
            if (declaration != null) Read(image, type, declaration);
        }
        return types.ContainsKey((image, type));
    }

    internal HostMember? Resolve(LoadedAssembly image, TypeDefinitionHandle type, MethodDefinitionHandle member) =>
        types.GetValueOrDefault((image, type))?.GetValueOrDefault(member);

    internal bool Read(LoadedAssembly image, TypeDefinitionHandle type, DecodedAttribute declaration)
    {
        inspected.Add((image, type));
        if (!declaration.Named.TryGetValue(ExternalModule.Import, out var specifier)) return false;
        var metadata = image.Metadata;
        var owner = metadata.GetTypeDefinition(type);
        if (!ModuleDeclaration.IsStaticClass(owner))
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleNotStaticClass, DiagnosticSeverity.Error,
                $"外部模块 {image.Name}::{image.TypeName(type)} 必须为静态类。"));
            return true;
        }
        if (!ExternalModule.TryRead(!declaration.Arguments.IsEmpty, specifier as string, out var source, out var reason))
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error,
                $"模块类 {image.Name}::{image.TypeName(type)} 的导入说明符无效（{reason}）。"));
            return true;
        }
        if (source.StartsWith("./", StringComparison.Ordinal)) Files.Add(source[2..]);
        var members = new Dictionary<MethodDefinitionHandle, HostMember>();
        types.Add((image, type), members);
        foreach (var field in owner.GetFields())
            Report(metadata.GetString(metadata.GetFieldDefinition(field).Name), ExternalModule.InvalidDeclaration);

        var getters = new Dictionary<MethodDefinitionHandle, PropertyDefinitionHandle>();
        foreach (var handle in owner.GetProperties())
        {
            var accessors = metadata.GetPropertyDefinition(handle).GetAccessors();
            if (!accessors.Getter.IsNil && accessors.Setter.IsNil) getters.Add(accessors.Getter, handle);
        }
        foreach (var handle in owner.GetMethods())
        {
            var method = metadata.GetMethodDefinition(handle);
            var property = getters.TryGetValue(handle, out var getter);
            var spelling = metadata.GetString(property ? metadata.GetPropertyDefinition(getter).Name : method.Name);
            var name = AttributeDecoder.WireName(image, handle, formatter) ??
                (property ? AttributeDecoder.WireName(image, getter, formatter) : null) ?? spelling;
            var signature = method.DecodeSignature(formatter, Instantiation.Empty);
            var valid = (method.Attributes & (MethodAttributes.Static | MethodAttributes.PinvokeImpl)) == MethodAttributes.Static &&
                HostDeclaration.IsNative(method) && (property ? signature.ParameterTypes.IsEmpty :
                    !method.Attributes.HasFlag(MethodAttributes.SpecialName));
            var inline = AttributeDecoder.Decode(image, method.GetCustomAttributes(), formatter, ContractNames.SnippetAttribute).Any();
            var byRef = TypeShapeInfo.HasByReferenceShape(signature.ReturnType) ||
                signature.ParameterTypes.Any(TypeShapeInfo.HasByReferenceShape);
            if (ExternalModule.CheckMember(valid, inline, byRef, name) is { } error)
            {
                Report(spelling, error);
                continue;
            }
            var (spread, optional) = WebProjection.HostParameters(image, method, formatter, platform: false);
            members.Add(handle, new(property ? HostOperation.Read : HostOperation.Invoke, null, name,
                SpreadLast: spread, OptionalCount: optional, Import: source));
        }

        return true;

        void Report(string name, string reason) => diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidContractArgument,
            DiagnosticSeverity.Error, $"{image.Name}::{image.TypeName(type)}.{name}（{reason}）。"));
    }
}
