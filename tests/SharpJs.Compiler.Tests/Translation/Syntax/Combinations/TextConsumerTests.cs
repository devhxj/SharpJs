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
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _108a0cebdc4430d6(`a${x}b`);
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = `a${x}b`;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = `a${x}b`;
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value = text;
          return _c1eba4adc0194ef4(value, _108a0cebdc4430d6(value) - 1 | 0);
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
          x = x | 0;
          const text = `a${x}b`;
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterpolationCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = $"a{x}b";
            return s == "a" ? x : 1;
        }
        """,
        """
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _9b73fcd16f4f84ce(`a${x}b`, "a") ? x : 1;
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
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = `a${x}b`;
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
          x = x | 0;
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = `a${x}b`;
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
          x = x | 0;
          const text = `a${x}b`;
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = `a${value.x}b`;
          value.s = value2;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          let V_2 = Create(2, 1);
          AppendLiteral(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), "a");
          AppendFormatted(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), Box("System.Int32", x, true));
          AppendLiteral(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), "b");
          const s = ToStringAndClear(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }));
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
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), "X4");
          return _108a0cebdc4430d6(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })));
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
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), "X4");
          const value2 = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          let total = 0;
          const text = value2;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), "X4");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value2 = text;
          return _c1eba4adc0194ef4(value2, _108a0cebdc4430d6(value2) - 1 | 0);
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
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), "X4");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FormatCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = $"{x:X4}";
            return s == "a" ? x : 1;
        }
        """,
        """
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), "X4");
          return _9b73fcd16f4f84ce(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })), "a") ? x : 1;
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
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), "X4");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Add, Create as Create$1, GetItem } from "./bcl/DictionaryT2Module.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), "X4");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          const value2 = Create$1("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value2, text, x, "System.String");
          return GetItem(value2, text, "System.String");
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
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), "X4");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), "X4");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          return `[${text ?? ""}]${x}`;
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
        import { AppendFormattedFormat, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          let value2 = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => value2, $v => {
            value2 = $v;
          }), Box("System.Int32", value.x, true), "X4");
          const value3 = ToStringAndClear(CreateReference(() => value2, $v => {
            value2 = $v;
          }));
          value.s = value3;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          let V_2 = Create(0, 1);
          AppendFormattedFormat(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), Box("System.Int32", x, true), "X4");
          const s = ToStringAndClear(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }));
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
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(2, 1);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "]");
          return _108a0cebdc4430d6(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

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
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(2, 1);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "]");
          const value2 = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          let total = 0;
          const text = value2;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(2, 1);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "]");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value2 = text;
          return _c1eba4adc0194ef4(value2, _108a0cebdc4430d6(value2) - 1 | 0);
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
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(2, 1);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "]");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AlignCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = $"[{x, 4}]";
            return s == "a" ? x : 1;
        }
        """,
        """
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(2, 1);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "]");
          return _9b73fcd16f4f84ce(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })), "a") ? x : 1;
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
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(2, 1);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "]");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Add, Create as Create$1, GetItem } from "./bcl/DictionaryT2Module.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(2, 1);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "]");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          const value2 = Create$1("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value2, text, x, "System.String");
          return GetItem(value2, text, "System.String");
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
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(2, 1);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "]");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(2, 1);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), "]");
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          return `[${text ?? ""}]${x}`;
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
        import { AppendFormattedAligned, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          let value2 = Create(2, 1);
          AppendLiteral(CreateReference(() => value2, $v => {
            value2 = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => value2, $v => {
            value2 = $v;
          }), Box("System.Int32", value.x, true), 4);
          AppendLiteral(CreateReference(() => value2, $v => {
            value2 = $v;
          }), "]");
          const value3 = ToStringAndClear(CreateReference(() => value2, $v => {
            value2 = $v;
          }));
          value.s = value3;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
          x = x | 0;
          let V_2 = Create(2, 1);
          AppendLiteral(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), "[");
          AppendFormattedAligned(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), Box("System.Int32", x, true), 4);
          AppendLiteral(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), "]");
          const s = ToStringAndClear(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }));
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _108a0cebdc4430d6(_ed4005d0c4e10889("v=", String(x)));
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const value = _ed4005d0c4e10889("v=", String(x));
          let total = 0;
          const text = value;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("v=", String(x));
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value = text;
          return _c1eba4adc0194ef4(value, _108a0cebdc4430d6(value) - 1 | 0);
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
        import { _108a0cebdc4430d6, _d4513492f3afc741, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("v=", String(x));
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConcatCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = "v=" + x;
            return s == "a" ? x : 1;
        }
        """,
        """
        import { _9b73fcd16f4f84ce, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _9b73fcd16f4f84ce(_ed4005d0c4e10889("v=", String(x)), "a") ? x : 1;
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
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("v=", String(x));
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("v=", String(x));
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("v=", String(x));
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("v=", String(x));
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const x3 = value.x;
          const value2 = _ed4005d0c4e10889("v=", String(x3));
          value.s = value2;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          const s = _ed4005d0c4e10889("v=", String(x));
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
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
        import { _108a0cebdc4430d6, _8a1c3de10a2a14b1 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _108a0cebdc4430d6(_8a1c3de10a2a14b1("\n\t", String(x), "Ω"));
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
        import { _108a0cebdc4430d6, _8a1c3de10a2a14b1, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const value = _8a1c3de10a2a14b1("\n\t", String(x), "Ω");
          let total = 0;
          const text = value;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _108a0cebdc4430d6, _8a1c3de10a2a14b1, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _8a1c3de10a2a14b1("\n\t", String(x), "Ω");
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value = text;
          return _c1eba4adc0194ef4(value, _108a0cebdc4430d6(value) - 1 | 0);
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
        import { _108a0cebdc4430d6, _8a1c3de10a2a14b1, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _8a1c3de10a2a14b1("\n\t", String(x), "Ω");
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapedCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = "\n\t" + x + "\u03A9";
            return s == "a" ? x : 1;
        }
        """,
        """
        import { _8a1c3de10a2a14b1, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _9b73fcd16f4f84ce(_8a1c3de10a2a14b1("\n\t", String(x), "Ω"), "a") ? x : 1;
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
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { _108a0cebdc4430d6, _8a1c3de10a2a14b1, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _8a1c3de10a2a14b1("\n\t", String(x), "Ω");
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
        import { _8a1c3de10a2a14b1 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _8a1c3de10a2a14b1("\n\t", String(x), "Ω");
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
        import { _108a0cebdc4430d6, _8a1c3de10a2a14b1, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _8a1c3de10a2a14b1("\n\t", String(x), "Ω");
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
        import { _8a1c3de10a2a14b1 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _8a1c3de10a2a14b1("\n\t", String(x), "Ω");
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _8a1c3de10a2a14b1, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const x3 = value.x;
          const value2 = _8a1c3de10a2a14b1("\n\t", String(x3), "Ω");
          value.s = value2;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
        import { _108a0cebdc4430d6, _8a1c3de10a2a14b1 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          const s = _8a1c3de10a2a14b1("\n\t", String(x), "Ω");
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _108a0cebdc4430d6(_ed4005d0c4e10889("a\\b", String(x)));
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const value = _ed4005d0c4e10889("a\\b", String(x));
          let total = 0;
          const text = value;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("a\\b", String(x));
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value = text;
          return _c1eba4adc0194ef4(value, _108a0cebdc4430d6(value) - 1 | 0);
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
        import { _108a0cebdc4430d6, _d4513492f3afc741, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("a\\b", String(x));
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VerbatimCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = @"a\b" + x;
            return s == "a" ? x : 1;
        }
        """,
        """
        import { _9b73fcd16f4f84ce, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _9b73fcd16f4f84ce(_ed4005d0c4e10889("a\\b", String(x)), "a") ? x : 1;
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
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("a\\b", String(x));
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("a\\b", String(x));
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("a\\b", String(x));
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _ed4005d0c4e10889("a\\b", String(x));
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const x3 = value.x;
          const value2 = _ed4005d0c4e10889("a\\b", String(x3));
          value.s = value2;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          const s = _ed4005d0c4e10889("a\\b", String(x));
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeLength() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            return s.Length;
        }
        """,
        """
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _108a0cebdc4430d6(x >= 0 ? "aΩ" : "\uD83D\uDE00");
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          let total = 0;
          const text = result;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value = text;
          return _c1eba4adc0194ef4(value, _108a0cebdc4430d6(value) - 1 | 0);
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
          x = x | 0;
          const text = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnicodeCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "😀" : "aΩ";
            return s == "a" ? x : 1;
        }
        """,
        """
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          return _9b73fcd16f4f84ce(result, "a") ? x : 1;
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
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
          x = x | 0;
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
          x = x | 0;
          const text = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          value2.x = x | 0;
          const value = value2;
          const result = (value.x | 0) >= 0 ? "aΩ" : "\uD83D\uDE00";
          value.s = result;
          const callback = CreateDelegate(value2, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value2.x;
          value2.x = x2 + 1 | 0;
          return callback();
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
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          const s = x >= 0 ? "aΩ" : "\uD83D\uDE00";
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterLength() => Check(
        """
        public static int Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            return s.Length;
        }
        """,
        """
        import { CharacterString } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let ch = (x + 65 | 0) & 65535;
          return _108a0cebdc4430d6(CharacterString(ch));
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
        import { CharacterString } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let ch = (x + 65 | 0) & 65535;
          const value = CharacterString(ch);
          let total = 0;
          const text = value;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { CharacterString } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let ch = (x + 65 | 0) & 65535;
          const text = CharacterString(ch);
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value = text;
          return _c1eba4adc0194ef4(value, _108a0cebdc4430d6(value) - 1 | 0);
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
        import { CharacterString } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let ch = (x + 65 | 0) & 65535;
          const text = CharacterString(ch);
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CharacterCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = ((char)(x + 65)).ToString();
            return s == "a" ? x : 1;
        }
        """,
        """
        import { CharacterString } from "./bcl/RuntimeModule.js";
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let ch = (x + 65 | 0) & 65535;
          return _9b73fcd16f4f84ce(CharacterString(ch), "a") ? x : 1;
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
        import { CharacterString } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let ch = (x + 65 | 0) & 65535;
          const text = CharacterString(ch);
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
        import { CharacterString } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let ch = (x + 65 | 0) & 65535;
          const text = CharacterString(ch);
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
        import { CharacterString } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let ch = (x + 65 | 0) & 65535;
          const text = CharacterString(ch);
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
        import { CharacterString } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let ch = (x + 65 | 0) & 65535;
          const text = CharacterString(ch);
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CharacterString, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Probe$Closure0_0.$new();
          value3.x = x | 0;
          const value2 = value3;
          let ch = (value2.x + 65 | 0) & 65535;
          const value = CharacterString(ch);
          value2.s = value;
          const callback = CreateDelegate(value3, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value3.x;
          value3.x = x2 + 1 | 0;
          return callback();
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
        import { CharacterString } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          let V_2 = (x + 65 | 0) & 65535;
          const s = CharacterString(V_2);
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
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
          x = x | 0;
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
          x = x | 0;
          const value = _d4513492f3afc741("abcde", x & 3);
          let total = 0;
          const text = value;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _d4513492f3afc741("abcde", x & 3);
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value = text;
          return _c1eba4adc0194ef4(value, _108a0cebdc4430d6(value) - 1 | 0);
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
          x = x | 0;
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
            return s == "a" ? x : 1;
        }
        """,
        """
        import { _9b73fcd16f4f84ce, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _9b73fcd16f4f84ce(_d4513492f3afc741("abcde", x & 3), "a") ? x : 1;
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
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _d4513492f3afc741("abcde", x & 3);
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
          x = x | 0;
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
        import { _108a0cebdc4430d6, _d4513492f3afc741, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = _d4513492f3afc741("abcde", x & 3);
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
          x = x | 0;
          const text = _d4513492f3afc741("abcde", x & 3);
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _d4513492f3afc741, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = _d4513492f3afc741("abcde", value.x & 3);
          value.s = value2;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
          x = x | 0;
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
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _108a0cebdc4430d6(x >= 0 ? String(x) : "");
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x >= 0 ? String(x) : "";
          let total = 0;
          const text = result;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x >= 0 ? String(x) : "";
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value = text;
          return _c1eba4adc0194ef4(value, _108a0cebdc4430d6(value) - 1 | 0);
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
          x = x | 0;
          const text = x >= 0 ? String(x) : "";
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "" : x.ToString();
            return s == "a" ? x : 1;
        }
        """,
        """
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x >= 0 ? String(x) : "";
          return _9b73fcd16f4f84ce(result, "a") ? x : 1;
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
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x >= 0 ? String(x) : "";
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
          x = x | 0;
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x >= 0 ? String(x) : "";
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
          x = x | 0;
          const text = x >= 0 ? String(x) : "";
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value2 = value;
          if ((value.x | 0) >= 0) {
            const x3 = value.x;
            merged = String(x3);
          } else {
            merged = "";
          }
          value2.s = merged;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          const s = x >= 0 ? String(x) : "";
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, x <= 0 ? "-" : "+");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          return _108a0cebdc4430d6(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })));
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, x <= 0 ? "-" : "+");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const value2 = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          let total = 0;
          const text = value2;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, x <= 0 ? "-" : "+");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value2 = text;
          return _c1eba4adc0194ef4(value2, _108a0cebdc4430d6(value2) - 1 | 0);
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, x <= 0 ? "-" : "+");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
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
            return s == "a" ? x : 1;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, x <= 0 ? "-" : "+");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          return _9b73fcd16f4f84ce(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })), "a") ? x : 1;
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, x <= 0 ? "-" : "+");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, x <= 0 ? "-" : "+");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, x <= 0 ? "-" : "+");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, x <= 0 ? "-" : "+");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value4 = value;
          let value2 = Create(0, 2);
          const result = (value.x | 0) <= 0 ? "-" : "+";
          AppendFormatted(CreateReference(() => value2, $v => {
            value2 = $v;
          }), result);
          AppendFormatted(CreateReference(() => value2, $v => {
            value2 = $v;
          }), Box("System.Int32", value.x, true));
          const value3 = ToStringAndClear(CreateReference(() => value2, $v => {
            value2 = $v;
          }));
          value4.s = value3;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          let V_2 = Create(0, 2);
          const result = x <= 0 ? "-" : "+";
          AppendFormatted(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), result);
          AppendFormatted(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), Box("System.Int32", x, true));
          const s = ToStringAndClear(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }));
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          return _108a0cebdc4430d6(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })));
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const value2 = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          let total = 0;
          const text = value2;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value2 = text;
          return _c1eba4adc0194ef4(value2, _108a0cebdc4430d6(value2) - 1 | 0);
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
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
            return s == "a" ? x : 1;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          return _9b73fcd16f4f84ce(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })), "a") ? x : 1;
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
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          let value2 = Create(0, 1);
          AppendFormatted(CreateReference(() => value2, $v => {
            value2 = $v;
          }), Box("System.Int32", value.x, true));
          const value3 = ToStringAndClear(CreateReference(() => value2, $v => {
            value2 = $v;
          }));
          value.s = value3;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          let V_2 = Create(0, 1);
          AppendFormatted(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), Box("System.Int32", x, true));
          const s = ToStringAndClear(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }));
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, NullableBox("System.Int32", x >= 0 ? x : null));
          return _108a0cebdc4430d6(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })));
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, NullableBox("System.Int32", x >= 0 ? x : null));
          const value2 = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          let total = 0;
          const text = value2;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value2 = text;
          return _c1eba4adc0194ef4(value2, _108a0cebdc4430d6(value2) - 1 | 0);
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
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
            return s == "a" ? x : 1;
        }
        """,
        """
        import { AppendFormatted, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, NullableBox("System.Int32", x >= 0 ? x : null));
          return _9b73fcd16f4f84ce(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })), "a") ? x : 1;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(0, 1);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, NullableBox("System.Int32", x >= 0 ? x : null));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableBox } from "./bcl/NullableModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value4 = value;
          let value2 = Create(0, 1);
          const result = (value.x | 0) >= 0 ? value.x : null;
          AppendFormatted(CreateReference(() => value2, $v => {
            value2 = $v;
          }), NullableBox("System.Int32", result));
          const value3 = ToStringAndClear(CreateReference(() => value2, $v => {
            value2 = $v;
          }));
          value4.s = value3;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          let V_2 = Create(0, 1);
          const result = x >= 0 ? x : null;
          AppendFormatted(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), NullableBox("System.Int32", result));
          const s = ToStringAndClear(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }));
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(1, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x;
          x = value2 + 1 | 0;
          AppendFormatted(reference, Box("System.Int32", value2, true));
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          return _108a0cebdc4430d6(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })));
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(1, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value3 = x;
          x = value3 + 1 | 0;
          AppendFormatted(reference, Box("System.Int32", value3, true));
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const value2 = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          let total = 0;
          const text = value2;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(1, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value3 = x;
          x = value3 + 1 | 0;
          AppendFormatted(reference, Box("System.Int32", value3, true));
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value2 = text;
          return _c1eba4adc0194ef4(value2, _108a0cebdc4430d6(value2) - 1 | 0);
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(1, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x;
          x = value2 + 1 | 0;
          AppendFormatted(reference, Box("System.Int32", value2, true));
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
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
            return s == "a" ? x : 1;
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(1, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x;
          x = value2 + 1 | 0;
          AppendFormatted(reference, Box("System.Int32", value2, true));
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          return _9b73fcd16f4f84ce(ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          })), "a") ? x : 1;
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
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(1, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x;
          x = value2 + 1 | 0;
          AppendFormatted(reference, Box("System.Int32", value2, true));
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(1, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value3 = x;
          x = value3 + 1 | 0;
          AppendFormatted(reference, Box("System.Int32", value3, true));
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          const value2 = Create$1("System.Collections.Generic.Dictionary<System.String, System.Int32>", "System.Collections.Generic.KeyValuePair<System.String, System.Int32>");
          Add(value2, text, x, "System.String");
          return GetItem(value2, text, "System.String");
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(1, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x;
          x = value2 + 1 | 0;
          AppendFormatted(reference, Box("System.Int32", value2, true));
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
          return _108a0cebdc4430d6(GetArrayElement(array, x & 1, false));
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(1, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x;
          x = value2 + 1 | 0;
          AppendFormatted(reference, Box("System.Int32", value2, true));
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x, true));
          const text = ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          let value2 = Create(1, 2);
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          AppendFormatted(CreateReference(() => value2, $v => {
            value2 = $v;
          }), Box("System.Int32", x3, true));
          AppendLiteral(CreateReference(() => value2, $v => {
            value2 = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value2, $v => {
            value2 = $v;
          }), Box("System.Int32", value.x, true));
          const value3 = ToStringAndClear(CreateReference(() => value2, $v => {
            value2 = $v;
          }));
          value.s = value3;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return callback();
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
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          let V_2 = Create(1, 2);
          const V_3 = x;
          x = V_3 + 1 | 0;
          AppendFormatted(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), Box("System.Int32", V_3, true));
          AppendLiteral(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), ":");
          AppendFormatted(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }), Box("System.Int32", x, true));
          const s = ToStringAndClear(CreateReference(() => V_2, $v => {
            V_2 = $v;
          }));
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
            string s = x == 0 ? "A" : "a";
            return s.Length;
        }
        """,
        """
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _108a0cebdc4430d6(x ? "a" : "A");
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x ? "a" : "A";
          let total = 0;
          const text = result;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x ? "a" : "A";
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value = text;
          return _c1eba4adc0194ef4(value, _108a0cebdc4430d6(value) - 1 | 0);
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
          x = x | 0;
          const text = x ? "a" : "A";
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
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
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x ? "a" : "A";
          return _9b73fcd16f4f84ce(result, "a") ? x : 1;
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
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x ? "a" : "A";
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
          x = x | 0;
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x ? "a" : "A";
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
          x = x | 0;
          const text = x ? "a" : "A";
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          value2.x = x | 0;
          const value = value2;
          const result = value.x ? "a" : "A";
          value.s = result;
          const callback = CreateDelegate(value2, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value2.x;
          value2.x = x2 + 1 | 0;
          return callback();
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
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          const s = x ? "a" : "A";
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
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
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          return _108a0cebdc4430d6(x >= 0 ? "false" : "true");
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
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x >= 0 ? "false" : "true";
          let total = 0;
          const text = result;
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = Math.imul(total, 31) + _c1eba4adc0194ef4(text, i) | 0;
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
            return s.Length > 0 ? s[^1] : -1;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x >= 0 ? "false" : "true";
          if ((_108a0cebdc4430d6(text) | 0) <= 0) {
            return -1;
          }
          const value = text;
          return _c1eba4adc0194ef4(value, _108a0cebdc4430d6(value) - 1 | 0);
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
          x = x | 0;
          const text = x >= 0 ? "false" : "true";
          return _108a0cebdc4430d6(text) ? _108a0cebdc4430d6(_d4513492f3afc741(text, 1)) + x | 0 : 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LiteralCompare() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? "true" : "false";
            return s == "a" ? x : 1;
        }
        """,
        """
        import { _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x >= 0 ? "false" : "true";
          return _9b73fcd16f4f84ce(result, "a") ? x : 1;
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
                "A" => 1,
                { Length: > 2 } => 2,
                _ => 3
            };
        }
        """,
        """
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x >= 0 ? "false" : "true";
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 0;
          }
          if (_9b73fcd16f4f84ce(text, "A")) {
            return 1;
          }
          return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 2 ? 2 : 3;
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
          x = x | 0;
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
        import { _108a0cebdc4430d6, _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const text = x >= 0 ? "false" : "true";
          const array = CreateArray(null, 2, "System.String", null);
          SetArrayElement(array, 0, text, false);
          SetArrayElement(array, 1, _ed4005d0c4e10889(text, String(x)), false);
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
          x = x | 0;
          const text = x >= 0 ? "false" : "true";
          return `[${text ?? ""}]${x}`;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _ed4005d0c4e10889 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            const s = EnsureNotNull(this).s;
            const x = EnsureNotNull(this).x;
            return _ed4005d0c4e10889(s, String(x));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = Probe$Closure0_0.$new();
          value2.x = x | 0;
          const value = value2;
          const result = (value.x | 0) >= 0 ? "false" : "true";
          value.s = result;
          const callback = CreateDelegate(value2, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/string|", "System.Func<System.String>", 1, 0);
          const x2 = value2.x;
          value2.x = x2 + 1 | 0;
          return callback();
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
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export async function Run(x) {
          x = x | 0;
          const s = x >= 0 ? "false" : "true";
          await 0;
          return _108a0cebdc4430d6(s) + x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
