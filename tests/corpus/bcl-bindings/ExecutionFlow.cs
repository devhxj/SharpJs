using SharpJs.Web;

[Chunk("execution-flow.js")]
public static class ExecutionFlow
{
    public static string Suppression()
    {
        var local = new AsyncLocal<int> { Value = 10 };
        var control = ExecutionContext.SuppressFlow();
        var copy = control;
        var nested = ExecutionContext.SuppressFlow();
        string result = $"{control != default}/{control.Equals(copy)}/{copy.Equals((object)control)}/{nested == default}/{nested.GetHashCode()}/{ExecutionContext.Capture() == null}";
        nested.Dispose();
        local.Value++;
        result += $"/{ExecutionContext.IsFlowSuppressed()}/{local.Value}";
        control.Undo();
        control.Dispose();
        result += $"/{control == default}/{ExecutionContext.IsFlowSuppressed()}/{local.Value}";
        try { copy.Undo(); }
        catch (InvalidOperationException error) { result += "/" + error.Message; }
        try { ExecutionContext.RestoreFlow(); }
        catch (InvalidOperationException error) { result += "/" + error.Message; }
        return result;
    }

    public static async Task<int> Queue()
    {
        var local = new AsyncLocal<int> { Value = 12 };
        Task<int> first;
        Task<int> second;
        using (ExecutionContext.SuppressFlow())
        {
            first = Task.Run(() => local.Value);
            second = Read(local);
        }
        int flowed = await Task.Run(() => local.Value);
        return (await first) * 1000000 + (await second) * 100 + flowed;
    }

    private static async Task<int> Read(AsyncLocal<int> local)
    {
        int start = local.Value;
        await Task.Yield();
        return start * 100 + local.Value;
    }
}
