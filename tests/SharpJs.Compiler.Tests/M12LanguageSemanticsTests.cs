using System.Reflection;
using System.Text.Json;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M12LanguageSemanticsTests : TranslationTest
{
    [Fact]
    public async Task LanguageFeaturesMatchCoreClr()
    {
        const string source = """
            using System;
            using System.Collections.Generic;
            using System.Numerics;

            [SharpJs.Web.ESModule("probes.js")]
            public static class Probes
            {
                private record Pair(int A, int B);
                private record struct Point(int X, int Y);
                private enum Mode { None = 0, A = 1, B = 2, C = 4 }

                public static int Tuple3(int x)
                {
                    var t = (x, x + 1, x + 2);
                    return t.Item1 + t.Item2 + t.Item3;
                }

                public static int TupleEquality(int x)
                {
                    var a = (x, x + 1);
                    var b = (x, x + 1);
                    return a == b ? 1 : 0;
                }

                public static int RecordClassEquality(int x)
                {
                    var a = new Pair(x, 3);
                    var b = a with { B = x };
                    return a == b ? 0 : b.A + 1;
                }

                public static int RecordStructEquality(int x)
                {
                    var a = new Point(x, 3);
                    var b = a with { Y = x };
                    return a == b ? 0 : b.X + 1;
                }

                public static int RecordStructUpdates(int x)
                {
                    var original = new Point(x, 3);
                    var copy = original with { X = x + 1, Y = x };
                    return 1000 * original.X + 100 * original.Y + 10 * copy.X + copy.Y;
                }

                public static int ComparerDefault(int x) =>
                    EqualityComparer<int>.Default.Equals(x, 3) ? 1 : 0;

                public static int Equatable(int x) => Same(x, 3) ? 1 : 0;
                private static bool Same<T>(T a, T b) where T : IEquatable<T> => a.Equals(b);

                public static int NullableCompare(int x) =>
                    Nullable.Compare<uint>((uint)x, 1u) + Nullable.Compare<decimal>(x, 1);

                public static int NullableEquals(int x) =>
                    Nullable.Equals<int>(x > 0 ? x : null, 1) ? 1 : 0;

                public static int GenericMath(int x) => Add(x, x);
                private static T Add<T>(T a, T b) where T : INumber<T> => a + b;

                public static int EnumFlags(int x) => ((Mode)x).HasFlag(Mode.B) ? 1 : 0;
                public static int EnumString(int x) => ((Mode)x).ToString().Length;
            }
            """;

        var folder = Directory.CreateTempSubdirectory("sharpjs-m12-language-");
        var cancellation = TestContext.Current.CancellationToken;
        try
        {
            var path = Path.Combine(folder.FullName, "Language.dll");
            EmitAssembly(path, source);
            var assembly = Assembly.Load(await File.ReadAllBytesAsync(path, cancellation));
            var methods = assembly.GetType("Probes", true)!.GetMethods(BindingFlags.Public | BindingFlags.Static);
            Assert.Equal(12, methods.Length);
            var expected = new Dictionary<string, int>();
            foreach (var method in methods)
                foreach (int x in new[] { -1, 0, 1, 3 })
                    expected.Add($"{method.Name}:{x}", (int)method.Invoke(null, [x])!);

            using var set = AssemblySet.Open(path, [folder.FullName, AssemblySet.FrameworkDirectory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            result.WriteTo(folder.FullName);
            var script = Path.Combine(folder.FullName, "run.mjs");
            await File.WriteAllTextAsync(script, $$"""
                import * as probes from "./probes.js";
                const results = {};
                for (const name of {{JsonSerializer.Serialize(methods.Select(m => m.Name))}})
                    for (const x of [-1, 0, 1, 3])
                        results[`${name}:${x}`] = probes[name](x);
                console.log(JSON.stringify(results));
                """, cancellation);
            var output = await NodeHostClient.RunFileAsync(script, cancellationToken: cancellation);
            Assert.True(output.ExitCode == 0, output.Stderr);
            var actual = JsonSerializer.Deserialize<Dictionary<string, int>>(output.Stdout);
            Assert.NotNull(actual);
            Assert.Equal(expected.Count, actual.Count);
            Assert.All(expected, pair =>
            {
                Assert.True(actual.TryGetValue(pair.Key, out int value), pair.Key);
                Assert.True(value == pair.Value, $"{pair.Key} CoreCLR={pair.Value}, JS={value}");
            });
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
