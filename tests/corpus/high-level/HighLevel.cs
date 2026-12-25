using System;
using SharpJs.Web;

internal class Point(int x, int y)
{
    public int X = x;
    public int Y { get; set; } = y;

    public virtual int Sum() => X + Y;

    public void Deconstruct(out int first, out int second)
    {
        first = X;
        second = Y;
        X++;
    }
}

internal sealed class Score(int points)
{
    public int Points = points;
    public static Score operator +(Score a, int b) => new Score(a.Points + b);
    public static Score operator &(Score a, Score b) => new Score(a.Points * 10 + b.Points);
    public static Score operator |(Score a, Score b) => new Score(a.Points * 100 + b.Points);
    public static bool operator true(Score value) => value.Points > 0;
    public static bool operator false(Score value) => value.Points < 0;
}

internal sealed class Digits : System.Collections.IEnumerable
{
    public int Value;
    public void Add(int digit) => Value = Value * 10 + digit;
    public System.Collections.IEnumerator GetEnumerator() => throw new NotSupportedException();
}

[ESModule("high-level.js")]
public static class HighLevel
{
    private static Score total = new Score(0);

    private static int Step(int value)
    {
        order = order * 10 + value;
        return value;
    }

    private static int Combine(int first, int second) => first * 10 + second;

    public static int Collection(int divisor)
    {
        order = 0;
        try
        {
            var items = new Digits { Step(1), Step(2) / divisor, Step(3) };
            return items.Value * 1000 + order;
        }
        catch (DivideByZeroException) { return -order; }
    }

    public static int Named(int divisor)
    {
        order = 0;
        try { return Step(3) * 1000 + Combine(second: Step(1), first: Step(2) / divisor) + order * 100; }
        catch (DivideByZeroException) { return -order; }
    }

    public static int Sparse(int x)
    {
        order = 0;
        var a = new int[5];
        a[1] = Step(x);
        a[3] = Step(2);
        return a[0] + a[1] + a[2] + a[3] + a[4] + order * 100;
    }

    public static int Initializers(int seed)
    {
        order = 0;
        var point = new Point(seed, 0) { X = Step(1), Y = Step(2) };
        int[] numbers = { Step(3), Step(4), Step(5) };
        int value = Combine(second: Step(6), first: Step(7));
        return order + point.Sum() * 100 + numbers[1] * 10 + value;
    }

    public static long CaptureLong(long value)
    {
        long Shift(long amount) => value + amount;
        return Shift(3) + Shift(9);
    }

    public static double CaptureMixed(double factor, int delta)
    {
        double Scale(int number) => factor * (number + delta);
        return Scale(1) + Scale(3);
    }

    public static int SharedCapture(int seed)
    {
        int Increase(int value) => seed += value;
        int Read() => seed;
        int result = Increase(2) * 100 + Read() * 10;
        return result + Increase(1);
    }

    public static int CapturePerIteration(int seed)
    {
        var callbacks = new Func<int>[3];
        for (int i = 0; i < 3; i++)
        {
            int local = seed + i;
            callbacks[i] = () => ++local;
        }
        return callbacks[0]() * 1000 + callbacks[1]() * 100 + callbacks[0]() * 10 + callbacks[2]();
    }

    public static int Update(int x, int y)
    {
        var p = new Point(x, y);
        p.X += y;
        p.Y *= p.X;
        return p.X++ + p.Sum();
    }

    public static int Operator(int x, int y)
    {
        total = new Score(x);
        total += y;
        return total.Points;
    }

    private static Score Divide(int divisor) => new Score(6 / divisor);
    private static Score Either(Score left, int divisor) => left || Divide(divisor);
    private static Score Both(Score left, int divisor) => left && Divide(divisor);

    public static int Logic(bool and, int left, int divisor)
    {
        var score = new Score(left);
        return (and ? Both(score, divisor) : Either(score, divisor)).Points;
    }

    private static int Match(object? value) =>
        value is Point { X: > 0 } p ? p.Sum() : value is int number ? number + 1 : -1;

    public static int Pattern(int kind, int value) =>
        Match(kind == 0 ? null : kind == 1 ? new Point(value, 2) : (object)value);

    public static int Unpack(int x, int y)
    {
        var p = new Point(x, y);
        int a = 0, b = 0;
        (a, b) = p;
        return a * 100 + b * 10 + p.X;
    }

    public static int UnpackInto(int x, int y)
    {
        var source = new Point(x, y);
        var target = new Point(0, 0);
        (target.X, target.Y) = source;
        return target.X * 100 + target.Y * 10 + source.X;
    }

    private static Func<int> Bind(Point p) => p.Sum;
    public static int Invoke(int x, int y) => Bind(new Point(x, y))();

    private static int? Maybe(int n) => n < 0 ? null : n;
    private static int order;
    private static int? Read(int digit, int n)
    {
        order = order * 10 + digit;
        return Maybe(n);
    }
    public static int CompareNullable(int left, int right)
    {
        order = 0;
        int sign = Nullable.Compare(Read(1, left), Read(2, right));
        bool equal = Nullable.Equals(Read(3, left), Read(4, right));
        return order * 100 + sign * 10 + (equal ? 1 : 0);
    }
    private static double? Floating(int kind) => kind switch
    {
        -1 => null,
        0 => double.NaN,
        1 => -0.0,
        _ => double.NegativeInfinity
    };
    public static int CompareFloating(int left, int right) =>
        10 * Nullable.Compare(Floating(left), Floating(right)) +
        (Nullable.Equals(Floating(left), Floating(right)) ? 1 : 0);
    public static int CompareWide(long left, long right) =>
        Nullable.Compare<long>(left, right) * 10 + (Nullable.Equals<long>(left, right) ? 1 : 0);
    public static int Coalesce(int n, int divisor) => Maybe(n) ?? (12 / divisor);
    public static int Add(int n, int m) => (Maybe(n) + Maybe(m)) ?? -1;
    public static int Comparison(int n, int m) => Maybe(n) == Maybe(m) ? 1 : Maybe(n) > Maybe(m) ? 2 : 3;
    public static int NullableSwitch(int n) => Maybe(n) switch { null => 7, 0 => 11, 1 => 13, 2 => 19, _ => 23 };
    public static int Required(int n) => Maybe(n)!.Value;
    public static int Box(int n)
    {
        object? boxed = Maybe(n);
        int? copy = (int?)boxed;
        return copy.GetValueOrDefault(17);
    }

    private static bool? Flag(int value) => value < 0 ? null : value != 0;
    private static int Encode(bool? value) => value.HasValue ? value.Value ? 2 : 1 : 0;
    public static int ThreeValues(int a, int b) => Encode(Flag(a) & Flag(b)) * 10 + Encode(Flag(a) | Flag(b));
}
