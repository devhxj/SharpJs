using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using System.IO;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class StructuredMethodTests : TranslationTest
{
    [Fact]
    public void TranslationReportsFollowCompletedBodiesAcrossLocalFunctions()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("order.js")]
            public static class Order
            {
                public static int First(int x) => x + 1;
                public static int Second(int x)
                {
                    int Add(int y) => x + y;
                    return Add(3) - Add(7);
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "order.js").Content;
        Assert.Contains("export function Second(x) {\n  x |= 0;\n  function Add(y)", js);
        // Nested bodies finish before their owner, even when planning visited the local method first.
        Assert.Collection(result.MethodTranslations.Where(m => m.Assembly == "Example"),
            first => Assert.Contains(" First(", first.Method),
            local => Assert.Contains("<Second>g__Add", local.Method),
            second => Assert.Contains(" Second(", second.Method));
    }

    [Fact]
    public void AsyncEntryAndResumptionMatchCompleteModuleGoldens()
    {
        var directory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/async-delegates-generics"));
        var result = Compile(File.ReadAllText(Path.Combine(directory, "AsyncOrder.cs")));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = result.MethodTranslations.Where(m => m.Assembly == "Example").ToArray();
        Assert.Equal("ILSpy", Assert.Single(methods, m => m.Method.Contains(" Compute(", StringComparison.Ordinal)).Provider);
        var resume = Assert.Single(methods, m => m.Method.Contains(" MoveNext(", StringComparison.Ordinal));
        Assert.Equal("ILSpy", resume.Provider);
        Assert.Contains("TryCatch", resume.VisitedNodes);
        Assert.Contains(resume.Protocols, p => p.Kind == "await.suspend");
        Assert.True(resume.Structured, resume.FallbackReason);
        const string name = "async-order.js";
        var actual = Assert.Single(result.Files, f => f.RelativePath == name).Content;
        Assert.DoesNotContain("$pc", actual);
        Assert.All(methods, m => Assert.Equal(0, m.UnresolvedStackSlots));
        AssertScriptEqual(File.ReadAllText(Path.Combine(directory, "golden", name)), actual);
    }

    [Fact]
    public void EmitsReadableStructuresAsACompleteModuleGolden()
    {
        var directory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/readable-structures"));
        var result = Compile(File.ReadAllText(Path.Combine(directory, "ReadableStructures.cs")));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = result.MethodTranslations.Where(m => m.Assembly == "Example").ToArray();
        Assert.NotEmpty(methods);
        Assert.All(methods, m => Assert.True(m.Structured, m.Method + " " + m.FallbackReason));
        Assert.Contains(typeof(SharpJsCompiler).Assembly.GetReferencedAssemblies(), a => a.Name == "ICSharpCode.Decompiler");
        Assert.All(methods, m =>
        {
            Assert.Equal("ILSpy", m.Provider);
            Assert.Contains("ILFunction", m.VisitedNodes);
            Assert.Contains("ILSpyStatements", m.CompletedStages);
            Assert.DoesNotContain("ReadBlocks", m.CompletedStages);
            Assert.DoesNotContain("RecoverFlow", m.CompletedStages);
        });
        Assert.All(result.Files, file => Assert.DoesNotContain("ICSharpCode.Decompiler", file.Content));
        const string path = "readable-structures.js";
        var actual = Assert.Single(result.Files, f => f.RelativePath == path).Content;
        Assert.DoesNotContain("$pc", actual, StringComparison.Ordinal);
        Assert.All(methods, m => Assert.Equal(0, m.UnresolvedStackSlots));
        var expectedPath = Path.Combine(directory, "golden", path);
        AssertScriptEqual(File.ReadAllText(expectedPath), actual);
    }

    [Fact]
    public void ProductionVisitorPreservesSwitchAndLoopTransferTargets()
    {
        var directory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/readable-structures"));
        var result = Compile(File.ReadAllText(Path.Combine(directory, "ReadableStructures.cs")));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var method = Assert.Single(result.MethodTranslations, m => m.Method.Contains(" SwitchInLoop(", StringComparison.Ordinal));
        Assert.Equal("ILSpy", method.Provider);
        Assert.Contains("SwitchInstruction", method.VisitedNodes);
        Assert.Contains("Branch", method.VisitedNodes);
        Assert.Contains("Leave", method.VisitedNodes);
        var js = Assert.Single(result.Files, file => file.RelativePath == "readable-structures.js").Content;
        var module = new Acornima.Parser().ParseModule(js);
        var export = Assert.Single(module.Body.OfType<Acornima.Ast.ExportNamedDeclaration>(),
            e => e.Declaration is Acornima.Ast.FunctionDeclaration { Id.Name: "SwitchInLoop" });
        var nodes = Descendants(export).ToArray();
        var loop = Assert.Single(nodes.OfType<Acornima.Ast.WhileStatement>());
        var selection = Assert.Single(Descendants(loop).OfType<Acornima.Ast.SwitchStatement>());
        Assert.Contains(Descendants(selection), n => n is Acornima.Ast.ContinueStatement { Label: null });
        Assert.Contains(Descendants(selection), n => n is Acornima.Ast.BreakStatement { Label: null });
        Assert.Empty(nodes.OfType<Acornima.Ast.LabeledStatement>());
        var counted = Assert.Single(module.Body.OfType<Acornima.Ast.ExportNamedDeclaration>(),
            e => e.Declaration is Acornima.Ast.FunctionDeclaration { Id.Name: "SwitchWithStep" });
        var forLoop = Assert.Single(Descendants(counted).OfType<Acornima.Ast.ForStatement>());
        Assert.IsType<Acornima.Ast.UpdateExpression>(forLoop.Update);
        var body = Assert.IsAssignableFrom<Acornima.Ast.BlockStatement>(forLoop.Body);
        Assert.IsType<Acornima.Ast.SwitchStatement>(body.Body[0]);
        Assert.Single(Descendants(body.Body[1]).OfType<Acornima.Ast.CallExpression>(),
            call => call.Callee is Acornima.Ast.Identifier { Name: "Record" });

        static IEnumerable<Acornima.Ast.Node> Descendants(Acornima.Ast.Node root)
        {
            foreach (var child in root.ChildNodes)
            {
                yield return child;
                foreach (var nested in Descendants(child)) yield return nested;
            }
        }
    }

    [Fact]
    public async Task OptionalDelegateFieldCapturesAValueWithoutBindingItsOwner()
    {
        var result = Compile("""
            using SharpJs.Web;
            public sealed class Holder
            {
                public System.Action<int> Callback;
            }
            [Chunk("callbacks.js")]
            public static class Callbacks
            {
                public static void Run(Holder holder, int value) => holder.Callback?.Invoke(value);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Runner", _ => { }))!;
        result.WriteTo(directory);
        var script = Path.Combine(directory, "run.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(script, """
            import { Run } from "./callbacks.js";
            const log = [];
            const holder = { get Callback() {
              log.push("get");
              return function (value) { log.push(this === undefined, value); };
            }};
            Run(holder, 42);
            Run({ Callback: null }, 1);
            Run({ Callback: undefined }, 2);
            try { Run(null, 3); } catch { log.push("null holder"); }
            try { Run({ Callback() { throw 4; } }, 5); } catch (error) { log.push(error); }
            process.stdout.write(JSON.stringify(log));
            """, token);
        var node = await NodeHostClient.RunFileAsync(script, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("""["get",true,42,"null holder",4]""", node.Stdout);
    }

    [Fact]
    public void RecoversConstructorCallAsExpression()
    {
        var source = """
            using SharpJs.Web;

            public sealed class Holder
            {
                public int Value;
                public Holder(int value) => Value = value;
            }

            [Chunk("construct.js")]
            public static class Factory
            {
                public static Holder Create(int value) => new Holder(value);
            }
            """;

        AssertScriptEqual("""
            import { RegisterType } from "./bcl/MetadataModule.js";

            class Holder {
              constructor(value) {
                RegisterType(this, ["Holder", "System.Object"], Holder.prototype, null);
                this.Value = value | 0;
              }
              Value = 0;
            }

            export function Create(value) {
              value |= 0;
              return new Holder(value);
            }

            """, CompileAndEmit(source, "construct.js"));
    }

    [Fact]
    public void KeepsMultiUseCallResultInOneTemporary()
    {
        var source = """
            using SharpJs.Web;
            using System;

            [Chunk("effects.js")]
            public static class Effects
            {
                public static int ReadTwice(Func<int> getValue)
                {
                    var value = getValue();
                    return value + value;
                }
            }
            """;

        AssertScriptEqual("""
            import { EnsureNotNull } from "./bcl/RuntimeModule.js";

            export function ReadTwice(getValue) {
              const value = EnsureNotNull(getValue)();
              return value + value | 0;
            }

            """, CompileAndEmit(source, "effects.js"));
    }

    [Fact]
    public void InlinesSingleAssignmentLocalIntoReturnExpression()
    {
        var source = """
            using SharpJs.Web;
            [Chunk("local.js")]
            public static class Local
            {
                public static int Combine(int left, int right)
                {
                    var value = left + right;
                    return value;
                }
            }
            """;
        AssertScriptEqual("""
            export function Combine(left, right) {
              left |= 0;
              right |= 0;
              return left + right | 0;
            }

            """, CompileAndEmit(source, "local.js"));
    }

    [Fact]
    public void RecoversArithmeticAndBoxingAsExpressions()
    {
        var source = """
            using SharpJs.Web;

            [Chunk("structured.js")]
            public static class Structured
            {
                public static int Combine(int left, int right) => (left + right) * 2;
                public static int BoxRoundTrip(int value) => (int)(object)value;
            }
            """;

        AssertScriptEqual("""
            import { Box, UnboxAny } from "./bcl/RuntimeModule.js";

            export function BoxRoundTrip(value) {
              value |= 0;
              return UnboxAny(Box("System.Int32", value, true), "System.Int32", true);
            }
            export function Combine(left, right) {
              left |= 0;
              right |= 0;
              return (left + right) * 2 | 0;
            }

            """, CompileAndEmit(source, "structured.js"));
    }
}
