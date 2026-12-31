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
    public void LongSubtractionUsesNativeNumberArithmetic()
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
              return value - 1;
            }

            """, CompileAndEmit(code, "wide.js"));
    }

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
                public static int HighUnsigned(int x) => (int)((ulong)(long)x >> 32);
                public static int Fold(int x) => (int)(((ulong)(long)x >> 32) ^ (uint)x);
                public static int Unsigned(int x) => (int)(((ulong)(long)x >> 33) ^ (uint)x);
                public static int Negative(int x) => (int)(((long)x >> 33) ^ (uint)x);
                public static int Dynamic(int x) => (int)((long)(x | 1) << x);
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
                foreach (var name in new[] { "Low", "Small", "Mask", "Negative" })
                    Assert.Empty(Nodes(methods[name]).OfType<CallExpression>());
                Assert.Equal(2, Calls(methods["Effects"], "Read").Count());
                Assert.Empty(Calls(methods["Effects"], "BigInt"));
                Assert.Single(MemberCalls(methods["High"], "asIntN"));
                Assert.Single(MemberCalls(methods["HighUnsigned"], "asIntN"));
                Assert.Empty(MemberCalls(methods["Fold"], "asIntN"));
                Assert.Single(MemberCalls(methods["Fold"], "asUintN"));
                Assert.Single(MemberCalls(methods["Unsigned"], "asUintN"));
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
