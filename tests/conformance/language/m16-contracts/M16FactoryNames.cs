[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private sealed class Expression(int value)
    {
        public static Expression Constant(int x) => new(x + 5);
        public int Compile() => value * 2;
    }

    private static class Binder
    {
        public static int Convert(int value) => value + 3;
    }

    public static int Run(int x) => Binder.Convert(Expression.Constant(x).Compile());
}
