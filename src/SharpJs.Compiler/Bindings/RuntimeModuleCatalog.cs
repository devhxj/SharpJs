using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Bindings;

/// <summary>Index the runtime module without making every public method a compilation root.</summary>
internal sealed class RuntimeModuleCatalog(ModuleRecord module)
{
    public const string AssemblyName = "SharpJs.Runtime";
    public const string TypeName = AssemblyName + ".RuntimeModule";
    public ModuleRecord Module { get; } = module;
    private readonly Dictionary<string, MethodDefinitionHandle> _methods = new(StringComparer.Ordinal);
    private readonly HashSet<string> _exports = new(StringComparer.Ordinal);

    public static bool IsRuntimeAssembly(LoadedAssembly assembly) => assembly.Name == AssemblyName;

    public bool TryGetMethod(string name, out MethodDefinitionHandle handle) => _methods.TryGetValue(name, out handle);
    public bool IsExport(string name) => _exports.Contains(name);

    public static RuntimeModuleCatalog? TryLoad(AssemblySet set, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var assembly = set.Find(AssemblyName);
        if (assembly is null || !assembly.TryFindType(TypeName, out var runtimeType)) return null;
        var metadata = assembly.Metadata;
        var type = metadata.GetTypeDefinition(runtimeType);
        var attributes = AttributeDecoder.Decode(assembly, type.GetCustomAttributes(), formatter, ModuleScanner.AttributeFullName);
        if (!attributes.Any(a => a.ArgumentsComplete && a.Arguments is [BindingTable.RuntimeModulePath]))
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                $"{TypeName} 缺少有效的 [ESModule(\"runtime.mjs\")] 声明。"));
            return null;
        }
        var catalog = new RuntimeModuleCatalog(ModuleScanner.Describe(assembly, runtimeType,
            BindingTable.RuntimeModulePath, formatter, diagnostics));
        foreach (var handle in type.GetMethods())
        {
            var method = metadata.GetMethodDefinition(handle);
            if (!method.Attributes.HasFlag(MethodAttributes.Static) || method.RelativeVirtualAddress == 0) continue;
            var name = TypePlan.ModuleMethodName(catalog.Module, handle, metadata.GetString(method.Name), [], formatter);
            if (!catalog._methods.TryAdd(name, handle))
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"运行时方法名重复 '{name}'。"));
            if (method.Attributes.HasFlag(MethodAttributes.Public))
                catalog._exports.Add(name);
        }
        return catalog;
    }
}
