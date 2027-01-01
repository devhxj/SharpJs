using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>
/// Executable checks for the transformations listed in ILAstMechanisms.tsv.
/// The differential scenarios in tests/corpus/ilspy-adoption/case.txt cover
/// runtime behavior. These tests bind each upstream theme to the actual
/// production compiler path and to explicit rejection diagnostics where the
/// current ILAst visitor cannot prove a JavaScript-safe lowering.
/// </summary>
public sealed class ILSpyAdoptionCasesTests : TranslationTest
{
    private static readonly Lazy<CompilationResult> Corpus = new(() =>
    {
        var dll = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            "../../../../corpus/ilspy-adoption/bin/Release/net11.0/ILSpyAdoption.dll"));
        using var set = AssemblySet.Open(dll, TestRuntime.SearchDirectories(dll));
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result;
    });

    private static Module Module(string path)
    {
        var file = Assert.Single(Corpus.Value.Files, f => f.RelativePath == path);
        return new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 }).ParseModule(file.Content, path);
    }

    private static FunctionDeclaration Function(string name) =>
        Assert.Single(Module("ilspy-adoption.js").Body.OfType<ExportNamedDeclaration>()
            .Select(static e => e.Declaration).OfType<FunctionDeclaration>(), f => f.Id?.Name == name);

    [Fact]
    public void EveryAdoptionMethodUsesTheLibraryTreeAndVisitedNodesAreRecorded()
    {
        var translations = Corpus.Value.MethodTranslations
            .Where(static t => t.Assembly == "ILSpyAdoption")
            .ToArray();
        Assert.NotEmpty(translations);
        Assert.All(translations, static t =>
        {
            Assert.True(t.Structured, t.Method + " " + t.FallbackReason);
            Assert.Equal("ILSpy", t.Provider);
            Assert.Contains("ILFunction", t.VisitedNodes);
            Assert.Contains("ILSpyStatements", t.CompletedStages);
            Assert.DoesNotContain("ReadBlocks", t.CompletedStages);
            Assert.DoesNotContain("RecoverFlow", t.CompletedStages);
        });
        var module = Assert.Single(Corpus.Value.Files, static f => f.RelativePath == "ilspy-adoption.js").Content;
        Assert.DoesNotContain("$pc", module, StringComparison.Ordinal);
        Assert.All(translations, t => Assert.Equal(0, t.UnresolvedStackSlots));
    }

    [Fact]
    public void SwitchInLoopAndNestedContinueRetainStructuredTransfers()
    {
        var loop = Function("SwitchInLoop");
        var selection = Assert.Single(Nodes(loop).OfType<SwitchStatement>());
        Assert.Contains(Nodes(selection), static n => n is ContinueStatement { Label: null });
        Assert.Contains(Nodes(selection), static n => n is BreakStatement { Label: null });
        Assert.Empty(Nodes(loop).OfType<LabeledStatement>());
        var nested = Function("NestedContinueSwitch");
        var outer = Assert.Single(Nodes(nested).OfType<ForStatement>());
        var inner = Assert.Single(Nodes(outer).OfType<SwitchStatement>());
        Assert.Contains(Nodes(inner), static n => n is ContinueStatement { Label: null });
        Assert.Contains(Nodes(inner), static n => n is ReturnStatement);
    }

    [Fact]
    public void ShortCircuitAndConditionalKeepPerArmEffects()
    {
        var nested = Function("NestedConditional");
        var conditional = Assert.Single(Nodes(nested).OfType<ConditionalExpression>());
        Assert.IsType<Identifier>(conditional.Test);
        Assert.Empty(Calls(conditional.Test, "Probe"));
        Assert.Single(Calls(conditional.Consequent, "Probe"));
        var guarded = Assert.Single(Nodes(conditional.Alternate).OfType<LogicalExpression>());
        Assert.Equal(Operator.LogicalAnd, guarded.Operator);
        Assert.Single(Calls(guarded.Left, "Probe"));
        Assert.Single(Calls(guarded.Right, "Probe"));
        var throwing = Assert.Single(Nodes(Function("ConditionalRightThrow")).OfType<ConditionalExpression>());
        Assert.Empty(Calls(throwing.Consequent, "DivideInt32"));
        Assert.Single(Calls(throwing.Alternate, "DivideInt32"));
    }

    [Fact]
    public void IntegerStringAndHashSwitchesKeepExactLabelsAndFallbacks()
    {
        var sparse = Function("SparseIntegerSwitch");
        var sparseSwitch = Assert.Single(Nodes(sparse).OfType<SwitchStatement>());
        Assert.Contains(sparseSwitch.Cases, static c => c.Test is null);
        var sparseKeys = sparseSwitch.Cases.Where(c => c.Test != null).Select(static c => c.Test).Select(static test => test switch
        {
            NumericLiteral number => (int)number.Value,
            UnaryExpression { Operator: Operator.UnaryNegation, Argument: NumericLiteral number } => (int)-number.Value,
            _ => throw new InvalidOperationException("Expected an integer switch label.")
        }).Order().ToArray();
        Assert.Equal([-2147483648, -100, 0, 9, 50000, 2147483647], sparseKeys);
        var shifted = Assert.Single(Nodes(Function("ShiftedIntegerSwitch")).OfType<SwitchStatement>());
        Assert.Contains(shifted.Cases, static c => c.Test is UnaryExpression { Operator: Operator.UnaryNegation });
        var text = Function("StringSwitch");
        Assert.Contains(Nodes(text).OfType<StringLiteral>(), static literal => literal.Value == "😀");
        Assert.NotEmpty(Nodes(text).OfType<SwitchStatement>());
        var hash = Function("HashBucket");
        Assert.NotEmpty(Calls(hash, "Record"));
        Assert.NotEmpty(Nodes(hash).OfType<IfStatement>());
    }

    [Fact]
    public void AddressesCopiesAndEvaluationOrderStayExplicit()
    {
        var alias = Function("Alias");
        Assert.Contains(Calls(alias, "CreateReference"), static c => true);
        var reset = Function("ResetAliased");
        Assert.Contains(Calls(reset, "Clone"), static c => true);
        var competing = Function("CompetingFailure");
        var conditional = Assert.Single(Nodes(competing).OfType<ConditionalExpression>());
        var call = Assert.Single(Calls(competing, "EnsureNotNull"));
        Assert.True(conditional.Start < call.Start);
        Assert.Contains(Calls(competing, "Record"), static c => true);
        var nested = Function("NestedCopy");
        Assert.True(Calls(nested, "Clone").Count() >= 2);
    }

    [Fact]
    public void InitializersIndexersAndDeconstructionKeepSetterAndWriteOrder()
    {
        var members = Nodes(Module("ilspy-adoption.js")).OfType<MethodDefinition>();
        IEnumerable<string> Operations(string method) =>
            Nodes(Assert.Single(members, m => m.Key is Identifier key && key.Name == method))
                .OfType<CallExpression>().Where(c => c.Callee is MemberExpression { Property: Identifier })
                .Select(c => ((Identifier)((MemberExpression)c.Callee).Property).Name);
        Assert.Equal(["set_First", "set_Second"], Operations("OrderedSetters")
            .Where(n => n.StartsWith("set_", StringComparison.Ordinal)));
        Assert.Equal(["Index", "get_Item", "set_Item", "get_Item", "get_Item"],
            Operations("SideEffectingIndex").Where(n => n.Contains("Item", StringComparison.Ordinal) || n == "Index"));
        var swap = Function("SwapValues");
        Assert.True(Nodes(swap).OfType<AssignmentExpression>().Count() >= 2);
    }

    [Fact]
    public void NullPropagationDistinguishesGuardPositionsAndArguments()
    {
        var read = Assert.Single(Module("ilspy-adoption.js").Body.OfType<FunctionDeclaration>(), f => f.Id?.Name == "ReadLabel");
        Assert.Single(Calls(read, "Record"));
        var fallback = Assert.Single(Nodes(read).OfType<LogicalExpression>());
        Assert.IsType<ChainExpression>(fallback.Left);
        Assert.IsType<NullLiteral>(fallback.Right);
        var field = Function("OptionalField");
        Assert.NotEmpty(Nodes(field).OfType<ConditionalExpression>());
        var fieldRead = Assert.Single(Module("ilspy-adoption.js").Body.OfType<FunctionDeclaration>(), f => f.Id?.Name == "PickInt");
        Assert.Single(Nodes(fieldRead).OfType<ChainExpression>());
        var optional = Function("OptionalArgument");
        var argument = Assert.Single(Nodes(optional).OfType<ChainExpression>());
        Assert.Single(Calls(optional, "Record"));
        Assert.Single(Calls(optional, "DivideInt32"));
        Assert.Single(Calls(argument, "Record"));
        Assert.Single(Calls(argument, "DivideInt32"));
    }

    [Fact]
    public void ExceptionFiltersFinallyAndForeachTransfersRemainExplicit()
    {
        var resource = Assert.Single(Corpus.Value.MethodTranslations, t => t.Method.Contains(" DisposeEarly("));
        Assert.Contains("using: non-null resource", resource.Decisions);
        Assert.Single(Nodes(Function("DisposeEarly")).OfType<TryStatement>(), t => t.Finalizer != null);
        var filter = Function("ExceptionFilterTrace");
        Assert.NotEmpty(Nodes(filter).OfType<TryStatement>());
        var cleanup = Function("ThrowInFinally");
        Assert.NotEmpty(Nodes(cleanup).OfType<TryStatement>());
        var loop = Function("ContinueInCatchInForeach");
        Assert.NotEmpty(Nodes(loop).OfType<ForStatement>());
        Assert.NotEmpty(Nodes(loop).OfType<TryStatement>());
        Assert.NotEmpty(Nodes(loop).OfType<ContinueStatement>());
    }

    [Fact]
    public void CapturesDelegatesAndArrayIterationKeepIdentityBoundaries()
    {
        var captures = Function("Captures");
        Assert.Empty(Calls(captures, "CreateReference"));
        var locals = captures.Body.ChildNodes.OfType<FunctionDeclaration>().ToArray();
        Assert.Equal(2, locals.Length);
        var increment = Assert.Single(locals, f => f.Params.Count == 1);
        var read = Assert.Single(locals, f => f.Params.Count == 0);
        Assert.Equal(2, Calls(captures, increment.Id!.Name).Count());
        Assert.Empty(Assert.Single(Calls(captures, read.Id!.Name)).Arguments);
        Assert.Contains(Nodes(increment), n => n is AssignmentExpression { Left: Identifier { Name: "value" } });
        var iteration = Function("IterationCaptures");
        Assert.Single(Calls(iteration, "BindDelegate"));
        var delegates = Function("DelegateCalls");
        Assert.Empty(Calls(delegates, "CreateDelegate"));
        Assert.Equal(2, MemberCalls(delegates, "Add").Count());
        Assert.Single(Calls(delegates, "IncrementValue"));
        var virtualCall = Function("VirtualDelegate");
        Assert.Contains(Calls(virtualCall, "CreateDelegate"), static c => true);
        Assert.Contains(Nodes(virtualCall).OfType<CallExpression>(), static c =>
            c.Callee is Identifier { Name: "callback" } || c.Callee is MemberExpression);
        var multicast = Function("Multicast");
        Assert.NotEmpty(Calls(multicast, "CreateDelegate"));
        var array = Function("ForeachArray");
        Assert.Contains(Nodes(array).OfType<ForOfStatement>(), static _ => true);
    }

    [Fact]
    public void AsyncAndNamingKeepProtocolSitesWithoutSyntheticDispatch()
    {
        var async = Assert.Single(Corpus.Value.MethodTranslations,
            static m => m.Assembly == "ILSpyAdoption" && m.Method.Contains("<AsyncStack>", StringComparison.Ordinal) && m.Method.Contains("MoveNext(", StringComparison.Ordinal));
        Assert.Equal("ILSpy", async.Provider);
        Assert.Contains(async.Protocols, static p => p.Kind == "await.suspend");
        Assert.DoesNotContain("$pc", Assert.Single(Corpus.Value.Files,
            static f => f.RelativePath == "ilspy-adoption.js").Content, StringComparison.Ordinal);
        var repeated = Assert.Single(Corpus.Value.MethodTranslations, t => t.Method.Contains("<RepeatAwait>") && t.Method.Contains("MoveNext("));
        Assert.Contains("await: loop with separate initial and resume edges", repeated.Decisions);
        var restore = Assert.Single(repeated.Protocols, p => p.Kind == "await.restore");
        Assert.Contains(repeated.Protocols, p => p.Kind == "await.resume" && p.Target == restore.Block);
        Assert.Contains(repeated.Protocols, p => p.Kind == "await.result" && p.Block == restore.Target);
        var scopes = Function("SourceScopes");
        var loop = Assert.Single(Nodes(scopes).OfType<ForStatement>());
        Assert.Single(Calls(Assert.Single(Nodes(loop).OfType<IfStatement>()).Consequent, "Record"));
        Assert.Single(Nodes(scopes).OfType<ReturnStatement>());
    }

    [Fact]
    public async Task LiftedUserOperatorPreservesNullableStorageAndSideEffects()
    {
        var result = Compile("""
            using SharpJs.Web;
            public struct Counter
            {
                public static int Calls;
                public static Counter operator +(Counter x, Counter y) { Calls++; return x; }
            }
            [Chunk("lift.mjs")]
            public static class Probe
            {
                public static int Count(bool present)
                {
                    Counter? value = present ? new Counter() : null;
                    return (value + value).HasValue ? Counter.Calls : 0;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Runner", _ => { }))!;
        result.WriteTo(directory);
        var file = Path.Combine(directory, "run-lift.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, """
            import { Count } from "./lift.mjs";
            process.stdout.write(JSON.stringify([Count(false), Count(true)]));
            """, token);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("[0,1]", node.Stdout);
    }

    [Fact]
    public async Task MonitorAndDynamicAdditionReachTheEmittedModule()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("probes.mjs")]
            public static class Probes
            {
                public static int Critical(object target) { lock (target) return 1; }
                public static object Add(dynamic x) => x + 1;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.MethodTranslations, t => t.VisitedNodes.Contains("DynamicBinaryOperatorInstruction"));
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Runner", _ => { }))!;
        result.WriteTo(directory);
        var file = Path.Combine(directory, "run-probes.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, """
            import { Critical, Add } from "./probes.mjs";
            process.stdout.write(JSON.stringify([Critical({}), Add(41), Add("a")]));
            """, token);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("""[1,42,"a1"]""", node.Stdout);
    }

    [Fact]
    public void UnsupportedBlockingWaitRejectsWithoutPartialFiles()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("unsupported.mjs")]
            public static class Probes
            {
                public static void Probe(System.Threading.Tasks.Task target) => target.Wait();
            }
            """);
        Assert.False(result.Success);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Severity == DiagnosticSeverity.Error &&
            d.Message.Contains("Wait", StringComparison.Ordinal));
    }
}
