namespace SyntaxCases;

public static class Streams
{
    private static IEnumerable<int> Terms()
    {
        yield return 12;
        yield return 30;
        yield break;
    }

    private static async IAsyncEnumerable<int> Values()
    {
        foreach (int value in Terms())
        {
            await Task.Yield();
            yield return value;
        }
    }

    public static async Task<bool> Run()
    {
        await using var stream = new System.IO.MemoryStream();
        int total = 0;
        await foreach (var n in Values())
        {
            total += n;
        }
        return total == 42;
    }
}
