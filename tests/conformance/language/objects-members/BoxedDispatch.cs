using System;
using SharpJs.Web;

public interface IAdvance
{
    int Advance();
    void Assign(int n);
    void Clear();
    void Replace(int n);
}

public struct Counter(int value) : IAdvance
{
    public int Value = value;
    public int Advance() => ++Value;
    public int Add(int delta) => Value += delta;
    public void Assign(int n) => this = new Counter(n);
    public void Clear() => this = default;
    public void Replace(int n) => Write(ref this, n);
    public int Change(ref Counter target)
    {
        target = new Counter(30);
        return ++Value;
    }
    private static void Write(ref Counter target, int n) => target = new Counter(n);
    public override int GetHashCode() => Advance();
    public override bool Equals(object other) => other is Counter counter && counter.Value == Value;
}

public sealed class Shared
{
    public int Value;
}

public struct Pair(Counter inner, Shared link)
{
    public Counter Inner = inner;
    public Shared Link = link;

    public int ReplaceAndRead(Pair replacement)
    {
        ref var alias = ref Inner.Value;
        this = replacement;
        return ++alias;
    }
}

[ESModule("probe.js")]
public static class Entry
{
    private static int trace;
    private static int Mark(int digit, int value)
    {
        trace = 10 * trace + digit;
        return value;
    }

    private static int Update(Pair[] array, int index) => array[Mark(1, index)].Inner.Add(Mark(2, 7));

    private static bool CheckAddresses()
    {
        trace = 0;
        var pairs = new Pair[1];
        try { Update(null, 0); return false; }
        catch (NullReferenceException) { if (trace != 1) return false; }
        try { Update(pairs, -1); return false; }
        catch (IndexOutOfRangeException) { if (trace != 11) return false; }
        if (Update(pairs, 0) != 7 || trace != 1112 || pairs[0].Inner.Value != 7) return false;

        var pair = new Pair(new Counter(2), new Shared());
        var replacement = new Pair(new Counter(20), new Shared());
        if (pair.ReplaceAndRead(replacement) != 21 || pair.Inner.Value != 21 ||
            replacement.Inner.Value != 20 || pair.Link != replacement.Link) return false;
        var counter = new Counter(9);
        if (counter.Change(ref counter) != 31 || counter.Value != 31) return false;
        if (pair.Inner.Change(ref pair.Inner) != 31 || pair.Inner.Value != 31) return false;
        if (pairs[0].Inner.Change(ref pairs[0].Inner) != 31 || pairs[0].Inner.Value != 31) return false;
        if (counter.Change(ref pair.Inner) != 32 || counter.Value != 32 || pair.Inner.Value != 30) return false;
        return true;
    }

    private static Func<int> Capture(object value) => value.GetHashCode;
    private static void Replace(ref object value, int n) => value = n;
    private static object Reset(ref Counter source, int n)
    {
        source = new Counter(n);
        return source;
    }

    private static int Overwrite(ref Pair pair)
    {
        pair = new Pair(new Counter(13), new Shared { Value = 8 });
        return 17;
    }

    private static bool CheckCopies(int x)
    {
        var inner = new Counter(x);
        var link = new Shared();
        var pairs = new[] { new Pair(inner, link) };
        object box = pairs[0];
        pairs[0].Inner.Advance();
        var copy = (Pair)box;
        copy.Inner.Advance();
        copy.Inner.Advance();
        copy.Link.Value++;
        if (inner.Value != x || ((Pair)box).Inner.Value != x ||
            pairs[0].Inner.Value != x + 1 || copy.Inner.Value != x + 2 ||
            ((Pair)box).Link.Value != 1 || link.Value != 1) return false;
        // 右侧替换了整个结构体，写入的目标仍是同一局部的新内容。
        copy.Inner.Value = Overwrite(ref copy);
        return copy.Inner.Value == 17 && copy.Link.Value == 8;
    }

    public static int Run(int x)
    {
        var original = new Counter(x);
        object box = original;
        IAdvance alias = (IAdvance)box;
        Func<int> next = box.GetHashCode;
        if (next != Capture(box) || next == Capture(original)) return -1;
        if (box.GetHashCode() != x + 1 || alias.Advance() != x + 2 || next() != x + 3) return -2;
        var copy = (Counter)box;
        if (copy.Advance() != x + 4 || ((Counter)box).Value != x + 3 || original.Value != x) return -3;

        // 装箱冻结了旧值，取址则在实参改写存储后读取新值。
        if (((object)original).Equals(Reset(ref original, x + 1))) return -4;
        if (!original.Equals(Reset(ref original, x + 2))) return -5;
        object replaced = original;
        Replace(ref replaced, x);
        if (replaced.GetHashCode() != x) return -6;

        Counter? optional = x < 0 ? null : original;
        object maybe = optional;
        try
        {
            if (maybe.Equals(Reset(ref original, x + 3)) || x < 0) return -7;
        }
        catch (NullReferenceException)
        {
            if (x >= 0) return -8;
        }
        if (original.Value != x + 3 || !CheckCopies(x)) return -9;
        alias.Assign(37);
        if (((Counter)box).Value != 37 || next() != 38) return -10;
        alias.Clear();
        if (((Counter)box).Value != 0 || box.GetHashCode() != 1) return -11;
        alias.Replace(x + 3);
        if (((Counter)box).Value != x + 3 || copy.Value != x + 4) return -12;
        if (!CheckAddresses()) return -13;
        return ((Counter)box).Value + original.Value;
    }
}
