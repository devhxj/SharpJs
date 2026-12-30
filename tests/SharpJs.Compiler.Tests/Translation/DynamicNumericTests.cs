using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>动态数值跨 object 时须保留装箱身份。将同一份 CIL 的结果与实际 ES 模块逐项对照。</summary>
public sealed class DynamicNumericTests : TranslationTest
{
    [Fact]
    public Task ConversionsRespectTheRuntimeTypeSignednessAndCheckedContext() => CompareExports("""
        using System;
        using Microsoft.CSharp.RuntimeBinder;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static T Cast<T>(dynamic item) => (T)item;
            public static int Unsigned(int x)
            {
                dynamic n = (uint)x;
                long a = n;
                double b = n;
                return (a == (uint)x ? 1 : 0) + (b == (uint)x ? 2 : 0) + (Cast<uint>((object)n) == (uint)x ? 4 : 0);
            }
            public static int Wide(int x)
            {
                dynamic n = (ulong)(uint)x << 32 | 0x12345678u;
                double a = n;
                float b = n;
                return (a > 0 ? 1 : 0) + (b > 0 ? 2 : 0) + (int)n;
            }
            public static int Narrow(int x)
            {
                dynamic n = (long)x + (1L << 55);
                return (byte)n + (sbyte)n * 2 + (short)n * 3 + (ushort)n * 4 + (char)n * 5 + (int)(uint)n;
            }
            public static int Checked(int x)
            {
                dynamic n = x;
                int a, b, c;
                try { a = checked((byte)n); } catch (OverflowException) { a = -1; }
                try { b = checked((int)(dynamic)(uint)x); } catch (OverflowException) { b = -2; }
                try { c = checked((int)(long)(dynamic)(ulong)(long)x); } catch (OverflowException) { c = -3; }
                return a * 31 + b * 7 + c;
            }
            public static int Implicit(int x)
            {
                dynamic n = (long)x;
                try { int invalid = n; return invalid; }
                catch (RuntimeBinderException) { return 15; }
            }
            public static int Nullable(int x)
            {
                dynamic n = x > 0 ? (int?)x : null;
                long? item = n;
                return (int)(item ?? -1);
            }
        }
        """, [int.MinValue, -32769, -1, 0, 127, 255, 256, 65535, int.MaxValue], module =>
    {
        var functions = Functions(module);
        Assert.NotEmpty(Calls(functions["Unsigned"], "DynamicConvert"));
        Assert.All(Calls(functions["Implicit"], "DynamicConvert"),
            c => Assert.Equal(0, Assert.IsType<NumericLiteral>(c.Arguments[2]).Value));
    }, new Dictionary<string, Func<int, (int, int)>>
    {
        ["Wide"] = x =>
        {
            long bits = (long)x << 32 | 0x12345678;
            return (3 + (int)bits, 3 + (int)(long)(double)bits);
        },
        ["Narrow"] = x =>
        {
            static int Sum(long n) => (byte)n + (sbyte)n * 2 + (short)n * 3 + (ushort)n * 4 + (char)n * 5 + (int)(uint)n;
            long bits = (1L << 55) + x;
            return (Sum(bits), Sum((long)(double)bits));
        }
    });

    [Fact]
    public Task FloatingConversionsRoundNumberInputsAndSaturateLikeClr() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Single(int x)
            {
                dynamic n = x;
                float f = n;
                return (int)(f / 2);
            }
            public static int FromWide(int x)
            {
                dynamic n = (1UL << 63) + (1UL << 39) + (ulong)(long)x;
                float f = n;
                return f > (float)(1UL << 63) ? 1 : 2;
            }
            public static int Truncate(int x)
            {
                dynamic n = x / 2.0 + 0.75;
                return (int)(long)n + (int)(ulong)n + (int)n + (byte)n + (sbyte)n;
            }
            public static int NonFinite(int x)
            {
                dynamic n = x / 0.0;
                try { return checked((int)n); }
                catch (OverflowException) { return (int)n ^ (int)(long)n ^ (int)(ulong)n; }
            }
        }
        """, [int.MinValue, -16777219, -129, -1, 0, 1, 256, 16777219, int.MaxValue], module =>
    {
        var functions = Functions(module);
        Assert.Single(Calls(functions["Single"], "DynamicConvert"));
        Assert.Single(Calls(functions["FromWide"], "DynamicConvert"));
    }, new Dictionary<string, Func<int, (int, int)>>
    {
        ["FromWide"] = x =>
        {
            const ulong start = 1UL << 63;
            ulong value = start + (1UL << 39) + (ulong)(long)x;
            return ((float)value > start ? 1 : 2, (float)(double)value > start ? 1 : 2);
        },
        // 正无穷先饱和到 long.MaxValue，转成 number 后等于 2^63，低 32 位从 -1 变为 0。
        ["NonFinite"] = x => (x > 0 ? int.MaxValue : x < 0 ? int.MinValue : 0, x == 0 ? 0 : int.MinValue)
    });
}
