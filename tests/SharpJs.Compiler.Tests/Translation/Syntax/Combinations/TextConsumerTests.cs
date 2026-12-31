using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class TextConsumerTests : SyntaxTest
{
    [Fact]
    public Task InterpolationLength() => Check(
        """
        public static int Run(int x)
        {
            string s = $"a{x}b";
            return s.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `a${x}b`.length;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = $"a{x}b";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const text = `a${x}b`;
          for (let i = 0; i < (text.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(text, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationLast() => Check(
        """
        public static int Run(int x)
        {
            string s = $"a{x}b";
            return s.Length > 0 ? s[^1] * 31 + s[0] + s.Length : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = `a${x}b`;
          if ((text.length | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, text.length - 1 | 0) * 31 + _c1eba4adc0194ef4(text, 0) + text.length | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = $"a{x}b";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = `a${x}b`;
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = $"a{x}b";
            return s == "a2b" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `a${x}b` !== "a2b" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = $"a{x}b";
            return s switch
            {
                "" => 0,
                "a2b" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const text = `a${x}b`;
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "a2b") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = $"a{x}b";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create as Create$1, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const text = `a${x}b`;
          const value = Create$1("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationArray() => Check(
        """
        public static int Run(int x)
        {
            string s = $"a{x}b";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = `a${x}b`;
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = $"a{x}b";
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${`a${x}b`}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = $"a{x}b";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = this.s;
            const x = this.x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = `a${value.x | 0}b`;
          value.s = value2;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = $"a{x}b";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x |= 0;
          const value = Create(2, 1);
          AppendLiteral(value, "a");
          AppendFormatted(value, Box("System.Int32", x, true));
          AppendLiteral(value, "b");
          const s = ToStringAndClear(value);
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatLength() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x:X4}";
            return s.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return (x >>> 0).toString(16).toUpperCase().padStart(4, "0").length;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x:X4}";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const text = (x >>> 0).toString(16).toUpperCase().padStart(4, "0");
          for (let i = 0; i < (text.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(text, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatLast() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x:X4}";
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = (x >>> 0).toString(16).toUpperCase().padStart(4, "0");
          if ((text.length | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, text.length - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x:X4}";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = (x >>> 0).toString(16).toUpperCase().padStart(4, "0");
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x:X4}";
            return s == "0002" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return (x >>> 0).toString(16).toUpperCase().padStart(4, "0") !== "0002" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x:X4}";
            return s switch
            {
                "" => 0,
                "0002" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const text = (x >>> 0).toString(16).toUpperCase().padStart(4, "0");
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "0002") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x:X4}";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create as Create$1, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const text = (x >>> 0).toString(16).toUpperCase().padStart(4, "0");
          const value = Create$1("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatArray() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x:X4}";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = (x >>> 0).toString(16).toUpperCase().padStart(4, "0");
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = $"{x:X4}";
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${(x >>> 0).toString(16).toUpperCase().padStart(4, "0")}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = $"{x:X4}";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = this.s;
            const x = this.x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = (value.x >>> 0).toString(16).toUpperCase().padStart(4, "0");
          value.s = value2;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = $"{x:X4}";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormattedFormat(value, Box("System.Int32", x, true), "X4");
          const s = ToStringAndClear(value);
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignLength() => Check(
        """
        public static int Run(int x)
        {
            string s = $"[{x, 4}]";
            return s.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${String(x).padStart(4)}]`.length;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4, 12345]);

    [Fact]
    public Task AlignCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = $"[{x, 4}]";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let total = 0;
          const text = `[${String(x).padStart(4)}]`;
          for (let i = 0; i < (text.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(text, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignLast() => Check(
        """
        public static int Run(int x)
        {
            string s = $"[{x, 4}]";
            return s.Length > 1 ? s[^1] * 31 + s[^2] : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = `[${String(x).padStart(4)}]`;
          if ((text.length | 0) <= 1) {
            return -1;
          }
          const value = _c1eba4adc0194ef4(text, text.length - 1 | 0) * 31 | 0;
          return value + _c1eba4adc0194ef4(text, text.length - 2 | 0) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = $"[{x, 4}]";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = `[${String(x).padStart(4)}]`;
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = $"[{x, 4}]";
            return s == "[   2]" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${String(x).padStart(4)}]` !== "[   2]" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = $"[{x, 4}]";
            return s switch
            {
                "" => 0,
                "[   2]" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const text = `[${String(x).padStart(4)}]`;
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "[   2]") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = $"[{x, 4}]";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create as Create$1, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const text = `[${String(x).padStart(4)}]`;
          const value = Create$1("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignArray() => Check(
        """
        public static int Run(int x)
        {
            string s = $"[{x, 4}]";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = `[${String(x).padStart(4)}]`;
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = $"[{x, 4}]";
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${`[${String(x).padStart(4)}]`}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = $"[{x, 4}]";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = this.s;
            const x = this.x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = `[${String(value.x | 0).padStart(4)}]`;
          value.s = value2;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = $"[{x, 4}]";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x |= 0;
          let value = Create(2, 1);
          AppendLiteral(value, "[");
          AppendFormattedAligned(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(value, "]");
          const s = ToStringAndClear(value);
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatLength() => Check(
        """
        public static int Run(int x)
        {
            string s = "v=" + x;
            return s.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return ("v=" + String(x)).length;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = "v=" + x;
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = "v=" + String(x);
          let total = 0;
          for (let i = 0; i < (value.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(value, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatLast() => Check(
        """
        public static int Run(int x)
        {
            string s = "v=" + x;
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = "v=" + String(x);
          if ((text.length | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, text.length - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = "v=" + x;
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = "v=" + String(x);
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = "v=" + x;
            return s == "v=2" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return "v=" + String(x) !== "v=2" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = "v=" + x;
            return s switch
            {
                "" => 0,
                "v=2" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const text = "v=" + String(x);
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "v=2") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = "v=" + x;
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const text = "v=" + String(x);
          const value = Create("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatArray() => Check(
        """
        public static int Run(int x)
        {
            string s = "v=" + x;
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = "v=" + String(x);
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = "v=" + x;
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${"v=" + String(x)}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = "v=" + x;
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = this.s;
            const x = this.x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x3 = value.x;
          const value2 = "v=" + String(x3);
          value.s = value2;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = "v=" + x;
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const s = "v=" + String(x);
          await 0;
          return s.length + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedLength() => Check(
        """
        public static int Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            return s.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return ("\n\t" + String(x) + "Ω").length;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = "\n\t" + String(x) + "Ω";
          let total = 0;
          for (let i = 0; i < (value.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(value, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedLast() => Check(
        """
        public static int Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            return s.Length > 0 ? s[^1] * 31 + s[0] + s.Length : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = "\n\t" + String(x) + "Ω";
          if ((text.length | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, text.length - 1 | 0) * 31 + _c1eba4adc0194ef4(text, 0) + text.length | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = "\n\t" + String(x) + "Ω";
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            return s == "\n\t2\u03A9" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return "\n\t" + String(x) + "Ω" !== "\n\t2Ω" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            return s switch
            {
                "" => 0,
                "\n\t2\u03A9" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const text = "\n\t" + String(x) + "Ω";
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "\n\t2Ω") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const text = "\n\t" + String(x) + "Ω";
          const value = Create("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedArray() => Check(
        """
        public static int Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = "\n\t" + String(x) + "Ω";
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${"\n\t" + String(x) + "Ω"}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = this.s;
            const x = this.x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x3 = value.x;
          const value2 = "\n\t" + String(x3) + "Ω";
          value.s = value2;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const s = "\n\t" + String(x) + "Ω";
          await 0;
          return s.length + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimLength() => Check(
        """
        public static int Run(int x)
        {
            string s = @"a\b" + x;
            return s.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return ("a\\b" + String(x)).length;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = @"a\b" + x;
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = "a\\b" + String(x);
          let total = 0;
          for (let i = 0; i < (value.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(value, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimLast() => Check(
        """
        public static int Run(int x)
        {
            string s = @"a\b" + x;
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = "a\\b" + String(x);
          if ((text.length | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, text.length - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = @"a\b" + x;
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = "a\\b" + String(x);
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = @"a\b" + x;
            return s == "a\\b2" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return "a\\b" + String(x) !== "a\\b2" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = @"a\b" + x;
            return s switch
            {
                "" => 0,
                "a\\b2" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const text = "a\\b" + String(x);
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "a\\b2") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = @"a\b" + x;
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const text = "a\\b" + String(x);
          const value = Create("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimArray() => Check(
        """
        public static int Run(int x)
        {
            string s = @"a\b" + x;
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = "a\\b" + String(x);
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = @"a\b" + x;
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${"a\\b" + String(x)}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = @"a\b" + x;
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = this.s;
            const x = this.x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const x3 = value.x;
          const value2 = "a\\b" + String(x3);
          value.s = value2;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = @"a\b" + x;
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const s = "a\\b" + String(x);
          await 0;
          return s.length + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeLength() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ😀";
            return s.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return (x >= 0 ? "aΩ\uD83D\uDE00" : "\uD83D\uDE00").length;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const result = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          let total = 0;
          for (let i = 0; i < (result.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(result, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeLast() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          if ((text.length | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, text.length - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            return s == "😀" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return (x >= 0 ? "aΩ" : "\uD83D\uDE00") !== "\uD83D\uDE00" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            return s switch
            {
                "" => 0,
                "😀" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "\uD83D\uDE00") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          const value = Create("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeArray() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${x >= 0 ? "aΩ" : "\uD83D\uDE00"}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const result = (value.x | 0) >= 0 ? "aΩ" : "\uD83D\uDE00";
          value.s = result;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const s = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          await 0;
          return s.length + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterLength() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "" : ((char)(x + 65)).ToString();
            return s.Length;
        }
        """,
        """
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            const ch = x + 65 & 65535;
            merged = String.fromCharCode(ch);
          } else {
            merged = "";
          }
          return _108a0cebdc4430d6(merged);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x + 65 & 65535;
          const value = String.fromCharCode(ch);
          let total = 0;
          for (let i = 0; i < (value.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(value, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterLast() => Check(
        """
        public static int Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x + 65 & 65535;
          const text = String.fromCharCode(ch);
          if ((text.length | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, text.length - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x + 65 & 65535;
          const text = String.fromCharCode(ch);
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            return s == "C" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const ch = x + 65 & 65535;
          return String.fromCharCode(ch) !== "C" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            return s switch
            {
                "" => 0,
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const ch = x + 65 & 65535;
          const text = String.fromCharCode(ch);
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "A") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const ch = x + 65 & 65535;
          const text = String.fromCharCode(ch);
          const value = Create("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterArray() => Check(
        """
        public static int Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x + 65 & 65535;
          const text = String.fromCharCode(ch);
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const ch = x + 65 & 65535;
          return `[${String.fromCharCode(ch)}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = this.s;
            const x = this.x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = new Probe$Closure0_0;
          value2.x = x;
          const ch = value2.x + 65 & 65535;
          const value = String.fromCharCode(ch);
          value2.s = value;
          const x2 = value2.x;
          value2.x = x2 + 1 | 0;
          return value2.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const ch = x + 65 & 65535;
          const s = String.fromCharCode(ch);
          await 0;
          return s.length + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexLength() => Check(
        """
        public static int Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            return s.Length;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          return _108a0cebdc4430d6(_d4513492f3afc741("abcde", x & 3));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = _d4513492f3afc741("abcde", x & 3);
          let total = 0;
          for (let i = 0; i < (_108a0cebdc4430d6(value) | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(value, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexLast() => Check(
        """
        public static int Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            return s.Length > 0 ? s[^1] * 31 + s[0] * 7 + s.Length : -1;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = _d4513492f3afc741("abcde", x & 3);
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, _108a0cebdc4430d6(text) - 1 | 0) * 31 + _c1eba4adc0194ef4(text, 0) * 7 + _108a0cebdc4430d6(text) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = _d4513492f3afc741("abcde", x & 3);
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            return s == "cde" ? x : 1;
        }
        """,
        """
        import { _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          return _d4513492f3afc741("abcde", x & 3) !== "cde" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            return s switch
            {
                "" => 0,
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = _d4513492f3afc741("abcde", x & 3);
          if ((text ?? null) !== null && !text.length) {
            return 0;
          }
          if (text === "A") {
            return 1;
          }
          return (text ?? null) !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";
        import { _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = _d4513492f3afc741("abcde", x & 3);
          const value = Create("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexArray() => Check(
        """
        public static int Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = _d4513492f3afc741("abcde", x & 3);
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            return $"[{s}]{x}";
        }
        """,
        """
        import { _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          return `[${_d4513492f3afc741("abcde", x & 3) ?? ""}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        import { _d4513492f3afc741 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = this.s;
            const x = this.x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = _d4513492f3afc741("abcde", value.x & 3);
          value.s = value2;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task IndexAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = "abcde"[(x & 3)..];
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x |= 0;
          const s = _d4513492f3afc741("abcde", x & 3);
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalLength() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            return s.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return (x >= 0 ? String(x) : "").length;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const result = x >= 0 ? String(x) : "";
          let total = 0;
          for (let i = 0; i < (result.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(result, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalLast() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? String(x) : "";
          if ((text.length | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, text.length - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? String(x) : "";
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            return s == "2" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return (x >= 0 ? String(x) : "") !== "2" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            return s switch
            {
                "" => 0,
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? String(x) : "";
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "A") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? String(x) : "";
          const value = Create("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalArray() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? String(x) : "";
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${x >= 0 ? String(x) : ""}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const value = new Probe$Closure0_0;
          value.x = x;
          if ((value.x | 0) >= 0) {
            const x3 = value.x;
            merged = String(x3);
          } else {
            merged = "";
          }
          value.s = merged;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const s = x >= 0 ? String(x) : "";
          await 0;
          return s.length + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLength() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            return s.Length;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 2);
          AppendFormatted(value, x <= 0 ? "-" : "+");
          const value2 = Box("System.Int32", x, true);
          AppendFormatted(value, value2);
          return _108a0cebdc4430d6(ToStringAndClear(value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 2);
          AppendFormatted(value, x <= 0 ? "-" : "+");
          const value3 = Box("System.Int32", x, true);
          AppendFormatted(value, value3);
          const value2 = ToStringAndClear(value);
          let total = 0;
          for (let i = 0; i < (_108a0cebdc4430d6(value2) | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(value2, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLast() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 2);
          AppendFormatted(value, x <= 0 ? "-" : "+");
          const value2 = Box("System.Int32", x, true);
          AppendFormatted(value, value2);
          const text = ToStringAndClear(value);
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, _108a0cebdc4430d6(text) - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 2);
          AppendFormatted(value, x <= 0 ? "-" : "+");
          const value2 = Box("System.Int32", x, true);
          AppendFormatted(value, value2);
          const text = ToStringAndClear(value);
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            return s == "+2" ? x : 1;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 2);
          AppendFormatted(value, x <= 0 ? "-" : "+");
          const value2 = Box("System.Int32", x, true);
          AppendFormatted(value, value2);
          return ToStringAndClear(value) !== "+2" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            return s switch
            {
                "" => 0,
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 2);
          AppendFormatted(value, x <= 0 ? "-" : "+");
          const value2 = Box("System.Int32", x, true);
          AppendFormatted(value, value2);
          const text = ToStringAndClear(value);
          if ((text ?? null) !== null && !text.length) {
            return 0;
          }
          if (text === "A") {
            return 1;
          }
          return (text ?? null) !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Add, Create as Create$1, GetItem } from "./bcl/DictionaryT2Module.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 2);
          AppendFormatted(value, x <= 0 ? "-" : "+");
          const value3 = Box("System.Int32", x, true);
          AppendFormatted(value, value3);
          const text = ToStringAndClear(value);
          const value2 = Create$1("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value2, text, x, "System.String");
          return GetItem(value2, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedArray() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 2);
          AppendFormatted(value, x <= 0 ? "-" : "+");
          const value2 = Box("System.Int32", x, true);
          AppendFormatted(value, value2);
          const text = ToStringAndClear(value);
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            return $"[{s}]{x}";
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 2);
          AppendFormatted(value, x <= 0 ? "-" : "+");
          const value2 = Box("System.Int32", x, true);
          AppendFormatted(value, value2);
          return `[${ToStringAndClear(value) ?? ""}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = Create(0, 2);
          AppendFormatted(value2, (value.x | 0) <= 0 ? "-" : "+");
          AppendFormatted(value2, Box("System.Int32", value.x, true));
          const value3 = ToStringAndClear(value2);
          value.s = value3;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = $"{(x > 0 ? "+" : "-")}{x}";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x |= 0;
          const value = Create(0, 2);
          AppendFormatted(value, x <= 0 ? "-" : "+");
          AppendFormatted(value, Box("System.Int32", x, true));
          const s = ToStringAndClear(value);
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedLength() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(object)x}";
            return s.Length;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, Box("System.Int32", x, true));
          return _108a0cebdc4430d6(ToStringAndClear(value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(object)x}";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, Box("System.Int32", x, true));
          const value2 = ToStringAndClear(value);
          let total = 0;
          for (let i = 0; i < (_108a0cebdc4430d6(value2) | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(value2, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedLast() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(object)x}";
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, Box("System.Int32", x, true));
          const text = ToStringAndClear(value);
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, _108a0cebdc4430d6(text) - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(object)x}";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, Box("System.Int32", x, true));
          const text = ToStringAndClear(value);
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(object)x}";
            return s == "2" ? x : 1;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, Box("System.Int32", x, true));
          return ToStringAndClear(value) !== "2" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(object)x}";
            return s switch
            {
                "" => 0,
                "2" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, Box("System.Int32", x, true));
          const text = ToStringAndClear(value);
          if ((text ?? null) !== null && !text.length) {
            return 0;
          }
          if (text === "2") {
            return 1;
          }
          return (text ?? null) !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(object)x}";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Add, Create as Create$1, GetItem } from "./bcl/DictionaryT2Module.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, Box("System.Int32", x, true));
          const text = ToStringAndClear(value);
          const value2 = Create$1("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value2, text, x, "System.String");
          return GetItem(value2, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedArray() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(object)x}";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, Box("System.Int32", x, true));
          const text = ToStringAndClear(value);
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = $"{(object)x}";
            return $"[{s}]{x}";
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, Box("System.Int32", x, true));
          return `[${ToStringAndClear(value) ?? ""}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = $"{(object)x}";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = this.s;
            const x = this.x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = Create(0, 1);
          AppendFormatted(value2, Box("System.Int32", value.x, true));
          const value3 = ToStringAndClear(value2);
          value.s = value3;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxedAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = $"{(object)x}";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, Box("System.Int32", x, true));
          const s = ToStringAndClear(value);
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableLength() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            return s.Length;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 1);
          AppendFormatted(value, NullableBox("System.Int32", x >= 0 ? x : null));
          return _108a0cebdc4430d6(ToStringAndClear(value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 1);
          AppendFormatted(value, NullableBox("System.Int32", x >= 0 ? x : null));
          const value2 = ToStringAndClear(value);
          let total = 0;
          for (let i = 0; i < (_108a0cebdc4430d6(value2) | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(value2, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableLast() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 1);
          AppendFormatted(value, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(value);
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, _108a0cebdc4430d6(text) - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 1);
          AppendFormatted(value, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(value);
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            return s == "2" ? x : 1;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 1);
          AppendFormatted(value, NullableBox("System.Int32", x >= 0 ? x : null));
          return ToStringAndClear(value) !== "2" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            return s switch
            {
                "" => 0,
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 1);
          AppendFormatted(value, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(value);
          if ((text ?? null) !== null && !text.length) {
            return 0;
          }
          if (text === "A") {
            return 1;
          }
          return (text ?? null) !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Add, Create as Create$1, GetItem } from "./bcl/DictionaryT2Module.js";
        import { NullableBox } from "./bcl/NullableModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 1);
          AppendFormatted(value, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(value);
          const value2 = Create$1("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value2, text, x, "System.String");
          return GetItem(value2, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableArray() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(value);
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            return $"[{s}]{x}";
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(0, 1);
          AppendFormatted(value, NullableBox("System.Int32", x >= 0 ? x : null));
          return `[${ToStringAndClear(value) ?? ""}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = Create(0, 1);
          AppendFormatted(value2, NullableBox("System.Int32", (value.x | 0) >= 0 ? value.x : null));
          const value3 = ToStringAndClear(value2);
          value.s = value3;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = $"{(x < 0 ? (int? )null : x)}";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x |= 0;
          const value = Create(0, 1);
          AppendFormatted(value, NullableBox("System.Int32", x >= 0 ? x : null));
          const s = ToStringAndClear(value);
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteLength() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x++}:{x}";
            return s.Length;
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(1, 2);
          AppendFormatted(value, Box("System.Int32", x, true));
          AppendLiteral(value, ":");
          AppendFormatted(value, Box("System.Int32", x + 1 | 0, true));
          return _108a0cebdc4430d6(ToStringAndClear(value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x++}:{x}";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(1, 2);
          const value3 = x;
          x = value3 + 1 | 0;
          AppendFormatted(value, Box("System.Int32", value3, true));
          AppendLiteral(value, ":");
          AppendFormatted(value, Box("System.Int32", x, true));
          const value2 = ToStringAndClear(value);
          let total = 0;
          for (let i = 0; i < (_108a0cebdc4430d6(value2) | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(value2, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteLast() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x++}:{x}";
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(1, 2);
          const value2 = x;
          x = value2 + 1 | 0;
          AppendFormatted(value, Box("System.Int32", value2, true));
          AppendLiteral(value, ":");
          AppendFormatted(value, Box("System.Int32", x, true));
          const text = ToStringAndClear(value);
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, _108a0cebdc4430d6(text) - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x++}:{x}";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(1, 2);
          const value2 = x;
          x = value2 + 1 | 0;
          AppendFormatted(value, Box("System.Int32", value2, true));
          AppendLiteral(value, ":");
          AppendFormatted(value, Box("System.Int32", x, true));
          const text = ToStringAndClear(value);
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x++}:{x}";
            return s == "2:3" ? x : 1;
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(1, 2);
          const value2 = x;
          x = value2 + 1 | 0;
          AppendFormatted(value, Box("System.Int32", value2, true));
          AppendLiteral(value, ":");
          AppendFormatted(value, Box("System.Int32", x, true));
          return ToStringAndClear(value) !== "2:3" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x++}:{x}";
            return s switch
            {
                "" => 0,
                "2:3" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(1, 2);
          const value2 = x;
          x = value2 + 1 | 0;
          AppendFormatted(value, Box("System.Int32", value2, true));
          AppendLiteral(value, ":");
          AppendFormatted(value, Box("System.Int32", x, true));
          const text = ToStringAndClear(value);
          if ((text ?? null) !== null && !text.length) {
            return 0;
          }
          if (text === "2:3") {
            return 1;
          }
          return (text ?? null) !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x++}:{x}";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Add, Create as Create$1, GetItem } from "./bcl/DictionaryT2Module.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(1, 2);
          const value2 = x + 1 | 0;
          AppendFormatted(value, Box("System.Int32", x, true));
          AppendLiteral(value, ":");
          AppendFormatted(value, Box("System.Int32", value2, true));
          const text = ToStringAndClear(value);
          const value3 = Create$1("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value3, text, value2, "System.String");
          return GetItem(value3, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteArray() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x++}:{x}";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(1, 2);
          const value2 = x + 1 | 0;
          AppendFormatted(value, Box("System.Int32", x, true));
          AppendLiteral(value, ":");
          AppendFormatted(value, Box("System.Int32", value2, true));
          const text = ToStringAndClear(value);
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(value2), false);
          return _108a0cebdc4430d6(GetArrayElement(array, value2 & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = $"{x++}:{x}";
            return $"[{s}]{x}";
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create(1, 2);
          const value2 = x + 1 | 0;
          AppendFormatted(value, Box("System.Int32", x, true));
          AppendLiteral(value, ":");
          AppendFormatted(value, Box("System.Int32", value2, true));
          return `[${ToStringAndClear(value) ?? ""}]${value2}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = $"{x++}:{x}";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = this.s;
            const x = this.x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value2 = Create(1, 2);
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          AppendFormatted(value2, Box("System.Int32", x3, true));
          AppendLiteral(value2, ":");
          AppendFormatted(value2, Box("System.Int32", value.x, true));
          const value3 = ToStringAndClear(value2);
          value.s = value3;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task WriteAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = $"{x++}:{x}";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x |= 0;
          const value2 = Create(1, 2);
          const value = x;
          x = value + 1 | 0;
          AppendFormatted(value2, Box("System.Int32", value, true));
          AppendLiteral(value2, ":");
          AppendFormatted(value2, Box("System.Int32", x, true));
          const s = ToStringAndClear(value2);
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalLength() => Check(
        """
        public static int Run(int x)
        {
            string s = x == 0 ? "A" : "aA";
            return s.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return (x ? "aA" : "A").length;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = x == 0 ? "A" : "a";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const result = x ? "a" : "A";
          let total = 0;
          for (let i = 0; i < (result.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(result, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalLast() => Check(
        """
        public static int Run(int x)
        {
            string s = x == 0 ? "A" : "a";
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x ? "a" : "A";
          if ((text.length | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, text.length - 1 | 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = x == 0 ? "A" : "a";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x ? "a" : "A";
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = x == 0 ? "A" : "a";
            return s == "a" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return (x ? "a" : "A") !== "a" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = x == 0 ? "A" : "a";
            return s switch
            {
                "" => 0,
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const text = x ? "a" : "A";
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "A") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = x == 0 ? "A" : "a";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const text = x ? "a" : "A";
          const value = Create("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalArray() => Check(
        """
        public static int Run(int x)
        {
            string s = x == 0 ? "A" : "a";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x ? "a" : "A";
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = x == 0 ? "A" : "a";
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${x ? "a" : "A"}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = x == 0 ? "A" : "a";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const result = value.x ? "a" : "A";
          value.s = result;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrdinalAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = x == 0 ? "A" : "a";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const s = x ? "a" : "A";
          await 0;
          return s.length + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralLength() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            return s.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return (x >= 0 ? "false" : "true").length;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralCharLoop() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            int sum = 0;
            foreach (char c in s)
                sum = sum * 31 + c;
            return sum;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const result = x >= 0 ? "false" : "true";
          let total = 0;
          for (let i = 0; i < (result.length | 0); i++) {
            total = total * 31 + _c1eba4adc0194ef4(result, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralLast() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            return s.Length > 0 ? s[^1] * 31 + s[0] + s.Length : -1;
        }
        """,
        """
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? "false" : "true";
          if ((text.length | 0) <= 0) {
            return -1;
          }
          return _c1eba4adc0194ef4(text, text.length - 1 | 0) * 31 + _c1eba4adc0194ef4(text, 0) + text.length | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralSlice() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            return s.Length == 0 ? 0 : s[1..].Length + x;
        }
        """,
        """
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? "false" : "true";
          return text.length ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            return s == "true" ? x : 1;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return (x >= 0 ? "false" : "true") !== "true" ? 1 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralSwitch() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            return s switch
            {
                "" => 0,
                "true" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? "false" : "true";
          if (text !== null && !text.length) {
            return 0;
          }
          if (text === "true") {
            return 1;
          }
          return text !== null && (text.length | 0) > 2 ? 2 : 3;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralLookup() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            var d = new Dictionary<string, int>
            {
                {
                    s,
                    x
                }
            };
            return d[s];
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? "false" : "true";
          const value = Create("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value, text, x, "System.String");
          return GetItem(value, text, "System.String");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralArray() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            string[] a = [s, s + x];
            return a[x & 1].Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x >= 0 ? "false" : "true";
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, (text ?? "") + String(x), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralInterpolation() => Check(
        """
        public static string Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            return $"[{s}]{x}";
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return `[${x >= 0 ? "false" : "true"}]${x}`;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralCapture() => Check(
        """
        public static string Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            Func<string> next = () => s + x;
            x++;
            return next();
        }
        """,
        """
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          s = null;
          x = 0;
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return (s ?? "") + String(x);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const result = (value.x | 0) >= 0 ? "false" : "true";
          value.s = result;
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return value.$lambda$Run$0();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralAwait() => Check(
        """
        public static async Task<int> Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            await Task.Yield();
            return s.Length + x;
        }
        """,
        """
        export async function Run(x) {
          x |= 0;
          const s = x >= 0 ? "false" : "true";
          await 0;
          return s.length + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
