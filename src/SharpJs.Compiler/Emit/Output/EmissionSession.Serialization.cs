using System.Collections.Immutable;
using SharpJs.Compiler.Diagnostics;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>模块图检查通过后才打印文件，路径冲突时不交付部分产物。</summary>
        private ImmutableArray<EmittedFile> Serialize(List<ModuleDocument> documents, List<ModuleEmitPlan> modulePlans)
        {
            var files = new List<EmittedFile>(documents.Count + modulePlans.Count);
            var documentation = BindingDocumentation(modulePlans, requirements.EmittedBindings);
            foreach (var document in documents)
            {
                var map = symbols.IncludePositions ? new SourceMapWriter() : null;
                var js = document.Print(map, documentation.GetValueOrDefault(document.Path));
                if (map?.Serialize(document.Path, js) is { } content)
                {
                    var mapPath = document.Path + ".map";
                    files.Add(new EmittedFile(mapPath, content));
                    js += "//# sourceMappingURL=" + Uri.EscapeDataString(Path.GetFileName(mapPath)) + "\n";
                }
                files.Add(new EmittedFile(document.Path, js));
            }
            foreach (var plan in modulePlans.Where(p => p.IsEntry))
            {
                var types = new DeclarationTypes(set, formatter, frontend.Session);
                files.Add(new EmittedFile(DtsPathFor(plan.ModulePath), RenderDts(plan, frontend.NativeIterators, types)));
            }
            var paths = files.Select(f => f.RelativePath).Concat(catalog.External.Files);
            foreach (var (path, _) in ModuleOutputPath.FindConflicts(paths, static path => path, includeDeclarations: false))
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error,
                    $"模块、外部文件、声明、映射或所需目录的输出路径冲突：{path}。"));
            }
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];
            return [.. files.OrderBy(static f => f.RelativePath, StringComparer.Ordinal)];
        }
    }
}
