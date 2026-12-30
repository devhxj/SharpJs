using System.Diagnostics;

namespace SharpJs.Compiler.Tests.Infrastructure;

/// <summary>启动单独的构建或检查进程。测试可在独立目录限定 NuGet 源与包缓存。</summary>
internal static class ToolProcess
{
    internal static readonly string RepoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
    internal static readonly string Configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;

    internal static string ToolDirectory(string project) =>
        Path.Combine(RepoRoot, project, "bin", Configuration, $"net{Environment.Version.Major}.0");

    internal static (int ExitCode, string Stdout, string Stderr) RunDotnet(
        string args, string? workingDirectory = null, string? packages = null)
    {
        var start = new ProcessStartInfo("dotnet", args.StartsWith("build ", StringComparison.Ordinal) ? args + " -nodeReuse:false" : args)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        start.Environment["MSBUILDDISABLENODEREUSE"] = "1";
        if (workingDirectory != null) start.WorkingDirectory = workingDirectory;
        if (packages != null) start.Environment["NUGET_PACKAGES"] = packages;
        using var proc = Process.Start(start)!;
        var stdoutTask = proc.StandardOutput.ReadToEndAsync();
        var stderrTask = proc.StandardError.ReadToEndAsync();
        proc.WaitForExit();
        Task.WaitAll(stdoutTask, stderrTask);
        return (proc.ExitCode, stdoutTask.Result, stderrTask.Result);
    }
}
