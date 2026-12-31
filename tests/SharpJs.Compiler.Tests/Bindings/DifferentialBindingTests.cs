using System.Reflection;
using System.Text.Json;
using Differential;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class DifferentialBindingTests
{
    private const string Dispatcher = """
        function Read(hash, ...args) {
            switch (hash) {
                case "a": if (args.length === 0) return first(...args); break;
                case "b": if (args.length === 1) return second(...args); break;
            }
            throw new TypeError();
        }
        """;
    private const string Signatures = """
        export function Read(hash: "a"): number;
        export function Read(hash: "b", item: string): number;
        export function first(): number;
        export function second(item: string): number;
        """;

    private static Dictionary<string, string> ReadBranches(string js)
    {
        var function = Assert.IsType<Acornima.Ast.FunctionDeclaration>(Assert.Single(new Acornima.Parser().ParseModule(js).Body));
        return SharpJsLeg.ReadDispatcher(function, "calls.js", new Dictionary<string, int> { ["first"] = 0, ["second"] = 1 });
    }

    [Theory]
    [InlineData("switch (hash)", "switch (args)")]
    [InlineData("...args)", "args)")]
    [InlineData("\"b\"", "\"a\"")]
    [InlineData("args.length", "other.length")]
    [InlineData("=== 1", "=== 0")]
    [InlineData("=== 1", "== 1")]
    [InlineData("second(...args)", "second(...other)")]
    [InlineData("second(...args)", "missing(...args)")]
    [InlineData("=== 1) return second", "=== 0) return first")]
    [InlineData("break;", "return;")]
    [InlineData("throw new TypeError();", "return;")]
    public void DispatchCasesMustValidateAndForwardTheOriginalArguments(string before, string after)
    {
        var branches = ReadBranches(Dispatcher);
        Assert.Equal("first", branches["a"]);
        Assert.Equal("second", branches["b"]);
        var error = Assert.Throws<InvalidOperationException>(() => ReadBranches(Dispatcher.Replace(before, after)));
        Assert.Contains("calls.js", error.Message);
    }

    [Theory]
    [InlineData("hash: \"b\"", "hash: \"a\"")]
    [InlineData("hash: \"a\"", "hash: \"c\"")]
    [InlineData("hash: \"a\"", "hash: string")]
    [InlineData("hash: \"b\", ", "")]
    [InlineData("second(item: string)", "second(item: number)")]
    [InlineData("first(): number", "first(): bigint")]
    [InlineData("export function Read(hash: \"a\"): number;", "")]
    public void SelectorDeclarationsMustMatchTheirOwnImplementation(string before, string after)
    {
        Dictionary<string, Dictionary<string, string>> branches = new() { ["Read"] = ReadBranches(Dispatcher) };
        var (exports, _) = SharpJsLeg.ParseDtsExports(Signatures, "calls", "calls.d.ts", branches);
        Assert.Equal(2, exports["Read"]);
        Assert.Equal(0, exports["first"]);
        Assert.Equal(1, exports["second"]);
        var error = Assert.Throws<InvalidOperationException>(() =>
            SharpJsLeg.ParseDtsExports(Signatures.Replace(before, after), "calls", "calls.d.ts", branches));
        Assert.Contains("calls.d.ts", error.Message);
    }

    [Fact]
    public void DeclarationArityIgnoresNestedDelegatesAndQuotedPunctuation()
    {
        var (functions, variables) = SharpJsLeg.ParseDtsExports("""
            type Price = { amount: number };
            export let currency: "C,)" | "A\"(";
            export function Quote<T0>(filter: ((a: T0, b: Price) => "a,)\"" | "b"), items: Array<((v: T0) => Price)>, scale: number): T0;
            export function Count(): number;
            """, "ledger", "ledger.d.ts");
        Assert.Equal(3, functions["Quote"]);
        Assert.Equal(0, functions["Count"]);
        Assert.Equal("currency", Assert.Single(variables));
    }

    [Theory]
    [InlineData("export function Quote(filter: ((x: number) => number): number;")]
    [InlineData("export function Quote(items: Array<Price]): number;")]
    [InlineData("export function Quote(key: \"a,b): number;")]
    [InlineData("export function Quote(x: number,): number;")]
    [InlineData("export function Quote(): number;\nexport function Quote(): number;")]
    [InlineData("export const count: number;\nexport let count: number;")]
    public void MalformedOrDuplicateDeclarationsFailTheConsistencyCheck(string content)
    {
        var error = Assert.Throws<InvalidOperationException>(() => SharpJsLeg.ParseDtsExports(content, "ledger", "ledger.d.ts"));
        Assert.Contains("ledger.d.ts", error.Message);
    }

    [Theory]
    [InlineData("take -1 Values(3)")]
    [InlineData("take 2147483648 Values(3)")]
    [InlineData("take Values(3)")]
    [InlineData("take 0 ")]
    public void EnumerationRejectsInvalidCountsBeforeRunningTheCase(string line)
    {
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        File.WriteAllText(Path.Combine(dir, "case.txt"), $"module: Example\n{line}\n");
        var error = Assert.Throws<FormatException>(() => CaseFile.Load(dir));
        Assert.Contains("case.txt:2:", error.Message);
    }

    [Theory]
    [InlineData("# @number int64:1 | int64:1 | equal")]
    [InlineData("# @number int64:1 | int64:2 | ")]
    [InlineData("# @number int64:1 | int64:2 | first\n# @number int64:1 | int64:2 | second")]
    public void NumberResultsRequireOneDistinctPairAndAReason(string annotation)
    {
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        File.WriteAllText(Path.Combine(dir, "case.txt"), $"module: Example\n# @scenario test | precision\n{annotation}\ncall Next(1)\n");
        Assert.Throws<FormatException>(() => CaseFile.Load(dir));
    }

    [Fact]
    public void NumberResultsRejectChangesOnEitherLegOrTheCallPrefix()
    {
        var step = new Step("Example", "Next", ["9007199254740992L"], false)
        {
            Number = new("int32:1", "int32:0", "The increment rounds away at 2^53.")
        };
        var expected = step.Prefix(0) + "int32:1";
        var actual = step.Prefix(0) + "int32:0";
        Assert.True(step.Matches(0, expected, actual));
        Assert.False(step.Matches(0, actual, actual));
        Assert.False(step.Matches(0, expected, expected));
        Assert.False(step.Matches(1, expected, actual));
    }

    private static class Api
    {
        public static byte Read(byte value) => value;
        public static long Read(long value) => value;
        public static int Read(int value) => value;
        public static T Read<T>(T value) where T : struct => value;
        public static short Narrow(short value) => value;
        public static ushort Narrow(ushort value) => value;
        public static T Pick<T>(bool first, T left, T right) => first ? left : right;
    }

    [Theory]
    [InlineData("7", typeof(int))]
    [InlineData("7L", typeof(long))]
    [InlineData("2147483648", typeof(uint))]
    [InlineData("18446744073709551615uL", typeof(ulong))]
    [InlineData("42Lu", typeof(ulong))]
    public void ExactLiteralTypeTakesPriorityOverConvertibleOverloads(string literal, Type expected)
    {
        var step = new Step("Api", "Read", [literal], false);
        var (method, arguments) = CoreClrLeg.Resolve(typeof(Api), step);
        Assert.Equal(expected, method.ReturnType);
        Assert.Equal(expected, Assert.Single(arguments)!.GetType());
        Assert.Equal(expected == typeof(uint) || expected == typeof(ulong), method.IsGenericMethod);
    }

    [Fact]
    public void EquallyGoodConversionsReportTheAmbiguousStep()
    {
        var step = new Step("Api", "Narrow", ["7"], false);
        var error = Assert.Throws<AmbiguousMatchException>(() => CoreClrLeg.Resolve(typeof(Api), step));
        Assert.Contains(step.Display, error.Message);
    }

    [Fact]
    public void RepeatedGenericParameterUsesItsPositionInTheSignature()
    {
        var step = new Step("Api", "Pick", ["false", "1UL", "2UL"], false);
        var (method, _) = CoreClrLeg.Resolve(typeof(Api), step);
        var binding = StepBinding.From(method);
        Assert.Equal("uint64", binding.ReturnTag);
        Assert.Equal(["bool", "uint64", "uint64"], binding.ParameterTags);
    }

    [Theory]
    [InlineData("Missing", "void", "missing export Missing")]
    [InlineData("Count", "void", "not callable: Count")]
    [InlineData("StringValue", "float32", "expected number, got string")]
    [InlineData("BigValue", "float64", "expected number, got bigint")]
    public async Task InvalidExportFailsBeforeExceptionComparison(string member, string tag, string expected)
    {
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        var runner = Path.Combine(dir, "runner.mjs");
        File.Copy(Path.Combine(AppContext.BaseDirectory, "runner.mjs"), runner);
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(Path.Combine(dir, "api.mjs"), """
            export const Count = 1;
            export const StringValue = () => "1";
            export const BigValue = () => 1n;
            """, cancellation);
        var plan = new
        {
            modules = new { api = "./api.mjs" },
            steps = new[] { new { module = "api", member, prefix = "step 0 ", tag, args = Array.Empty<int>() } }
        };
        await File.WriteAllTextAsync(Path.Combine(dir, "__steps.json"), JsonSerializer.Serialize(plan), cancellation);
        var node = await NodeHostClient.RunFileAsync(runner, cancellationToken: cancellation);
        Assert.NotEqual(0, node.ExitCode);
        Assert.Contains("step 0 " + expected, node.Stderr, StringComparison.Ordinal);
    }
}
