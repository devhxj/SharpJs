using System.Reflection;
using System.Text.Json;
using Differential;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class DifferentialBindingTests
{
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
