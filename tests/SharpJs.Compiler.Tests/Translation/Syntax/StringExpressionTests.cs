using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class StringExpressionTests : SyntaxTest
{
    [Fact]
    public Task ConcatenateNullable() => Check(
        """
        public static string Run(int x)
        {
            string s = x == 0 ? null : "ok";
            return "<" + s + ">";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return "<" + (x ? "ok" : "") + ">";
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConcatenateNumber() => Check(
        """
        public static string Run(int x) => "x=" + x;
        """,
        """
        export function Run(x) {
          x |= 0;
          return "x=" + String(x);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task Interpolation() => Check(
        """
        public static string Run(int x) => $"({x},{x + 1})";
        """,
        """
        export function Run(x) {
          x |= 0;
          return `(${x},${x + 1 | 0})`;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EscapedBraces() => Check(
        """
        public static string Run(int x) => $"{{{x}}}";
        """,
        """
        export function Run(x) {
          x |= 0;
          return `{${x}}`;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AlignmentAndFormat() => Check(
        """
        public static string Run(int x) => $"[{x, 5:X2}]";
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${(x >>> 0).toString(16).toUpperCase().padStart(2, "0").padStart(5)}]`;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task VerbatimLiteral() => Check(
        """
        public static string Run(int x) => x < 0 ? @"a\b" : @"a""b";
        """,
        """
        export function Run(x) {
          x |= 0;
          return x >= 0 ? "a\"b" : "a\\b";
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EscapedCharacters() => Check(
        """
        public static string Run(int x) => x < 0 ? "\0\t\n\"" : "\u03A9\U0001F600";
        """,
        """
        export function Run(x) {
          x |= 0;
          return x >= 0 ? "Ω\uD83D\uDE00" : "\u0000\t\n\"";
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CharacterIndex() => Check(
        """
        public static int Run(int x) => "a😀b"[x];
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          return _c1eba4adc0194ef4("a\uD83D\uDE00b", x);
        }

        """u8,
        [0, 1, 2, 3]);

    [Fact]
    public Task StringRange() => Check(
        """
        public static string Run(int x) => "abcd"[x..^1];
        """,
        """
        import { _7aecef16f5f90368 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = "abcd";
          return _7aecef16f5f90368(text, x, text.length - 1 - x | 0);
        }

        """u8,
        [0, 1, 2, 3]);

    [Fact]
    public Task StringFromEnd() => Check(
        """
        public static int Run(int x) => "abcd"[^x];
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = "abcd";
          return _c1eba4adc0194ef4(value, value.length - x | 0);
        }

        """u8,
        [1, 2, 3, 4]);

    [Fact]
    public Task OrdinalEquality() => Check(
        """
        public static bool Run(int x)
        {
            string s = x == 0 ? "A" : x < 0 ? null : "a";
            return s == "a";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let merged;
          if (x) {
            merged = x >= 0 ? "a" : null;
          } else {
            merged = "A";
          }
          return merged === "a";
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NullOrEmpty() => Check(
        """
        public static bool Run(int x) => string.IsNullOrEmpty(x == 0 ? "" : x < 0 ? null : " ");
        """,
        """
        import { _12fb2fe624432eb1 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x) {
            merged = x >= 0 ? " " : null;
          } else {
            merged = "";
          }
          return Boolean(_12fb2fe624432eb1(merged));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task Utf8Literal() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> data = "aΩ"u8;
            return data[x];
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          return GetSpanItemReference(Utf8("aΩ"), x).get();
        }

        """u8,
        [0, 1, 2]);
}
