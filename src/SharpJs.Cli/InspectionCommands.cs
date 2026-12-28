using SharpJs.Compiler.Bindings;
using System.Globalization;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Cli;

/// <summary>将 IL 方法体或可达闭包按编译器返回的顺序流式写入报告。</summary>
internal static class InspectionCommands
{
    public static int Il(CommandOptions options)
    {
        var path = options.RequireAssemblyPath();
        using var set = AssemblySet.Open(path);
        var assembly = set.Main;
        var formatter = new TypeNameFormatter(set);
        var filter = options.Value(Option.Type);
        return CommandOutput.Write(options.Value(Option.Output), writer =>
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

    public static int Scan(CommandOptions options)
    {
        var path = options.RequireAssemblyPath();
        using var set = AssemblySet.Open(path, CompilerInputs.SearchDirectories(options, path));
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
        var modules = ModuleScanner.Scan(set, formatter, diagnostics, bindings);
        if (modules.Count == 0)
            diagnostics.Add(new Diagnostic(DiagnosticIds.NoModules, DiagnosticSeverity.Error, $"{Path.GetFileName(path)} 中没有 [ESModule] 模块类，没有可扫描的根。"));
        var result = ReachabilityAnalyzer.Analyze(set, modules, diagnostics, bindings, enableRta: true);

        var exit = CommandOutput.Write(options.Value(Option.Output), writer =>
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
            if (options.Flag(Option.Verbose))
                foreach (var method in result.Methods)
                    writer.WriteLine("  [" + method.Assembly.Name + "] " + method.DisplayName + " " + method.Inst.Key + " # " + method.Reason);
            writer.WriteLine("fields: " + result.Fields.Length.ToString(CultureInfo.InvariantCulture));
            foreach (var field in result.Fields)
                writer.WriteLine("  [" + field.Assembly.Name + "] " + field.DisplayName + (field.Inst.IsEmpty ? string.Empty : " " + field.Inst.Key));
            writer.WriteLine("types: " + result.Types.Length.ToString(CultureInfo.InvariantCulture));
            if (options.Flag(Option.Verbose))
                foreach (var type in result.Types)
                    writer.WriteLine("  [" + type.Assembly.Name + "] " + type.DisplayName);
            writer.WriteLine("external: " + result.ExternalReferences.Length.ToString(CultureInfo.InvariantCulture));
            foreach (var reference in result.ExternalReferences)
                writer.WriteLine("  [" + reference.Assembly + "] " + reference.Kind + " " + reference.FullName);
            writer.WriteLine("assemblies loaded: " + string.Join(", ", set.Assemblies.Select(assembly => assembly.Name)));
            writer.WriteLine("diagnostics: " + result.Diagnostics.Length.ToString(CultureInfo.InvariantCulture));
            CommandOutput.WriteDiagnostics(writer, result.Diagnostics);
        });
        return result.Diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) ? 1 : exit;
    }
}
