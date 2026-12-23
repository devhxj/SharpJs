using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class StructuredFlowTests
{
    [Theory]
    [InlineData("pre", "while (true)", "0,0,-2,0,0")]
    [InlineData("post", "do {", "0,-1,-3,0,0")]
    [InlineData("diamond", "if (", "11,21,11,11,11")]
    [InlineData("switch", "switch (s0 >>> 0)", "30,10,30,20,30")]
    [InlineData("shared", "case 2:", "31,11,31,21,11")]
    [InlineData("sharedGuard", "break $b", "10,10,20,10,10")]
    [InlineData("loopReturn", "while (true)", "42,0,-2,0,42")]
    [InlineData("loopAnd", "while (true)", "0,0,-2,0,0")]
    [InlineData("loopMixed", "break $run", "1,0,-2,1,1")]
    [InlineData("irreducible", "switch ($pc)", "-1,-2,-3,0,-1")]
    [InlineData("guard", "if (", "0,0,0,0,0")]
    [InlineData("early", "if (", "0,42,0,0,0")]
    [InlineData("nested", "while (true)", "-1,0,-2,0,-1")]
    [InlineData("expression", "Math.imul(", "-35,0,0,-3,-8")]
    [InlineData("dup", "let s1;", "10,0,-4,2,4")]
    [InlineData("deep", "let s0;", "5,0,-2,1,2")]
    public async Task EmittedControlFlowPreservesBothPaths(string shape, string expectedSyntax, string values)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Flow", b =>
        {
            var sig = b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32());
            b.AddStaticClass("", "Entry", [new("Run", sig, Body: enc => EmitBody(enc, shape))], modulePath: "flow.mjs");
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = result.Files.Single(f => f.RelativePath == "flow.mjs").Content;
        Assert.Contains(expectedSyntax, js, StringComparison.Ordinal);
        if (shape != "irreducible") Assert.DoesNotContain("$pc", js, StringComparison.Ordinal);
        if (shape == "expression") Assert.DoesNotContain("let s", js, StringComparison.Ordinal);
        if (shape == "shared") Assert.Equal(1, js.Split("s0 = 10;").Length - 1);
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(dir);
        var path = Path.Combine(dir, "run.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(path, """
            import { Run } from "./flow.mjs";
            process.stdout.write([5, 0, -2, 1, 2].map(x => Run(x)).join(","));
            """, cancellation);
        var node = await NodeHostClient.RunFileAsync(path, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal(values, node.Stdout);
    }

    private static void EmitBody(InstructionEncoder enc, string shape)
    {
        var a = enc.DefineLabel();
        var b = enc.DefineLabel();
        if (shape is "loopAnd" or "loopMixed")
        {
            // x > 0 && (x == 2 || 12 / (x - 2) > 0) must skip a throwing RHS
            // at x == 2. In the simpler variant x > 0 guards the division by x.
            var exit = enc.DefineLabel();
            enc.Branch(ILOpCode.Br_s, b);
            enc.MarkLabel(a);
            enc.LoadArgument(0);
            enc.LoadConstantI4(1);
            enc.OpCode(ILOpCode.Sub);
            enc.StoreArgument(0);
            enc.MarkLabel(b);
            enc.LoadArgument(0);
            enc.LoadConstantI4(0);
            enc.Branch(ILOpCode.Ble_s, exit);
            if (shape == "loopMixed")
            {
                enc.LoadArgument(0);
                enc.LoadConstantI4(2);
                enc.Branch(ILOpCode.Beq_s, a);
            }
            enc.LoadConstantI4(12);
            enc.LoadArgument(0);
            if (shape == "loopMixed")
            {
                enc.LoadConstantI4(2);
                enc.OpCode(ILOpCode.Sub);
            }
            enc.OpCode(ILOpCode.Div);
            enc.LoadConstantI4(0);
            enc.Branch(ILOpCode.Bgt_s, a);
            enc.MarkLabel(exit);
            enc.LoadArgument(0);
            enc.OpCode(ILOpCode.Ret);
            return;
        }
        if (shape == "sharedGuard")
        {
            // The default arm runs another test and reuses both switch targets.
            enc.LoadArgument(0);
            var branches = enc.Switch(4);
            branches.Branch(a);
            branches.Branch(a);
            branches.Branch(a);
            branches.Branch(b);
            enc.LoadArgument(0);
            enc.LoadConstantI4(5);
            enc.Branch(ILOpCode.Beq_s, a);
            enc.MarkLabel(b);
            enc.LoadConstantI4(20);
            enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(a);
            enc.LoadConstantI4(10);
            enc.OpCode(ILOpCode.Ret);
            return;
        }
        if (shape == "loopReturn")
        {
            var exit = enc.DefineLabel();
            enc.MarkLabel(a);
            enc.LoadArgument(0);
            enc.LoadConstantI4(0);
            enc.Branch(ILOpCode.Ble_s, exit);
            enc.LoadArgument(0);
            enc.LoadConstantI4(2);
            enc.Branch(ILOpCode.Bne_un_s, b);
            enc.LoadConstantI4(42);
            enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(b);
            enc.LoadArgument(0);
            enc.LoadConstantI4(1);
            enc.OpCode(ILOpCode.Sub);
            enc.StoreArgument(0);
            enc.Branch(ILOpCode.Br_s, a);
            enc.MarkLabel(exit);
            enc.LoadArgument(0);
            enc.OpCode(ILOpCode.Ret);
            return;
        }
        if (shape is "expression" or "dup" or "deep")
        {
            enc.LoadArgument(0);
            if (shape == "deep")
            {
                for (var i = 0; i < 64; i++) enc.OpCode(ILOpCode.Neg);
            }
            else if (shape == "dup")
            {
                enc.OpCode(ILOpCode.Dup);
                enc.OpCode(ILOpCode.Add);
            }
            else
            {
                enc.LoadArgument(0);
                enc.LoadConstantI4(2);
                enc.OpCode(ILOpCode.Add);
                enc.OpCode(ILOpCode.Mul);
                enc.OpCode(ILOpCode.Neg);
                enc.OpCode(ILOpCode.Conv_i1);
            }
            enc.OpCode(ILOpCode.Ret);
            return;
        }
        if (shape == "irreducible")
        {
            // Both nodes in this cycle have an incoming edge from outside the loop.
            enc.LoadArgument(0);
            enc.Branch(ILOpCode.Brfalse_s, b);
            enc.MarkLabel(a);
            DecrementAndBranch(1, b);
            enc.MarkLabel(b);
            DecrementAndBranch(2, a);
            return;

            void DecrementAndBranch(int amount, LabelHandle target)
            {
                enc.LoadArgument(0);
                enc.LoadConstantI4(amount);
                enc.OpCode(ILOpCode.Sub);
                enc.StoreArgument(0);
                enc.LoadArgument(0);
                enc.LoadConstantI4(0);
                enc.Branch(ILOpCode.Bgt_s, target);
                enc.LoadArgument(0);
                enc.OpCode(ILOpCode.Ret);
            }
        }
        if (shape is "switch" or "shared")
        {
            var join = enc.DefineLabel();
            enc.LoadArgument(0);
            var cases = enc.Switch(shape == "shared" ? 3 : 2);
            cases.Branch(a);
            cases.Branch(b);
            if (shape == "shared") cases.Branch(a);
            enc.LoadConstantI4(30);
            if (shape == "shared") enc.Branch(ILOpCode.Br_s, join);
            else enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(a);
            enc.LoadConstantI4(10);
            if (shape == "shared") enc.Branch(ILOpCode.Br_s, join);
            else enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(b);
            enc.LoadConstantI4(20);
            if (shape == "shared")
            {
                enc.MarkLabel(join);
                enc.LoadConstantI4(1);
                enc.OpCode(ILOpCode.Add);
            }
            enc.OpCode(ILOpCode.Ret);
            return;
        }
        if (shape == "diamond")
        {
            enc.LoadArgument(0);
            enc.Branch(ILOpCode.Brfalse_s, a);
            enc.LoadConstantI4(10);
            enc.Branch(ILOpCode.Br_s, b);
            enc.MarkLabel(a);
            enc.LoadConstantI4(20);
            enc.MarkLabel(b);
            enc.LoadConstantI4(1);
            enc.OpCode(ILOpCode.Add);
            enc.OpCode(ILOpCode.Ret);
            return;
        }
        if (shape is "guard" or "early")
        {
            var positive = enc.DefineLabel();
            enc.LoadArgument(0);
            if (shape == "early")
            {
                enc.Branch(ILOpCode.Brtrue_s, positive);
                enc.LoadConstantI4(42);
                enc.OpCode(ILOpCode.Ret);
                enc.MarkLabel(positive);
                enc.LoadArgument(0);
                positive = enc.DefineLabel();
            }
            enc.LoadConstantI4(0);
            enc.Branch(ILOpCode.Bge_s, positive);
            enc.LoadArgument(0);
            enc.OpCode(ILOpCode.Neg);
            enc.StoreArgument(0);
            enc.MarkLabel(positive);
        }
        if (shape is "pre" or "guard" or "early" or "nested") enc.Branch(ILOpCode.Br_s, b);
        enc.MarkLabel(a);
        if (shape == "nested")
        {
            var skip = enc.DefineLabel();
            enc.LoadArgument(0);
            enc.LoadConstantI4(1);
            enc.Branch(ILOpCode.Ble_s, skip);
            enc.LoadArgument(0);
            enc.LoadConstantI4(2);
            enc.OpCode(ILOpCode.Sub);
            enc.StoreArgument(0);
            enc.MarkLabel(skip);
        }
        enc.LoadArgument(0);
        enc.LoadConstantI4(1);
        enc.OpCode(ILOpCode.Sub);
        enc.StoreArgument(0);
        enc.MarkLabel(b);
        enc.LoadArgument(0);
        enc.LoadConstantI4(0);
        enc.Branch(ILOpCode.Bgt_s, a);
        enc.LoadArgument(0);
        enc.OpCode(ILOpCode.Ret);
    }
}
