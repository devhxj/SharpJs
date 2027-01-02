using System.Runtime.CompilerServices;
using System.Text;
using SharpJs.Web;

[Chunk("application-state.js")]
public static class ApplicationState
{
    private sealed class Item
    {
        public int Reads;
        public override int GetHashCode() => ++Reads;
    }

    private static object? Next(object? value, ref int calls) { calls++; return value; }

    public static bool Hashing(int mode)
    {
        var hash = new HashCode();
        hash.Add(17);
        hash.Add(-32);
        if (mode == 0) return hash.ToHashCode() == HashCode.Combine(17, -32);
        if (mode == 1) return HashCode.Combine(2, 3, 4, 5) == HashCode.Combine(2, 3, 4, 5);
        object boxed = hash;
        try
        {
            if (mode == 2) return boxed.Equals(boxed);
            return boxed.GetHashCode() == hash.ToHashCode();
        }
        catch (NotSupportedException error) { return error.Message.Length > 0; }
    }

    public static bool Domain(int mode)
    {
        var domain = AppDomain.CurrentDomain;
        return mode == 0 ? ReferenceEquals(domain, AppDomain.CurrentDomain) :
            domain.ToString().Contains(domain.FriendlyName);
    }

    public static bool Identity(int mode)
    {
        var item = new Item();
        object? value = mode == 0 ? null : mode == 1 ? item : mode == 2 ? new int[] { 3 } : "value";
        int count = 0;
        var copy = Unsafe.As<object>(Next(value, ref count));
        int a = RuntimeHelpers.GetHashCode(value);
        int b = RuntimeHelpers.GetHashCode(copy);
        return ReferenceEquals(value, copy) && a == b && (value != null || a == 0) && item.Reads == 0 && count == 1;
    }

    public static string Options(int mode)
    {
        string key = "SharpJs.probe." + mode;
        switch (mode)
        {
            case 0: break;
            case 1: AppContext.SetData(key, " \tTrUe "); break;
            case 2: AppContext.SetData(key, "false"); break;
            case 3: AppContext.SetData(key, true); break;
            case 4: AppContext.SetData(key, "true"); AppContext.SetSwitch(key, false); break;
            case 5: AppContext.SetSwitch(key, false); AppContext.SetSwitch(key, true); break;
            case 6: AppContext.SetData(key, "true"); AppContext.SetData(key, null); break;
            case 7: key = ""; break;
            case 8: key = null!; break;
            case 9: AppContext.SetSwitch("", false); break;
            case 10: AppContext.SetData(null!, 3); break;
            case 11: AppContext.GetData(null!); break;
            case 12:
                var obj = new Item();
                AppContext.SetData("__proto__", obj);
                return ReferenceEquals(obj, AppContext.GetData("__proto__")) ? "ok" : "lost";
            case 13: return Path.IsPathRooted(AppContext.BaseDirectory) && Path.EndsInDirectorySeparator(AppContext.BaseDirectory) ? "ok" : "bad";
            case 14:
                const string root = "APP_CONTEXT_BASE_DIRECTORY";
                var previous = AppContext.GetData(root);
                try { AppContext.SetData(root, "/mount"); return AppContext.BaseDirectory; }
                finally { AppContext.SetData(root, previous); }
            case 15: AppContext.SetData(key.ToLowerInvariant(), "true"); break;
        }
        return AppContext.TryGetSwitch(key, out bool enabled) + "/" + enabled;
    }

    private static string Posix(string path) => path.Replace(Path.DirectorySeparatorChar, '/');

    private static string FullPosix(string path)
    {
        string full = Path.GetFullPath(path);
        string root = Path.GetPathRoot(full) ?? "";
        return "/" + Posix(full[root.Length..]);
    }

    public static string? Paths(int mode)
    {
        string[] paths = mode == 0 ? ["one", null!, "/root", "tail"] : ["a", "", "/root/", "dir", "", "end/"];
        return mode switch
        {
            0 or 1 => Posix(Path.Combine(paths)),
            2 => Posix(Path.Combine(paths.AsSpan(1, 3))),
            3 => Posix(Path.Combine("one", "two", "three", "four")),
            4 => Posix(Path.Join("one/", "/two", "three", "four")),
            5 => FullPosix("/a/b/../c//./d/"),
            6 => FullPosix("/x/../../.."),
            7 => FullPosix("/z/..x/../."),
            8 => FullPosix(Path.GetFullPath("b/../c", Path.GetFullPath("/a/"))),
            9 => Path.GetFullPath("/a\0b"),
            10 => Path.GetFullPath("a", "b"),
            11 => Posix(Path.GetFullPath("./data/../test")).EndsWith("/test") ? "ok" : "bad",
            12 => Path.GetFileNameWithoutExtension("/a/b.tar.gz"),
            13 => Path.GetFileName("/a/b/"),
            14 => Path.GetFileNameWithoutExtension(null),
            15 => Path.GetFileNameWithoutExtension("/.hidden"),
            16 => Posix(Path.Combine("p/", "q", "/reset")),
            17 => Path.IsPathRooted("relative/a") ? "rooted" : "relative",
            18 => FullPosix("/a/./..//b/.../"),
            _ => Path.Combine(Array.Empty<string>())
        };
    }

    public static bool Stack()
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        return RuntimeHelpers.TryEnsureSufficientExecutionStack();
    }

    public static int Search(int mode)
    {
        ReadOnlySpan<char> chars = "abacaba".AsSpan(1, 5);
        ReadOnlySpan<byte> bytes = new byte[] { 1, 0, 2, 0, 1 };
        return mode switch
        {
            0 => chars.LastIndexOf('a'),
            1 => chars.LastIndexOf('x'),
            2 => chars.IndexOf('c'),
            3 => chars.IndexOf("ac".AsSpan()),
            4 => chars.SequenceEqual("bacab".AsSpan()) ? 1 : 0,
            5 => bytes.IndexOf((byte)2),
            6 => bytes.LastIndexOf((byte)0),
            7 => bytes.CommonPrefixLength(new byte[] { 1, 0, 3 }),
            8 => chars.IndexOfAny('x', 'y', 'c'),
            9 => chars.IndexOfAnyExcept('b'),
            10 => chars.Slice(2, 0).LastIndexOf('c'),
            _ => chars.CommonPrefixLength("bake".AsSpan())
        };
    }

    public static string Limits(int mode)
    {
        try
        {
            if (mode < 2) return new Rune(0x1F601).EncodeToUtf16(new char[mode + 1]).ToString();
            if (mode == 2) return TimeSpan.FromSeconds(double.NaN).Ticks.ToString();
            if (mode == 3) return TimeSpan.FromSeconds(double.PositiveInfinity).Ticks.ToString();
            if (mode == 4) return TimeSpan.FromMilliseconds(1_000_000_000_000_000L).Ticks.ToString();
            return (TimeSpan.FromMilliseconds(22L) + TimeSpan.FromSeconds(1.25) - TimeSpan.FromTicks(3)).Ticks.ToString();
        }
        catch (Exception error) { return error.Message; }
    }

    public static double Rounding(int mode)
    {
        double x = mode switch
        {
            0 => 2.675,
            1 => Math.Round(2.675, 2),
            2 => Math.Round(1.125, 2),
            3 => Math.Round(-1.125, 2, MidpointRounding.AwayFromZero),
            4 => Math.Round(-1.121, 2, MidpointRounding.ToNegativeInfinity),
            5 => Math.Round(-1.129, 2, MidpointRounding.ToPositiveInfinity),
            6 => Math.Round(1.129, 2, MidpointRounding.ToZero),
            7 => Math.Round(-0.00001, 2),
            8 => Math.Round(double.Epsilon, 322, MidpointRounding.ToPositiveInfinity),
            9 => Math.Round(double.Epsilon, int.MaxValue),
            10 => Math.Round(1.234567890123456, 29),
            11 => Math.Round(1d, -1),
            12 => Math.Round(1d, 3, (MidpointRounding)5),
            13 => MathF.Round(1.125f, 2),
            14 => MathF.Round(1.125f, 2, MidpointRounding.AwayFromZero),
            15 => MathF.Round(1.2345678f, 13),
            16 => Math.Round(1e-25, 21, MidpointRounding.ToPositiveInfinity),
            17 => Math.Round(-0d, 1),
            _ => Math.Round(double.PositiveInfinity, 2)
        };
        return x == 0 ? 1 / x : x;
    }
}
