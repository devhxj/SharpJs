using System.Diagnostics;
using System.Text;

namespace IlReaderConformance;

/// <summary>Runs Microsoft's IL disassembler with raw token comments.</summary>
internal static class Ildasm
{
    public static string? Locate()
    {
        var overridePath = Environment.GetEnvironmentVariable("ILDASM");
        if (!string.IsNullOrEmpty(overridePath)) return overridePath;
        var name = OperatingSystem.IsWindows() ? "ildasm.exe" : "ildasm";
        var candidates = new List<string> { Path.Combine(AppContext.BaseDirectory, name) };
        var programs = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        foreach (var tools in new[] { "NETFX 4.8 Tools", "NETFX 4.6.2 Tools" })
            candidates.Add(Path.Combine(programs, "Microsoft SDKs", "Windows", "v10.0A", "bin", tools, "ildasm.exe"));
        foreach (var directory in (Environment.GetEnvironmentVariable("PATH") ?? string.Empty).Split(Path.PathSeparator))
            candidates.Add(Path.Combine(directory, name));
        return candidates.FirstOrDefault(File.Exists);
    }

    public static string Disassemble(string ildasmPath, string dll)
    {
        var output = Path.Combine(Path.GetTempPath(), "sharpjs-" + Guid.NewGuid().ToString("N") + ".il");
        try
        {
            var start = new ProcessStartInfo(ildasmPath)
            {
                ArgumentList = { "-utf8", "-tokens", "-out=" + output, dll },
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            using var process = Process.Start(start)!;
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            process.WaitForExit();
            Task.WaitAll(stdout, stderr);
            if (process.ExitCode != 0 || !File.Exists(output) || new FileInfo(output).Length == 0)
                throw new InvalidOperationException(
                    $"{ildasmPath} failed for {dll} (exit {process.ExitCode}). Microsoft ildasm with -tokens is required. {stderr.Result.Trim()} {stdout.Result.Trim()}");
            return File.ReadAllText(output, Encoding.UTF8);
        }
        finally
        {
            try
            {
                File.Delete(output);
            }
            catch (IOException) { }
        }
    }
}
