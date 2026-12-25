namespace SharpJs.NodeHost;

/// <summary>单次模块执行的退出码和独立捕获的标准输出、标准错误。</summary>
/// <remarks>模块拒绝或运行时执行失败会将错误追加到 Stderr 并返回退出码 1。</remarks>
public sealed record NodeExecutionResult(int ExitCode, string Stdout, string Stderr);
