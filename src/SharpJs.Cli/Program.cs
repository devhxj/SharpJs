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

    private static readonly Command[] Commands =
    [
        new("il", InspectionCommands.Il, "<dll>", [Option.Type, Option.OutputFile],
            "Dump every method body decoded by the IL reader."),
        new("scan", InspectionCommands.Scan, "<dll>",
            [Option.Reference, Option.Binding, Option.Framework, Option.Verbose, Option.OutputFile],
            "Find [ESModule] classes and compute the reachability closure.\n" +
            "      --framework resolves references into the shared framework's IL; without it they are external."),
        new("emit", EmitCommand.Run, "<dll>", [Option.Verbose, Option.Output, Option.Reference, Option.Binding,
            Option.Assets, Option.Framework, Option.Incremental, Option.SourceMap],
            "Compile [ESModule] classes to ES2022 .js modules, .d.ts declarations, bindings.mjs, and runtime.mjs.", true),
        new("manifest", ManifestCommand.Run, "<typeName>...",
            [Option.Output, Option.Dll, Option.Reference, Option.Binding, Option.Framework],
            "Generate signature manifests (doc/<Module>.md), scaffolds (module/<Module>.cs) and internal BindingContract.cs for a binding project.", true)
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
