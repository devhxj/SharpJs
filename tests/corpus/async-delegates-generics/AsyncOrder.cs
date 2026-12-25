using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("async-order.js")]
public static class AsyncOrder
{
    private static int trace;

    public static int Trace() => trace;

    public static async Task<int> Compute(int divisor)
    {
        trace = 1;
        try
        {
            await Task.Yield();
            trace = trace * 10 + 2;
            int result = 12 / divisor;
            await Task.Yield();
            trace = trace * 10 + 3;
            return result;
        }
        finally
        {
            trace = trace * 10 + 4;
        }
    }
}
