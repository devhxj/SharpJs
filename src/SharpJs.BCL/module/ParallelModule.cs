using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>目标环境向托管代码报告一个处理器，因此同步 Parallel.For 使用单个分区。</summary>
/// <remarks>执行顺序属于 Parallel 允许的调度之一。调用期间不向事件循环让出控制，保留局部状态、
/// Break 与 Stop 的互斥关系、异常包装以及 localFinally 在失败时的调用约定。</remarks>
[Jazor(Op.Allowed, "System.Threading.Tasks.Parallel")]
[Jazor(Op.Allowed, "System.Threading.Tasks.ParallelLoopState")]
[Jazor(Op.Allowed, "System.Threading.Tasks.ParallelLoopResult")]
[Chunk("bcl/ParallelModule.js")]
internal static class ParallelModule
{
    private const string Probe = "Scheduling.ParallelLoops";

    internal sealed class Loop : IShapeObject
    {
        public int Index { get; set; }
        public bool Stopped { get; set; }
        public bool Exceptional { get; set; }
        public long? Lowest { get; set; }
    }

    private sealed class Result(bool completed, long? lowest) : IShapeObject
    {
        public bool Completed { get; } = completed;
        public long? Lowest { get; } = lowest;
    }

    [Snippet("__arg1")]
    private static extern Result? AsResult(object? value);

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ParallelLoopResult::get_IsCompleted()", DifferentialCase = Probe)]
    public static bool Completed(object? result) => AsResult(RuntimeModule.Deref(result))?.Completed ?? false;

    [Jazor(Op.Import, "instance System.Nullable<int64> System.Threading.Tasks.ParallelLoopResult::get_LowestBreakIteration()", DifferentialCase = Probe)]
    public static long? Lowest(object? result) => AsResult(RuntimeModule.Deref(result))?.Lowest;

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ParallelLoopState::get_IsStopped()", DifferentialCase = Probe)]
    public static bool Stopped(Loop loop) => loop.Stopped;

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ParallelLoopState::get_IsExceptional()", DifferentialCase = Probe)]
    public static bool Exceptional(Loop loop) => loop.Exceptional;

    [Jazor(Op.Import, "instance System.Nullable<int64> System.Threading.Tasks.ParallelLoopState::get_LowestBreakIteration()", DifferentialCase = Probe)]
    public static long? LowestIteration(Loop loop) => loop.Lowest;

    [Jazor(Op.Import, "instance bool System.Threading.Tasks.ParallelLoopState::get_ShouldExitCurrentIteration()", DifferentialCase = Probe)]
    public static bool Exit(Loop loop) => loop.Stopped || loop.Exceptional || loop.Index > loop.Lowest;

    [Jazor(Op.Import, "instance void System.Threading.Tasks.ParallelLoopState::Stop()", DifferentialCase = Probe)]
    public static void Stop(Loop loop)
    {
        if (loop.Lowest != null) throw new InvalidOperationException("Stop cannot be called after Break has been called.");
        loop.Stopped = true;
    }

    [Jazor(Op.Import, "instance void System.Threading.Tasks.ParallelLoopState::Break()", DifferentialCase = Probe)]
    public static void Break(Loop loop)
    {
        if (loop.Stopped) throw new InvalidOperationException("Break cannot be called after Stop has been called.");
        if (!loop.Exceptional && (loop.Lowest == null || loop.Index < loop.Lowest)) loop.Lowest = loop.Index;
    }

    [Jazor(Op.Import, "System.Threading.Tasks.ParallelLoopResult System.Threading.Tasks.Parallel::For(int32, int32, System.Action<int32>)",
        DifferentialCase = Probe)]
    public static object For(int start, int end, Action<int>? body) =>
        Execute(start, end, body, null, null, null, null);

    [Jazor(Op.Import, "System.Threading.Tasks.ParallelLoopResult System.Threading.Tasks.Parallel::For(int32, int32, System.Action<int32, System.Threading.Tasks.ParallelLoopState>)",
        DifferentialCase = Probe)]
    public static object ForState(int start, int end, Action<int, Loop>? body) =>
        Execute(start, end, null, body, null, null, null);

    [Jazor(Op.Import, "generic<1> System.Threading.Tasks.ParallelLoopResult System.Threading.Tasks.Parallel::For(int32, int32, System.Func<TLocal>, System.Func<int32, System.Threading.Tasks.ParallelLoopState, TLocal, TLocal>, System.Action<TLocal>)",
        DifferentialCase = Probe)]
    public static object ForLocal(int start, int end, object? init, object? body, object? finish)
    {
        if (init == null) throw new ArgumentNullException("localInit");
        if (body == null) throw new ArgumentNullException("body");
        if (finish == null) throw new ArgumentNullException("localFinally");
        return Execute(start, end, null, null, init, body, finish);
    }

    [Snippet("__arg1(__arg2, __arg3, __arg4)")]
    private static extern object? InvokeLocal(object body, int index, Loop loop, object? local);

    // 索引是委托签名中的 int，必须按值传递。经 object 形参调用会把它装箱。
    private static object Execute(int start, int end, Action<int>? action, Action<int, Loop>? stateful,
        object? init, object? body, object? finish)
    {
        if (action == null && stateful == null && body == null) throw new ArgumentNullException("body");
        if (start >= end) return new Result(true, null);
        var loop = new Loop();
        try
        {
            var local = init == null ? null : JsRuntime.Apply0(init, null);
            try
            {
                for (int index = start; index < end; ++index)
                {
                    loop.Index = index;
                    if (body != null) local = InvokeLocal(body, index, loop, local);
                    else if (stateful != null) stateful(index, loop);
                    else action!(index);
                    if (loop.Stopped || loop.Lowest != null) break;
                }
            }
            catch
            {
                loop.Exceptional = true;
                throw;
            }
            finally
            {
                if (finish != null) JsRuntime.Invoke1(finish, local);
            }
        }
        catch (System.Exception error)
        {
            throw ExceptionModule.Aggregate(new System.Exception[] { error });
        }
        return new Result(!loop.Stopped && loop.Lowest == null, loop.Lowest);
    }
}
