using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: SyntaxCases.Tag("assembly", Rank = 1)]
[module: SyntaxCases.Tag("module")]

namespace SyntaxCases
{
    [AttributeUsage(AttributeTargets.All)]
    public class TagAttribute(string name) : Attribute
    {
        public string Name { get; } = name;
        public int Rank { get; set; }
    }

    public sealed class LabelAttribute<T> : Attribute;

    [Flags]
    public enum Flags : byte
    {
        None, First, Second, Both = First | Second
    }

    public interface ISource<out T>
    {
        T Get();
        int Double(int value) => 2 * value;
    }

    public interface IAdd<T> where T : IAdd<T>
    {
        static abstract T operator +(T left, T right);
        static virtual int Unit => 1;
    }

    public abstract class Basis
    {
        protected Basis(int start) => Value = start;
        public virtual int Value { get; protected set; }
        public abstract object Copy();
        public virtual T? Echo<T>(T? value) => value;
        private protected int Read() => Value;
    }

    [type: Label<int>]
    public sealed partial class Meter : Basis, ISource<int>
    {
        private volatile int calls;
        private readonly int[] items = new int[2];
        public const int Limit = 42;
        public static readonly int Default = Limit;
        [property: Tag("name")]
        public required string Name { get; init; }
        public int Count
        {
            get;
            set => field = Math.Max(0, value);
        }
        [field: Tag("value")]
        public int Code { get; private set; }
        public partial int Total { get; }
        public override int Value => base.Value;
        public int this[int index]
        {
            get => items[index];
            set => items[index] = value;
        }

        public event Action? Changed;
        public partial event Action Listening;
        public Meter() : this(0) { }
        public partial Meter(int start);
        partial void OnChanged();
        int ISource<int>.Get() => Read();
        public override string Copy() => Name;
        public override T? Echo<T>(T? value) where T : default => value;
        public void Notify()
        {
            calls++;
            Code = calls;
            Changed?.Invoke();
            OnChanged();
        }
    }

    public sealed partial class Meter
    {
        public partial Meter(int start) : base(start) { }
        public partial int Total => this[0] + this[1];
        public partial event Action Listening
        {
            add => Changed += value;
            remove => Changed -= value;
        }
        partial void OnChanged() { }
    }

    public readonly record struct Number(int Value) : IAdd<Number>
    {
        public static Number operator +(Number a, Number b) => new(a.Value + b.Value);
        public static Number operator checked +(Number a, Number b) => new(checked(a.Value + b.Value));
        public static implicit operator Number(int value) => new(value);
        public static explicit operator int(Number n) => n.Value;
    }

    public struct Counter
    {
        public int Value = 0;
        public Counter() { }
        public void operator +=(int n) => Value += n;
        public readonly int Read() => Value;
    }

    public record Entry(string Name);
    public sealed record Pair(string Key, int Value) : Entry(Key);

    [InlineArray(2)]
    public struct Two
    {
        private int first;
    }

    public class Lifetime
    {
        ~Lifetime() { }
    }

    file static class Local
    {
        public static int Limit => 42;
    }

    public static class Types
    {
        public static T Make<[typevar: Tag("arg")] T>() where T : class, new() => new();
        public static bool Has<T>(T value) where T : struct, Enum => value.ToString().Length > 0;
        public static T Identity<T>(T value) where T : notnull => value;
        public static T Method<T>(T value) where T : Delegate => value;
        public static int Size<T>() where T : unmanaged => Unsafe.SizeOf<T>();
        private static T Add<T>(T x, T y) where T : IAdd<T> => x + y;

        public static bool Run()
        {
            Meter meter = new(21) { Name = "sample", [0] = 12, [1] = 30 };
            int calls = 0;
            Action listener = () => calls++;
            meter.Listening += listener;
            meter.Notify();
            meter.Listening -= listener;
            ISource<int> source = meter;
            Counter counter = new();
            counter += 42;
            Two values = default;
            values[1] = 42;
            var pair = new Pair("x", 1) with { Value = 42 };
            return calls == 1 && meter.Total == 42 && source.Double(source.Get()) == 42 &&
                counter.Read() == 42 && (int)Add<Number>(12, 30) == 42 &&
                pair is { Name: "x", Value: 42 } && Local.Limit == values[1] && Has(Flags.First);
        }
    }
}
