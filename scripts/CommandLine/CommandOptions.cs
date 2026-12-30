namespace SharpJs.Cli;

/// <summary>命令声明和参数读取共用的选项，值占位符与可重复性同时决定帮助文本。</summary>
internal sealed record Option(string Name, string? Placeholder = null, bool Repeat = false)
{
    public static readonly Option Dll = new("dll", "path");
    public static readonly Option Type = new("type", "text");
    public static readonly Option Output = new("out", "dir");
    public static readonly Option OutputFile = Output with { Placeholder = "file" };
    public static readonly Option Reference = new("ref", "dir", true);
    public static readonly Option IncludeInherited = new("include-inherited");
    public static readonly Option Verbose = new("verbose");
    public static readonly Option Incremental = new("incremental");
    public static readonly Option SourceMap = new("source-map");
    public static readonly Option TargetFramework = new("tfm", "target-framework");
    public static readonly Option RuntimeIdentifier = new("rid", "runtime-identifier");
    public static readonly Option TopLevelAwait = new("top-level-await", "module", true);
    public static readonly Option Assets = new("assets", "project.assets.json");

    public string Usage(bool required = false)
    {
        var text = Placeholder == null ? $"--{Name}" : $"--{Name} <{Placeholder}>";
        return required ? text : $"[{text}]" + (Repeat ? "..." : "");
    }
}

/// <summary>按出现顺序保留位置参数和重复选项，单值读取取首次提供的值。</summary>
/// <remarks>未知选项在执行命令前失败，避免误把未生效的选项当作有效输入。</remarks>
internal sealed class CommandOptions
{
    private readonly string _command;
    private readonly Dictionary<string, List<string>> _values = new(StringComparer.OrdinalIgnoreCase);

    public CommandOptions(string command, string[] args, Option[] options)
    {
        _command = command;
        for (var i = 0; i < args.Length; i++)
        {
            if (!args[i].StartsWith("--", StringComparison.Ordinal))
            {
                Positional.Add(args[i]);
                continue;
            }
            var name = args[i][2..];
            var option = options.FirstOrDefault(o => StringComparer.OrdinalIgnoreCase.Equals(o.Name, name))
                ?? throw new InvalidOperationException($"{command}: unknown option --{name}.");
            if (option.Placeholder == null)
            {
                _values.TryAdd(name, []);
                continue;
            }
            if (i + 1 == args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(args[i + 1]))
                throw new InvalidOperationException($"{command}: {option.Usage(required: true)} requires a value.");
            if (!_values.TryGetValue(name, out var list)) _values[name] = list = [];
            list.Add(args[++i]);
        }
    }

    public List<string> Positional { get; } = [];

    public bool Flag(Option option) => _values.ContainsKey(option.Name);

    public string? Value(Option option) => _values.TryGetValue(option.Name, out var list) ? list.FirstOrDefault() : null;

    public IEnumerable<string> Values(Option option) => _values.TryGetValue(option.Name, out var list) ? list : [];

    public string RequireAssemblyPath() => Positional.FirstOrDefault()
        ?? throw new InvalidOperationException($"{_command} needs the path of a managed DLL.");

    public string RequireOutputDirectory() => Value(Option.Output)
        ?? throw new InvalidOperationException($"{_command} needs --out <dir>.");
}
