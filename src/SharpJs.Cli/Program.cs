namespace SharpJs.Cli;

/// <summary>命令、可用选项和帮助文本按同一顺序声明。解析器由选项元数据判断是否消耗下一项。</summary>
internal static class Program
{
    private sealed record Command(string Name, Func<CommandOptions, int> Execute, string Operand,
        Option[] Options, string Help, bool RequiresOutput = false)
    {
        public string Synopsis => string.Join(' ', Options.Select(option =>
            option.Usage(RequiresOutput && option == Option.Output)));
    }

    private static readonly Option[] ApplicationReferences = [Option.Reference, Option.Assets, Option.Framework];
    private static readonly Command[] Commands =
    [
        new("il", InspectionCommands.Il, "<dll>", [Option.Type, Option.OutputFile],
            "Dump every method body decoded by the IL reader."),
        new("scan", InspectionCommands.Scan, "<dll>",
            [.. ApplicationReferences, Option.Verbose, Option.OutputFile],
            "Report the compiler's reachable members and diagnostics before emission.\n" +
            "      --framework resolves references into the shared framework's IL."),
        new("emit", EmitCommand.Run, "<dll>", [Option.Verbose, Option.Output, .. ApplicationReferences,
            Option.Incremental, Option.SourceMap, Option.NoWhitelistOptimizations],
            "Compile [ESModule] classes to ES2022 modules, .d.ts declarations and their dependencies.\n" +
            "      Use a separate --out directory per application. Each emit replaces the previous listed outputs.\n" +
            "      --no-whitelist-optimizations skips optional ILAst rewrites and keeps required adapters.", true),
        new("manifest", ManifestCommand.Run, "<typeName>...",
            [Option.Output, Option.Dll, Option.Reference, Option.Framework, Option.IncludeInherited],
            "Maintain SharpJs.Bindings.Core by generating internal signature manifests and module scaffolds.\n" +
            "      --include-inherited also lists public and protected members from resolved base classes.", true)
    ];

    public static int Main(string[] args)
    {
        if (args.Length == 0 || Commands.FirstOrDefault(c => c.Name == args[0]) is not { } command)
        {
            Console.Error.WriteLine("usage:");
            foreach (var item in Commands)
            {
                Console.Error.WriteLine($"  sharpjs {item.Name} {item.Operand} {item.Synopsis}");
                Console.Error.WriteLine($"      {item.Help}");
            }
            return 2;
        }

        try
        {
            return command.Execute(new(command.Name, args[1..], command.Options));
        }
        catch (Exception exception) when (exception is BadImageFormatException or IOException or InvalidOperationException or FileNotFoundException)
        {
            Console.Error.WriteLine("error: " + exception.Message);
            return 1;
        }
    }
}
