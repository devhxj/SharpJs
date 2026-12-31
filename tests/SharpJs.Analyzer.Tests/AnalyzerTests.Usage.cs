using Xunit;

namespace SharpJs.Analyzer.Tests;

public sealed partial class AnalyzerTests
{
    [Fact]
    public async Task HelperCallsPropagateModuleContextAcrossCyclesAndAccessors()
    {
        var diagnostics = await RunAsync("""
            using System.Threading.Tasks;
            using System.Runtime.InteropServices.JavaScript;
            [SharpJs.Web.Chunk("usage.js")]
            public static class Entry
            {
                public static int First() => Helper.Start<int>(1);
                public static int Again() => Helper.Start<long>(2);
            }
            static class Helper
            {
                public static int Start<T>(int n) => n < 1 ? Value : Recur(n);
                private static int Recur(int n) => Start<int>(n - 1);
                private static int Value
                {
                    get
                    {
                        Task.CompletedTask.Wait();
                        return Js() + ValueTask.FromResult(42).Result;
                    }
                }
                [JSImport("globalThis.value")] private static extern int Js();
                public static int Unused() => Task.FromResult(7).Result;
            }
            """, new ModuleContractAnalyzer());
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, d => Assert.Equal("SJS0009", d.Id));
        Assert.Contains(diagnostics, d => d.GetMessage().Contains("Wait()"));
        Assert.Contains(diagnostics, d => d.GetMessage().Contains("[JSImport]"));
    }

    [Fact]
    public async Task HelperInitializersAndReferencedMethodsUseTheModuleGate()
    {
        var diagnostics = await RunAsync("""
            using System;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("entry.js")]
            public static class Entry
            {
                public static Action Get() => Helper.Run;
                public static int Read() => Helper.Current;
            }
            static class Helper
            {
                public static readonly int Current = Task.FromResult(42).Result;
                static Helper() => Task.CompletedTask.Wait();
                public static void Run() => Task.WaitAll([]);
            }
            static class Never
            {
                static Never() => Task.CompletedTask.Wait();
                public static int Other => Task.FromResult(42).Result;
            }
            """, new ModuleContractAnalyzer());
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, d => Assert.Contains("Wait", d.GetMessage()));
        Assert.All(diagnostics, d => Assert.Equal("SJS0009", d.Id));
    }

    [Fact]
    public async Task NativeBasesAndCallbackDeclarationsHaveSeparateConstructionRules()
    {
        var diagnostics = await RunAsync("""
            using SharpJs.Web;
            public class Native : Array<int> { }
            public class Handler : ProxyHandler<object>
            {
                public override bool Has(object target, PropertyKeyRef property) => true;
            }
            [Realm] public class Local { }
            public class Ordinary : Local { }
            """, new ModuleContractAnalyzer());
        var error = Assert.Single(diagnostics);
        Assert.Equal("SJS0009", error.Id);
        Assert.Contains("Array<int>", error.GetMessage());
    }
}
