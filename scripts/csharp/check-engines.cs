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
            // Relative imports resolve against the declaring module, including nested adapters.
            foreach (var asset in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
            {
                if (Path.GetExtension(asset) is not (".js" or ".mjs")) continue;
                var destination = Path.Combine(temp.FullName, Path.GetRelativePath(folder, asset));
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Copy(asset, destination);
            }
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
