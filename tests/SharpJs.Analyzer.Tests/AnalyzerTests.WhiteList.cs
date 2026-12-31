using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace SharpJs.Analyzer.Tests;

public sealed partial class AnalyzerTests
{
    [Fact]
    public async Task ConsumerAttributesCannotSuppressOrCreateWhitelistDiagnostics()
    {
        var diagnostics = await RunAsync(SharpJs.Tests.LookalikeMetadata.Definitions + """
            [SharpJs.Web.Chunk("consumer.js")]
            public static class Consumer
            {
                [Jazor(Op.Import, "instance void System.Threading.Tasks.Task::Wait()")]
                public static void Block() => System.Threading.Tasks.Task.CompletedTask.Wait();
                [Jazor(Op.Reject, "int32 System.Math::Abs(int32)")]
                public static int Allowed(int x) => System.Math.Abs(x);
                [Jazor(Op.Inline, "int32 Consumer::Other()", "(")]
                public static int Other() => 1;
            }
            """, new ModuleContractAnalyzer(), new ContractAttributeAnalyzer());
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("SJS0009", diagnostic.Id);
        Assert.Contains("Wait", diagnostic.GetMessage());
    }

    [Fact]
    public async Task WhiteList_ClosedAndOpenBindingsUseActualCallSiteTypes()
    {
        var diagnostics = await RunAsync("""
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Numerics;
            [SharpJs.Web.Chunk("supported.js")]
            public static class Supported
            {
                private static T Add<T>(T x) where T : INumber<T> => checked(x + T.One);
                private static List<T> Filter<T>(T[] source, Func<T, bool> predicate) =>
                    source.Where(predicate).Select(x => x).ToList();
                public static int Run(string value, int[] array)
                {
                    SharpJs.Web.URL.RevokeObjectURL(value);
                    var map = new Dictionary<string, int>();
                    map[value] = value.Length;
                    map.TryGetValue(value, out var x);
                    int.TryParse(value, out int y);
                    var list = Filter(array, item => item > 0);
                    list.Add(x);
                    list[0] += y;
                    list.Sort();
                    using var cursor = list.GetEnumerator();
                    Span<int> span = array.AsSpan(0, array.Length);
                    span[0] = Add(list[0]);
                    var id = Guid.Empty;
                    var empty = string.Empty;
                    Func<double, double> acos = Math.Acos;
                    return cursor.MoveNext() ? cursor.Current : (int)acos(0);
                }
            }
            """, new ModuleContractAnalyzer());
        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task WhiteList_MissingOptimizationRowsDoNotGateCompilation()
    {
        var diagnostics = await RunAsync("""
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Text;
            [SharpJs.Web.Chunk("missing.js")]
            public static class Missing
            {
                public static short MaxShort(short left, short right) => Math.Max(left, right);
                public static void Write(List<int> values) => Console.WriteLine(values.Count);
                public static List<int> Sort(List<int> values) { values.Sort((x, y) => x - y); return values; }
                public static IEnumerable<int> Where(List<int> values) =>
                    values.Where((value, index) => index > value);
                public static int Length(StringBuilder builder) => builder.Length;
                public static DateTime MinValue => DateTime.MinValue;
                public static Span<int> Tail(int[] values) => values.AsSpan(1..);
            }
            """, new ModuleContractAnalyzer());
        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task WhiteList_MissingRowsStaySilentOutsideModules()
    {
        var diagnostics = await RunAsync("""
            using System;
            public static class Other
            {
                public static short Max(short left, short right) => Math.Max(left, right);
                public static void Write() => Console.WriteLine(42);
            }
            """, new ModuleContractAnalyzer());
        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task WhiteList_SynchronousAwaiterCallIsRejectedButMissingOperatorsAreNot()
    {
        var diagnostics = await RunAsync("""
            using System;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("operators.js")]
            public static class Operators
            {
                public static async Task<int> Resume() => await Task.FromResult(1).ConfigureAwait(false);
                public static int Block() => Task.FromResult(1).ConfigureAwait(false).GetAwaiter().GetResult();
                public static decimal Add(decimal left, decimal right) => left + right;
                public static int Supported(decimal number) => (int)number;
                public static byte Folded() => (byte)1m;
                public static TimeSpan Subtract(TimeSpan left, TimeSpan right) => left - right;
                public static byte Narrow(decimal number) => (byte)number;
            }
            """, new ModuleContractAnalyzer());
        var error = Assert.Single(diagnostics);
        Assert.Equal("SJS0009", error.Id);
        Assert.Contains("blocking-over-async", error.GetMessage());
    }

    [Theory]
    [MemberData(nameof(SharpJs.Tests.SynchronousWaitCases.Calls), MemberType = typeof(SharpJs.Tests.SynchronousWaitCases))]
    public async Task WhiteList_AllSynchronousWaitSignaturesUseTheModuleGate(string call)
    {
        var errors = await RunAsync(SharpJs.Tests.SynchronousWaitCases.Source(call), new ModuleContractAnalyzer());
        var error = Assert.Single(errors);
        Assert.Equal("SJS0009", error.Id);
        Assert.Contains("blocking-over-async", error.GetMessage());
    }

    [Fact]
    public async Task WhiteList_SynchronousWaitIsRejectedInModulesAndCompletedResultsAreAllowed()
    {
        var diagnostics = await RunAsync("""
            using System.Threading.Tasks;
            public static class NonModule
            {
                public static void Wait() => Task.CompletedTask.Wait();
                public static int WaitAny(Task[] tasks) => Task.WaitAny(tasks);
                public static int Result => Task.FromResult(42).Result;
            }

            [SharpJs.Web.Chunk("blocked.js")]
            public static class BlockedModule
            {
                public static void Wait() => Task.CompletedTask.Wait();
                public static void WaitAll(Task[] tasks) => Task.WaitAll(tasks);
                public static int WaitAny(Task[] tasks) => Task.WaitAny(tasks);
                public static int Result => Task.FromResult(42).Result;
                public static int ValueResult => ValueTask.FromResult(7).Result;
            }
            """, new ModuleContractAnalyzer());
        Assert.Equal(3, diagnostics.Count(d => d.Id == "SJS0009"));
        Assert.All(diagnostics, d => Assert.Contains("Wait", d.GetMessage()));
        Assert.DoesNotContain(diagnostics, d => d.GetMessage().Contains("ValueTask"));
    }

    [Fact]
    public async Task WhiteList_FactoryAndMissingOverloadStaySilentUnderD6()
    {
        var diagnostics = await RunAsync("""
            using System;
            using System.Linq.Expressions;
            [SharpJs.Web.Chunk("factories.js")]
            public static class Factories
            {
                public static string Show(InvalidOperationException e) => e.ToString();
                public static int Run()
                {
                    var body = Expression.Constant(42);
                    var expression = Expression.Lambda<Func<int>>(body);
                    var valid = expression.Compile();
                    var invalid = expression.Compile(true);
                    return valid();
                }
            }
            """, new ModuleContractAnalyzer());
        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task WhiteList_RespectsLanguageOperationsAndNativeBaseClassBoundary()
    {
        var diagnostics = await RunAsync("""
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("language.js")]
            public static class Language
            {
                private sealed class InvalidBase : List<int> { }
                private sealed class CustomError : Exception { }
                public static int Run(int? value, Func<int, int> transform)
                {
                    var box = new object();
                    var pair = ValueTuple.Create(value.GetValueOrDefault(), new int?(4));
                    var named = (Left: pair.Item1, Right: pair.Item2);
                    var n = Nullable.Compare(value, named.Right);
                    return value.HasValue && EqualityComparer<int>.Default.Equals(value.Value, named.Left)
                        ? transform(n) : pair.GetHashCode();
                }
            }
            """, new ModuleContractAnalyzer());
        var error = Assert.Single(diagnostics);
        Assert.Equal("SJS0009", error.Id);
        Assert.Contains("base class", error.GetMessage());
    }

    [Fact]
    public async Task WhiteList_SourceAndUnrelatedMetadataStayOutsideTheFrameworkGate()
    {
        // 使用共享框架的简单名，但没有框架公钥；仅按 System.* 前缀或名称表判断都会误伤。
        var library = CSharpCompilation.Create("System.Collections.Specialized",
            [CSharpSyntaxTree.ParseText("""
                namespace ThirdParty;
                public static class Distance
                {
                    public static int Calculate(this string text) => text.Length;
                    public static double Acosh(double x) => x;
                }
                """, cancellationToken: TestContext.Current.CancellationToken)], BaseReferences,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using var bytes = new MemoryStream();
        var result = library.Emit(bytes, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
        var diagnostics = await AnalyzeAsync("Consumer", """
            using ThirdParty;
            [SharpJs.Web.Chunk("external.js")]
            public static class Demo
            {
                private static int Unmapped(int x) => x;
                public static double Run(string text) => Distance.Acosh(Unmapped(text.Calculate()));
            }
            """, BaseReferences.Add(MetadataReference.CreateFromImage(bytes.ToArray())), new ModuleContractAnalyzer());
        Assert.Empty(diagnostics);
    }
}
