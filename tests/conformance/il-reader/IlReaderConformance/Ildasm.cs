using System.Diagnostics;
using System.Text;

namespace IlReaderConformance;

/// <summary>Runs the Windows SDK ildasm and returns its UTF-8 disassembly with raw tokens in comments.</summary>
internal static class Ildasm
{
    public static string? Locate()
    {
        var candidates = new List<string>();
        var overridePath = Environment.GetEnvironmentVariable("ILDASM");
        if (!string.IsNullOrEmpty(overridePath)) candidates.Add(overridePath);
        var programs = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        foreach (var tools in new[] { "NETFX 4.8 Tools", "NETFX 4.6.2 Tools" })
            candidates.Add(Path.Combine(programs, "Microsoft SDKs", "Windows", "v10.0A", "bin", tools, "ildasm.exe"));
        foreach (var directory in (Environment.GetEnvironmentVariable("PATH") ?? string.Empty).Split(Path.PathSeparator))
            candidates.Add(Path.Combine(directory, "ildasm.exe"));
        return candidates.FirstOrDefault(File.Exists);
    }

    public static string Disassemble(string ildasmPath, string dll)
    {
        var output = Path.Combine(Path.GetTempPath(), "disguiser-" + Guid.NewGuid().ToString("N") + ".il");
        try
        {
            var start = new ProcessStartInfo(ildasmPath, $"/utf8 /nobar /tokens /output=\"{output}\" \"{dll}\"")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            using var process = Process.Start(start)!;
            var stdout = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            if (!File.Exists(output)) throw new InvalidOperationException($"ildasm produced no output for {dll} (exit {process.ExitCode}): {stdout.Trim()}");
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
