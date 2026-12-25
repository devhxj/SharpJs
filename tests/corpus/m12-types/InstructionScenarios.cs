using System;
using System.Linq.Expressions;

public static partial class TypeScenarios
{
    public static int TypeTokens(int mode)
    {
        var token = typeof(int).TypeHandle;
        object other = mode switch
        {
            0 => token, 1 => typeof(uint).TypeHandle, 2 => "System.Int32", _ => null!
        };
        return (token == other ? 1 : 0) + (other == token ? 2 : 0)
            + (token != other ? 4 : 0) + (other != token ? 8 : 0)
            + (Type.GetTypeFromHandle(token) == typeof(int) ? 16 : 0);
    }

    public static int TypedReference(int x)
    {
        TypedReference cell = __makeref(x);
        if (__reftype(cell) != typeof(int)) return -1;
        __refvalue(cell, int) += 7;
        return x;
    }

    public static int SpanWrite(int x)
    {
        Span<int> values = stackalloc int[3];
        values[0] = x;
        values[2] = x + 1;
        return values[0] * 10 + values[2];
    }

    public static int Utf8Bytes(int index)
    {
        ReadOnlySpan<byte> bytes = "A\0中文"u8;
        return bytes[index];
    }

    private static int Add(int a, int b) => a + b;
    private static int Subtract(int a, int b) => a - b;

    public static unsafe int Indirect(bool subtract, int value)
    {
        delegate* managed<int, int, int> operation = subtract ? &Subtract : &Add;
        return operation(value, 4);
    }

    public static int DynamicArithmetic(int x)
    {
        dynamic n = x;
        return (int)(-n + 3);
    }

    public static int DynamicIndex(int x)
    {
        dynamic a = new int[] { x, 2 };
        a[0] += 3;
        return (int)a[0];
    }

    public static int DynamicIndexWrite(int x)
    {
        int[] data = [4, 7];
        dynamic receiver = data;
        int index = 0;
        receiver[index++] = x;
        return data[0] * 10 + index;
    }

    private sealed class Signal
    {
        public event Action? Changed;
        public void Raise() => Changed?.Invoke();
    }

    public static int DynamicEvent(int x)
    {
        var target = new Signal();
        dynamic receiver = target;
        int seen = 0;
        Action handler = () => seen += x;
        receiver.Changed += handler;
        target.Raise();
        receiver.Changed -= handler;
        target.Raise();
        return seen;
    }

    public static int ExpressionCast(int x)
    {
        Expression<Func<int, short>> narrow = n => checked((short)n);
        try { return narrow.Compile()(x); }
        catch (OverflowException) { return -7; }
    }

    public static int ExpressionNumeric(int x)
    {
        Expression<Func<int, byte>> narrow = n => (byte)n;
        Expression<Func<uint, long>> widen = n => n;
        Expression<Func<uint, double>> floating = n => n;
        Expression<Func<double, int>> truncate = n => (int)n;
        var limited = narrow.Compile();
        return limited(x) + limited(x + 1) + (widen.Compile()((uint)x) > 0 ? 1000 : 0)
            + (floating.Compile()((uint)x) > 0 ? 2000 : 0) + truncate.Compile()(x + 0.5);
    }

    public static int ExpressionBox(int x)
    {
        Expression<Func<int, object>> box = n => (object)n;
        Expression<Func<uint, float>> single = n => n;
        Expression<Func<int, long>> nested = n => (long)(uint)n;
        var value = box.Compile()(x);
        return (value is int ? 100 : 0) + (int)value
            + (single.Compile()((uint)x) > 0 ? 10 : 0) + (nested.Compile()(x) > 0 ? 1 : 0);
    }

    public static int ExpressionReference(bool valid)
    {
        Expression<Func<object, string>> text = o => (string)o;
        Expression<Func<object, int>> unbox = o => (int)o;
        try { return text.Compile()(valid ? "abc" : 5).Length + unbox.Compile()(7); }
        catch (InvalidCastException) { return -1; }
    }

    public static unsafe int PointerWidths(int x)
    {
        byte* buffer = stackalloc byte[16];
        *(sbyte*)buffer = (sbyte)x;
        int sum = *(sbyte*)buffer + *buffer;
        *(short*)buffer = (short)x;
        sum += *(short*)buffer + *(ushort*)buffer;
        *(uint*)buffer = (uint)x;
        sum += *(uint*)buffer > 0 ? 10 : 0;
        *(long*)buffer = (long)x + 1;
        sum += (int)*(long*)buffer;
        *(float*)buffer = x + 1.5f;
        sum += (int)*(float*)buffer;
        *(double*)buffer = x - 1.25;
        sum += (int)*(double*)buffer;
        *(nint*)buffer = x;
        return sum + (int)*(nint*)buffer;
    }

    public static int DynamicShortCircuit(bool condition)
    {
        dynamic left = condition;
        int calls = 0;
        bool result = left && Next(ref calls) > 0;
        return calls * 10 + (result ? 1 : 0);
    }

    private sealed class Counter
    {
        public int Value { get; set; }
        public Counter(int value) => Value = value;
        public int Add(int n) => Value += n;
    }

    public static int DynamicMembers(int x)
    {
        dynamic arg = x;
        dynamic instance = new Counter(arg);
        instance.Value = instance.Value + 2;
        return (int)instance.Add(3);
    }

    public static int DynamicDelegate(int x)
    {
        dynamic apply = new Func<int, int>(Twice);
        return (int)apply(x);
    }

    private static int Twice(int x) => x * 2;

    public static unsafe int RawMemory(int x)
    {
        int* p = stackalloc int[2];
        p[0] = x;
        p[1] = x + 4;
        Span<int> alias = new Span<int>(p, 2);
        alias[0] += 2;
        return *p * 10 + p[1];
    }

    public static unsafe int PinWrite(int x)
    {
        var data = new[] { x, 2 };
        fixed (int* p = data)
            p[1] = p[0] + 3;
        return data[1];
    }

    public static unsafe int PinnedArray(int x)
    {
        var data = new[] { x, x + 2 };
        fixed (int* p = data)
            p[1] += p[0];
        return data[1];
    }
}
