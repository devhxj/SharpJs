using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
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

    public static bool IsRuntimeAssembly(LoadedAssembly assembly) =>
        assembly.Name == AssemblyName && WhiteList.Find(assembly) == WhiteList.Runtime;

    public bool TryGetMethod(string name, out MethodDefinitionHandle handle) => index.Methods.TryGetValue(name, out handle);
    public bool IsExport(string name) => index.Exports.Contains(name);

    public static RuntimeModuleCatalog? TryLoad(AssemblySet set, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var assembly = set.Find(AssemblyName);
        if (assembly is null || !IsRuntimeAssembly(assembly)) return null;
        if (Volatile.Read(ref builtIn) is { } shared)
            return new RuntimeModuleCatalog(shared.Attach(assembly), shared);
        int initialDiagnostics = diagnostics.Count;
        var metadata = assembly.Metadata;
        var modules = ModuleRecord.Declarations(assembly, formatter).ToArray();
        if (modules.Length != 1 || modules[0].Attribute is not { ArgumentsComplete: true, Arguments: [string raw] } ||
            !ModuleOutputPath.TryNormalize(raw, out var path, out _, []))
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                $"{AssemblyName} 需要唯一且路径有效的 [ESModule] 声明。"));
            return null;
        }
        var type = metadata.GetTypeDefinition(modules[0].Handle);
        var module = ModuleRecord.Describe(assembly, modules[0].Handle, path, formatter, diagnostics);
        var index = new Index(module);
        foreach (var handle in type.GetMethods())
        {
            var method = metadata.GetMethodDefinition(handle);
            var rawName = metadata.GetString(method.Name);
            var exported = ModuleRecord.IsExport(method);
            var name = TypePlan.ModuleMethodName(module, handle, rawName, [], formatter);
            if (!method.Attributes.HasFlag(MethodAttributes.Static) || method.RelativeVirtualAddress == 0) continue;
            if (!index.Methods.TryAdd(name, handle))
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"运行时方法名重复 '{name}'。"));
            if (exported)
                index.Exports.Add(name);
        }
        // 生成器已按声明方法去重。这里仅把同一 MVID 下的令牌连接到实际的模块导出名。
        foreach (var (operation, token) in WhiteList.Runtime.Operations)
        {
            var handle = (MethodDefinitionHandle)MetadataTokens.EntityHandle(token);
            var method = metadata.GetMethodDefinition(handle);
            var name = TypePlan.ModuleMethodName(module, handle, metadata.GetString(method.Name), [], formatter);
            if (!index.Exports.Contains(name) || index.Methods[name] != handle)
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"运行时操作 {operation} 缺少公开静态实现。"));
            else index.Operations.Add(operation, name);
        }
        if (diagnostics.Count == initialDiagnostics)
            Interlocked.CompareExchange(ref builtIn, index, null);
        return new RuntimeModuleCatalog(module, index);
    }
}
