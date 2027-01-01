using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using Ast = Acornima.Ast;

namespace SharpJs.Compiler.Tests;

public sealed class VariableAdoptionTests : TranslationTest
{
    private const string Source = """
        using SharpJs.Web;
        [Chunk("variables.js")]
        public static class Variables
        {
            public static int Named(int input)
            {
                int sum = 0;
                for (int index = 0; index < input; index++)
                    sum += index;
                return sum;
            }

            public static int Scoped(int input)
            {
                if (input > 0)
                {
                    int branchValue = input + 1;
                    while (branchValue < 5) branchValue++;
                    return branchValue;
                }
                int branchValue2 = input - 1;
                while (branchValue2 > -5) branchValue2--;
                return branchValue2;
            }

            public static int LocalWithCapture(int value)
            {
                int AddOffset(int n) => n + value;
                return AddOffset(3) + AddOffset(4);
            }

            public static int LocalWithoutCapture(int value)
            {
                int Scale(int n) => n * 3;
                return Scale(value) + Scale(value + 1);
            }

            public static int TwoCaptures(int left, int right)
            {
                int Combine(int n) => (n + left) * right;
                return Combine(3) + Combine(4);
            }

            public static int MutableCapture(int value)
            {
                int Increase(int amount) => value += amount;
                return Increase(1) * 10 + Increase(2);
            }

            public static int MultipleLocals(int value)
            {
                int Add(int n) => n + value;
                int Multiply(int n) => n * value;
                return Add(3) + Multiply(4);
            }

            public static int RecursiveLocal(int seed, int count)
            {
                int Step(int n) => n <= 0 ? seed : Step(n - 1) + 1;
                return Step(count);
            }

            public static int MutualLocal(int count, int seed)
            {
                int Even(int n) => n <= 0 ? seed : Odd(n - 1);
                int Odd(int n) => n <= 0 ? -seed : Even(n - 1);
                return Even(count);
            }

            public static int ForwardingLocal(int value)
            {
                int Add(int n) => n + value;
                int Forward(int n) => Add(n);
                return Forward(5);
            }

            public static int DelegateLocal(int value)
            {
                int Add(int n) => n + value;
                System.Func<int, int> callback = Add;
                return callback(3);
            }
        }
        """;

    private static CompilationResult WithSymbols()
    {
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        var path = Path.Combine(directory, "Variables.dll");
        EmitAssembly(path, true, Source);
        using var set = AssemblySet.Open(path, [directory, TestRuntime.Directory]);
        return SharpJsCompiler.Compile(set);
    }

    [Fact]
    public void UsesPdbNamesForOriginalLocalsWhenTheSlotAndOffsetAreUnambiguous()
    {
        var result = WithSymbols();
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "variables.js");
        var named = Function(module, "Named");
        Assert.Contains(Descendants(named), node => node is Identifier { Name: "sum" });
        Assert.Contains(Descendants(named), node => node is Identifier { Name: "index" });
    }

    [Fact]
    public void OnePdbSlotCanNameDisjointAndNestedLiveRanges()
    {
        var symbols = new SourceSymbols.MethodPoints([]);
        symbols.Locals.AddRange([(0, "left", 0, 9), (0, "right", 9, 17), (0, "conflict", 9, 17),
            (0, "inner", 11, 14), (1, "unrelated", 10, 13)]);
        Assert.Equal("left", AssignVariableNames.NameAt(symbols, 0, 8));
        Assert.Null(AssignVariableNames.NameAt(symbols, 0, 9));
        Assert.Equal("inner", AssignVariableNames.NameAt(symbols, 0, 11));
        Assert.Null(AssignVariableNames.NameAt(symbols, 0, 14));
        Assert.Null(AssignVariableNames.NameAt(symbols, 0, 17));
        symbols.Locals.RemoveAt(2);
        Assert.Equal("right", AssignVariableNames.NameAt(symbols, 0, 9));
    }

    [Fact]
    public void KeepsSeparateLexicalBindingsForBranchesAndLoops()
    {
        var result = WithSymbols();
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "variables.js");
        var scoped = Function(module, "Scoped");
        var names = Descendants(scoped).OfType<Identifier>().Select(static id => id.Name).ToArray();
        Assert.Contains("branchValue", names);
        Assert.Contains("branchValue2", names);
        var forLoop = Assert.Single(Descendants(Function(module, "Named")).OfType<ForStatement>());
        Assert.IsType<VariableDeclaration>(forLoop.Init);
    }

    [Fact]
    public void LiftsReadOnlyLocalFunctionAndKeepsCapturedArgument()
    {
        var result = WithSymbols();
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "variables.js");
        var outer = Function(module, "LocalWithCapture");
        var nested = Assert.Single(outer.Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Equal("AddOffset", nested.Id!.Name);
        Assert.Single(nested.Params);
        Assert.Contains(Descendants(nested.Body), node => node is Identifier { Name: "value" });
        Assert.Equal(2, Descendants(outer).OfType<CallExpression>().Count(call =>
            call.Callee is Identifier { Name: "AddOffset" }));
    }

    [Fact]
    public void IndependentCapturesReadTheirOwnFields()
    {
        var outer = Function(Parse(WithSymbols(), "variables.js"), "TwoCaptures");
        var nested = Assert.Single(outer.Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Single(nested.Params);
        var names = Descendants(nested.Body).OfType<Identifier>().Select(i => i.Name).ToArray();
        Assert.Contains("left", names);
        Assert.Contains("right", names);
        Assert.DoesNotContain("CreateReference", names);
    }

    [Fact]
    public void LiftsLocalFunctionWithoutCaptureAsTheOriginalName()
    {
        var result = WithSymbols();
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "variables.js");
        var outer = Function(module, "LocalWithoutCapture");
        var nested = Assert.Single(outer.Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Equal("Scale", nested.Id!.Name);
        Assert.Single(nested.Params);
    }

    [Fact]
    public void NestedMutableFunctionWritesTheOuterParameterWithoutAFrame()
    {
        var result = WithSymbols();
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "variables.js");
        var mutable = Function(module, "MutableCapture");
        var nested = Assert.Single(mutable.Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Equal("Increase", nested.Id!.Name);
        Assert.Single(nested.Params);
        Assert.Contains(Descendants(nested).OfType<AssignmentExpression>(),
            write => write.Left is Identifier { Name: "value" });
        Assert.DoesNotContain(Descendants(mutable).OfType<CallExpression>(), call =>
            call.Callee is Identifier { Name: "CreateReference" or "Clone" });
        var uses = Descendants(mutable).OfType<CallExpression>().Where(call =>
            call.Callee is Identifier { Name: "Increase" }).ToArray();
        Assert.Equal(2, uses.Length);
        Assert.All(uses, call => Assert.Single(call.Arguments));
    }

    [Fact]
    public void LiftsMultipleLocalFunctionsUnderTheSameOwner()
    {
        var result = WithSymbols();
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var outer = Function(Parse(result, "variables.js"), "MultipleLocals");
        var nested = outer.Body.ChildNodes.OfType<FunctionDeclaration>().ToArray();
        Assert.Equal(2, nested.Length);
        Assert.Contains(nested, function => function.Id?.Name == "Add");
        Assert.Contains(nested, function => function.Id?.Name == "Multiply");
        Assert.All(nested, function => Assert.Single(function.Params));
        Assert.DoesNotContain("CreateReference", Descendants(outer).OfType<Identifier>().Select(static id => id.Name));
    }

    [Fact]
    public void LiftsRecursiveAndMutuallyRecursiveLocalFunctions()
    {
        var result = WithSymbols();
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "variables.js");

        var recursive = Function(module, "RecursiveLocal");
        var step = Assert.Single(recursive.Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Equal("Step", step.Id!.Name);
        Assert.Single(step.Params);
        Assert.Contains(Descendants(step.Body), node => node is Identifier { Name: "seed" });
        Assert.Contains(Descendants(step.Body).OfType<CallExpression>(),
            call => call.Callee is Identifier { Name: "Step" });

        var mutual = Function(module, "MutualLocal");
        var names = mutual.Body.ChildNodes.OfType<FunctionDeclaration>().Select(static f => f.Id!.Name).ToArray();
        Assert.Contains("Even", names);
        Assert.Contains("Odd", names);
        Assert.All(mutual.Body.ChildNodes.OfType<FunctionDeclaration>(), function => Assert.Single(function.Params));
        Assert.DoesNotContain("CreateReference", Descendants(mutual).OfType<Identifier>().Select(static id => id.Name));
    }

    [Fact]
    public void LiftsForwardingLocalFunctionAndCallsUnobservedDelegateDirectly()
    {
        var result = WithSymbols();
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "variables.js");

        var forwarding = Function(module, "ForwardingLocal");
        var declarations = forwarding.Body.ChildNodes.OfType<FunctionDeclaration>().ToArray();
        Assert.Equal(2, declarations.Length);
        Assert.Contains(declarations, function => function.Id?.Name == "Add");
        Assert.Contains(declarations, function => function.Id?.Name == "Forward");
        var forward = Assert.Single(declarations, function => function.Id?.Name == "Forward");
        Assert.Contains(Descendants(forward.Body).OfType<CallExpression>(),
            call => call.Callee is Identifier { Name: "Add" });

        var delegated = Function(module, "DelegateLocal");
        Assert.Empty(delegated.Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Empty(Descendants(delegated).OfType<CallExpression>());
        Assert.Empty(Descendants(delegated).OfType<NewExpression>());
        Assert.True(Assert.Single(Descendants(delegated).OfType<ReturnStatement>()).Argument is
            BinaryExpression { Operator: Acornima.Operator.BitwiseOr, Right: NumericLiteral { Value: 0 },
                Left: BinaryExpression { Operator: Acornima.Operator.Addition,
                    Left: NumericLiteral { Value: 3 }, Right: Identifier { Name: "value" } } });
    }

    [Fact]
    public void SourceMapSwitchDoesNotChangeVariableNames()
    {
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Variables", _ => { }))!;
        var path = Path.Combine(directory, "Variables.dll");
        EmitAssembly(path, true, Source);
        using var set = AssemblySet.Open(path, [directory, TestRuntime.Directory]);
        var plain = SharpJsCompiler.Compile(set, sourceMap: false);
        Assert.True(plain.Success, string.Join("\n", plain.Diagnostics));
        var mapped = SharpJsCompiler.Compile(set, sourceMap: true);
        Assert.True(mapped.Success, string.Join("\n", mapped.Diagnostics));
        Assert.Equal(
            Descendants(Parse(plain, "variables.js")).OfType<Identifier>().Select(static id => id.Name),
            Descendants(Parse(mapped, "variables.js")).OfType<Identifier>().Select(static id => id.Name));
        Assert.Contains(mapped.Files, file => file.RelativePath == "variables.js.map");
        Assert.DoesNotContain("sourceMappingURL",
            Assert.Single(plain.Files, file => file.RelativePath == "variables.js").Content, StringComparison.Ordinal);
    }

    private static FunctionDeclaration Function(Acornima.Ast.Module module, string name) =>
        module.Body.OfType<Ast.ExportNamedDeclaration>().Select(static e => e.Declaration)
            .OfType<FunctionDeclaration>().Single(f => f.Id?.Name == name);

    private static IEnumerable<Node> Descendants(Node node)
    {
        foreach (var child in node.ChildNodes)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }
}
