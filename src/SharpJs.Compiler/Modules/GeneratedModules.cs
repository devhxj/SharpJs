using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Modules;

/// <summary>Resolved output locations for a single compilation, independent of the assembly lifetime.</summary>
public sealed record GeneratedModules(string Runtime, string Bindings, string Types)
{
    internal static GeneratedModules Defaults { get; } = new(
        ModuleOutputPath.DefaultName(ModuleOutputPath.Role.Runtime),
        ModuleOutputPath.DefaultName(ModuleOutputPath.Role.Bindings),
        ModuleOutputPath.DefaultName(ModuleOutputPath.Role.Types));

    internal string[] Paths => [Runtime, Bindings, Types];
    public bool Contains(string path) => path == Runtime || path == Bindings || path == Types;
}

/// <summary>Producer declarations and compiler-owned outputs are resolved before user modules are scanned.</summary>
internal sealed record ModuleCatalog(GeneratedModules Outputs, RuntimeModuleCatalog? Runtime)
{
    public static ModuleCatalog Discover(AssemblySet set, TypeNameFormatter formatter,
        List<Diagnostic> diagnostics, string? typesPath = null)
    {
        var runtime = RuntimeModuleCatalog.TryLoad(set, formatter, diagnostics);
        var defaults = GeneratedModules.Defaults;
        var bindings = defaults.Bindings;
        var provider = set.Find(Path.GetFileNameWithoutExtension(BindingScanner.CoreBindingsAssemblyFileName));
        if (provider is not null)
        {
            var attributes = AttributeDecoder.Decode(provider,
                provider.Metadata.GetAssemblyDefinition().GetCustomAttributes(), formatter,
                "System.Reflection.AssemblyMetadataAttribute");
            foreach (var attribute in attributes)
                if (attribute.Arguments is ["SharpJs.BindingsModule", string path])
                    bindings = path;
        }

        var outputs = new GeneratedModules(runtime?.Module.OutputPath ?? defaults.Runtime,
            Normalize(bindings), Normalize(typesPath ?? defaults.Types));
        foreach (var (path, _) in ModuleOutputPath.FindConflicts(outputs.Paths, static path => path))
            diagnostics.Add(new Diagnostic(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error,
                $"生成模块的输出路径冲突：{path}。"));
        return new ModuleCatalog(outputs, runtime);

        string Normalize(string raw)
        {
            if (ModuleOutputPath.TryNormalize(raw, out var path, out var reason, [])) return path;
            diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error,
                $"生成模块路径 '{raw}' 无效（{reason}）。"));
            return string.Empty;
        }
    }
}
