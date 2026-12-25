using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SharpJs.Web;

internal interface IFirst
{
    int Read(int value);
}

internal interface ISecond
{
    int Read(int value);
}

internal interface IScore
{
    int Number();
    int Total() => Number() + 10;
}

internal class DispatchBase
{
    public int Value;
    public virtual int Compute(int x) => x + Value;
    public int Direct(int x) => x + 1;
}

internal sealed class DispatchDerived : DispatchBase
{
    public new int Direct(int x) => x + 2;
    public override int Compute(int x) => base.Compute(x) * 2;
}

internal class ExplicitResource : IDisposable
{
    public int Value;
    public void Dispose() => Value = 4;
    void IDisposable.Dispose() => Value = 2;
}

internal class InterfaceOwner : IFirst, ISecond
{
    public int Read(int value) => value + 1;
    int IFirst.Read(int value) => value + 2;
    int ISecond.Read(int value) => value + 3;
}

internal sealed class InterfaceChild : InterfaceOwner, IFirst
{
    public new int Read(int value) => value + 4;
    int IFirst.Read(int value) => value + 5;
}

internal sealed class InterfaceReimplementation : InterfaceOwner, IFirst
{
    int IFirst.Read(int value) => value + 6;
}

internal sealed class Score : IScore
{
    public int Value;
    public Score(int value) => Value = value;
    public int Number() => Value;
}

internal struct Counter : IFirst
{
    public int Value;
    public Counter(int value) => Value = value;
    public void Add(int amount) => Value += amount;
    public int Sum() => Value;
    public int Read(int amount)
    {
        Value += amount;
        return Value;
    }
}

internal struct Outer
{
    public Counter Inner;
    public int Scale;
}

internal sealed class SharedBox
{
    public int Value;
    public SharedBox(int value) => Value = value;
}

internal sealed class GenericFirst : IFirst
{
    public int Value;
    public GenericFirst(int value) => Value = value;
    public int Read(int amount) => Value + amount;
}

internal static class Trace
{
    private static int _value;
    public static void Reset() => _value = 0;
    public static int Record(int value)
    {
        _value = _value * 10 + value;
        return value;
    }
    public static int Value => _value;
}

internal sealed class Resource : IDisposable
{
    private readonly int _mark;
    private readonly bool _fail;
    public Resource(int mark, bool fail = false)
    {
        _mark = mark;
        _fail = fail;
    }
    public void Dispose()
    {
        Trace.Record(_mark);
        if (_fail) throw new InvalidOperationException("dispose");
    }
}

internal sealed class Sequence
{
    private readonly int _limit;
    public Sequence(int limit) => _limit = limit;
    public Cursor GetEnumerator() => new Cursor(_limit);
}

internal sealed class Cursor : IDisposable
{
    private readonly int _limit;
    private int _current;
    public Cursor(int limit) => _limit = limit;
    public int Current => _current;
    public bool MoveNext() => ++_current <= _limit;
    public void Dispose() => Trace.Record(9);
}

internal sealed class GenericBox<T>
{
    public T Value;
    public GenericBox(T value) => Value = value;
    public T Get() => Value;
    public void Set(T value) => Value = value;
}

internal struct GenericPair<TFirst, TSecond>
{
    public TFirst First;
    public TSecond Second;
    public GenericPair(TFirst first, TSecond second)
    {
        First = first;
        Second = second;
    }
}

[ESModule("m11-semantics.js")]
public static class Semantics
{
    private static int Next(int value) => Trace.Record(value);

    private static bool Filter(Exception error, int mode)
    {
        Trace.Record(1);
        if (mode == 2) throw new ArgumentException("filter");
        return mode == 1 && error.Message.Length > 0;
    }

    public static int TraceValue() => Trace.Value;

    // Explicit interface implementation and ordinary method share a metadata name.
    public static int ExplicitInterfaceAlias()
    {
        var resource = new ExplicitResource();
        resource.Dispose();
        int direct = resource.Value;
        ((IDisposable)resource).Dispose();
        return direct * 10 + resource.Value;
    }

    // callvirt on a non-virtual hidden method must bind the base slot.
    public static int NonVirtualCallvirt(bool derived)
    {
        DispatchBase item = derived ? new DispatchDerived() : new DispatchBase();
        return item.Direct(10);
    }

    public static int VirtualAndBaseDispatch(bool derived)
    {
        DispatchBase item = derived ? new DispatchDerived() : new DispatchBase();
        return item.Compute(3) * 100 + item.Direct(3);
    }

    // Different interfaces and re-implementations share a signature.
    public static int InterfaceMatrix(int form)
    {
        IFirst first;
        ISecond second;
        if (form == 0)
        {
            var owner = new InterfaceOwner();
            first = owner;
            second = owner;
        }
        else if (form == 1)
        {
            var child = new InterfaceChild();
            first = child;
            second = child;
        }
        else
        {
            var child = new InterfaceReimplementation();
            first = child;
            second = child;
        }
        return first.Read(0) * 10 + second.Read(0);
    }

    public static int InterfaceInheritedView()
    {
        var child = new InterfaceChild();
        var owner = (InterfaceOwner)child;
        return owner.Read(0) * 100 + ((IFirst)owner).Read(0) * 10 + ((ISecond)owner).Read(0);
    }

    public static int DefaultInterfaceMethod() => ((IScore)new Score(4)).Total();

    public static int ConstrainedGenericInterface(int seed)
    {
        Counter counter = new Counter(seed);
        int result = Bump(ref counter);
        return result * 100 + counter.Value;
    }

    private static int Bump<T>(ref T value) where T : IFirst => value.Read(2);

    public static int BoxedInterface(int seed)
    {
        var original = new Counter(seed);
        object box = original;
        IFirst first = (IFirst)box;
        IFirst second = first;
        int saved = first.Read(2);
        var copy = (Counter)box;
        second.Read(3);
        copy.Add(1);
        return original.Value * 1000 + saved * 100 + copy.Value * 10 + ((Counter)box).Value;
    }

    // Exception filter side effects and cleanup ordering.
    public static int FilteredException(int mode)
    {
        Trace.Reset();
        try
        {
            try
            {
                Next(2);
                if (mode != 0) throw new InvalidOperationException("boom");
                Next(3);
            }
            catch (InvalidOperationException error) when (Filter(error, mode))
            {
                Next(4);
            }
            finally
            {
                Next(5);
            }
        }
        catch (ArgumentException)
        {
            Next(6);
        }
        catch (InvalidOperationException)
        {
            Next(7);
        }
        return Trace.Value;
    }

    // Evaluation order: receiver, arguments, null check and single evaluation.
    public static int OrderedCall(bool present, int divisor)
    {
        Trace.Reset();
        DispatchBase? receiver = present ? new DispatchBase { Value = 1 } : null;
        try
        {
            return receiver!.Compute(Next(2) / divisor) * 100 + Trace.Value;
        }
        catch (DivideByZeroException)
        {
            return Trace.Value * 100 + 1;
        }
        catch (NullReferenceException)
        {
            return Trace.Value * 100 + 2;
        }
    }

    // byref aliasing: two references to one local and field address.
    private static void Mutate(ref int first, ref int second, int delta)
    {
        first += delta;
        second *= 2;
    }

    public static int ByRefAliases(int initial, int delta)
    {
        int value = initial;
        Mutate(ref value, ref value, delta);
        return value;
    }

    private static void Replace(ref SharedBox first, ref SharedBox second, int replacement)
    {
        first.Value += 1;
        second = new SharedBox(replacement);
    }

    public static int ByRefReferenceAliases(int initial, int replacement)
    {
        var box = new SharedBox(initial);
        Replace(ref box, ref box, replacement);
        return box.Value;
    }

    private static ref int AddressOut(ref int value)
    {
        try
        {
            return ref value;
        }
        finally
        {
            value = 9;
        }
    }

    public static int ByRefReturnAndFinally()
    {
        int value = 3;
        ref int alias = ref AddressOut(ref value);
        int saved = alias;
        alias = 6;
        return saved * 100 + value;
    }

    // Value-type defensive copies across methods, fields, arrays and generics.
    private static void BumpByValue(Counter counter) => counter.Add(100);

    public static int StructCopies(int seed, int delta)
    {
        var original = new Counter(seed);
        var copy = original;
        copy.Add(delta);
        BumpByValue(original);
        var outer = new Outer { Inner = original, Scale = 2 };
        var outerCopy = outer;
        outerCopy.Inner.Add(10);
        return original.Value * 10000 + copy.Value * 100 + outer.Inner.Value * 10 + outerCopy.Inner.Value;
    }

    public static int StructArrayIsolation(int seed)
    {
        var items = new Counter[2];
        items[0] = new Counter(seed);
        items[1] = items[0];
        items[1].Add(7);
        return items[0].Value * 100 + items[1].Value;
    }

    public static int GenericStructCopies(int first, int second)
    {
        var pair = new GenericPair<int, string>(first, "a");
        var copy = pair;
        copy.First += second;
        return pair.First * 100 + copy.First;
    }

    public static int GenericReferenceAndValue(int value, string text)
    {
        var numbers = new GenericBox<int>(value);
        var words = new GenericBox<string>(text);
        numbers.Set(numbers.Get() + 5);
        words.Set(string.Concat(words.Get(), "!"));
        return numbers.Get() * 1000 + words.Get().Length;
    }

    // Closed private generic calls cover constrained calls and generic newobj.
    public static int GenericDispatch(int seed) => GenericDispatchCore(new GenericFirst(seed), seed);

    private static int GenericDispatchCore<T>(T value, int seed) where T : IFirst
    {
        var box = new GenericBox<T>(value);
        return box.Get().Read(seed);
    }

    public static async Task<int> AsyncConstrained(int seed, int count)
    {
        await Task.Yield();
        int total = CountMatches(new GenericFirst(seed), count);
        await Task.Yield();
        return total;
    }

    private static int CountMatches<T>(T value, int count) where T : IFirst
    {
        int total = 0;
        for (int i = 0; i < count; i++)
            total += value.Read(i);
        return total;
    }

    // Nullable patterns, coalescing and short-circuit combinations.
    private static int? Maybe(int value) => value < 0 ? null : value;

    public static int NullableCombination(int value, int divisor)
    {
        int? number = Maybe(value);
        int fallback = divisor == 0 ? -1 : 12 / divisor;
        int selected = number ?? fallback;
        return selected * 10 + (number.HasValue ? 1 : 0);
    }

    public static int PatternAndDeconstruction(int kind, int value)
    {
        object? item = kind == 0 ? null : kind == 1 ? new Counter(value) : (object)value;
        if (item is Counter counter)
        {
            var (first, second) = (counter.Value, counter.Sum());
            return first * 100 + second;
        }
        return item is int number ? number + 1 : -1;
    }

    public static int SwitchAndLoop(int limit)
    {
        Trace.Reset();
        int sum = 0;
        for (int i = 0; i < limit; i++)
        {
            switch (i)
            {
                case 0:
                    continue;
                case 1:
                    sum += Next(1);
                    break;
                case 2:
                    sum += Next(2);
                    continue;
                default:
                    sum += i;
                    break;
            }
            sum += Next(7);
        }
        return sum * 100 + Trace.Value;
    }

    // Resource disposal with exceptions and early exits.
    public static int UsingAndFilteredThrow(bool fail, bool filterThrows)
    {
        Trace.Reset();
        try
        {
            using (var resource = new Resource(1, fail))
            {
                Next(2);
                if (fail) throw new InvalidOperationException("body");
                Next(3);
            }
        }
        catch (InvalidOperationException error) when (Filter(error, filterThrows ? 2 : 1))
        {
            Next(4);
        }
        catch (Exception)
        {
            Next(5);
        }
        return Trace.Value;
    }

    public static int ForeachAndDispose(int limit, bool fail)
    {
        Trace.Reset();
        try
        {
            foreach (var item in new Sequence(limit))
            {
                Next(item);
                if (fail && item == 1) throw new InvalidOperationException("loop");
            }
        }
        catch (InvalidOperationException)
        {
            Next(8);
        }
        return Trace.Value;
    }

    // Closures, local functions, delegates and identity.
    public static int LocalFunctionCombination(int seed, int delta)
    {
        Trace.Reset();
        int total = seed;
        int Step(int value)
        {
            total += value;
            Trace.Record(value);
            return total;
        }
        var first = Step(delta);
        var second = Step(delta + 1);
        return first * 1000 + second * 10 + total;
    }

    public static int MutableClosureCombination(int seed, int delta)
    {
        int total = seed;
        Func<int, int> add = value => total += value;
        var first = add(delta);
        var second = add(delta);
        return first * 100 + second * 10 + total;
    }

    public static int DelegateIdentityAndCombine(int seed)
    {
        Func<int, int> first = value => value + seed;
        Func<int, int> second = value => value * 2;
        Func<int, int>? combined = null;
        combined += first;
        combined += second;
        return combined!(3) * 10 + first(3);
    }

    // Async suspension, exception filters and cleanup.
    public static async Task<int> AsyncCombination(int value, bool fail)
    {
        Trace.Reset();
        try
        {
            await Task.Yield();
            Next(value);
            if (fail) throw new InvalidOperationException("async");
            await Task.Yield();
            Next(value + 1);
        }
        catch (InvalidOperationException) when (value > 0)
        {
            Next(8);
        }
        finally
        {
            Next(9);
        }
        return Trace.Value;
    }

    // Combined struct/ref/generic/exception/delegate scenario.
    public static int CombinedSemantics(int seed, int divisor, bool useDerived)
    {
        Trace.Reset();
        var pair = new GenericPair<Counter, int>(new Counter(seed), divisor);
        var copy = pair;
        copy.First.Add(3);
        try
        {
            DispatchBase item = useDerived ? new DispatchDerived() : new DispatchBase();
            Func<int, int> invoke = item.Compute;
            return invoke(Next(2) / divisor) * 10000
                + pair.First.Value * 100
                + copy.First.Value * 10
                + item.Direct(1)
                + Trace.Value;
        }
        catch (DivideByZeroException)
        {
            return Trace.Value * 100 + pair.First.Value;
        }
    }
}
