using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class StructuredFlowTests
{
    [Theory]
    [InlineData(127)]
    [InlineData(128)]
    [InlineData(129)]
    [InlineData(512)]
    public async Task LargeGraphsPreserveLocalDefinitionsAndTheLoopHeader(int blocks)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Scale", b =>
        {
            var sig = b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32());
            var locals = b.AddStandaloneSignature([0x07, 0x01, 0x08]);
            b.AddStaticClass("", "Scale", [new("Run", sig, Body: enc =>
            {
                var header = enc.DefineLabel();
                var exit = enc.DefineLabel();
                enc.LoadConstantI4(0);
                enc.StoreLocal(0);
                enc.Branch(ILOpCode.Br, header);
                enc.MarkLabel(header);
                enc.LoadLocal(0);
                enc.LoadArgument(0);
                enc.Branch(ILOpCode.Bge, exit);
                for (int i = 4; i < blocks; i++)
                {
                    var next = enc.DefineLabel();
                    enc.Branch(ILOpCode.Br, next);
                    enc.MarkLabel(next);
                }
                enc.LoadLocal(0);
                enc.LoadConstantI4(1);
                enc.OpCode(ILOpCode.Add);
                enc.StoreLocal(0);
                enc.Branch(ILOpCode.Br, header);
                enc.MarkLabel(exit);
                enc.LoadLocal(0);
                enc.OpCode(ILOpCode.Ret);
            }, LocalSignature: locals)], modulePath: "scale.mjs");
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var evidence = Assert.Single(result.MethodTranslations, m => m.Assembly == "Scale");
        Assert.True(evidence.Structured, evidence.FallbackReason);
        Assert.Equal(blocks, evidence.Blocks);
        Assert.Equal(0, evidence.Spills);
        var script = result.Files.Single(f => f.RelativePath == "scale.mjs").Content;
        Assert.Equal(script, SharpJsCompiler.Compile(set).Files.Single(f => f.RelativePath == "scale.mjs").Content);
        Assert.DoesNotContain("$pc", script);
        var tree = new Acornima.Parser().ParseModule(script);
        var function = Assert.IsType<Acornima.Ast.FunctionDeclaration>(
            Assert.Single(tree.Body.OfType<Acornima.Ast.ExportNamedDeclaration>()).Declaration);
        Assert.Single(function.Body.ChildNodes, n => n is Acornima.Ast.ForStatement or Acornima.Ast.WhileStatement);
        Assert.InRange(Depth(function), 3, 16);
        static int Depth(Acornima.Ast.Node node) => 1 + node.ChildNodes.Select(Depth).DefaultIfEmpty().Max();
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(dir);
        var path = Path.Combine(dir, "scale-run.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(path, """
            import { Run } from "./scale.mjs";
            process.stdout.write(JSON.stringify([-2, 0, 1, 21].map(Run)));
            """, token);
        var node = await NodeHostClient.RunFileAsync(path, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("[0,0,1,21]", node.Stdout);
    }

    [Theory]
    [InlineData("pre", "while (arg0 > 0)", "0,0,-2,0,0")]
    [InlineData("post", "do {", "0,-1,-3,0,0")]
    [InlineData("diamond", " ? ", "11,21,11,11,11")]
    [InlineData("switch", "switch (arg0)", "30,10,30,20,30")]
    [InlineData("shared", "case 2:", "31,11,31,21,11")]
    [InlineData("sharedGuard", "case 5:", "10,10,20,10,10")]
    [InlineData("unsignedRange", "case -2:", "11,13,17,13,19,17,13,13,13,13,13")]
    [InlineData("wideRange", "arg0 >= 100 && arg0 <= 150", "11,13,13,13,19,13,13,13,17,17,13")]
    [InlineData("wrappedTable", "case -2147483648:", "30,30,30,30,30,10,20,21")]
    [InlineData("loopReturn", "while (arg0 > 0)", "42,0,-2,0,42")]
    [InlineData("loopAnd", " && ", "0,0,-2,0,0")]
    [InlineData("loopMixed", " || ", "1,0,-2,1,1")]
    [InlineData("loopExits", "continue;", "-1,0,-2,-1,1,-1")]
    [InlineData("localDeadFault", "DivideInt32(12, arg0)", "5,System.DivideByZeroException,-2,1,2")]
    [InlineData("irreducible", "switch ($pc)", "-1,-2,-3,0,-1")]
    [InlineData("guard", "if (", "0,0,0,0,0")]
    [InlineData("early", "if (", "0,42,0,0,0")]
    [InlineData("nested", "while (arg0 > 0)", "-1,0,-2,0,-1")]
    [InlineData("expression", "Math.imul(", "-35,0,0,-3,-8")]
    [InlineData("dup", "return arg0 + arg0 | 0;", "10,0,-4,2,4")]
    [InlineData("localAddress", "return ", "6,1,-1,2,3")]
    [InlineData("constantPath", "return arg0;", "5,0,-2,1,2")]
    [InlineData("localCopy", "return arg0 + arg0 | 0;", "10,0,-4,2,4")]
    [InlineData("localSnapshot", "return arg0 + arg0 | 0;", "10,0,-4,2,4")]
    [InlineData("localSplit", "const value2 = value + value | 0;", "24,4,-4,8,12")]
    [InlineData("localJoin", " ? ", "14,18,14,14,14")]
    [InlineData("localInitial", "do {", "20,4,4,4,8")]
    [InlineData("deep", "const value", "5,0,-2,1,2")]
    public async Task EmittedControlFlowPreservesBothPaths(string shape, string expectedSyntax, string values)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Flow", b =>
        {
            var sig = b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32());
            var locals = shape.StartsWith("local", StringComparison.Ordinal)
                ? b.AddStandaloneSignature([0x07, 0x01, 0x08]) : default;
            b.AddStaticClass("", "Entry", [new("Run", sig, Body: enc => EmitBody(enc, shape),
                LocalSignature: locals)], modulePath: "flow.mjs");
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var translation = Assert.Single(result.MethodTranslations, m => m.Assembly == "Flow");
        Assert.Equal(shape != "irreducible", translation.Structured);
        if (shape == "irreducible")
        {
            Assert.NotNull(translation.Offset);
            Assert.StartsWith("dispatcher:", translation.FallbackReason);
        }
        else
        {
            Assert.Null(translation.FallbackReason);
            Assert.Equal("ILSpy", translation.Provider);
            Assert.Equal("ILReader", translation.CompletedStages[0]);
            Assert.Contains("ILInlining", translation.CompletedStages);
            Assert.Contains("BlockContainer", translation.VisitedNodes);
            Assert.Equal(["ILSpyStatements", "StorageAndEvaluationOrder", "TargetExpressions", "PlaceDeclarations",
                "AssignVariableNames"], translation.CompletedStages.TakeLast(5).ToArray());
        }
        var js = result.Files.Single(f => f.RelativePath == "flow.mjs").Content;
        Assert.Contains(expectedSyntax, js, StringComparison.Ordinal);
        if (shape != "irreducible") Assert.DoesNotContain("$pc", js, StringComparison.Ordinal);
        Assert.Equal(0, translation.UnresolvedStackSlots);
        if (shape is "localAddress" or "constantPath")
        {
            Assert.Equal(1, translation.Revisited);
            Assert.DoesNotContain("CreateReference(", js);
            Assert.DoesNotContain("if (", js);
            Assert.Equal(0, translation.Locals);
        }
        if (shape == "deep") Assert.Contains("snapshot: depth limit", translation.Decisions);
        if (shape == "shared") Assert.Equal(1, js.Split("merged = 10;").Length - 1);
        if (shape == "wideRange") Assert.Equal(3, js.Split("case ").Length - 1);
        if (shape == "loopExits") Assert.Contains("break;", js, StringComparison.Ordinal);
        if (shape == "localDeadFault") Assert.DoesNotContain("let ", js, StringComparison.Ordinal);
        if (shape == "sharedGuard")
        {
            Assert.DoesNotContain("break $b", js, StringComparison.Ordinal);
            Assert.Equal(1, js.Split("return 10;").Length - 1);
        }
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(dir);
        var path = Path.Combine(dir, "run.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        int[] inputs = shape switch
        {
            "wrappedTable" => [5, 0, -2, 1, 2, int.MaxValue, int.MinValue, int.MinValue + 1],
            "loopExits" => [5, 0, -2, 1, 2, 3],
            "unsignedRange" or "wideRange" => [5, 0, -2, 1, 2, -1, -3, 99, 100, 150, 151],
            _ => [5, 0, -2, 1, 2]
        };
        await File.WriteAllTextAsync(path, $$"""
            import { Run } from "./flow.mjs";
            const inputs = {{System.Text.Json.JsonSerializer.Serialize(inputs)}};
            process.stdout.write(inputs.map(x => {
              try { return Run(x); }
              catch (error) {
                if (x !== 0 || "{{shape}}" !== "localDeadFault") throw error;
                return error.name;
              }
            }).join(","));
            """, cancellation);
        var node = await NodeHostClient.RunFileAsync(path, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal(values, node.Stdout);
    }

    [Theory]
    [InlineData("localAddress")]
    [InlineData("localInitial")]
    [InlineData("constantPath")]
    [InlineData("irreducible")]
    [InlineData("sharedGuard")]
    public void TranslationIsRepeatableAndPreservesVerifiedOperands(string shape)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Analysis", b =>
        {
            var sig = b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32());
            var locals = b.AddStandaloneSignature([0x07, 0x01, 0x08]);
            b.AddStaticClass("", "Analysis", [new("Run", sig, Body: enc => EmitBody(enc, shape),
                LocalSignature: locals)], modulePath: "analysis.mjs");
        });
        var diagnostics = new List<Diagnostics.Diagnostic>();
        using var pipeline = new StructuredMethodPipeline(set);
        var formatter = new TypeNameFormatter(set);
        var scope = new IrBuilder.LoweringScope(new ExternalMembers(formatter, diagnostics),
            new Dictionary<(int, int), Modules.ModuleRecord>(), Bindings.BindingTable.Default, diagnostics);
        var method = IrBuilder.BuildInScope(set, null, set.Main, set.Main.Metadata.MethodDefinitions.Single(),
            formatter, scope, pipeline);
        Assert.Empty(diagnostics);
        Assert.NotNull(method);
        var original = method.Format();
        var first = pipeline.Run(method, null, null);
        Assert.Throws<StructuredMethodPipeline.TranslationFailure>(() => pipeline.Run(method, null, null));
        Assert.Single(pipeline.Translations);
        var second = pipeline.Preview(method);
        Assert.Equal(original, method.Format());
        Assert.Equal(first.Describe(), second.Describe());
        Assert.NotSame(first.Body, second.Body);
        Assert.Equal(first.Decisions, second.Decisions);
        Assert.Equal(first.Rewrites, second.Rewrites);
        Assert.All(pipeline.Translations, translation =>
        {
            Assert.Equal("ILSpy", translation.Provider);
            Assert.Contains("ILSpyStatements", translation.CompletedStages);
            Assert.DoesNotContain("RecoverFlow", translation.CompletedStages);
            Assert.Equal(shape != "irreducible", translation.Structured);
        });
        Assert.Equal(first.Locals.Select(v => (v.Name, v.StoreCount, v.LoadCount, v.AddressCount)),
            second.Locals.Select(v => (v.Name, v.StoreCount, v.LoadCount, v.AddressCount)));
        Assert.Equal(method.FormatStructure(), first.Describe());
    }

    private static void EmitBody(InstructionEncoder enc, string shape)
    {
        var a = enc.DefineLabel();
        var b = enc.DefineLabel();
        if (shape == "constantPath")
        {
            enc.LoadConstantI4(0);
            enc.Branch(ILOpCode.Brtrue_s, a);
            enc.LoadArgument(0);
            enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(a);
            enc.LoadConstantI4(1);
            enc.LoadConstantI4(0);
            enc.OpCode(ILOpCode.Div);
            enc.OpCode(ILOpCode.Ret);
            return;
        }
        if (shape == "localAddress")
        {
            enc.LoadLocalAddress(0);
            enc.LoadArgument(0);
            enc.LoadConstantI4(1);
            enc.OpCode(ILOpCode.Add);
            enc.OpCode(ILOpCode.Stind_i4);
            enc.LoadLocal(0);
            enc.OpCode(ILOpCode.Ret);
            return;
        }
        if (shape == "loopExits")
        {
            enc.MarkLabel(a);
            enc.LoadArgument(0);
            enc.LoadConstantI4(0);
            enc.Branch(ILOpCode.Ble_s, b);
            Decrement();
            enc.LoadArgument(0);
            enc.LoadConstantI4(3);
            enc.Branch(ILOpCode.Beq_s, a);
            enc.LoadArgument(0);
            enc.LoadConstantI4(1);
            enc.Branch(ILOpCode.Beq_s, b);
            Decrement();
            enc.Branch(ILOpCode.Br_s, a);
            enc.MarkLabel(b);
            enc.LoadArgument(0);
            enc.OpCode(ILOpCode.Ret);
            return;

            void Decrement()
            {
                enc.LoadArgument(0);
                enc.LoadConstantI4(1);
                enc.OpCode(ILOpCode.Sub);
                enc.StoreArgument(0);
            }
        }
        if (shape.StartsWith("local", StringComparison.Ordinal))
        {
            switch (shape)
            {
                case "localDeadFault":
                    enc.LoadConstantI4(12);
                    enc.LoadArgument(0);
                    enc.OpCode(ILOpCode.Div);
                    enc.StoreLocal(0);
                    enc.LoadArgument(0);
                    enc.OpCode(ILOpCode.Ret);
                    return;
                case "localCopy":
                case "localSnapshot":
                    enc.LoadArgument(0);
                    enc.StoreLocal(0);
                    if (shape == "localSnapshot")
                    {
                        enc.LoadConstantI4(42);
                        enc.StoreArgument(0);
                    }
                    break;
                case "localSplit":
                    enc.LoadArgument(0);
                    enc.LoadConstantI4(1);
                    enc.OpCode(ILOpCode.Add);
                    enc.StoreLocal(0);
                    DoubleLocal();
                    enc.StoreLocal(0);
                    break;
                case "localJoin":
                    enc.LoadArgument(0);
                    enc.Branch(ILOpCode.Brfalse_s, a);
                    enc.LoadConstantI4(7);
                    enc.StoreLocal(0);
                    enc.Branch(ILOpCode.Br_s, b);
                    enc.MarkLabel(a);
                    enc.LoadConstantI4(9);
                    enc.StoreLocal(0);
                    enc.MarkLabel(b);
                    break;
                case "localInitial":
                    // The first read sees initlocals on entry and the previous
                    // iteration's store on the back edge. Only the last store splits.
                    enc.MarkLabel(a);
                    enc.LoadLocal(0);
                    enc.LoadConstantI4(1);
                    enc.OpCode(ILOpCode.Add);
                    enc.StoreLocal(0);
                    enc.LoadArgument(0);
                    enc.LoadConstantI4(1);
                    enc.OpCode(ILOpCode.Sub);
                    enc.OpCode(ILOpCode.Dup);
                    enc.StoreArgument(0);
                    enc.LoadConstantI4(0);
                    enc.Branch(ILOpCode.Bgt_s, a);
                    DoubleLocal();
                    enc.StoreLocal(0);
                    break;
                default: throw new ArgumentException(shape);
            }
            DoubleLocal();
            enc.OpCode(ILOpCode.Ret);
            return;

            void DoubleLocal()
            {
                enc.LoadLocal(0);
                enc.LoadLocal(0);
                enc.OpCode(ILOpCode.Add);
            }
        }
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
        if (shape is "unsignedRange" or "wideRange")
        {
            // (uint)(x + 2) <= 1 selects -2 and -1. The wider variant
            // (uint)(x - 100) <= 50 should stay a range check.
            var c = enc.DefineLabel();
            enc.LoadArgument(0);
            enc.LoadConstantI4(shape == "wideRange" ? 100 : 2);
            enc.OpCode(shape == "wideRange" ? ILOpCode.Sub : ILOpCode.Add);
            enc.LoadConstantI4(shape == "wideRange" ? 50 : 1);
            enc.Branch(ILOpCode.Ble_un_s, a);
            enc.LoadArgument(0);
            enc.LoadConstantI4(2);
            enc.Branch(ILOpCode.Beq_s, b);
            enc.LoadArgument(0);
            enc.LoadConstantI4(5);
            enc.Branch(ILOpCode.Beq_s, c);
            enc.LoadConstantI4(13);
            enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(a);
            enc.LoadConstantI4(17);
            enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(b);
            enc.LoadConstantI4(19);
            enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(c);
            enc.LoadConstantI4(11);
            enc.OpCode(ILOpCode.Ret);
            return;
        }
        if (shape == "wrappedTable")
        {
            var c = enc.DefineLabel();
            enc.LoadArgument(0);
            enc.LoadConstantI4(int.MaxValue);
            enc.OpCode(ILOpCode.Sub);
            var table = enc.Switch(3);
            table.Branch(a);
            table.Branch(b);
            table.Branch(c);
            enc.LoadConstantI4(30);
            enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(a);
            enc.LoadConstantI4(10);
            enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(b);
            enc.LoadConstantI4(20);
            enc.OpCode(ILOpCode.Ret);
            enc.MarkLabel(c);
            enc.LoadConstantI4(21);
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
