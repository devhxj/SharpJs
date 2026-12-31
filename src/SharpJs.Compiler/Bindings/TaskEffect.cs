namespace SharpJs.Compiler.Bindings;

/// <summary>绑定签名对任务身份与完成状态的作用。完成包括成功、失败和取消。</summary>
internal enum TaskEffect { None, Completed, Configure, CompletedIfTrue, ReadResult, Continuation, GetAwaiter, GetResult, Await }
