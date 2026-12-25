using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Bindings;

/// <summary>按需提供运行时方法。只有被调用的操作会进入编译闭包。</summary>
internal sealed class RuntimeModuleCatalog
{
    public const string AssemblyName = ContractNames.RuntimeAssembly;
    public ModuleRecord Module { get; }
    private readonly Index index;

    // 只发布校验成功且 MVID 与生成清单一致的索引。缓存里只有元数据行号、字符串
    // 和操作号，不保留上一次编译的 ModuleRecord、读取器或诊断。
    private static Index? builtIn;

    private sealed class Index(ModuleRecord module)
    {
        private readonly TypeDefinitionHandle type = module.TypeHandle;
        private readonly int token = module.TypeToken;
        private readonly string name = module.TypeName;
        private readonly string path = module.OutputPath;
        private readonly IReadOnlyDictionary<EntityHandle, string>? names = module.Names;
        public readonly Dictionary<string, MethodDefinitionHandle> Methods = new(StringComparer.Ordinal);
        public readonly HashSet<string> Exports = new(StringComparer.Ordinal);
        public readonly Dictionary<RuntimeOp, string> Operations = [];

        public ModuleRecord Attach(LoadedAssembly assembly) => new(assembly, type, token, name, path) { Names = names };
    }

    private RuntimeModuleCatalog(ModuleRecord module, Index index) => (Module, this.index) = (module, index);

    public string? Resolve(RuntimeOp operation) => index.Operations.GetValueOrDefault(operation);

    public static bool IsRuntimeAssembly(LoadedAssembly assembly) => assembly.Name == AssemblyName;

    public bool TryGetMethod(string name, out MethodDefinitionHandle handle) => index.Methods.TryGetValue(name, out handle);
    public bool IsExport(string name) => index.Exports.Contains(name);

    public static RuntimeModuleCatalog? TryLoad(AssemblySet set, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var assembly = set.Find(AssemblyName);
        if (assembly is null) return null;
        bool generated = WhiteList.Find(assembly.Name, BindingDeclarations.ModuleVersionId(assembly)) != null;
        if (generated && Volatile.Read(ref builtIn) is { } shared)
            return new RuntimeModuleCatalog(shared.Attach(assembly), shared);
        int initialDiagnostics = diagnostics.Count;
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
        var module = ModuleScanner.Describe(assembly, modules[0].Handle, path, formatter, diagnostics);
        var index = new Index(module);
        foreach (var handle in type.GetMethods())
        {
            var method = metadata.GetMethodDefinition(handle);
            var rawName = metadata.GetString(method.Name);
            var exported = ModuleRecord.IsExport(method);
            var name = TypePlan.ModuleMethodName(module, handle, rawName, [], formatter);
            foreach (var attribute in AttributeDecoder.Decode(assembly, method.GetCustomAttributes(), formatter,
                         ContractNames.RuntimeIntrinsicAttribute))
            {
                if (!exported || method.RelativeVirtualAddress == 0 ||
                    !BindingDeclarations.TryGetOperation(attribute, out var operation))
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"运行时方法 '{rawName}' 的操作声明无效，必须指定已知操作并提供公开静态方法体。"));
                else if (index.Operations.TryGetValue(operation, out var existing) && existing != name)
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"运行时操作 {operation} 重复映射到 '{existing}' 和 '{name}'。"));
                else
                    index.Operations[operation] = name;
            }
            if (!method.Attributes.HasFlag(MethodAttributes.Static) || method.RelativeVirtualAddress == 0) continue;
            if (!index.Methods.TryAdd(name, handle))
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"运行时方法名重复 '{name}'。"));
            if (exported)
                index.Exports.Add(name);
        }
        if (generated && diagnostics.Count == initialDiagnostics)
            Interlocked.CompareExchange(ref builtIn, index, null);
        return new RuntimeModuleCatalog(module, index);
    }
}
