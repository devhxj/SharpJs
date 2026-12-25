using System.Globalization;
using System.Reflection.Metadata;
using System.Text;
using SharpJs.Compiler;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Cli;

/// <summary>
/// Command line over the compiler library: <c>il</c> dumps decoded method bodies,
/// <c>scan</c> runs root scanning and reachability, <c>emit</c> compiles to ES2022 modules and <c>.d.ts</c>.
/// </summary>
internal static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length == 0) return Usage();
        var command = args[0];
        var options = new Options(args[1..], command switch
        {
            "scan" => new HashSet<string>(["framework", "verbose"], StringComparer.OrdinalIgnoreCase),
            "emit" => new HashSet<string>(["framework", "verbose", "incremental", "source-map"], StringComparer.OrdinalIgnoreCase),
            "manifest" => new HashSet<string>(["framework"], StringComparer.OrdinalIgnoreCase),
            _ => new HashSet<string>(StringComparer.OrdinalIgnoreCase),
        });
        try
        {
            return command switch
            {
                "il" => Il(options),
                "scan" => Scan(options),
                "emit" => Emit(options),
                "manifest" => Manifest(options),
                _ => Usage(),
            };
        }
        catch (Exception exception) when (exception is BadImageFormatException or IOException or InvalidOperationException or FileNotFoundException)
        {
            Console.Error.WriteLine("error: " + exception.Message);
            return 1;
        }
    }

    private static int Il(Options options)
    {
        var path = options.Positional.FirstOrDefault() ?? throw new InvalidOperationException("il needs the path of a managed DLL.");
        using var set = AssemblySet.Open(path);
        var assembly = set.Main;
        var formatter = new TypeNameFormatter(set);
        var filter = options.Value("type");
        return Write(options.Value("out"), writer =>
        {
            var bodies = 0;
            foreach (var handle in assembly.Metadata.MethodDefinitions)
            {
                var method = assembly.Metadata.GetMethodDefinition(handle);
                if (method.RelativeVirtualAddress == 0) continue;
                var display = assembly.MethodDisplayName(handle, formatter, Instantiation.Empty);
                if (filter is not null && !display.Contains(filter, StringComparison.Ordinal)) continue;
                writer.WriteLine("// " + assembly.Name + " | " + display);
                writer.WriteLine(IlFormatter.FormatBody(assembly, IlReader.Read(assembly.PE.GetMethodBody(method.RelativeVirtualAddress)), formatter));
                bodies++;
            }
            writer.WriteLine("// " + assembly.Name + ": " + bodies.ToString(CultureInfo.InvariantCulture) + " method bodies");
        });
    }

    private static int Scan(Options options)
    {
        var path = options.Positional.FirstOrDefault() ?? throw new InvalidOperationException("scan needs the path of a managed DLL.");
        var searchDirectories = new List<string> { Path.GetDirectoryName(Path.GetFullPath(path))! };
        searchDirectories.AddRange(options.Values("ref"));
        if (options.Flag("framework")) searchDirectories.Add(AssemblySet.FrameworkDirectory);

        using var set = AssemblySet.Open(path, searchDirectories);
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadAndScan(set, BindingTable.Default, formatter, diagnostics, options.Values("binding"), includeCoreBindings: true);
        var modules = ModuleScanner.Scan(set, formatter, diagnostics);
        if (modules.Count == 0)
            diagnostics.Add(new Diagnostic(DiagnosticIds.NoModules, DiagnosticSeverity.Error, $"{Path.GetFileName(path)} 中没有 [ESModule] 模块类，没有可扫描的根。"));
        var result = ReachabilityAnalyzer.Analyze(set, modules, diagnostics, bindings, enableRta: true);

        var exit = Write(options.Value("out"), writer =>
        {
            writer.WriteLine("modules: " + result.Modules.Length.ToString(CultureInfo.InvariantCulture));
            foreach (var module in result.Modules)
                writer.WriteLine("  [" + module.Assembly.Name + "] " + module.TypeName + " -> " + (string.IsNullOrEmpty(module.OutputPath) ? "<no path>" : module.OutputPath));
            writer.WriteLine("edges: " + result.Edges.Length.ToString(CultureInfo.InvariantCulture));
            foreach (var edge in result.Edges)
                writer.WriteLine("  " + edge.FromModule + " -> " + edge.ToModule + " : " + edge.Member);
            writer.WriteLine("methods: " + result.Methods.Length.ToString(CultureInfo.InvariantCulture)
                + " (instantiated: " + result.InstantiatedMethods.ToString(CultureInfo.InvariantCulture)
                + "; instructions: " + result.Instructions.ToString(CultureInfo.InvariantCulture)
                + "; strings: " + result.StringLiterals.ToString(CultureInfo.InvariantCulture) + ")");
            if (options.Flag("verbose"))
                foreach (var method in result.Methods)
                    writer.WriteLine("  [" + method.Assembly.Name + "] " + method.DisplayName + " " + method.Inst.Key + " # " + method.Reason);
            writer.WriteLine("fields: " + result.Fields.Length.ToString(CultureInfo.InvariantCulture));
            foreach (var field in result.Fields)
                writer.WriteLine("  [" + field.Assembly.Name + "] " + field.DisplayName + (field.Inst.IsEmpty ? string.Empty : " " + field.Inst.Key));
            writer.WriteLine("types: " + result.Types.Length.ToString(CultureInfo.InvariantCulture));
            if (options.Flag("verbose"))
                foreach (var type in result.Types)
                    writer.WriteLine("  [" + type.Assembly.Name + "] " + type.DisplayName);
            writer.WriteLine("external: " + result.ExternalReferences.Length.ToString(CultureInfo.InvariantCulture));
            foreach (var reference in result.ExternalReferences)
                writer.WriteLine("  [" + reference.Assembly + "] " + reference.Kind + " " + reference.FullName);
            writer.WriteLine("assemblies loaded: " + string.Join(", ", set.Assemblies.Select(assembly => assembly.Name)));
            writer.WriteLine("diagnostics: " + result.Diagnostics.Length.ToString(CultureInfo.InvariantCulture));
            foreach (var diagnostic in result.Diagnostics) writer.WriteLine("  " + diagnostic);
        });
        return result.Diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) ? 1 : exit;
    }

    /// <summary>Streams to the console or to <c>--out</c>. A closure that enters the shared framework has millions of rows; it never fits one string.</summary>
    private static int Write(string? output, Action<TextWriter> write)
    {
        if (output is null)
        {
            write(Console.Out);
            Console.Out.Flush();
            return 0;
        }
        using var writer = new StreamWriter(output, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        write(writer);
        Console.Out.WriteLine("written: " + Path.GetFullPath(output));
        return 0;
    }

    private static int Emit(Options options)
    {
        var path = options.Positional.FirstOrDefault() ?? throw new InvalidOperationException("emit needs the path of a managed DLL.");
        var outDir = options.Value("out") ?? throw new InvalidOperationException("emit needs --out <dir>.");
        var assets = options.Value("assets");
        var incremental = options.Flag("incremental");
        var sourceMap = options.Flag("source-map");
        var searchDirectories = new List<string> { Path.GetDirectoryName(Path.GetFullPath(path))! };
        searchDirectories.AddRange(options.Values("ref"));
        if (!string.IsNullOrWhiteSpace(assets))
            searchDirectories.AddRange(ProjectAssetsReader.GetRuntimeSearchDirectories(assets));
        if (options.Flag("framework")) searchDirectories.Add(AssemblySet.FrameworkDirectory);

        var bindingPaths = options.Values("binding").ToArray();
        using var set = AssemblySet.Open(path, searchDirectories);
        string? inputHash = null;
        if (incremental)
        {
            inputHash = IncrementalCache.ComputeInputHash(set, assets, bindingPaths, sourceMap);
            if (IncrementalCache.IsUpToDate(outDir, inputHash))
            {
                Console.Out.WriteLine($"skipped (up-to-date, hash={inputHash})");
                return 0;
            }
        }

        var result = SharpJsCompiler.Compile(set, extraBindingAssemblyPaths: bindingPaths, sourceMap: sourceMap);
        foreach (var diagnostic in result.Diagnostics)
            Console.Error.WriteLine("  " + diagnostic);
        if (!result.Success) return 1;

        if (options.Flag("verbose"))
            foreach (var method in result.MethodTranslations)
            {
                Console.Out.WriteLine($"provider={method.Provider} profile={method.Profile} {method.Method} [{string.Join(" -> ", method.CompletedStages)}] blocks={method.Blocks} locals={method.Locals} merges={method.Merges} spills={method.Spills} iterations={method.IterationBindings} rewrites={method.Rewrites} revisits={method.Revisited} {method.FallbackReason}");
                Console.Out.WriteLine($"  engine={method.EngineVersion} assembly={method.Assembly} token=0x{method.Token:X8} instance={method.Instantiation} nodes={string.Join(",", method.VisitedNodes)}");
                foreach (var warning in method.Warnings) Console.Out.WriteLine($"  warning: {warning}");
                foreach (var site in method.Protocols)
                    Console.Out.WriteLine($"  IL_{site.Offset:X4} B{site.Block} {site.Kind}" +
                        (site.Target is int target ? $" -> B{target}" : "") + (site.Line is int line ? $" line={line}" : ""));
                foreach (var decision in method.Decisions) Console.Out.WriteLine($"  {decision}");
                foreach (var local in method.SourceLocals) Console.Out.WriteLine($"  {local}");
            }

        var relativeOutputs = result.Files.Select(static f => f.RelativePath).ToArray();
        // A full emission or an interrupted write must not leave a valid hash for old contents.
        IncrementalCache.InvalidateStamp(outDir);
        // A former output (a.js) can become a directory (a.js/b.js), or vice versa.
        // Clean only after compilation succeeds and before creating the new layout.
        if (incremental)
            IncrementalCache.CleanStaleOutputs(outDir, relativeOutputs);
        result.WriteTo(outDir);
        if (inputHash is not null)
            IncrementalCache.WriteStamp(outDir, inputHash, relativeOutputs);
        Console.Out.WriteLine($"emitted {result.Files.Length.ToString(CultureInfo.InvariantCulture)} file(s) to {Path.GetFullPath(outDir)}");
        return 0;
    }

    private static int Manifest(Options options)
    {
        var typeNames = options.Positional;
        if (typeNames.Count == 0)
            throw new InvalidOperationException("manifest needs one or more CLR metadata full type names (e.g. System.Math System.Collections.Generic.List`1).");
        var outDir = options.Value("out") ?? throw new InvalidOperationException("manifest needs --out <dir>.");
        var searchDirectories = new List<string>();
        searchDirectories.AddRange(options.Values("ref"));
        if (options.Flag("framework") || options.Value("dll") is null)
            searchDirectories.Add(AssemblySet.FrameworkDirectory);

        var mainDll = options.Value("dll") ?? Path.Combine(AssemblySet.FrameworkDirectory, "System.Private.CoreLib.dll");
        var mainDir = Path.GetDirectoryName(Path.GetFullPath(mainDll));
        if (!string.IsNullOrEmpty(mainDir)) searchDirectories.Insert(0, mainDir);

        using var set = AssemblySet.Open(mainDll, searchDirectories);
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadAndScan(set, BindingTable.Default, formatter, diagnostics, options.Values("binding"), includeCoreBindings: true);
        var files = BindingManifestGenerator.Generate(set, typeNames, formatter, bindings, diagnostics);
        foreach (var diagnostic in diagnostics)
            Console.Error.WriteLine("  " + diagnostic);
        if (diagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error))
            return 1;

        var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        foreach (var file in files)
        {
            var fullPath = Path.Combine(outDir, file.RelativePath.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, file.Content, utf8);
        }
        Console.Out.WriteLine($"generated {files.Length.ToString(CultureInfo.InvariantCulture)} manifest/scaffold file(s) to {Path.GetFullPath(outDir)}");
        return 0;
    }

    private static int Usage()
    {
        Console.Error.WriteLine("""
            usage:
              sharpjs il <dll> [--type <text>] [--out <file>]
                  Dump every method body decoded by the IL reader.
              sharpjs scan <dll> [--ref <dir>]... [--binding <dll>]... [--framework] [--verbose] [--out <file>]
                  Find [ESModule] classes and compute the reachability closure.
                  --framework resolves references into the shared framework's IL; without it they are external.
              sharpjs emit <dll> [--verbose] --out <dir> [--ref <dir>]... [--binding <dll>]... [--assets <project.assets.json>] [--framework] [--incremental] [--source-map]
                  Compile [ESModule] classes to ES2022 .js modules, .d.ts declarations, bindings.mjs, and runtime.mjs.
              sharpjs manifest <typeName>... --out <dir> [--dll <path>] [--ref <dir>]... [--binding <dll>]... [--framework]
                  Generate signature manifests (doc/<Module>.md), scaffolds (module/<Module>.cs) and internal BindingContract.cs for a binding project.
            """);
        return 2;
    }

    private sealed class Options
    {
        private readonly Dictionary<string, List<string>> _values = new(StringComparer.OrdinalIgnoreCase);

        public Options(string[] args, IReadOnlySet<string> flags)
        {
            for (var i = 0; i < args.Length; i++)
            {
                if (!args[i].StartsWith("--", StringComparison.Ordinal))
                {
                    Positional.Add(args[i]);
                    continue;
                }
                var name = args[i][2..];
                if (flags.Contains(name))
                {
                    _values[name] = [];
                    continue;
                }
                if (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    if (!_values.TryGetValue(name, out var list)) _values[name] = list = [];
                    list.Add(args[++i]);
                }
                else _values[name] = [];
            }
        }

        public List<string> Positional { get; } = [];

        public bool Flag(string name) => _values.ContainsKey(name);

        public string? Value(string name) => _values.TryGetValue(name, out var list) ? list.FirstOrDefault() : null;

        public IEnumerable<string> Values(string name) => _values.TryGetValue(name, out var list) ? list : [];
    }
}
