using System.Text.Json;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class BooleanBoundaryTests
{
    [Fact]
    public async Task JavaScriptConsumersObserveBooleansAndArrayIdentity()
    {
        var dll = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "corpus",
            "scenario-boolean", "bin", "Release", "net11.0", "scenario-boolean.dll"));
        using var set = AssemblySet.Open(dll, [Path.GetDirectoryName(dll)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var declarations = result.Files.Single(f => f.RelativePath == "scenario-boolean.d.ts").Content;
        Assert.Contains("export function Flags(value: number): Array<boolean>;", declarations, StringComparison.Ordinal);
        Assert.Contains("export function AfterYield(value: number): Promise<boolean>;", declarations, StringComparison.Ordinal);
        var js = result.Files.Single(f => f.RelativePath == "scenario-boolean.js").Content;
        Assert.DoesNotContain("switch ($pc)", js, StringComparison.Ordinal);
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        result.WriteTo(dir);
        var file = Path.Combine(dir, "observe.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, """
            import assert from "node:assert/strict";
            import * as api from "./scenario-boolean.js";
            assert.equal(api.And(true, true), true);
            assert.equal(api.FromDouble(NaN), true);
            assert.equal(api.FromDouble(-0), false);
            assert.equal(api.Flag, true);
            api.__set_Flag(0);
            assert.equal(api.Flag, false);
            assert.equal(api.Toggle(), true);
            assert.equal(api.Flag, true);
            const flags = api.Flags(1);
            assert.ok(Array.isArray(flags));
            assert.deepEqual([...flags], [true, true, false]);
            const external = [true, false];
            assert.equal(api.Store(external, 0), external);
            assert.deepEqual(external, [false, false]);
            const task = api.AfterYield(6);
            assert.ok(task instanceof Promise);
            assert.equal(await task, false);
            assert.equal(task.$result, false);
            assert.equal(await api.Immediate(-1), true);
            assert.equal(await api.Completed(-1), false);
            process.stdout.write("ok");
            """, cancellation);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("ok", node.Stdout);
    }

    [Theory]
    [InlineData("read", "number")]
    [InlineData("asyncRead", "string")]
    [InlineData("flag", "object")]
    public async Task DifferentialRunnerRejectsNonBooleanValues(string member, string actualType)
    {
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        var file = Path.Combine(dir, "runner.mjs");
        File.Copy(Path.Combine(AppContext.BaseDirectory, "runner.mjs"), file);
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(Path.Combine(dir, "bad.mjs"), """
            export const read = () => 1;
            export const asyncRead = async () => "false";
            export const flag = null;
            """, cancellation);
        var plan = new
        {
            modules = new { bad = "./bad.mjs" },
            steps = new[] { new { module = "bad", member, prefix = member + " ", tag = "bool",
                isAsync = member == "asyncRead", args = member == "flag" ? null : Array.Empty<int>() } }
        };
        await File.WriteAllTextAsync(Path.Combine(dir, "__steps.json"), JsonSerializer.Serialize(plan), cancellation);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: cancellation);
        Assert.NotEqual(0, node.ExitCode);
        Assert.Contains(member + " expected boolean, got " + actualType, node.Stderr, StringComparison.Ordinal);
    }
}
