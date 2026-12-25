using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Numerics;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("composition.js")]
public static class Composition
{
    private struct Pair
    {
        public int Left;
        public int Right;
    }

    private readonly record struct Key(int A, int B);

    public static int StoreAndReplace(int x)
    {
        var item = new Pair { Left = x, Right = 3 };
        var values = new Dictionary<Key, Pair>();
        values[new Key(x, 1)] = item;
        Replace(ref item, ref item.Right, x);
        var copy = values[new Key(x, 1)];
        return copy.Left * 1000 + copy.Right * 100 + item.Left * 10 + item.Right;
    }

    private static void Replace(ref Pair whole, ref int field, int x)
    {
        whole = new Pair { Left = x + 1, Right = 4 };
        field += 3;
    }

    public static int ArrayAddress(int x)
    {
        object[] values = x == 0 ? new object[1] : new string[1];
        int calls = 0;
        try
        {
            ref object element = ref values[0];
            ++calls;
            element = "ok";
            return calls;
        }
        catch (ArrayTypeMismatchException)
        {
            return 10 + calls;
        }
    }

    private class Base
    {
        public virtual object Get() => new object();
    }

    private sealed class Derived : Base
    {
        public override string Get() => "derived";
    }

    public static int Dispatch(bool derived)
    {
        Base target = derived ? new Derived() : new Base();
        object value = target.Get();
        object sequence = new[] { "item" };
        return (value is string ? 1 : 0) + (sequence is IReadOnlyList<object> ? 2 : 0)
            + (sequence is IEnumerable<int> ? 4 : 0);
    }

    private static T Add<T>(T left, T right) where T : INumber<T> => left + right;
    private static T CheckedAdd<T>(T left, T right) where T : INumber<T> => checked(left + right);

    public static int Arithmetic(int n)
    {
        var value = (byte)n;
        var low = Add(value, (byte)1);
        try
        {
            return low + 1000 * CheckedAdd(value, (byte)1);
        }
        catch (OverflowException)
        {
            return low - 1;
        }
    }

    public static int OrderedFold(int n)
    {
        int count = 0;
        var values = new[] { 2, n, 3, 0, n, 1 };
        var sorted = values.OrderBy(i => i & 1).ThenBy(i => { ++count; return i; });
        int result = sorted.Aggregate(0, (a, b) => a * 10 + b);
        return result * 10 + count;
    }

    public static int CapturedExpression(int n)
    {
        Expression<Func<int, int>> add = i => i + n;
        var f = add.Compile();
        var first = f(2);
        n += 4;
        return 100 * first + f(-1);
    }

    public static string Formatted(int n) => $"|{n,5}|{n + 0.125:F2}|";

    public static async Task<int> FirstCompleted(int n)
    {
        Task<int> task = n < 0 ? Task.FromException<int>(new InvalidOperationException()) : Task.FromResult(n);
        var winner = await Task.WhenAny(new[] { task, Task.FromResult(99) });
        try
        {
            return await winner;
        }
        catch (InvalidOperationException)
        {
            return -2;
        }
    }

    private static int attempts;

    private static class Failed
    {
        public static readonly int Value;
        static Failed()
        {
            attempts++;
            Value = 5;
            throw new InvalidOperationException();
        }
    }

    public static int Initializer(bool read)
    {
        try
        {
            return read ? Failed.Value : attempts;
        }
        catch (TypeInitializationException error)
        {
            return attempts * 10 + (error.InnerException is InvalidOperationException ? 2 : 3);
        }
    }
}
