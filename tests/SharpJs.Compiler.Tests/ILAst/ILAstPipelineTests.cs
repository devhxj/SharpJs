using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using ICSharpCode.Decompiler.CSharp;
using ICSharpCode.Decompiler.IL;
using ICSharpCode.Decompiler.IL.Transforms;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using Ast = Acornima.Ast;

namespace SharpJs.Compiler.Tests;

public sealed class ILAstPipelineTests : TranslationTest
{
    private const string Source = """
        using System;
        using System.Collections.Generic;
        using System.Threading.Tasks;
        public static class Cases
        {
            public static int Combine(int left, int right) => (left + right) * 2;
            public static int Loop(int n)
            {
                int sum = 0;
                for (int i = 0; i < n; i++) sum += i;
                return sum;
            }
            public static bool Guard(int n) => n != 0 && 12 / n > 1;
            public static int Select(int n)
            {
                switch (n) { case 0: return 41; case 1: return 53; case 2: return 67; default: return -1; }
            }
            public static int Filter(Func<int> read, bool accept)
            {
                try { return read(); }
                catch (Exception ex) when (accept && ex.Message != null) { return -1; }
                finally { GC.KeepAlive(read); }
            }
            public static async Task<int> Suspend(int n) { await Task.Yield(); return n + 1; }
            public static IEnumerable<int> Enumerate(int n)
            {
                for (int i = 0; i < n; i++) yield return i;
            }
            public static Func<int, int> Closure(int n) => value => value + n;
            public static int Local(int n)
            {
                int Add(int value) => value + n;
                return Add(1) + Add(2);
            }
            public static T Identity<T>(T value) => value;
            public static int Update(ref int value) => ++value;
            public static Box Create(int value) => new Box(value);
        }
        public sealed class Box
        {
            public int Value;
            public Box(int value) { Value = value; }
        }
        """;

    [Fact]
    public void ReturnsLibraryOwnedNodesAndExecutesEveryStandardTransform()
    {
        WithSession((set, session) =>
        {
            var result = Read(set, session, "Combine");
            Assert.Equal("ICSharpCode.Decompiler", result.Function!.GetType().Assembly.GetName().Name);
            var stages = CSharpDecompiler.GetILTransforms().Select(Describe);
            Assert.Equal(new[] { "ILReader" }.Concat(stages).ToArray(), result.CompletedStages.ToArray());
            Assert.Contains("LoopDetection", ILAstPipeline.Stages);
            Assert.Contains("ConditionDetection", ILAstPipeline.Stages);
            Assert.Contains("StatementTransform", ILAstPipeline.Stages);
            Assert.Contains("AsyncAwaitDecompiler", ILAstPipeline.Stages);
            Assert.Contains("YieldReturnDecompiler", ILAstPipeline.Stages);
            Assert.Contains("LocalFunctionDecompiler", ILAstPipeline.Stages);
            Assert.Equal("AssignVariableNames", result.CompletedStages[^1]);
        });
    }

    [Fact]
    public void RawModeStopsAtTheLibraryReader()
    {
        WithSession((set, session) =>
        {
            var raw = Read(set, session, "Loop", raw: true);
            Assert.Equal(["ILReader"], raw.CompletedStages.ToArray());
            Assert.All(raw.Function!.Descendants.OfType<BlockContainer>(), c => Assert.Equal(ContainerKind.Normal, c.Kind));
            var structured = Read(set, session, "Loop");
            Assert.Contains(structured.Function!.Descendants.OfType<BlockContainer>(), c => c.Kind == ContainerKind.For);
            Assert.NotEqual(raw.Format(), structured.Format());
        });
    }

    [Theory]
    [InlineData("Guard", typeof(IfInstruction))]
    [InlineData("Select", typeof(SwitchInstruction))]
    [InlineData("Filter", typeof(TryCatch))]
    [InlineData("Filter", typeof(TryFinally))]
    [InlineData("Suspend", typeof(Await))]
    [InlineData("Enumerate", typeof(YieldReturn))]
    [InlineData("Closure", typeof(ILFunction))]
    [InlineData("Create", typeof(NewObj))]
    public void RecoversHighLevelStructures(string name, Type nodeType)
    {
        WithSession((set, session) =>
        {
            var result = Read(set, session, name);
            Assert.Contains(result.Function!.Body.Descendants, node => node.GetType() == nodeType);
        });
    }

    [Fact]
    public void VariablesRetainUseDefinitionIdentity()
    {
        WithSession((set, session) =>
        {
            var function = Read(set, session, "Loop").Function!;
            foreach (var variable in function.Variables)
            {
                Assert.Equal(variable.LoadCount, function.Descendants.OfType<LdLoc>().Count(n => ReferenceEquals(n.Variable, variable)));
                Assert.Equal(variable.StoreCount, function.Descendants.OfType<StLoc>().Count(n => ReferenceEquals(n.Variable, variable)) + (variable.UsesInitialValue ? 1 : 0));
                Assert.Equal(variable.AddressCount, function.Descendants.OfType<LdLoca>().Count(n => ReferenceEquals(n.Variable, variable)));
            }
            foreach (var node in function.Descendants)
                foreach (var child in node.Children) Assert.Same(node, child.Parent);
        });
    }

    [Fact]
    public void RecoversLocalFunctionDeclarationsAndCalls()
    {
        WithSession((set, session) =>
        {
            var function = Read(set, session, "Local").Function!;
            var local = Assert.Single(function.LocalFunctions);
            Assert.Equal(ILFunctionKind.LocalFunction, local.Kind);
            Assert.NotNull(local.Method);
            Assert.Contains("Add", local.Method.Name, StringComparison.Ordinal);
            Assert.Equal(2, function.Body.Descendants.OfType<ICSharpCode.Decompiler.IL.Call>().Count(call => call.Method.Name == "Add"));
        });
    }

    [Fact]
    public void ByRefAndGenericDefinitionsKeepTheirTypes()
    {
        WithSession((set, session) =>
        {
            var byRef = Read(set, session, "Update").Function!;
            Assert.NotNull(byRef.Method);
            Assert.Equal(ICSharpCode.Decompiler.TypeSystem.TypeKind.ByReference, byRef.Method.Parameters[0].Type.Kind);
            var generic = Read(set, session, "Identity").Function!;
            Assert.NotNull(generic.Method);
            Assert.Single(generic.Method.TypeParameters);
            Assert.Equal(ICSharpCode.Decompiler.TypeSystem.TypeKind.TypeParameter, generic.Method.ReturnType.Kind);
        });
    }

    [Fact]
    public void ReadingDoesNotExpandReachabilityRootsAndIsDeterministic()
    {
        WithSession((set, session) =>
        {
            var before = set.Assemblies.ToArray();
            var first = Read(set, session, "Suspend");
            Read(set, session, "Enumerate");
            Assert.Equal(first.Format(ranges: true), Read(set, session, "Suspend").Format(ranges: true));
            using var second = new ILAstSession(set);
            Assert.Equal(first.Format(ranges: true), Read(set, second, "Suspend").Format(ranges: true));
            Assert.Equal(before, set.Assemblies.ToArray());
        });
    }

    [Theory]
    [InlineData("Bad", nameof(InvalidExpression))]
    [InlineData("BadTarget", nameof(InvalidBranch))]
    public void InvalidCilDoesNotReturnATreeOrPoisonTheFollowingMethod(string method, string kind)
    {
        using var fixture = new MetadataFixture();
        using var set = AssemblySet.Open(fixture.WriteAssembly("InvalidCil", b =>
        {
            var signature = b.MethodSig(false, 0, r => r.Type().Int32());
            b.AddStaticClass("", "Cases", [
                new("Bad", signature, Body: e => { e.OpCode(ILOpCode.Pop); e.OpCode(ILOpCode.Ret); }),
                new("BadTarget", signature, Body: e => { e.OpCode(ILOpCode.Br_s); e.CodeBuilder.WriteByte(20); }),
                new("Good", signature, Body: e => { e.LoadConstantI4(7); e.OpCode(ILOpCode.Ret); })
            ]);
        }), [TestRuntime.Directory]);
        using var session = new ILAstSession(set);
        var bad = session.Read(set.Main, Find(set, method), cancellationToken: TestContext.Current.CancellationToken);
        Assert.Null(bad.Function);
        Assert.NotNull(bad.Failure);
        Assert.Equal("ILReader", bad.Failure.Stage);
        Assert.StartsWith(kind, bad.Failure.Reason, StringComparison.Ordinal);
        Assert.NotNull(bad.Failure.Offset);
        Assert.Contains("// failed ILReader", bad.Format(), StringComparison.Ordinal);
        Assert.NotNull(Read(set, session, "Good").Function);
        var diagnostics = new List<Compiler.Diagnostics.Diagnostic>();
        var verified = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), ModuleRecord>(), Find(set, method),
            new TypeNameFormatter(set), BindingTable.Default, diagnostics);
        Assert.Null(verified);
        Assert.Contains(diagnostics, d => d.Id == Compiler.Diagnostics.DiagnosticIds.InvalidIL);
    }

    [Fact]
    public void VerificationAndLibraryTreeAreBothPreserved()
    {
        WithSession((set, session) =>
        {
            var diagnostics = new List<Compiler.Diagnostics.Diagnostic>();
            var verified = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), ModuleRecord>(), Find(set, "Combine"),
                new TypeNameFormatter(set), BindingTable.Default, diagnostics);
            Assert.NotNull(verified);
            var tree = Read(set, session, "Combine");
            Assert.NotNull(tree.Function);
            Assert.Null(tree.Failure);
            Assert.Equal(verified.MethodHandle, tree.Method);
            Assert.Same(Instantiation.Empty, verified.Instantiation);
            Assert.Empty(diagnostics);
        });
    }

    [Fact]
    public void CancellationPropagatesAndTheSessionRemainsUsable()
    {
        WithSession((set, session) =>
        {
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();
            Assert.Throws<OperationCanceledException>(() => session.Read(set.Main, Find(set, "Combine"), cancellationToken: cancellation.Token));
            Assert.NotNull(Read(set, session, "Combine").Function);
        });
    }

    [Fact]
    public void DisposalIsIdempotentAndDoesNotDisposeTheCallersAssemblySet()
    {
        WithSession((set, session) =>
        {
            Read(set, session, "Loop");
            session.Dispose();
            session.Dispose();
            Assert.Throws<ObjectDisposedException>(() => session.Read(set.Main, Find(set, "Combine"), cancellationToken: TestContext.Current.CancellationToken));
            Assert.NotEmpty(set.Main.Metadata.MethodDefinitions);
            using var other = new ILAstSession(set);
            Assert.NotNull(Read(set, other, "Combine").Function);
        });
    }

    [Fact]
    public void RejectsAnImageOwnedByAnotherAssemblySet()
    {
        WithSession((set, session) =>
        {
            using var other = AssemblySet.Open(set.Main.Path, [TestRuntime.Directory]);
            Assert.Throws<ArgumentException>(() => session.Read(other.Main, Find(other, "Combine"), cancellationToken: TestContext.Current.CancellationToken));
        });
    }

    [Theory]
    [InlineData("valid")]
    [InlineData("missing")]
    [InlineData("mismatch")]
    [InlineData("malformed")]
    public void OptionalPortableSymbolsPreserveCilReading(string state)
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("NumericsAndObjects", _ => { });
        var corpus = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "corpus"));
        var original = Path.Combine(corpus, "numerics-and-objects", "bin", "Release", "net11.0", "NumericsAndObjects");
        File.Copy(original + ".dll", path, overwrite: true);
        var pdb = Path.ChangeExtension(path, ".pdb");
        if (state == "valid") File.Copy(original + ".pdb", pdb);
        if (state == "mismatch") File.Copy(Path.Combine(corpus, "exceptions", "bin", "Release", "net11.0", "Exceptions.pdb"), pdb);
        if (state == "malformed") File.WriteAllText(pdb, "invalid");
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set, symbols: true);
        var result = Read(set, session, "LoopSum", raw: true);
        if (state == "valid") Assert.Contains(result.Function!.Variables, v => v.Name == "acc");
        if (state == "malformed") Assert.Contains(result.Warnings, w => w.StartsWith("Portable PDB ignored", StringComparison.Ordinal));
        Assert.Equal(result.Format(), Read(set, session, "LoopSum", raw: true).Format());
    }

    [Theory]
    [InlineData("Shifted", new int[] { -12, -11, -9, -8 })]
    [InlineData("Sparse", new int[] { int.MinValue, -100, 0, 9, 50000, int.MaxValue })]
    public void ReferenceAndSharpJsRecoverIntegerSwitchLabels(string name, int[] expected)
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/readable-structures",
            "bin/Release/net11.0/ReadableStructures.dll"));
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set);
        var reference = Assert.Single(Read(set, session, name).Function!.Descendants.OfType<SwitchInstruction>());
        var fallback = reference.GetDefaultSection();
        var labels = reference.Sections.Where(section => section != fallback)
            .SelectMany(section => section.Labels.Values.Take(expected.Length + 1)).Select(key => (int)key).Order();
        Assert.Equal(expected, labels.ToArray());

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var script = Assert.Single(result.Files, file => file.RelativePath == "readable-structures.js").Content;
        var module = new Acornima.Parser().ParseModule(script);
        var function = module.Body.OfType<Ast.ExportNamedDeclaration>().Select(e => e.Declaration)
            .OfType<Ast.FunctionDeclaration>().Single(f => f.Id?.Name == name);
        var decision = Assert.Single(function.Body.ChildNodes.OfType<Ast.SwitchStatement>());
        Assert.Single(decision.Cases, arm => arm.Test is null);
        var actual = decision.Cases.Where(arm => arm.Test != null).Select(arm => arm.Test switch
        {
            Ast.NumericLiteral number => (int)number.Value,
            Ast.UnaryExpression { Operator: Operator.UnaryNegation, Argument: Ast.NumericLiteral number }
                => (int)-number.Value,
            _ => throw new InvalidOperationException("Expected a signed integer case label.")
        });
        Assert.Equal(expected, actual.Order().ToArray());
    }

    [Fact]
    public void ArrayLoopPreservesTheReferenceIterationAndKeepsObservableIndexes()
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/readable-structures",
            "bin/Release/net11.0/ReadableStructures.dll"));
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set);
        var reference = Read(set, session, "SumArray").Function!;
        var loop = Assert.Single(reference.Descendants.OfType<BlockContainer>(), b => b.Kind == ContainerKind.For);
        Assert.Single(loop.Descendants.OfType<LdLen>());
        Assert.Single(loop.Descendants.OfType<LdElema>());

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var script = Assert.Single(result.Files, file => file.RelativePath == "readable-structures.js").Content;
        var functions = new Acornima.Parser().ParseModule(script).Body.OfType<Ast.ExportNamedDeclaration>()
            .Select(e => e.Declaration).OfType<Ast.FunctionDeclaration>().ToDictionary(f => f.Id!.Name);
        var iteration = Assert.Single(functions["SumArray"].Body.ChildNodes.OfType<Ast.ForOfStatement>());
        var binding = Assert.IsType<Ast.VariableDeclaration>(iteration.Left);
        Assert.Equal(VariableDeclarationKind.Const, binding.Kind);
        var item = Assert.IsType<Ast.Identifier>(Assert.Single(binding.Declarations).Id);
        var source = Assert.IsType<Ast.ArrayExpression>(iteration.Right);
        Assert.Collection(source.Elements,
            first => Assert.Equal("first", Assert.IsType<Ast.Identifier>(first).Name),
            second => Assert.Equal("second", Assert.IsType<Ast.Identifier>(second).Name));
        Assert.DoesNotContain(Descendants(functions["SumArray"]).OfType<Ast.Identifier>(),
            id => id.Name == "Int32Array");
        Assert.Single(Descendants(iteration.Body).OfType<Ast.Identifier>(), id => id.Name == item.Name);
        var indexed = Assert.Single(functions["IndexedArray"].Body.ChildNodes.OfType<Ast.ForStatement>());
        var read = Assert.Single(Descendants(indexed.Body).OfType<Ast.MemberExpression>(), member => member.Computed);
        Assert.Equal("array", Assert.IsType<Ast.Identifier>(read.Object).Name);
        Assert.Equal("i", Assert.IsType<Ast.Identifier>(read.Property).Name);
        Assert.DoesNotContain(Descendants(indexed.Body).OfType<Ast.CallExpression>(),
            c => c.Callee is Ast.Identifier { Name: "GetArrayElement" });
    }

    [Fact]
    public void InvocationOnlyMethodGroupCallsDirectlyWhileEscapingGroupKeepsItsCache()
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/readable-structures",
            "bin/Release/net11.0/ReadableStructures.dll"));
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set);
        var reference = Read(set, session, "CachedMethod").Function!;
        Assert.Equal("Record", Assert.Single(reference.Descendants.OfType<LdFtn>()).Method.Name);

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var script = Assert.Single(result.Files, file => file.RelativePath == "readable-structures.js").Content;
        var module = new Acornima.Parser().ParseModule(script);
        var function = module.Body.OfType<Ast.ExportNamedDeclaration>()
            .Select(e => e.Declaration).OfType<Ast.FunctionDeclaration>().Single(f => f.Id?.Name == "CachedMethod");
        Assert.Empty(Descendants(function).OfType<Ast.VariableDeclarator>());
        Assert.Equal(["Record", "Record"], Descendants(function).OfType<Ast.CallExpression>()
            .Select(call => Assert.IsType<Ast.Identifier>(call.Callee).Name));

        // Replace 将委托发布到静态字段。此时外部可观察缓存身份和委托签名。
        var replace = module.Body.OfType<Ast.FunctionDeclaration>().Single(f => f.Id?.Name == "Replace");
        var cache = Assert.Single(Descendants(replace).OfType<Ast.AssignmentExpression>(),
            a => a.Operator == Operator.NullishCoalescingAssignment);
        Assert.IsType<Ast.MemberExpression>(cache.Left);
        var creation = Assert.IsType<Ast.CallExpression>(cache.Right);
        Assert.Equal("CreateDelegate", Assert.IsType<Ast.Identifier>(creation.Callee).Name);
        Assert.Equal(6, creation.Arguments.Count);
        Assert.IsType<Ast.NullLiteral>(creation.Arguments[0]);
        Assert.Equal("Observe", Assert.IsType<Ast.Identifier>(creation.Arguments[1]).Name);
        Assert.Equal("[ReadableStructures]ReadableStructures::Observe|0/0/1/void<int32>|",
            Assert.IsType<Ast.StringLiteral>(creation.Arguments[2]).Value);
        Assert.Equal("System.Action<System.Int32>", Assert.IsType<Ast.StringLiteral>(creation.Arguments[3]).Value);
        Assert.Equal(1, Assert.IsType<Ast.NumericLiteral>(creation.Arguments[4]).Value);
        Assert.Equal(1, Assert.IsType<Ast.NumericLiteral>(creation.Arguments[5]).Value);
        Assert.Empty(Descendants(creation).OfType<Ast.CallExpression>());
    }

    private static IEnumerable<Ast.Node> Descendants(Ast.Node node)
    {
        foreach (var child in node.ChildNodes)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }

    [Fact]
    public void ReferenceAndSharpJsGuardTheDelegateAndItsArgumentTogether()
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/readable-structures",
            "bin/Release/net11.0/ReadableStructures.dll"));
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set);
        var reference = Read(set, session, "Notify").Function!;
        var guarded = Assert.Single(reference.Descendants.OfType<NullableRewrap>());
        var invoke = Assert.IsType<CallVirt>(guarded.Argument);
        Assert.Equal("Invoke", invoke.Method.Name);
        var receiver = Assert.IsType<NullableUnwrap>(invoke.Arguments[0]);
        Assert.Equal("callback", Assert.IsType<LdLoc>(receiver.Argument).Variable.Name);
        Assert.Equal("Record", Assert.IsType<ICSharpCode.Decompiler.IL.Call>(invoke.Arguments[1]).Method.Name);

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var script = Assert.Single(result.Files, file => file.RelativePath == "readable-structures.js").Content;
        var module = new Acornima.Parser().ParseModule(script);
        var notify = module.Body.OfType<Ast.FunctionDeclaration>().Single(f => f.Id?.Name == "Notify");
        var effect = Assert.IsType<Ast.ExpressionStatement>(Assert.Single(notify.Body.ChildNodes), exactMatch: false);
        var chain = Assert.IsType<Ast.ChainExpression>(effect.Expression);
        var call = Assert.IsType<Ast.CallExpression>(chain.Expression);
        Assert.True(call.Optional);
        Assert.Equal("callback", Assert.IsType<Ast.Identifier>(call.Callee).Name);
        var argument = Assert.IsType<Ast.CallExpression>(Assert.Single(call.Arguments));
        Assert.Equal("Record", Assert.IsType<Ast.Identifier>(argument.Callee).Name);
    }

    [Fact]
    public void ReferenceAndSharpJsRecoverTheSameNullCoalescingOperands()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("Coalesce", _ => { });
        EmitAssembly(path, """
            using SharpJs.Web;
            [Chunk("choose.js")]
            public static class Cases
            {
                public static string Choose(string text) => text ?? "default";
            }
            """);
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set);
        var reference = Read(set, session, "Choose").Function!;
        var coalesce = Assert.Single(reference.Descendants.OfType<NullCoalescingInstruction>());
        Assert.Equal("text", Assert.IsType<LdLoc>(coalesce.ValueInst).Variable.Name);
        Assert.Equal("default", Assert.IsType<LdStr>(coalesce.FallbackInst).Value);

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        AssertScriptEqual("""
            export function Choose(text) {
              return text ?? "default";
            }

            """, Assert.Single(result.Files, file => file.RelativePath == "choose.js").Content);
    }

    [Fact]
    public void ReferenceAndSharpJsRecoverTheSameUtf16KeysAndLocalCalls()
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            "../../../../corpus/readable-structures/bin/Release/net11.0/ReadableStructures.dll"));
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = new Parser().ParseModule(result.Files.Single(f => f.RelativePath == "readable-structures.js").Content);
        Ast.FunctionDeclaration Function(string name) => module.Body.OfType<Ast.ExportNamedDeclaration>()
            .Select(e => e.Declaration).OfType<Ast.FunctionDeclaration>().Single(f => f.Id?.Name == name);
        var keys = Assert.Single(Read(set, session, "StringPartition").Function!.Descendants.OfType<StringToInt>());
        var selection = Assert.Single(Descendants(Function("StringPartition")).OfType<Ast.SwitchStatement>());
        Assert.Equal("value", Assert.IsType<Ast.Identifier>(Assert.IsType<Ast.LogicalExpression>(selection.Discriminant).Left).Name);
        Assert.Equal(keys.Map.Where(k => k.Key != null).Select(k => k.Key).Order(StringComparer.Ordinal),
            selection.Cases.Select(c => c.Test).OfType<Ast.StringLiteral>().Select(l => l.Value).Order(StringComparer.Ordinal));
        Assert.Single(selection.Cases, c => c.Test is Ast.NullLiteral);
        Assert.Single(selection.Cases, c => c.Test == null);
        var local = Assert.Single(Read(set, session, "LocalScale").Function!.LocalFunctions);
        var outer = Function("LocalScale");
        var nested = Assert.Single(outer.Body.ChildNodes.OfType<Ast.FunctionDeclaration>());
        Assert.Equal("Scale", nested.Id!.Name);
        Assert.StartsWith($"<LocalScale>g__{nested.Id.Name}|", local.Method!.Name, StringComparison.Ordinal);
        Assert.Equal(Find(set, local.Method.Name), (MethodDefinitionHandle)local.Method.MetadataToken);
        Assert.Equal(2, Descendants(outer).OfType<Ast.CallExpression>().Count(c =>
            c.Callee is Ast.Identifier id && id.Name == nested.Id.Name));
    }

    [Fact]
    public async Task NullableDispatchKeepsNullDistinctFromZero()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("NullableSwitch", _ => { });
        EmitAssembly(path, """
            using SharpJs.Web;
            [Chunk("nullable.js")]
            public static class Cases
            {
                public static int Select(bool has, int input)
                {
                    int? n = has ? input : null;
                    return n switch { null => 7, 0 => 3, 1 => 4, 2 => 5, _ => 9 };
                }
            }
            """);
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set);
        var tree = Read(set, session, "Select").Function!;
        Assert.Contains(tree.Descendants, n => n is SwitchInstruction or NullableUnwrap);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var script = Assert.Single(result.Files, f => f.RelativePath == "nullable.js").Content;
        Assert.DoesNotContain("$pc", script);
        var directory = Path.GetDirectoryName(path)!;
        result.WriteTo(directory);
        var runner = Path.Combine(directory, "test.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(runner, """
            import { Select } from "./nullable.js";
            process.stdout.write(JSON.stringify([Select(false, 0), ...[0,1,2,-1].map(i => Select(true,i))]));
            """, token);
        var node = await NodeHost.NodeHostClient.RunFileAsync(runner, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("[7,3,4,5,9]", node.Stdout);
    }

    private static string Describe(IILTransform transform) => transform is BlockILTransform block ? block.ToString() : transform.GetType().Name;

    [Theory]
    [InlineData("greetings/Greetings")]
    [InlineData("high-level/HighLevel")]
    [InlineData("suspension/Suspension")]
    [InlineData("m11-semantics/m11-semantics")]
    [InlineData("m12-types/m12-types")]
    [InlineData("m13-composition/m13-composition")]
    [InlineData("async-m12/async-m12")]
    [InlineData("ilspy-adoption/ILSpyAdoption")]
    [InlineData("readable-structures/ReadableStructures")]
    [InlineData("two-modules/TwoModules")]
    [InlineData("numerics-and-objects/NumericsAndObjects")]
    [InlineData("exceptions/Exceptions")]
    [InlineData("async-delegates-generics/AsyncDelegatesGenerics")]
    [InlineData("bcl-bindings/BclBindings")]
    [InlineData("bcl-interfaces/BclInterfaces")]
    [InlineData("extensions/Extensions")]
    [InlineData("scenario-boolean/scenario-boolean")]
    [InlineData("scenario-char/scenario-char")]
    [InlineData("scenario-conversions/scenario-conversions")]
    [InlineData("scenario-decimal/scenario-decimal")]
    [InlineData("scenario-float32/scenario-float32")]
    [InlineData("scenario-float64/scenario-float64")]
    [InlineData("scenario-int32/scenario-int32")]
    [InlineData("scenario-int64/scenario-int64")]
    [InlineData("scenario-slices/scenario-slices")]
    [InlineData("scenario-storage/scenario-storage")]
    [InlineData("scenario-uint64/scenario-uint64")]
    [InlineData("../conformance/il-reader/corpus/GraphCases/GraphCases")]
    [InlineData("../conformance/il-reader/corpus/SyntaxCases/SyntaxCases")]
    [InlineData("../conformance/il-reader/corpus/LegacyInterface/LegacyInterface", "netstandard2.0")]
    public void EveryCorpusMethodCompletesBothRawReadingAndTheFullPipeline(string input, string framework = "net11.0")
    {
        var corpus = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "corpus"));
        var path = Path.Combine(corpus, Path.GetDirectoryName(input)!, "bin", "Release", framework, Path.GetFileName(input) + ".dll");
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set, symbols: true);
        var count = 0;
        foreach (var method in set.Main.Metadata.MethodDefinitions)
        {
            if (set.Main.Metadata.GetMethodDefinition(method).RelativeVirtualAddress == 0) continue;
            var raw = session.Read(set.Main, method, raw: true, TestContext.Current.CancellationToken);
            Assert.True(raw.Failure is null, input + " " + method + " " + raw.Format());
            Assert.NotNull(raw.Function);
            Assert.Equal(["ILReader"], raw.CompletedStages.ToArray());
            var structured = session.Read(set.Main, method, cancellationToken: TestContext.Current.CancellationToken);
            Assert.True(structured.Failure is null, input + " " + method + " " + structured.Format());
            Assert.NotNull(structured.Function);
            Assert.Equal("AssignVariableNames", structured.CompletedStages[^1]);
            count++;
        }
        Assert.True(count > 0, input);
        if (File.Exists(Path.Combine(corpus, Path.GetDirectoryName(input)!, "case.txt")))
        {
            var compiled = SharpJsCompiler.Compile(set);
            Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
            Assert.NotEmpty(compiled.MethodTranslations);
            Assert.All(compiled.MethodTranslations, method =>
            {
                Assert.True(method.Structured, method.Method + " " + method.FallbackReason);
                Assert.Equal(ILAstPipeline.ExecutionProfile, method.Profile);
                Assert.Equal("ILSpy", method.Provider);
                Assert.Contains("ILFunction", method.VisitedNodes);
                Assert.DoesNotContain("RecoverFlow", method.CompletedStages);
            });
        }
    }

    [Fact]
    public void LowLevelPointerInstructionsCanBeReadWithoutDeclaringJavaScriptSupport()
    {
        using var fixture = new MetadataFixture();
        using var set = AssemblySet.Open(fixture.WriteAssembly("Pointer", b =>
        {
            b.AddStaticClass("", "Cases", [new("Run", b.MethodSig(false, 0, r => r.Type().Int32()), Body: e =>
            {
                e.LoadConstantI4(4);
                e.OpCode(ILOpCode.Localloc);
                e.OpCode(ILOpCode.Dup);
                e.LoadConstantI4(9);
                e.OpCode(ILOpCode.Stind_i4);
                e.OpCode(ILOpCode.Ldind_i4);
                e.OpCode(ILOpCode.Ret);
            })], addModuleAttr: false);
        }), [TestRuntime.Directory]);
        using var session = new ILAstSession(set);
        var raw = Read(set, session, "Run", raw: true);
        Assert.Contains(raw.Function!.Descendants, node => node is LocAlloc);
        Assert.NotNull(Read(set, session, "Run").Function);
    }

    [Fact]
    public void BodylessMethodsReturnAnExplicitFailure()
    {
        using var fixture = new MetadataFixture();
        using var set = AssemblySet.Open(fixture.WriteAssembly("Bodyless", b =>
            b.AddStaticClass("", "Cases", [new("Run", b.VoidMethodSig(false, 0))], addModuleAttr: false)), [TestRuntime.Directory]);
        using var session = new ILAstSession(set);
        var result = session.Read(set.Main, Find(set, "Run"), cancellationToken: TestContext.Current.CancellationToken);
        Assert.Null(result.Function);
        Assert.NotNull(result.Failure);
        Assert.Equal("Method has no CIL body.", result.Failure.Reason);
        Assert.Empty(result.CompletedStages);
    }

    private static MethodDefinitionHandle Find(AssemblySet set, string name) => set.Main.Metadata.MethodDefinitions
        .Single(h => set.Main.Metadata.GetString(set.Main.Metadata.GetMethodDefinition(h).Name) == name);

    private static ILAstMethodResult Read(AssemblySet set, ILAstSession session, string name, bool raw = false)
    {
        var result = session.Read(set.Main, Find(set, name), raw, TestContext.Current.CancellationToken);
        Assert.Null(result.Failure);
        Assert.NotNull(result.Function);
        return result;
    }

    private static void WithSession(Action<AssemblySet, ILAstSession> action)
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("Example", _ => { });
        EmitAssembly(path, Source);
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set);
        action(set, session);
    }
}
