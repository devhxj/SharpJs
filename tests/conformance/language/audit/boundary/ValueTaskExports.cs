using System;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using SharpJs.Web;

[Chunk("provider.js")]
public static class Provider
{
    private sealed class Source<T>(T value) : IValueTaskSource<T>
    {
        private bool consumed;

        public T GetResult(short token) => throw new InvalidOperationException("Wrong slot");

        T IValueTaskSource<T>.GetResult(short token)
        {
            if (consumed || token != 37) throw new InvalidOperationException();
            consumed = true;
            Reads++;
            return value;
        }

        public ValueTaskSourceStatus GetStatus(short token) => ValueTaskSourceStatus.Succeeded;
        public void OnCompleted(Action<object> callback, object state, short token, ValueTaskSourceOnCompletedFlags flags) =>
            throw new InvalidOperationException();
    }

    public static int Reads;
    public static ValueTask<char> Letter(char c) => new(new Source<char>(c), 37);
    public static ValueTask<bool> Flag(bool flag) => new(new Source<bool>(flag), 37);
    public static ValueTask<char> Direct(char c) => new(new Source<char>(c), 37);
    public static int AtCleanup;
    public static ValueTask<char> Cleanup(char c)
    {
        try { return new(new Source<char>(c), 37); }
        finally { AtCleanup = Reads; }
    }
    public static Task<char> Saved(char c) => Letter(c).AsTask();
    [Wire("Letter$managed")] public static int Independent() => 73;
}

[Chunk("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        int start = Provider.Reads;
        var c = Provider.Letter('K');
        if (Provider.Reads != start || c.Result != 'K' || Provider.Reads != start + 1) return -1;
        Func<char, ValueTask<char>> factory = Provider.Letter;
        var other = factory('Z');
        if (Provider.Reads != start + 1 || await other != 'Z') return -2;
        if (await Provider.Saved('P') != 'P' || !await Provider.Flag(true)) return -3;
        return x + 700;
    }
}
