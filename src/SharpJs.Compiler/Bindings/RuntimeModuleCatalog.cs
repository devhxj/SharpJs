using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Bindings;

/// <summary>Index the runtime module without making every public method a compilation root.</summary>
internal sealed class RuntimeModuleCatalog(ModuleRecord module)
{
    public const string AssemblyName = "SharpJs.Runtime";
    public ModuleRecord Module { get; } = module;
    private readonly Dictionary<string, MethodDefinitionHandle> _methods = new(StringComparer.Ordinal);
    private readonly HashSet<string> _exports = new(StringComparer.Ordinal);
    private readonly Dictionary<RuntimeOp, string> _operations = [];

    public string? Resolve(RuntimeOp operation) => _operations.GetValueOrDefault(operation);

    public static bool IsRuntimeAssembly(LoadedAssembly assembly) => assembly.Name == AssemblyName;

    public bool TryGetMethod(string name, out MethodDefinitionHandle handle) => _methods.TryGetValue(name, out handle);
    public bool IsExport(string name) => _exports.Contains(name);

    public static RuntimeModuleCatalog? TryLoad(AssemblySet set, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var assembly = set.Find(AssemblyName);
        if (assembly is null) return null;
        var metadata = assembly.Metadata;
        var modules = (from handle in metadata.TypeDefinitions
                       from attr in AttributeDecoder.Decode(assembly, metadata.GetTypeDefinition(handle).GetCustomAttributes(),
                           formatter, ModuleScanner.AttributeFullName)
                       select (Handle: handle, Attribute: attr)).ToArray();
        if (modules.Length != 1 || modules[0].Attribute is not { ArgumentsComplete: true, Arguments: [string raw] } ||
            !ModuleOutputPath.TryNormalize(raw, out var path, out _, []))
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                $"{AssemblyName} 需要唯一且路径有效的 [ESModule] 声明。"));
            return null;
        }
        var type = metadata.GetTypeDefinition(modules[0].Handle);
        var catalog = new RuntimeModuleCatalog(ModuleScanner.Describe(assembly, modules[0].Handle,
            path, formatter, diagnostics));
        foreach (var handle in type.GetMethods())
        {
            var method = metadata.GetMethodDefinition(handle);
            var rawName = metadata.GetString(method.Name);
            var exported = ModuleRecord.IsExport(method);
            var name = TypePlan.ModuleMethodName(catalog.Module, handle, rawName, [], formatter);
            foreach (var attribute in AttributeDecoder.Decode(assembly, method.GetCustomAttributes(), formatter,
                         AssemblyName + ".RuntimeIntrinsicAttribute"))
            {
                if (!exported || method.RelativeVirtualAddress == 0 || !attribute.ArgumentsComplete ||
                    attribute.Arguments is not [int id] || !Enum.IsDefined((RuntimeOp)id))
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"运行时方法 '{rawName}' 的操作声明无效，必须指定已知操作并提供公开静态方法体。"));
                else if (catalog._operations.TryGetValue((RuntimeOp)id, out var existing) && existing != name)
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"运行时操作 {(RuntimeOp)id} 重复映射到 '{existing}' 和 '{name}'。"));
                else
                    catalog._operations[(RuntimeOp)id] = name;
            }
            if (!method.Attributes.HasFlag(MethodAttributes.Static) || method.RelativeVirtualAddress == 0) continue;
            if (!catalog._methods.TryAdd(name, handle))
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"运行时方法名重复 '{name}'。"));
            if (exported)
                catalog._exports.Add(name);
        }
        return catalog;
    }
}
