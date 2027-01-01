using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class AdoptionTests : TranslationTest
{
    private static readonly Lazy<CompilationResult> Readable = new(() =>
    {
        var file = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            "../../../../corpus/readable-structures/ReadableStructures.cs"));
        var result = Compile(File.ReadAllText(file));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result;
    });

    private static FunctionDeclaration Function(string name) => new Parser().ParseModule(
        Readable.Value.Files.Single(f => f.RelativePath == "readable-structures.js").Content)
        .Body.Select(n => n is ExportNamedDeclaration e ? e.Declaration : n)
        .OfType<FunctionDeclaration>().Single(f => f.Id?.Name == name);

    [Fact]
    public void OnlyGuardedReadsAndTheCachedSnapshotLoseTheirNullChecks()
    {
        var label = Function("ReadLabel");
        var condition = Assert.Single(Nodes(label).OfType<ConditionalExpression>());
        Assert.Single(Calls(condition.Consequent, "ReadText"));
        Assert.IsType<MemberExpression>(condition.Alternate);
        Assert.Empty(Calls(label, "EnsureNotNull"));
        var cached = Function("CachedMethod");
        var snapshot = Assert.Single(Nodes(cached).OfType<VariableDeclarator>(),
            v => v.Init is AssignmentExpression { Operator: Operator.NullishCoalescingAssignment });
        Assert.Equal(2, Calls(cached, Assert.IsType<Identifier>(snapshot.Id).Name).Count());
        Assert.Empty(Calls(cached, "EnsureNotNull"));
        Assert.NotEmpty(Calls(Function("NullReceiver"), "EnsureNotNull"));
    }

    [Fact]
    public void FieldReadsAvoidCopiesWhileValueArgumentsRemainIsolated()
    {
        var body = Function("ParameterCopy");
        var call = Assert.Single(Calls(body, "UpdateParameter"));
        Assert.Single(Calls((Node)call.Arguments[0], "Clone"));
        Assert.Equal(2, Calls(body, "Clone").Count());
        Assert.DoesNotContain(Calls(body, "Clone"), c => c.Arguments[0] is CallExpression { Callee: Identifier { Name: "Clone" } });
        var nested = Function("NestedCopy");
        Assert.NotEmpty(Calls(nested, "Clone"));
        Assert.Empty(Calls(Assert.Single(Nodes(nested).OfType<ReturnStatement>()), "Clone"));
    }

    [Theory]
    [InlineData("SumArray", null)]
    [InlineData("SumUnsigned", null)]
    [InlineData("SumWide", "BigUint64Array")]
    [InlineData("SumSingles", "Float32Array")]
    public void FreshBuffersHaveOneIterationBindingAndNoIndexRead(string method, string? constructor)
    {
        var function = Function(method);
        var loop = Assert.Single(Nodes(function).OfType<ForOfStatement>());
        var item = Assert.IsType<VariableDeclaration>(loop.Left);
        Assert.Equal(VariableDeclarationKind.Const, item.Kind);
        if (constructor == null)
            Assert.Equal(2, Assert.IsType<ArrayExpression>(loop.Right).Elements.Count);
        else Assert.Contains(Nodes(loop.Right), n => n is Identifier id && id.Name == constructor);
        Assert.Empty(Calls(loop.Body, "GetArrayElement"));
        var translation = Assert.Single(Readable.Value.MethodTranslations, t => t.Method.Contains(" " + method + "(", StringComparison.Ordinal));
        Assert.Equal(1, translation.IterationBindings);
        Assert.Equal(0, translation.Spills);
    }

    [Fact]
    public void EmptyLiteralNeedsNoAllocationOrLoop()
    {
        var result = Assert.IsType<ReturnStatement>(Assert.Single(Function("SumEmpty").Body.Body));
        Assert.Equal(0, Assert.IsType<NumericLiteral>(result.Argument).Value);
    }

    [Fact]
    public void UsesTheActualBindingBodyForStringKeysAndConstantConcatenation()
    {
        var decision = Assert.Single(Nodes(Function("StringKey")).OfType<SwitchStatement>());
        Assert.Equal("value", Assert.IsType<Identifier>(decision.Discriminant).Name);
        Assert.Equal(["bat", "cat", "dog", "😀"], decision.Cases.Select(c => c.Test)
            .OfType<StringLiteral>().Select(c => c.Value).Order(StringComparer.Ordinal).ToArray());
        Assert.Single(decision.Cases, c => c.Test == null);
        Assert.Contains(Nodes(Function("Joined")), n => n is StringLiteral { Value: "ab" });
    }

    [Fact]
    public void HashPrefilterCannotReplaceAnExactKeyOrLoseItsEffect()
    {
        var method = Function("HashBucket");
        var record = Assert.Single(Calls(method, "Record"));
        var guard = Assert.Single(Nodes(method).OfType<IfStatement>(), n => Nodes(n.Test).Contains(record));
        var selection = Assert.Single(Nodes(method).OfType<SwitchStatement>());
        Assert.True(guard.Start < selection.Start);
        Assert.Equal(["one", "six", "two"], selection.Cases.Select(c => c.Test).OfType<StringLiteral>()
            .Select(t => t.Value).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void CustomEqualityIsNeverReplacedByOrdinalSwitch()
    {
        var directory = Directory.CreateTempSubdirectory("sharpjs-custom-string-");
        try
        {
            var dll = Path.Combine(directory.FullName, "Custom.dll");
            EmitAssembly(dll, """
                using SharpJs.Web;
                [Chunk("custom.js")]
                public static class Custom
                {
                    public static int Map(string key)
                    {
                        if (key == "x") return 1;
                        if (key == "y") return 2;
                        if (key == "z") return 3;
                        return 4;
                    }
                }
                """);
            using var set = AssemblySet.Open(dll, [directory.FullName, TestRuntime.Directory]);
            var result = ProducerFixture.Compile(set, new BindingTable([
                new BindingEntry("bool System.String::op_Equality(string, string)", "", "ordinal",
                    Kind: BindingKind.Inline, InlineTemplate: "__arg1.toLowerCase() === __arg2")]));
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var module = new Parser().ParseModule(result.Files.Single(f => f.RelativePath == "custom.js").Content);
            Assert.Empty(Nodes(module).OfType<SwitchStatement>());
            Assert.Equal(3, Nodes(module).OfType<MemberExpression>().Count(m => m.Property is Identifier { Name: "toLowerCase" }));
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void SingleOwnerFunctionsNestAndChainedStoresEvaluateOnce()
    {
        var method = Function("LocalScale");
        var inner = Assert.Single(method.Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Equal("Scale", inner.Id!.Name);
        Assert.Equal(2, Calls(method, "Scale").Count());
        var chain = Function("Chain");
        var write = Assert.Single(Nodes(chain).OfType<AssignmentExpression>(), a => a.Right is AssignmentExpression);
        Assert.Equal("left", Assert.IsType<Identifier>(write.Left).Name);
        Assert.Equal("right", Assert.IsType<Identifier>(((AssignmentExpression)write.Right).Left).Name);
        Assert.Single(Calls(chain, "Record"));
        Assert.Single(Calls(write, "Record"));
    }

    [Fact]
    public void MethodIdentitiesAndCaptureStorageRespectEscapes()
    {
        var immutable = Function("CapturedOffset");
        var nested = Assert.Single(immutable.Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Equal("AddOffset", nested.Id!.Name);
        Assert.Single(nested.Params);
        Assert.Contains(Nodes(nested.Body), n => n is Identifier { Name: "value" });
        Assert.Empty(Calls(immutable, "CreateReference"));
        var mutable = Function("MutableOffset");
        var increase = Assert.Single(mutable.Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Single(increase.Params);
        Assert.Empty(Calls(mutable, "CreateReference"));
        Assert.Equal(2, Calls(mutable, increase.Id!.Name).Count());
        Assert.All(Calls(mutable, increase.Id!.Name), call => Assert.Single(call.Arguments));
        var forward = Function("ForwardValue");
        var increment = Assert.Single(Calls(forward, "Increment"));
        Assert.Single(Calls(increment, "Record"));
        Assert.Empty(Calls(forward, "Relay"));
        var identity = Function("ForwardIdentity");
        var capture = Assert.Single(Calls(identity, "CreateDelegate"));
        Assert.Equal("BoundRelay", Assert.IsType<Identifier>(capture.Arguments[1]).Name);
        Assert.Single(Calls(identity, "BoundRelay"));
    }

    [Fact]
    public void TypeProofsApplyOnlyToTheTestedObjectAndTag()
    {
        var match = Function("MatchType");
        Assert.Single(Calls(match, "IsInstance"));
        Assert.Empty(Calls(match, "CastClass"));
        var condition = Assert.Single(Nodes(match).OfType<ConditionalExpression>());
        Assert.Equal("item", Assert.IsType<Identifier>(Assert.IsType<MemberExpression>(condition.Alternate).Object).Name);
        var negative = CompileAndEmit("""
            using SharpJs.Web;
            class A { public int N; }
            sealed class B : A { }
            sealed class C : A { }
            [Chunk("casts.js")]
            public static class Cases
            {
                private static int Read(A a, A b) =>
                    a is B ? ((B)b).N : a is C ? ((B)a).N : 0;
                public static int Test(bool b) => Read(b ? new B() : new C(), new A());
            }
            """, "casts.js");
        var module = new Parser().ParseModule(negative);
        var read = Assert.Single(module.Body.OfType<FunctionDeclaration>(), d => d.Id?.Name == "Read");
        Assert.Equal(["a", "b"], Calls(read, "CastClass").Select(c => Assert.IsType<Identifier>(c.Arguments[0]).Name)
            .Order(StringComparer.Ordinal));
    }

    [Fact]
    public void ProtectedLoopsDeclareCountersInTheirOwnTry()
    {
        var method = Function("ProtectedLoops");
        var region = Assert.Single(Nodes(method).OfType<TryStatement>());
        Assert.Equal(2, Nodes(region.Block).OfType<ForStatement>().Count());
        Assert.Empty(method.Body.ChildNodes.OfType<VariableDeclaration>());
        Assert.Single(Calls(region.Finalizer!, "Record"));
    }

    [Fact]
    public async Task TemplatesSnapshotDroppedThrowingAndReversedOperands()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("order.mjs")]
            public static class Order
            {
                private static int log;
                private static int Next(int n) { log = log * 10 + n; return n; }
                [Snippet("__arg2 * 10 + __arg1")] private static extern int Swap(int a, int b);
                [Snippet("__arg1")] private static extern int Ignore(int a, int b);
                public static int Reverse() { log = 0; return Swap(Next(1), Next(2)) * 100 + log; }
                public static int Drop(int n) { log = 0; return Ignore(Next(3), Next(4) / n); }
                public static int Log() => log;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Runner", _ => { }))!;
        result.WriteTo(directory);
        var file = Path.Combine(directory, "test.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, """
            import { Reverse, Drop, Log } from "./order.mjs";
            const trace = [Reverse(), Drop(1), Log()];
            try { Drop(0); } catch (error) { trace.push(error.name, Log()); }
            process.stdout.write(JSON.stringify(trace));
            """, token);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("[2112,3,34,\"System.DivideByZeroException\",34]", node.Stdout);
    }

    [Fact]
    public async Task NullableSwitchValueAndBooleanLogicUseManagedSemantics()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("nullable.js")]
            public static class NullableCases
            {
                public static int Switch(bool has, int number)
                {
                    int? n = has ? number : null;
                    return n switch { null => -1, 0 => 1, 2 => 3, _ => 4 };
                }
                public static int Value(bool has, int number)
                {
                    int? n = has ? number : null;
                    return n.Value;
                }
                public static bool ThreeValuedAnd(bool has, bool value)
                {
                    bool? b = has ? value : null;
                    return (b & true) == true;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Runner", _ => { }))!;
        result.WriteTo(directory);
        var file = Path.Combine(directory, "nullable.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, """
            import { Switch, Value, ThreeValuedAnd } from "./nullable.js";
            function capture(fn) {
              try { return fn(); }
              catch (error) { return error.name; }
            }
            process.stdout.write(JSON.stringify([
              Switch(false, 2),
              Switch(true, 0),
              Switch(true, 2),
              Switch(true, 5),
              capture(() => Value(false, 5)),
              Value(true, 5),
              ThreeValuedAnd(false, true),
              ThreeValuedAnd(true, true),
              ThreeValuedAnd(true, false)
            ]));
            """, token);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("[-1,1,3,4,\"System.InvalidOperationException\",5,false,true,false]", node.Stdout);
    }

    [Fact]
    public void OnlyClosedReferenceBoxesAreIdentityOperations()
    {
        var module = new Parser().ParseModule(CompileAndEmit("""
            using SharpJs.Web;
            [Chunk("boxing.js")]
            public static class Boxing
            {
                private static object AsObject<T>(T value) => value;
                public static bool IsMissing(string value) => AsObject(value) is null;
                public static bool IsZeroMissing(int value) => AsObject(value) is null;
            }
            """, "boxing.js"));
        var helpers = module.Body.OfType<FunctionDeclaration>().ToDictionary(f => f.Id!.Name);
        FunctionDeclaration Specialization(string name)
        {
            var export = Assert.Single(module.Body.OfType<ExportNamedDeclaration>()
                .Select(e => e.Declaration).OfType<FunctionDeclaration>(), f => f.Id!.Name == name);
            var call = Assert.Single(Nodes(export).OfType<CallExpression>());
            return helpers[Assert.IsType<Identifier>(call.Callee).Name];
        }
        var identity = Specialization("IsMissing");
        var returned = Assert.Single(Nodes(identity).OfType<ReturnStatement>());
        Assert.Equal(Assert.IsType<Identifier>(Assert.Single(identity.Params)).Name,
            Assert.IsType<Identifier>(returned.Argument).Name);
        var box = Assert.Single(Calls(Specialization("IsZeroMissing"), "Box"));
        Assert.True(Assert.IsType<BooleanLiteral>(box.Arguments[2]).Value);
    }
}
