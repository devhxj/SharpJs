using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Diagnostics.CodeAnalysis;

namespace SyntaxCases;

public delegate TResult Map<in T, out TResult>(T value);
public delegate void Change(ref int value);

public static class Functions
{
    [ModuleInitializer]
    internal static void Init() => Initialized = true;
    private static bool Initialized { get; set; }

    [method: Tag("method")]
    [return: Tag("return")]
    public static int Add([param: Tag("first")] int x, int y = 1) => x + y;

    public static int Sum(params ReadOnlySpan<int> values)
    {
        int total = 0;
        foreach (int value in values)
        {
            total += value;
        }
        return total;
    }

    public static int LengthOf([NotNull] string? text) =>
        (text ?? throw new ArgumentNullException(nameof(text))).Length;

    public static bool Run()
    {
        [Tag("local")]
        static int Multiply(int x) => x * 2;
        Map<int, int> next = n => n + 1;
        Func<int, int> old = delegate(int n) { return n - 1; };
        var lambda = [Tag("lambda")] static int (int n = 21) => n + n;
        var combine = (params int[] values) => values.Sum();
        Func<int, int, int> discard = (_, _) => 42;
        Change change = (ref n) => n++;
        int count = 41;
        change(ref count);
        var twice = Multiply;
        Expression<Func<int, int>> expression = n => Add(x: n);
        dynamic number = 41;
        int result = number + 1;
        int[] values = [12, 30];
        var query = from x in values
                    join y in values on x equals y into matches
                    from y in matches
                    let total = x + y
                    where total > 0
                    orderby total descending, x ascending
                    group x by y into g
                    select g.Single();
        (int n, _) = (42, 1);
        var (_, retained) = (1, n);
        (n, var other) = (count, 0);
        foreach (var (key, value) in new[] { (42, 0) })
        {
            other += key + value;
        }
        return Initialized && query.Sum() == 42 && Sum(12, 30) == 42 && next(old(n)) == 42 &&
            lambda() == 42 && combine(12, 30) == 42 && discard(1, 2) == 42 && count == 42 &&
            twice(21) == retained && expression.Compile()(41) == 42 && result == 42 && other == 42 &&
            int.TryParse("42", out var answer) && answer == 42;
    }
}
