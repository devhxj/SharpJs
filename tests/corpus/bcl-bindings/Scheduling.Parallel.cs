public static partial class Scheduling
{
    public static int ParallelLoops(int mode)
    {
        int total = 0;
        int locals = 0;
        try
        {
            switch (mode)
            {
                case 0:
                    var full = Parallel.For(-2, 9, i => Interlocked.Add(ref total, i));
                    return full.IsCompleted && full.LowestBreakIteration == null ? total : -1;
                case 1:
                    var empty = Parallel.For(6, 4, _ => Interlocked.Increment(ref total));
                    return empty.IsCompleted ? total : -1;
                case 2:
                    var reduced = Parallel.For(1, 50, () => { Interlocked.Increment(ref locals); return 0; },
                        (i, _, local) => local + i, n => { Interlocked.Add(ref total, n); Interlocked.Decrement(ref locals); });
                    return reduced.IsCompleted && locals == 0 ? total : -1;
                case 3:
                    var broken = Parallel.For(1, 2, (i, state) =>
                    {
                        state.Break();
                        state.Break();
                        if (!state.IsStopped && !state.IsExceptional && !state.ShouldExitCurrentIteration &&
                            state.LowestBreakIteration == i) total = 3;
                    });
                    return !broken.IsCompleted && broken.LowestBreakIteration == 1 ? total : -1;
                case 4:
                    var stopped = Parallel.For(2, 3, (_, state) =>
                    {
                        state.Stop();
                        if (state.IsStopped && state.ShouldExitCurrentIteration) total = 4;
                    });
                    return !stopped.IsCompleted && stopped.LowestBreakIteration == null ? total : -1;
                case 5: Parallel.For(0, 1, (_, state) => { state.Break(); state.Stop(); }); break;
                case 6: Parallel.For(0, 1, (_, state) => { state.Stop(); state.Break(); }); break;
                case 7: Parallel.For(0, 1, _ => throw new ArgumentException()); break;
                case 8: Parallel.For(0, 1, () => 8, (_, _, _) => throw new InvalidOperationException(), x => total = x); break;
                case 9: Parallel.For<int>(0, 0, () => ++total, (_, _, x) => ++x, x => total = x); return total;
                case 10: Parallel.For(0, 0, (Action<int>)null!); break;
                case 11: Parallel.For<int>(0, 1, null!, (_, _, n) => n, _ => { }); break;
                case 12: Parallel.For<int>(0, 1, () => 1, null!, _ => { }); break;
                case 13: Parallel.For<int>(0, 1, () => 1, (_, _, n) => n, null!); break;
                case 14: Parallel.For<int>(0, 1, () => throw new ArgumentException(), (_, _, n) => n, _ => total++); break;
                case 15: Parallel.For<int>(0, 1, () => 1, (_, _, n) => n, _ => throw new ArgumentException()); break;
                case 16:
                    var result = default(ParallelLoopResult);
                    return !result.IsCompleted && result.LowestBreakIteration == null ? 16 : -1;
            }
            return -1;
        }
        catch (ArgumentNullException) { return 20; }
        catch (AggregateException error)
        {
            return error.InnerExceptions.Count == 1 && error.InnerException is InvalidOperationException ? 30 + total :
                error.InnerException is ArgumentException ? 40 + total : -1;
        }
    }
}
