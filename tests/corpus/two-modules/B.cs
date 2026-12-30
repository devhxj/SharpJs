using SharpJs.Web;

/// <summary>带可写静态字段的模块，另含一个泛型方法和一个 i64 方法，供根扫描与单态化键核对。</summary>
[Chunk("b.js")]
public static class B
{
    public const int Negative = -42;
    public const string Label = "SharpJs \"引号\"";
    public const char Letter = 'λ';
    public const ulong Largest = ulong.MaxValue;
    public const uint High = uint.MaxValue;
    public const bool Enabled = true;
    public const double Unordered = double.NaN;
    public const string? Missing = null;
    public static int Counter;
    public static int Total;
    public static int s0;

    public static int Math(int x) => x * s0;
    public static int DivideInt32(int x) => Math(x) / 2;
    public static readonly int Step = 2;

    public static int Peek() => Counter;

    public static T Echo<T>(T value) => value;

    public static long Big(long value) => value;

    public static int Trace;

    public static bool RecordFilter(bool accept)
    {
        Trace = Trace * 10 + 1;
        return accept;
    }

    public static void ThrowAndCleanUp()
    {
        try
        {
            throw new System.ArgumentException("cross-module");
        }
        finally
        {
            Trace = Trace * 10 + 2;
        }
    }

    [Wire("balance")]
    public static int Account;

    [Wire("snapshot")]
    public static int Snapshot
    {
        get => Account;
        [Wire("restore")] set => Account = value;
    }

    [Wire("readText")]
    public static string Read(string text) => text;

    [Wire("readNumber")]
    public static int Read(int value) => Account + value;

    [Wire("readWide")]
    public static long Read(long value) => value - Account;

    [Wire("identity")]
    public static T Identity<T>(T value) => value;
    public static string? Cached;

    public static int Quote(int amount) => amount + 3;
    public static double Quote(double amount) => amount + 0.5;
    public static long Quote(long amount) => amount * 2;
    public static int Find(int key) => key + 1;
    public static double Find(double key) => key / 2;
    public static string LabelFor(string key) => key + "!";
    public static char LabelFor(char key) => (char)(key + 1);
    [Wire("Quote")] public static int Opening = 7;
    public static int Apply(System.Func<int, int, int> operation, int left, int right) => operation(left, right);
}
