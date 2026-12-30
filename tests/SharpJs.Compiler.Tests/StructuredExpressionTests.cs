using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class StructuredExpressionTests
{
    [Fact]
    public async Task ComparisonsAndShortCircuitResultsRespectTheConsumingType()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Expressions", b =>
        {
            var number = b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32());
            var boolean = b.MethodSig(false, 0, r => r.Type().Boolean(), p => p.Int32());
            var raw = b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32(), p => p.Boolean());
            b.AddStaticClass("", "Expressions", [
                new("NumberResult", number, Body: Compare),
                new("BooleanResult", boolean, Body: Compare),
                new("And", number, Body: e => ShortCircuit(e, and: true, raw: false)),
                new("Or", number, Body: e => ShortCircuit(e, and: false, raw: false)),
                new("AndRaw", raw, Body: e => ShortCircuit(e, and: true, raw: true)),
                new("OrRaw", raw, Body: e => ShortCircuit(e, and: false, raw: true))
            ], modulePath: "expressions.mjs");
        });

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var directory = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(directory);
        var script = Path.Combine(directory, "run.mjs");
        var token = TestContext.Current.CancellationToken;
        // JSON preserves the distinction between true/false and 1/0. Supply
        // a noncanonical i4 to check that only the skipped arm is normalized.
        await File.WriteAllTextAsync(script, """
            import * as e from "./expressions.mjs";
            const results = [-2, 0, 3].map(x => [
              e.NumberResult(x), e.BooleanResult(x), e.And(x), e.Or(x), e.AndRaw(x, 2), e.OrRaw(x, 2)
            ]);
            process.stdout.write(JSON.stringify(results));
            """, token);
        var node = await NodeHostClient.RunFileAsync(script, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("[[0,false,0,1,2,1],[0,false,0,0,0,2],[1,true,1,1,2,1]]", node.Stdout);

        static void Compare(InstructionEncoder e)
        {
            e.LoadArgument(0);
            e.LoadConstantI4(0);
            e.OpCode(ILOpCode.Cgt);
            e.OpCode(ILOpCode.Ret);
        }

        static void ShortCircuit(InstructionEncoder e, bool and, bool raw)
        {
            var skipped = e.DefineLabel();
            e.LoadArgument(0);
            e.Branch(and ? ILOpCode.Brfalse_s : ILOpCode.Brtrue_s, skipped);
            if (raw)
            {
                e.LoadArgument(1);
                e.OpCode(ILOpCode.Ret);
            }
            else Compare(e);
            e.MarkLabel(skipped);
            e.LoadConstantI4(and ? 0 : 1);
            e.OpCode(ILOpCode.Ret);
        }
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    public async Task EqualityFoldsOnlyProvenBooleanOperands(bool constantFirst, int constant)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BooleanComparison", b =>
        {
            var signature = b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32());
            b.AddStaticClass("", "Compare", [
                new("Raw", signature, Body: body => Compare(body, false)),
                new("Normalized", signature, Body: body => Compare(body, true))
            ], modulePath: "compare.mjs");
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var directory = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(directory);
        var script = Path.Combine(directory, "run.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(script, $$"""
            import { Raw, Normalized } from "./compare.mjs";
            import assert from "node:assert/strict";
            for (const input of [-1, 0, 1, 2]) {
              assert.equal(Raw(input), +(input === {{constant}}));
              assert.equal(Normalized(input), +(+(input > 0) === {{constant}}));
            }
            """, token);
        var node = await NodeHostClient.RunFileAsync(script, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);

        void Compare(InstructionEncoder body, bool normalize)
        {
            if (constantFirst) body.LoadConstantI4(constant);
            body.LoadArgument(0);
            if (normalize)
            {
                body.LoadConstantI4(0);
                body.OpCode(ILOpCode.Cgt);
            }
            if (!constantFirst) body.LoadConstantI4(constant);
            body.OpCode(ILOpCode.Ceq);
            body.OpCode(ILOpCode.Ret);
        }
    }

    [Fact]
    public async Task ComparingWithANullResultStillEvaluatesItsProducerExactlyOnce()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("ReferenceComparison", b =>
        {
            var counter = MetadataTokens.FieldDefinitionHandle(1);
            var integer = new BlobBuilder();
            new BlobEncoder(integer).FieldSignature().Int32();
            var read = b.MethodSig(false, 0, r => r.Type().Object());
            var compare = b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Object());
            b.AddStaticClass("", "Api", [
                new("Read", read, Body: body =>
                {
                    body.OpCode(ILOpCode.Ldsfld);
                    body.Token(counter);
                    body.LoadConstantI4(1);
                    body.OpCode(ILOpCode.Add);
                    body.OpCode(ILOpCode.Stsfld);
                    body.Token(counter);
                    body.OpCode(ILOpCode.Ldnull);
                    body.OpCode(ILOpCode.Ret);
                }),
                new("Present", compare, Body: body =>
                {
                    body.LoadArgument(0);
                    body.Call(MetadataTokens.MethodDefinitionHandle(1));
                    body.OpCode(ILOpCode.Cgt_un);
                    body.OpCode(ILOpCode.Ret);
                }),
            ], staticFields: [("Count", b.Metadata.GetOrAddBlob(integer))], modulePath: "compare.mjs");
        });

        var type = System.Reflection.Assembly.Load(File.ReadAllBytes(set.Main.Path)).GetType("Api")!;
        var present = type.GetMethod("Present")!.CreateDelegate<Func<object?, int>>();
        Assert.Equal(0, present(null));
        Assert.Equal(1, present(new object()));
        Assert.Equal(2, type.GetField("Count")!.GetValue(null));

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var directory = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(directory);
        var script = Path.Combine(directory, "run.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(script, """
            import { Count, Present } from "./compare.mjs";
            import assert from "node:assert/strict";
            assert.equal(Present(null), 0);
            assert.equal(Count, 1);
            assert.equal(Present({}), 1);
            assert.equal(Count, 2);
            """, token);
        var node = await NodeHostClient.RunFileAsync(script, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
    }
}
