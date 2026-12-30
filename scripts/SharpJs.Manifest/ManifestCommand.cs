using System.Globalization;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

using SharpJs.Cli;

namespace SharpJs.Manifest;

/// <summary>为指定的 CLR 类型生成绑定清单和脚手架，错误诊断阻止写入。</summary>
internal static class ManifestCommand
{
    public static int Main(string[] args)
    {
        Option[] allowed = [Option.Output, Option.Dll, Option.Reference, Option.IncludeInherited];
        if (args.Length == 0)
        {
            Console.Error.WriteLine("SharpJs.Manifest <typeName>... " +
                string.Join(" ", allowed.Select(option => option.Usage(option == Option.Output))));
            return 2;
        }
        try
        {
            return Run(new CommandOptions("manifest", args, allowed));
        }
        catch (Exception exception) when (exception is BadImageFormatException or IOException or InvalidOperationException
            or InvalidDataException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine("error: " + exception.Message);
            return 1;
        }
    }

    private static int Run(CommandOptions options)
    {
        var typeNames = options.Positional;
        if (typeNames.Count == 0)
            throw new InvalidOperationException("manifest needs one or more CLR metadata full type names (e.g. System.Math System.Collections.Generic.List`1).");
        var outDir = options.RequireOutputDirectory();
        // 维护命令的默认检查对象是核心库。它的目录仅用于这次清单生成，不参与应用的依赖解析。
        var path = options.Value(Option.Dll) ?? typeof(object).Assembly.Location;
        using var set = AssemblySet.Open(path, [Path.GetDirectoryName(Path.GetFullPath(path))!, .. options.Values(Option.Reference)]);
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
        var files = BindingManifestGenerator.Generate(set, typeNames, formatter, bindings, diagnostics,
            includeInherited: options.Flag(Option.IncludeInherited));
        CommandOutput.WriteDiagnostics(Console.Error, diagnostics);
        if (diagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error))
            return 1;

        foreach (var file in files)
        {
            var fullPath = Path.Combine(outDir, file.RelativePath.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, file.Content, CommandOutput.Utf8);
        }
        Console.Out.WriteLine($"generated {files.Length.ToString(CultureInfo.InvariantCulture)} manifest/scaffold file(s) to {Path.GetFullPath(outDir)}");
        return 0;
    }
}
