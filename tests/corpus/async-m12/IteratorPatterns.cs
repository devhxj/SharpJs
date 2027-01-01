using System.Collections.Generic;
using System.Threading.Tasks;
using SharpJs.Web;

[Chunk("iterator-patterns.js")]
public static class IteratorPatterns
{
    private sealed class Item(int value)
    {
        internal int Value => value;
    }

    public static int Trace;

    public static string Enumerate(string text, bool repeat)
    {
        Trace = 0;
        string result = "";
        foreach (string token in repeat ? Pairs(text) : Tokens(text))
        {
            result += "[" + token + "]";
            if (Trace == 3) break;
        }
        return result;
    }

    private static IEnumerable<string> Tokens(string text)
    {
        foreach (var token in text.Split([':', '/', '.', ',', ' ', '-'], StringSplitOptions.None))
            yield return token;
    }

    private static IEnumerable<string> Pairs(string text)
    {
        foreach (var part in text.Split(','))
        {
            foreach (var n in new List<int> { 1, 2 })
            {
                Trace++;
                if (n == 1 || n == 2) yield return part;
            }
        }
    }

    private static object? Read(object? value)
    {
        Trace++;
        return value;
    }

    public static IEnumerable<int> Walk()
    {
        Trace = 0;
        try
        {
            foreach (var value in new object?[] { new Item(3), 5, null, "wrong", new Item(9) })
            {
                if (Read(value) is Item item) yield return item.Value;
                else if (value is int number) yield return -number;
            }
        }
        finally
        {
            if (Read(11) is int add) Trace += add;
        }
    }

    private static IEnumerable<T> Filter<T>(object? value)
    {
        if (Read(value) is T found) yield return found;
    }

    public static int Generic()
    {
        Trace = 0;
        int total = 0;
        foreach (var value in Filter<int>(7)) total += value;
        foreach (var value in Filter<int>("7")) total += value;
        foreach (var value in Filter<Item>(new Item(13))) total += value.Value;
        return total * 10 + Trace;
    }

    public static async IAsyncEnumerable<int> AfterAwait()
    {
        Trace = 0;
        await Task.Yield();
        if (Read(new Item(4)) is Item item) yield return item.Value;
        if (Read(8) is int count) yield return count;
        if (Read(null) is int missing) yield return missing;
    }
}
