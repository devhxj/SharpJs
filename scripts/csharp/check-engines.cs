#:property PublishAot=false
using System.Diagnostics;

// Run the exact ES modules emitted by the two conformance comparators.
// Pass shell executable paths explicitly so CI can pin engine versions.
if (args.Length < 3)
    throw new ArgumentException("Expected app-dir library-dir [node=path] [jsc=path] [js=path]");
foreach (var argument in args.Skip(2))
{
    var parts = argument.Split('=', 2);
    if (parts.Length != 2 || parts[0] is not ("node" or "js" or "jsc"))
        throw new ArgumentException($"Unknown shell {argument}");
    foreach (var (folder, entry) in new[] { (args[0], "large-app"), (args[1], "real-library") })
    {
        var expected = File.ReadAllText(Path.Combine(folder, "coreclr.txt")).TrimEnd('\n', '\r');
        var temp = Directory.CreateTempSubdirectory("sharpjs-engine-");
        try
        {
            foreach (var asset in Directory.EnumerateFiles(folder))
                if (Path.GetExtension(asset) is ".js" or ".mjs")
                    File.Copy(asset, Path.Combine(temp.FullName, Path.GetFileName(asset)));
            File.WriteAllText(Path.Combine(temp.FullName, "package.json"), """{"type":"module"}""");
            var script = Path.Combine(temp.FullName, "check.mjs");
            var print = parts[0] == "node" ? "console.log" : "print";
            File.WriteAllText(script, $"import {{ Run }} from './{entry}.js';\n{print}(String(Run()));\n");
            var start = new ProcessStartInfo(parts[1]) { RedirectStandardOutput = true, UseShellExecute = false };
            if (parts[0] == "jsc") start.ArgumentList.Add("-m");
            start.ArgumentList.Add(parts[0] == "js" ? "--module=" + script : script);
            using var process = Process.Start(start)!;
            var stdout = process.StandardOutput.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(1));
            try { await process.WaitForExitAsync(timeout.Token); }
            catch (OperationCanceledException) { process.Kill(true); throw; }
            var actual = (await stdout).TrimEnd('\n', '\r');
            if (process.ExitCode != 0 || actual != expected)
                throw new InvalidDataException($"{parts[0]} {entry} exit={process.ExitCode} expected={expected} actual={actual}");
            Console.WriteLine($"{parts[0]} {entry} matches CoreCLR");
        }
        finally { temp.Delete(true); }
    }
}
