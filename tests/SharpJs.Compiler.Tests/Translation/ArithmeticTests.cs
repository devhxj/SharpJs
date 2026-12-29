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

            [ESModule("math.js")]
            public static class Arithmetic
            {
                public static int Add(int a, int b) => unchecked(a + b);
            }
            """;

        AssertScriptEqual("""
            export function Add(a, b) {
              a = a | 0;
              b = b | 0;
              return a + b | 0;
            }

            """, CompileAndEmit(code, "math.js"));
    }

    [Fact]
    public void CheckedAdditionImportsOnlyTheOverflowOperation()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("numbers/add.mjs")]
            public static class Arithmetic
            {
                public static int Add(int a, int b) => checked(a + b);
            }
            """;

        AssertScriptEqual("""
            import { AddCheckedInt32 } from "../bcl/NumericModule.js";

            export function Add(a, b) {
              a = a | 0;
              b = b | 0;
              return AddCheckedInt32(a, b);
            }

            """, CompileAndEmit(code, "numbers/add.mjs"));
    }

    [Fact]
    public void MultiplyKeepsLowBitsWithImul()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("math.js")]
            public static class Arithmetic
            {
                public static int Multiply(int a, int b) => a * b;
            }
            """;

        AssertScriptEqual("""
            export function Multiply(a, b) {
              a = a | 0;
              b = b | 0;
              return Math.imul(a, b);
            }

            """, CompileAndEmit(code, "math.js"));
    }

    [Fact]
    public void LongSubtractionKeepsSignedBigIntWidth()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("wide.js")]
            public static class Wide
            {
                public static long Previous(long value) => value - 1L;
            }
            """;

        AssertScriptEqual("""
            export function Previous(value) {
              value = BigInt.asIntN(64, value);
              return BigInt.asIntN(64, value - 1n);
            }

            """, CompileAndEmit(code, "wide.js"));
    }

    [Fact]
    public void FloatingPointArithmeticRetainsGrouping()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("geometry.js")]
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

            [ESModule("flags.js")]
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
