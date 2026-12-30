using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class CompilationUnitTests : SyntaxTest
{
    [Fact]
    public Task FileScoped() => CheckProgram(
        """
        namespace Samples;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Run(int x) => x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4], "Samples.Probe");

    [Fact]
    public Task Block() => CheckProgram(
        """
        namespace Samples
        {
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Run(int x) => x * 2;
            }
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4], "Samples.Probe");

    [Fact]
    public Task Alias() => CheckProgram(
        """
        using Number = System.Int32;

        namespace Samples;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Run(int x) => (Number)(x + 1);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4], "Samples.Probe");

    [Fact]
    public Task UsingStatic() => CheckProgram(
        """
        using static System.Math;

        namespace Samples
        {
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Run(int x) => Abs(x);
            }
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { NegationOverflow } from "./bcl/SRModule.js";

        class Math {
          static Abs$816af3d95a8bf233(value) {
            if (!((value | 0) >= 0)) {
              value = -value | 0;
              if (!((value | 0) >= 0)) {
                Math.ThrowNegateTwosCompOverflow();
              }
            }
            return value;
          }
          static ThrowNegateTwosCompOverflow() {
            const value = NegationOverflow();
            throw CreateException(["System.OverflowException", "System.ArithmeticException", "System.SystemException", "System.Exception", "System.Object"], value ?? "Arithmetic operation resulted in an overflow.", null, null);
          }
        }

        export function Run(x) {
          x = x | 0;
          return Math.Abs$816af3d95a8bf233(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4], "Samples.Probe");

    [Fact]
    public Task Global() => CheckProgram(
        """
        global using System;

        namespace Samples;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Run(int x) => Math.Sign(x);
        }
        """,
        """
        class Math {
          static Sign$cd077cf4680ba638(value) {
            return value >> 31 | ((-value | 0) >>> 31 | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          return Math.Sign$cd077cf4680ba638(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4], "Samples.Probe");

    [Fact]
    public Task FileLocal() => CheckProgram(
        """
        namespace Samples;
        file static class Local
        {
            public static int Get(int n) => n + 2;
        }

        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Run(int x) => Local.Get(x);
        }
        """,
        """
        class _3CExample0_3EF5BAEA9DF8EC4EE61135974F4CBA6A523B59FCD3DF57E90D3AEEE1E2FC104F28D__Local {
          static Get(n) {
            return n + 2 | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return _3CExample0_3EF5BAEA9DF8EC4EE61135974F4CBA6A523B59FCD3DF57E90D3AEEE1E2FC104F28D__Local.Get(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4], "Samples.Probe");

    [Fact]
    public Task Extension() => CheckProgram(
        """
        namespace Samples;
        static class Extensions
        {
            public static int Next(this int v) => v + 1;
        }

        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Run(int x) => x.Next();
        }
        """,
        """
        class Extensions {
          static Next(v) {
            return v + 1 | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return Extensions.Next(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4], "Samples.Probe");

    [Fact]
    public Task ExtensionBlock() => CheckProgram(
        """
        namespace Samples;
        static class Extensions
        {
            extension(int v)
            {
                public int Next => v + 1;
            }
        }

        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Run(int x) => x.Next;
        }
        """,
        """
        class Extensions {
          static get_Next(v) {
            return v + 1 | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          return Extensions.get_Next(x);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4], "Samples.Probe");
}
