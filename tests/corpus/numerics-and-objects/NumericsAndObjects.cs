using ECMAScript;

internal sealed class BoxRef
{
    public int Value;
    public BoxRef(int value) => Value = value;
}

internal struct Point
{
    public int X;
    public int Y;
    public BoxRef? Tag;

    public Point(int x, int y, BoxRef? tag)
    {
        X = x;
        Y = y;
        Tag = tag;
    }

    public void Move(int dx, int dy)
    {
        X += dx;
        Y += dy;
    }

    public int Sum() => X + Y;
}

internal struct OuterStruct
{
    public Point Origin;
    public int Scale;
}

internal interface IAdder
{
    int Add(int x);
}

internal class BaseCounter
{
    public static readonly int Seed;

    static BaseCounter()
    {
        Seed = 10;
    }

    public virtual int Compute(int x) => x + Seed;
}

internal sealed class DoubleCounter : BaseCounter, IAdder
{
    public override int Compute(int x) => (x + Seed) * 2;
    public int Add(int x) => x + 7;
}

internal struct StructAdder : IAdder
{
    public int Base;
    public StructAdder(int b) => Base = b;
    public int Add(int x) => Base + x;
}

[ECMAScriptModule("numerics.js")]
public static class Numerics
{
    public static int I32AddWrap(int a, int b) => unchecked(a + b);
    public static int I32Div(int a, int b) => a / b;
    public static int I32Rem(int a, int b) => a % b;
    public static uint U32Div(uint a, uint b) => a / b;
    public static uint U32Rem(uint a, uint b) => a % b;
    public static uint U32Shr(uint a, int s) => a >> s;
    public static int I32AddChecked(int a, int b) => checked(a + b);
    public static int I32MulChecked(int a, int b) => checked(a * b);
    public static int I32Bitwise(int a, int b) => ((a & b) | (a ^ ~b)) << 1;

    public static long I64AddWrap(long a, long b) => unchecked(a + b);
    public static long I64Div(long a, long b) => a / b;
    public static long I64ShiftMask(long a, int s) => a << s;
    public static ulong U64Div(ulong a, ulong b) => a / b;
    public static ulong U64Rem(ulong a, ulong b) => a % b;
    public static ulong U64Shr(ulong a, int s) => a >> s;
    public static long I64AddChecked(long a, long b) => checked(a + b);

    public static nint NIntWrap(nint a, nint b) => unchecked(a + b);
    public static nuint NUIntDiv(nuint a, nuint b) => a / b;

    public static float F32Add(float a, float b) => a + b;
    public static double F64Add(double a, double b) => a + b;

    public static int ConvI1Extend(int a) => (sbyte)a;
    public static int ConvU1Mask(int a) => (byte)a;
    public static int ConvOvfByte(int a) => checked((byte)a);

    public static int SwitchTest(int x) => x switch
    {
        0 => 100,
        1 => 200,
        2 => 300,
        _ => -1,
    };

    public static int LoopSum(int n)
    {
        var acc = 0;
        for (var i = 1; i <= n; i++)
            acc += i;
        return acc;
    }
}

[ECMAScriptModule("objects.js")]
public static class Objects
{
    private static int _propValue;

    static Objects()
    {
        _propValue = 42;
    }

    public static int Prop
    {
        get => _propValue;
        set => _propValue = value;
    }

    private static void MutateByValue(Point p)
    {
        p.Move(100, 200);
    }

    public static int StructByValueCopy()
    {
        var p = new Point(1, 2, null);
        MutateByValue(p);
        return p.Sum();
    }

    public static int StructLocalInPlaceMove()
    {
        var p = new Point(3, 4, null);
        p.Move(10, 20);
        return p.Sum();
    }

    public static int StructSharedRefField()
    {
        var shared = new BoxRef(5);
        var p1 = new Point(1, 1, shared);
        var p2 = p1;
        p2.Tag!.Value = 99;
        return p1.Tag!.Value;
    }

    public static int NestedStructCopy()
    {
        var o1 = new OuterStruct { Origin = new Point(5, 6, null), Scale = 2 };
        var o2 = o1;
        o2.Origin.Move(10, 10);
        return o1.Origin.Sum() * 100 + o2.Origin.Sum();
    }

    private static void Swap(ref int a, ref int b)
    {
        var t = a;
        a = b;
        b = t;
    }

    public static int RefSwapTest(int a, int b)
    {
        Swap(ref a, ref b);
        return a * 10 + b;
    }

    private static bool TryDouble(int input, out int output)
    {
        output = input * 2;
        return input >= 0;
    }

    public static int OutParamTest(int x)
    {
        return TryDouble(x, out var doubled) ? doubled : -1;
    }

    public static int BoxUnboxInt(int x)
    {
        object o = x;
        return (int)o;
    }

    public static int BoxWrongTypeThrows(int x)
    {
        object o = (short)x;
        return (int)o;
    }

    public static int VirtualDispatchTest(bool useDerived, int x)
    {
        BaseCounter c = useDerived ? new DoubleCounter() : new BaseCounter();
        return c.Compute(x);
    }

    public static int InterfaceDispatchTest(int x)
    {
        IAdder a = new DoubleCounter();
        return a.Add(x);
    }

    private static int InvokeAdder<T>(T adder, int x) where T : IAdder => adder.Add(x);

    public static int ConstrainedStructTest(int b, int x)
    {
        var s = new StructAdder(b);
        return s.Add(x);
    }
}
