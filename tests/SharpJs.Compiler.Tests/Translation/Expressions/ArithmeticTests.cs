using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class ArithmeticTests : TranslationTest
{
    [Fact]
    public void UncheckedAdditionWrapsInt32()
    {
        var code = """
            using SharpJs.Web;

            [Chunk("math.js")]
            public static class Arithmetic
            {
                public static int Add(int a, int b) => unchecked(a + b);
            }
            """;

        AssertScriptEqual("""
            export function Add(a, b) {
              a |= 0;
              b |= 0;
              return a + b | 0;
            }

            """, CompileAndEmit(code, "math.js"));
    }

    [Fact]
    public void CheckedAdditionImportsOnlyTheOverflowOperation()
    {
        var code = """
            using SharpJs.Web;

            [Chunk("numbers/add.mjs")]
            public static class Arithmetic
            {
                public static int Add(int a, int b) => checked(a + b);
            }
            """;

        AssertScriptEqual("""
            import { AddCheckedInt32 } from "../bcl/NumericModule.js";

            export function Add(a, b) {
              a |= 0;
              b |= 0;
              return AddCheckedInt32(a, b);
            }

            """, CompileAndEmit(code, "numbers/add.mjs"));
    }

    [Fact]
    public void MultiplyKeepsLowBitsWithImul()
    {
        var code = """
            using SharpJs.Web;

            [Chunk("math.js")]
            public static class Arithmetic
            {
                public static int Multiply(int a, int b) => a * b;
            }
            """;

        AssertScriptEqual("""
            export function Multiply(a, b) {
              a |= 0;
              b |= 0;
              return Math.imul(a, b);
            }

            """, CompileAndEmit(code, "math.js"));
    }

    [Fact]
    public void LongSubtractionWrapsBigIntAtTheSignedWidth()
    {
        var code = """
            using SharpJs.Web;

            [Chunk("wide.js")]
            public static class Wide
            {
                public static long Previous(long value) => value - 1L;
            }
            """;

        AssertScriptEqual("""
            export function Previous(value) {
              return BigInt.asIntN(64, value - 1n);
            }

            """, CompileAndEmit(code, "wide.js"));
    }

    [Fact]
    public Task NativeArithmeticKeepsItsWidthUntilAnInt32Read() =>
        CompareExports("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private static nint Divide(nint value) => value / 8;
                private static nint Remainder(nint value) => value % 8;
                private static nint Negate(nint value) => -value;
                private static nint Flip(nint value) => ~value;
                private static int Check(nuint value) => checked((int)value);
                public static int Quotient(int x) => (int)(Divide(x) * 8);
                public static int Modulus(int x) => (int)(Remainder(x) * 8);
                public static int Negative(int x) => (int)(Negate(x) >> 1);
                public static int Complement(int x) => (int)(Flip(x) >> 1);
                public static int FromUnsigned(int x)
                {
                    try { return Check((nuint)(uint)x); }
                    catch (System.OverflowException) { return -1; }
                }
            }
            """, [int.MinValue, -65, -64, -1, 0, 7, 8, 9, int.MaxValue], module =>
            {
                Assert.Empty(Calls(module, "DivideInt64"));
                Assert.Empty(Calls(module, "RemainderInt64"));
                Assert.Single(MemberCalls(module, "trunc"));
            });

    [Fact]
    public Task WideBitOperationsUseOnlyTheBitsReadByTheirConsumer() =>
        CompareExports("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private static int order;
                private static long Read(int marker, long value)
                {
                    order = order * 10 + marker;
                    return value;
                }

                public static int Low(int x) => (int)(~((long)x | 0x20000000000005L) ^ (long)(uint)x);
                public static int Small(int x) => (short)(((long)x & 65535L) << 3);
                public static int Mask(int x) => (x & 0x7fffL) == 42L ? 1 : 0;
                public static int High(int x) => (int)(((long)x << 32) >> 32);
                public static int Drop(int x) => (int)((long)x << 32);
                public static int DropWithEffect(int x)
                {
                    order = 0;
                    int ReadOnce() { order++; return x; }
                    return (int)((long)ReadOnce() << 42) + order;
                }
                public static int Complement(int x) => (int)~((long)x << 9);
                public static int NegativeWord(int x) => (int)(-((long)x << 23));
                public static int MaskAndShift(int x) => (int)(((long)x << 41) >>> 41);
                public static int MixedShifts(int x) => (int)(((long)x << 16) >> 17);
                public static int Single(int x) => (int)(float)(long)(uint)x;
                public static int Double(int x) => (int)(double)(long)x;
                public static int HighUnsigned(int x) => (int)((ulong)(long)x >> 32);
                public static int Fold(int x) => (int)(((ulong)(long)x >> 32) ^ (uint)x);
                public static int Unsigned(int x) => (int)(((ulong)(long)x >> 33) ^ (uint)x);
                public static int Negative(int x) => (int)(((long)x >> 33) ^ (uint)x);
                public static int Dynamic(int x) => (int)((long)(x | 1) << x);
                public static int Native(int x) => (int)((nuint)(nint)x >> 1);
                public static int NativeDynamic(int x) => (int)((nuint)(nint)(x | 1) >> (x & 15));
                public static int NativeByte(int x) => (byte)((nuint)(nint)(x | 1) >> (x & 15));
                public static int ProjectedFlag(int x) => (int)(long)(x == 0 ? 1 : 0);
                public static int Offset(int x) => (int)((long)(x + 1) * 2147483647L);
                public static int SignOrder(int x) => (long)x < (long)(x ^ int.MinValue) ? 1 : 0;
                public static int ZeroOrder(int x) => (long)(uint)x < (long)(uint)(x ^ int.MinValue) ? 1 : 0;
                public static int MixedOrder(int x) => (long)x == (long)(uint)x ? 1 : 0;
                public static int NarrowDivide(int x) => (int)((long)x / ((x & 2) + 1));
                public static int KeepDivide(int x) => (int)((long)x / -1);
                public static int Divide(int x)
                {
                    try { return (int)(long.MinValue / x); }
                    catch (System.OverflowException) { return 41; }
                    catch (System.DivideByZeroException) { return 42; }
                }
                public static int Effects(int x)
                {
                    order = 0;
                    int result = (int)(Read(1, x) & Read(2, 255));
                    return order * 256 + result;
                }
            }
            """, [int.MinValue, -65, -1, 0, 1, 31, 32, 33, 42, 63, 64, 65, int.MaxValue], module =>
            {
                var methods = Functions(module);
                foreach (var name in new[] { "Low", "Small", "Mask", "Negative", "High", "Drop", "Complement",
                    "NegativeWord", "HighUnsigned", "Fold", "Unsigned",
                    "Native", "SignOrder", "ZeroOrder", "NarrowDivide" })
                    Assert.Empty(Nodes(methods[name]).OfType<CallExpression>());
                Assert.Equal(2, Calls(methods["Effects"], "Read").Count());
                Assert.Single(Calls(methods["Effects"], "BigInt"));
                Assert.Single(MemberCalls(methods["Effects"], "asIntN"));
                Assert.Single(MemberCalls(methods["Dynamic"], "asIntN"));
            });

    [Fact]
    public Task NarrowLocalsRequireEveryUseAndKeepOneEvaluation() =>
        CompareExports("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                static int calls;
                static int Read(int n) { calls++; return n; }
                public static int HighSign(int n)
                {
                    long v = n;
                    return (int)(v ^ (v >> 32));
                }
                public static int HighZero(int n)
                {
                    ulong v = (uint)n;
                    return (int)(v ^ (v >> 32));
                }
                public static int Once(int n)
                {
                    calls = 0;
                    long v = (long)Read(n) + 1;
                    return (int)v * 17 + (int)v + calls;
                }
                public static int Snapshot(int n)
                {
                    long v = n++;
                    return (int)v * 17 + (int)(v + n);
                }
                public static int Nested(int n)
                {
                    calls = 0;
                    long left = Read(n);
                    long right = Read(n + 1);
                    int low = (int)(left + (long)(int)right);
                    return low + (int)(left >> 32) + (int)right + 10 * calls;
                }
                public static int NestedSame(int n)
                {
                    long v = n;
                    return (int)(v ^ (long)(int)v) + (int)(v >> 32);
                }
                public static int Flag(int n)
                {
                    double d = (double)(long)(n < 0 ? 1 : 0);
                    return d == 1d ? 10 : d == 0d ? 20 : -1;
                }
                public static int Carry(int n)
                {
                    long v = (long)(uint)n + 1;
                    return (int)v ^ (int)(v >> 32);
                }
                public static int Overflow(int n)
                {
                    long v = (long)n + 1;
                    try { return (int)v + checked((int)v); }
                    catch (System.OverflowException) { return 41; }
                }
                public static int Mutate(int n)
                {
                    long v = n;
                    int before = (int)v;
                    System.Threading.Interlocked.Add(ref v, 0x100000001L);
                    return before ^ (int)(v >> 32);
                }
            }
            """, [int.MinValue, -9, -1, 0, 1, 42, int.MaxValue], module =>
            {
                var methods = Functions(module);
                foreach (var name in new[] { "HighSign", "HighZero", "Once", "Snapshot", "Nested", "NestedSame", "Flag" })
                {
                    Assert.Empty(Calls(methods[name], "BigInt"));
                    Assert.Empty(MemberCalls(methods[name], "asIntN"));
                }
                Assert.Single(Calls(methods["Once"], "Read"));
                Assert.Equal(2, Calls(methods["Nested"], "Read").Count());
                Assert.NotEmpty(Calls(methods["Carry"], "BigInt"));
                Assert.NotEmpty(Calls(methods["Overflow"], "ConvertCheckedWide"));
            });

    [Fact]
    public Task WideArrayUpdatesUseTheSignednessOfTheActualView() =>
        CompareExports("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Unsigned(int x)
                {
                    ulong[] a = [(ulong)x | 0x8000000000000000UL];
                    a[0] >>= x;
                    a[0] /= 3;
                    a[0]++;
                    return (int)a[0] ^ (int)(a[0] >> 32);
                }
                public static int Reinterpret(int x)
                {
                    ulong[] a = [(ulong)x | 0x8000000000000000UL];
                    a[0] = (ulong)((long)a[0] >> x);
                    a[0] = (ulong)((long)a[0] / 3);
                    return (int)a[0] ^ (int)(a[0] >> 32);
                }
                public static int Logical(int x)
                {
                    long[] a = [long.MinValue | (uint)x];
                    a[0] >>>= x;
                    return (int)a[0] ^ (int)(a[0] >> 32);
                }
            }
            """, [int.MinValue, -1, 0, 1, 2, 31, 32, 63, 64, int.MaxValue], module =>
            {
                var methods = Functions(module);
                Assert.Single(Nodes(methods["Unsigned"]).OfType<UpdateExpression>());
                Assert.Equal(2, Nodes(methods["Unsigned"]).OfType<AssignmentExpression>()
                    .Count(a => a.Left is MemberExpression && a.Operator != Acornima.Operator.Assignment));
                Assert.Contains(Nodes(methods["Reinterpret"]), n => n is AssignmentExpression
                    { Left: MemberExpression, Operator: Acornima.Operator.Assignment });
                Assert.NotEmpty(MemberCalls(methods["Logical"], "asUintN"));
            });

    [Fact]
    public void FloatingPointArithmeticRetainsGrouping()
    {
        var code = """
            using SharpJs.Web;

            [Chunk("geometry.js")]
            public static class Geometry
            {
                public static double Area(double a, double b, double h) => (a + b) * h / 2;
            }
            """;

        AssertScriptEqual("""
            export function Area(a, b, h) {
              return (a + b) * h / 2;
            }

            """, CompileAndEmit(code, "geometry.js"));
    }

    [Fact]
    public void BooleanConstantsCrossTheModuleBoundaryAsBooleans()
    {
        var code = """
            using SharpJs.Web;

            [Chunk("flags.js")]
            public static class Flags
            {
                public static bool Enabled() => true;
                public static bool Disabled() => false;
            }
            """;

        AssertScriptEqual("""
            export function Disabled() {
              return false;
            }
            export function Enabled() {
              return true;
            }

            """, CompileAndEmit(code, "flags.js"));
    }
}
