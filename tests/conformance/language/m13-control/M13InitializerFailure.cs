using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int attempts;

    public static int Run(int x)
    {
        if (x < 0) return attempts;
        try
        {
            return x == 0 ? Broken.Get() : new Broken().Value;
        }
        catch (TypeInitializationException error)
        {
            return attempts * 10 + (error.InnerException is InvalidOperationException ? 1 : 2);
        }
    }

    private sealed class Broken
    {
        static Broken()
        {
            attempts++;
            throw new InvalidOperationException();
        }

        public readonly int Value = 7;
        public static int Get() => 0;
    }
}
