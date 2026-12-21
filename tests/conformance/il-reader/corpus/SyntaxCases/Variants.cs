using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SyntaxCases;

public readonly struct Point<T>(T value)
{
    public T Value { get; } = value;
}

public interface IView
{
    internal int Read();
}

public readonly ref struct View : IView
{
    public int Read() => 42;
    public void Dispose() { }
}

public interface IVariant<out T>
{
    static void Consume(T value) { }
}

public record Marker(int Id)
{
    public readonly int Id = Id;
    public sealed override string ToString() => Id.ToString();
}

public struct PartialInit
{
    public int A, B;
    public PartialInit(int a) => A = a;
    public static PartialInit operator <<(PartialInit value, byte shift) => new(value.A << shift);
}

public partial class Names
{
    private string? text;
    [MemberNotNull(nameof(text))]
    public void Assign() => text = "42";
    public int Value { [Obsolete] get; set; }
    public static string Key => nameof(Value);
    public partial int Read();
}

public partial class Names
{
    public partial int Read() => text?.Length ?? 0;
}

public abstract class GenericBase
{
    public abstract T? Optional<T>(T? arg) where T : class;
}

public sealed class GenericChild : GenericBase
{
    public override T? Optional<T>(T? arg) where T : class => arg;
}

public sealed class RangeSource;
public static class Variants
{
    public static int Twice(this int value) => value * 2;
    public static void Increment(this ref int value) => value++;
    public static T Or<T>(T a, T b) => a ?? b;
    public static bool IsString<T>(T value) => value is string s && s.Length > 0;
    public static int Shadow(int x)
    {
        Func<int, int> identity = x => x;
        return identity(x);
    }

    public static IEnumerator<int> GetEnumerator(this RangeSource source) =>
        Enumerable.Repeat(21, 1).GetEnumerator();

    public static async IAsyncEnumerator<int> GetAsyncEnumerator(this RangeSource source)
    {
        await Task.Yield();
        yield return 21;
    }

    [OverloadResolutionPriority(1)]
    public static int Choose(long n) => 42;
    public static int Choose(int n) => 0;
    public static int Pick<T>(T x) where T : struct => 0;
    public static int Pick(object x) => 42;

    [AsyncMethodBuilder(typeof(AsyncValueTaskMethodBuilder<>))]
    public static async ValueTask<int> ReadAsync()
    {
        var source = new RangeSource();
        int sum = 0;
        try
        {
            foreach (var n in source)
            {
                sum += n;
            }
            await foreach (var n in source)
            {
                sum += n;
            }
        }
        catch (FormatException)
        {
            await Task.Yield();
            throw;
        }
        finally
        {
            await Task.Yield();
        }
        ReadOnlySpan<int> values = [sum];
        return values[0];
    }

    public static unsafe int Pinned()
    {
        static int Length(Span<int> span) => span.Length;
        Span<int> data = stackalloc int[1];
        Buffer[] buffers = new Buffer[1];
        buffers[0].Bytes[0] = 42;
        fixed (int* p = data)
        {
            if (p is null)
            {
                throw new InvalidOperationException();
            }
            *p = buffers[0].Bytes[0];
        }
        int start = 0;
        for (ref int i = ref start; i < 1; i++) { }
        Point<int> point = new(1);
        return data[0] + Length(stackalloc int[1]) - sizeof(Point<int>) / 4 + point.Value - start;
    }

    public static int NativeDeclarationOnly()
    {
        [DllImport("syntax_fixture_only")]
        static extern int NeverCalled();
        return NeverCalled();
    }

    public static bool Run(bool flag)
    {
        using View view = new();
        int x = 20;
        x.Increment();
        var tuple = (x, flag);
        object choice = flag ? 42 : "42";
        string alt = @$"{tuple.x}";
        string interpolated = $"{
            tuple.x.Twice()
        }";
        string handler = string.Create(global::System.Globalization.CultureInfo.InvariantCulture, $"{x:D2}");
        ReadOnlySpan<char> chars = interpolated;
        Span<int> data = [21, 21];
        var row = new Row(2) { [^1] = 42 };
        var parts = new PartialInit(12) with { B = 30 };
        var numbers = from s in new[] { "42" }
                      where int.TryParse(s, out int result) && result > 0
                      select int.Parse(s);
        Func<int, int> increment = AddOne;
        return (flag ? choice is int : choice is string) && alt == handler &&
            chars is "42" && References.First(data) == 21 && row[1] == 42 &&
            parts.A + parts.B == 42 && numbers.Single() == 42 && Choose(1) == 42 &&
            Pick("x") == 42 && Functions.Add(x: 20, 22) == 42 && increment(41) == view.Read() &&
            Pinned() == 42 && Dispatch(flag) == 42;
    }

    private static int AddOne(int n) => n + 1;
    private static int Dispatch(bool flag)
    {
        switch (flag)
        {
            case true: return 42;
            case false: return 42;
        }
    }
}

public sealed class MoreForms
{
    public int this[int index] => index;
    public static int Escape(int @int) => @int;
    public static ReadOnlySpan<int> AsReadOnly(int[] data) => data;
    public static bool SpanBinding(int[] values) => values.IsPair();
}

public static class SpanExtension
{
    public static bool IsPair(this ReadOnlySpan<int> values) => values.Length == 2;
}
