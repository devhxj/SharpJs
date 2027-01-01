public static partial class Scheduling
{
    public static async Task<int> Run(int mode)
    {
        int calls = 0;
        var value = new AsyncLocal<int>();
        value.Value = 6;
        using var source = new CancellationTokenSource();
        Task? current = null;
        try
        {
            switch (mode)
            {
                case 0:
                    await Task.Run(() => { calls++; });
                    return calls;
                case 1:
                    var work = Task.Run(() =>
                    {
                        int observed = value.Value;
                        value.Value = 4;
                        return observed;
                    });
                    value.Value = 1;
                    return await work * 10 + value.Value;
                case 2:
                    await Task.Run(async () => { await Task.Yield(); calls++; });
                    return calls;
                case 3: return await Task.Run(async () => { await Task.Delay(2); return 43; });
                case 4:
                    source.Cancel();
                    current = Task.Run(() => { calls++; }, source.Token);
                    break;
                case 5:
                    source.Cancel();
                    current = Task.Run(() => ++calls, source.Token);
                    break;
                case 6: return await Task.Run(() => { source.Cancel(); return 7; }, source.Token);
                case 7:
                    current = Task.Run((Func<int>)(() => throw new InvalidOperationException()));
                    break;
                case 8:
                    current = Task.Run((Action)(() => throw new OperationCanceledException()));
                    break;
                case 9:
                    current = Task.Run(() => Task.FromException<int>(new OperationCanceledException()));
                    break;
                case 10:
                    current = Task.Run((Func<Task>)(() => null!));
                    break;
                case 11:
                    current = Task.Run(() => Task.FromCanceled<int>(new CancellationToken(true)), source.Token);
                    break;
                case 12:
                    await Task.Run(() => Task.CompletedTask, source.Token);
                    return 12;
                case 13: return await Task.Run(() => Task.FromResult(13), source.Token);
                case 14: return await Task.Run(() => true) ? 14 : -1;
                case 15:
                    Task<int> child = Task.FromResult(42);
                    return ReferenceEquals(child, await Task.Run<Task<int>>(() => child)) ? 15 : -1;
                case 16: await Task.Run((Action)null!); break;
                case 17: await Task.Run((Func<Task<int>>)null!); break;
                case 18:
                    current = Task.Run(() => { source.Cancel(); source.Token.ThrowIfCancellationRequested(); }, source.Token);
                    break;
                case 19:
                    var prior = SynchronizationContext.Current;
                    Task<bool> other;
                    try
                    {
                        SynchronizationContext.SetSynchronizationContext(new SynchronizationContext());
                        other = Task.Run(() => SynchronizationContext.Current == null);
                    }
                    finally { SynchronizationContext.SetSynchronizationContext(prior); }
                    return await other ? 19 : -1;
            }
            await current!;
            return -2;
        }
        catch (ArgumentNullException) { return 20; }
        catch (OperationCanceledException) { return (current!.IsCanceled ? 30 : 40) + calls; }
        catch (InvalidOperationException) { return current!.IsFaulted ? 50 : -1; }
    }
}
