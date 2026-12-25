using System.Collections.Generic;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("suspension.js")]
public static class Suspension
{
    public static int Trace;

    public static IEnumerator<int> Values(int seed)
    {
        try
        {
            try
            {
                yield return seed;
            }
            finally
            {
                Trace = 1;
            }
            yield return seed + 1;
        }
        finally
        {
            Trace = Trace * 10 + 2;
        }
    }

    public static IEnumerator<int> Progression(int count)
    {
        for (int i = 0; i < count; i++) yield return i * 3;
    }

    public static IEnumerable<int> Reusable(int seed)
    {
        yield return seed;
        yield return seed + 1;
    }

    public static async IAsyncEnumerable<int> Pulses(int seed)
    {
        try
        {
            Trace = 3;
            await Task.Yield();
            yield return seed;
            Trace = 4;
            await Task.Yield();
            yield return seed + 1;
        }
        finally
        {
            Trace = Trace * 10 + 5;
        }
    }

    public static async IAsyncEnumerator<int> Cursor(int seed)
    {
        yield return seed * 2;
        await Task.Yield();
        yield return seed * 3;
    }

    public static async Task<int> Sum(int count)
    {
        int total = 0;
        for (int step = 1; step <= count; step++)
        {
            await Task.Yield();
            total += step;
        }
        return total;
    }
}
