using ECMAScript;

[ECMAScriptModule("decimals.js")]
public static class DecimalOps
{
    public static decimal Add(decimal a, decimal b) => a + b;
    public static decimal Sub(decimal a, decimal b) => a - b;
    public static decimal Mul(decimal a, decimal b) => a * b;
    public static decimal Div(decimal a, decimal b) => a / b;
    public static decimal Neg(decimal a) => -a;
    public static decimal AddMaxOverflow()
    {
        var max = decimal.MaxValue;
        return max + decimal.One;
    }
    public static int ToInt(decimal a) => (int)a;
    public static long ToLong(decimal a) => (long)a;
    public static double ToDouble(decimal a) => (double)a;
    public static decimal FromInt(int a) => a;
    public static string ToText(decimal a) => a.ToString();

    public static string Compare(decimal a, decimal b)
    {
        var eq = a == b ? "1" : "0";
        var lt = a < b ? "1" : "0";
        var gt = a > b ? "1" : "0";
        return string.Concat(eq, lt, gt);
    }

    public static string LiteralExact()
    {
        var d = 0.1m + 0.2m;
        return d == 0.3m ? d.ToString() : "bad";
    }
}

[ECMAScriptModule("async-ext.js")]
public static class AsyncExt
{
    public static async ValueTask<int> ValueTaskSync(int x)
    {
        return await new ValueTask<int>(x + 1);
    }

    public static async ValueTask<int> ValueTaskYield(int x)
    {
        await Task.Yield();
        return x * 2;
    }

    public static async ValueTask ValueTaskVoid()
    {
        await new ValueTask();
        await Task.Yield();
    }

    public static async ValueTask<int> ValueTaskFromTask(int x)
    {
        return await new ValueTask<int>(DelayedValue(x));
    }

    public static async Task<int> ConfigureAwaitFalse(int x)
    {
        await Task.Delay(1).ConfigureAwait(false);
        var v = await Task.FromResult(x + 5).ConfigureAwait(false);
        return v * 2;
    }

    public static async Task<int> WhenAllSum(int a, int b)
    {
        var tasks = new Task<int>[2];
        tasks[0] = DelayedValue(a);
        tasks[1] = DelayedValue(b);
        var results = await Task.WhenAll(tasks);
        return results[0] + results[1];
    }

    public static async Task<int> WhenAllRejects()
    {
        var tasks = new Task<int>[2];
        tasks[0] = DelayedValue(10);
        tasks[1] = FailAsync();
        var results = await Task.WhenAll(tasks);
        return results[0] + results[1];
    }

    private static async Task<int> DelayedValue(int x)
    {
        await Task.Yield();
        return x;
    }

    private static async Task<int> FailAsync()
    {
        await Task.Yield();
        throw new InvalidOperationException("whenall-fail");
    }
}
