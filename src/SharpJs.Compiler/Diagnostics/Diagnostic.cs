namespace SharpJs.Compiler.Diagnostics;

/// <summary>错误阻止交付编译结果。警告保留可用产物，如缺少符号时仍可生成 JS。</summary>
public enum DiagnosticSeverity
{
    Warning,
    Error,
}

/// <summary>诊断由稳定编号、严重性和可本地化的文本组成。工具按编号识别规则。</summary>
public sealed record Diagnostic(string Id, DiagnosticSeverity Severity, string Message)
{
    public override string ToString() => $"{Id}: {(Severity == DiagnosticSeverity.Error ? "error" : "warning")} {Message}";
}
