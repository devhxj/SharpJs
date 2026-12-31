using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class StaticInterfaceDispatchTests : TranslationTest
{
    [Fact]
    public async Task StaticAbstractCallDispatchesToConcreteStructImplementation()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Entry
            {
                interface I { static abstract int F(int x); }
                struct N : I { public static int F(int x) => x + 1; }
                static int Add<T>(int x) where T : I => T.F(x);
                public static int Run(int x) => Add<N>(x);
            }
            """);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Reachability.Methods, static m =>
            m.DisplayName.Contains("Entry/N::", StringComparison.Ordinal) &&
            m.DisplayName.Contains("F", StringComparison.Ordinal));
        var types = Assert.Single(result.Files, static f => f.RelativePath == "probe.js").Content;
        Assert.Contains("static F(x)", types, StringComparison.Ordinal);
        Assert.DoesNotContain("class I ", types, StringComparison.Ordinal);
        Assert.Contains("N.F(", types, StringComparison.Ordinal);
        await Check(result, "4");
    }

    [Fact]
    public async Task StaticMethodPointersKeepOnlyTheSelectedClosedImplementations()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Entry
            {
                interface I { static abstract int F(int x); }
                struct A : I { public static int F(int x) => x + 1; }
                struct B : I
                {
                    static int I.F(int x) => x - 1;
                    public static int F(int x) => x + 100;
                }
                static Func<int, int> Bind<T>() where T : I => new Func<int, int>(T.F);
                public static int Run(int x)
                {
                    var a = Bind<A>();
                    var b = Bind<B>();
                    if (a == b || a != A.F) return -1;
                    return a(x) * 10 + b(x);
                }
            }
            """);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var method = Assert.Single(result.Reachability.Methods,
            m => m.DisplayName.Contains("Entry/B::", StringComparison.Ordinal));
        Assert.Contains("I.F", method.DisplayName, StringComparison.Ordinal);
        await Check(result, "42");
    }

    [Fact]
    public async Task StaticVirtualCallPrefersConcreteOverrideOverInterfaceDefault()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Entry
            {
                interface I { static virtual int F(int x) => x + 17; }
                struct N : I { public static int F(int x) => x + 1; }
                static int Add<T>(int x) where T : I => T.F(x);
                public static int Run(int x) => Add<N>(x);
            }
            """);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        await Check(result, "4");
    }

    [Fact]
    public async Task StaticVirtualDefaultBodyIsUsedWhenConcreteTypeDoesNotOverride()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Entry
            {
                interface I { static virtual int F(int x) => x + 17; }
                struct N : I { }
                static int Add<T>(int x) where T : I => T.F(x);
                public static int Run(int x) => Add<N>(x);
            }
            """);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var types = Assert.Single(result.Files, static f => f.RelativePath == "probe.js").Content;
        Assert.Contains("static F(x)", types, StringComparison.Ordinal);
        Assert.Contains("I.F(", types, StringComparison.Ordinal);
        await Check(result, "20");
    }

    [Fact]
    public async Task GenericMathAdditionUsesTypedIrWithoutFrameworkTypeImport()
    {
        var result = Compile("""
            using System;
            using System.Numerics;
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Entry
            {
                static T Add<T>(T x, T y) where T : INumber<T> => x + y;
                public static int Run(int x) => Add(x, x);
            }
            """);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var probe = Assert.Single(result.Files, static f => f.RelativePath == "probe.js").Content;
        Assert.Empty(result.GeneratedModules.Paths);
        Assert.Contains(" + ", probe, StringComparison.Ordinal);
        await Check(result, "6");
    }

    private static async Task Check(CompilationResult result, string expected)
    {
        var dir = Directory.CreateTempSubdirectory("sharpjs-static-interface-");
        try
        {
            result.WriteTo(dir.FullName);
            var file = Path.Combine(dir.FullName, "run.mjs");
            await File.WriteAllTextAsync(file, """
                import { Run } from "./probe.js";
                process.stdout.write(String(Run(3)));
                """, TestContext.Current.CancellationToken);
            var actual = await NodeHostClient.RunFileAsync(file, cancellationToken: TestContext.Current.CancellationToken);
            Assert.True(actual.ExitCode == 0, actual.Stderr);
            Assert.Equal(expected, actual.Stdout);
        }
        finally { dir.Delete(true); }
    }
}
