using Microsoft.Build.Framework;
using SharpJs.Compiler;
using SharpJs.Compiler.Diagnostics;

namespace SharpJs.Sdk;

/// <summary>在 MSBuild 节点中编译当前项目的实现程序集，并将带编号的诊断交给构建宿主。</summary>
/// <remarks>
/// 路径使用 MSBuild 已解析的 FullPath。顶层等待项是模块标识，只取原始 ItemSpec。
/// 每次 Execute 都独立打开和释放本项目的元数据，节点重用不能串用其他项目的引用或编译会话。
/// </remarks>
public sealed class CompileModules : Microsoft.Build.Utilities.Task
{
    public ITaskItem? AssemblyPath { get; set; }
    public ITaskItem? OutputDirectory { get; set; }
    public ITaskItem? OutputList { get; set; }
    public ITaskItem[] References { get; set; } = [];
    public ITaskItem[] TopLevelAwaitModules { get; set; } = [];
    public ITaskItem? AssetsFile { get; set; }
    public string? TargetFramework { get; set; }
    public string? RuntimeIdentifier { get; set; }
    public bool SourceMap { get; set; }

    public override bool Execute()
    {
        if (AssemblyPath == null || OutputDirectory == null || OutputList == null)
        {
            Log.LogError("SharpJs requires an input DLL, output directory and intermediate file list.");
            return false;
        }
        try
        {
            var file = AssemblyPath.GetMetadata("FullPath");
            var directory = OutputDirectory.GetMetadata("FullPath");
            var inventory = OutputList.GetMetadata("FullPath");
            var input = new ApplicationInput(file, [.. References.Select(item => item.GetMetadata("FullPath"))],
                AssetsFile?.GetMetadata("FullPath"), TargetFramework, RuntimeIdentifier);
            var result = input.Publish(directory, TopLevelAwaitModules.Select(item => item.ItemSpec), SourceMap);
            foreach (var diagnostic in result.Diagnostics)
            {
                if (diagnostic.Severity == DiagnosticSeverity.Error)
                    Log.LogError(null, diagnostic.Id, null, file, 0, 0, 0, 0, diagnostic.Message);
                else
                    Log.LogWarning(null, diagnostic.Id, null, file, 0, 0, 0, 0, diagnostic.Message);
            }
            if (!result.Success) return false;
            WriteInventory(inventory, result.Files);
            Log.LogMessage(MessageImportance.High, "SharpJs {0} -> {1}{2}", file, directory,
                result.Skipped ? " (up-to-date)" : "");
            return true;
        }
        catch (Exception error) when (error is BadImageFormatException or IOException or InvalidOperationException
            or ArgumentException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            Log.LogErrorFromException(error, showStackTrace: false);
            return false;
        }
    }

    // MSBuild 以清单的修改时间判定整轮是否成功。最后再原子替换，避免中断后留下半份 FileWrites。
    private static void WriteInventory(string inventory, IEnumerable<string> paths)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(inventory)!);
        var temporary = inventory + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllLines(temporary, paths);
            File.Move(temporary, inventory, overwrite: true);
        }
        finally { File.Delete(temporary); }
    }
}
