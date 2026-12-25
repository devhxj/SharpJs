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
            foreach (var document in documents)
            {
                var map = sourceMap ? new SourceMapWriter() : null;
                var js = document.Print(map);
                if (map?.Serialize(document.Path, js) is { } content)
                {
                    var mapPath = document.Path + ".map";
                    files.Add(new EmittedFile(mapPath, content));
                    js += "//# sourceMappingURL=" + Uri.EscapeDataString(Path.GetFileName(mapPath)) + "\n";
                }
                files.Add(new EmittedFile(document.Path, js));
            }
            foreach (var plan in modulePlans)
                files.Add(new EmittedFile(DtsPathFor(plan.ModulePath), RenderDts(plan, frontend.NativeIterators)));
            if (sourceMap)
            {
                var paths = files.Select(static f => f.RelativePath).ToHashSet(ModuleOutputPath.Comparer);
                var seen = new HashSet<string>(ModuleOutputPath.Comparer);
                foreach (var file in files)
                {
                    var path = file.RelativePath;
                    var conflict = !seen.Add(path);
                    for (var slash = path.IndexOf('/'); !conflict && slash >= 0; slash = path.IndexOf('/', slash + 1))
                        conflict = paths.Contains(path[..slash]);
                    if (!conflict) continue;
                    diagnostics.Add(new Diagnostic(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error,
                        $"源码映射与其他输出路径冲突：{path}。"));
                    return [];
                }
            }
            translations?.AddRange(frontend.Translations);
            return [.. files.OrderBy(static f => f.RelativePath, StringComparer.Ordinal)];
        }
    }
}
