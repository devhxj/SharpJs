using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class StatementFormTests : SyntaxTest
{
    [Fact]
    public Task UnaryOperator() => Check(
        """
        readonly struct V(int n)
        {
            public readonly int N = n;
            public static V operator +(V v) => new V(v.N + 2);
        }

        public static int Run(int x)
        {
            return (+new V(x)).N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c.N = $source.N;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this.N = n | 0;
          }
          static op_UnaryPlus(v) {
            return V.$new(v.N + 2 | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          return V.op_UnaryPlus(V.$new(x)).N;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnaryPromotion() => Check(
        """
        public static int Run(int x)
        {
            short a = (short)x;
            return +a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnaryNullable() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            return (+a) ?? 7;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let result2 = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          result = merged;
          if ((result ?? null) === null) {
            result2 = null;
            merged2 = result2;
          } else {
            merged2 = result ?? 0;
          }
          result2 = merged2;
          return result2 ?? 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnaryDynamic() => Check(
        """
        public static int Run(int x)
        {
            dynamic a = x;
            return (int)(+a);
        }
        """,
        """
        import { DynamicConvert, DynamicUnary } from "./bcl/DynamicModule.js";
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          return DynamicConvert(DynamicUnary(Box("System.Int32", x, true), "UnaryPlus", 0), "System.Int32", 16, 1, null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyFor() => Check(
        """
        public static int Run(int x)
        {
            int i;
            for (i = 0; i < x; i++)
                ;
            return i;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let i = 0;
          for (; i < x; i++) { }
          return i;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyWhile() => Check(
        """
        public static int Run(int x)
        {
            int i = 0;
            while (x > 0 && i++ < x)
                ;
            return i;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          while (x > 0) {
            const value = total;
            total = value + 1 | 0;
            if ((value | 0) >= x) {
              break;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyElse() => Check(
        """
        public static int Run(int x)
        {
            if (x < 0)
                x++;
            else
            {
            }
            return x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          if (!(x >= 0)) {
            x = x + 1 | 0;
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
