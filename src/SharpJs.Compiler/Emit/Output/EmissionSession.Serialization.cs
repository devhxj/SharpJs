using System.Collections.Immutable;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>模块图检查通过后才打印文件，路径无冲突时才交付翻译记录。</summary>
        private ImmutableArray<EmittedFile> Serialize(List<ModuleDocument> documents, List<ModuleEmitPlan> modulePlans,
            bool sourceMap, List<MethodTranslation>? translations)
        {
            var files = new List<EmittedFile>(documents.Count + modulePlans.Count);
            var documentation = BindingDocumentation(modulePlans, requirements.EmittedBindings);
            foreach (var document in documents)
            {
                var map = sourceMap ? new SourceMapWriter() : null;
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
                files.Add(new EmittedFile(DtsPathFor(plan.ModulePath), RenderDts(plan, frontend.NativeIterators)));
            foreach (var (path, _) in ModuleOutputPath.FindConflicts(files, static f => f.RelativePath, includeDeclarations: false))
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error,
                    $"模块、声明、映射或所需目录的输出路径冲突：{path}。"));
            }
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];
            translations?.AddRange(frontend.Translations);
            return [.. files.OrderBy(static f => f.RelativePath, StringComparer.Ordinal)];
        }
    }
}
