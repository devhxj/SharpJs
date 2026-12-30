using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

/// <summary>Per-method recovery evidence. Spills count shared evaluations and depth limits.</summary>
public sealed record MethodTranslation(string Method, string Assembly, int Token, string Instantiation,
    bool Structured, string? FallbackReason, int? Offset, int Locals, int Merges, int Spills,
    ImmutableArray<string> CompletedStages)
{
    /// <summary>验证完成后分配的函数名或成员槽名。关联闭合实现与最终语法树时无需重新打开输入映像。</summary>
    internal string JsName { get; init; } = "";
    public ImmutableArray<ProtocolSite> Protocols { get; init; } = [];
    public ImmutableArray<string> SourceLocals { get; init; } = [];
    public int Blocks { get; init; }
    public int Revisited { get; init; }
    public int Rewrites { get; init; }
    public int IterationBindings { get; init; }
    /// <summary>既未绑定为迭代变量，也没有保留求值快照依据的栈槽。源名称不能作为栈槽证据。</summary>
    public int UnresolvedStackSlots { get; init; }
    public ImmutableArray<string> Decisions { get; init; } = [];
    public string Provider { get; init; } = "";
    public string EngineVersion { get; init; } = "";
    public string Profile { get; init; } = "";
    public ImmutableArray<string> VisitedNodes { get; init; } = [];
    public ImmutableArray<string> Warnings { get; init; } = [];
}

/// <summary>一次方法翻译的证据。失败尝试的原因保留在报告中，只有成功的树参与计数。</summary>
internal sealed class TranslationTrace
{
    private static readonly string Version = typeof(ICSharpCode.Decompiler.IL.ILFunction).Assembly.GetName().Version!.ToString();
    internal string Profile { get; set; } = "verified";
    internal int? Offset { get; set; }
    internal List<string> Decisions { get; } = [];
    internal List<string> Warnings { get; } = [];
    internal ImmutableArray<string> Stages { get; set; } = [];

    internal MethodTranslation Complete(IrMethod input, StructuredMethodIr tree)
    {
        var reason = tree.Fallback;
        return new MethodTranslation(input.DisplayName, input.Assembly?.Name ?? "", MetadataTokens.GetToken(input.MethodHandle),
            input.Instantiation.Key, reason is null, reason, reason is null ? null : tree.FallbackOffset ?? Offset ?? input.Blocks[0].StartOffset,
            tree.Locals.Count(v => v.LoadCount + v.StoreCount + v.AddressCount != 0), tree.Merges.Count,
            tree.Temporaries.Count(v => !v.IsIterationVariable), [.. Stages, .. tree.Stages])
        {
            JsName = input.JsName,
            Blocks = input.Blocks.Length,
            Protocols = ProtocolAnalysis.Collect(input),
            SourceLocals = input.Symbols == null ? [] : [.. input.Symbols.Locals
                .Where(l => l.Index < input.Locals.Length && l.Start < l.End)
                .Select(l => $"V_{l.Index} {l.Name} IL_{l.Start:X4}..IL_{l.End:X4}")],
            Revisited = tree.Revisited, Rewrites = tree.Rewrites,
            IterationBindings = tree.Temporaries.Count(v => v.IsIterationVariable),
            UnresolvedStackSlots = tree.Temporaries.Count(v => !v.IsIterationVariable && string.IsNullOrEmpty(v.SnapshotReason)),
            Provider = "ILSpy", Profile = Profile, EngineVersion = Version, VisitedNodes = [.. tree.TranslatedNodes],
            Warnings = [.. Warnings], Decisions = [.. Decisions, .. tree.Decisions]
        };
    }
}
