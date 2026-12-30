using System.Reflection.Metadata;
using ICSharpCode.Decompiler.Util;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using Xunit;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Tests;

public sealed class ILAstExecutionTests
{
    [Fact]
    public void RecoveredSignaturesCloseBothOwnersInsideVectorsPointersAndReferences()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(folder.FullName, "Signatures.dll");
            Infrastructure.TranslationTest.EmitAssembly(path, """
                public unsafe class Holder<T> where T : unmanaged
                {
                    public static void Use<U>(ref T item, T[] vector, U[,] matrix, U* pointer,
                        System.Collections.Generic.List<T[]> arrays, dynamic value) where U : unmanaged { }
                }
                """);
            using var set = AssemblySet.Open(path, [folder.FullName, TestRuntime.Directory]);
            using var session = new ILAstSession(set, execution: true);
            var image = set.Main;
            var reader = image.Metadata;
            var method = Assert.Single(reader.MethodDefinitions, h => reader.StringComparer.Equals(reader.GetMethodDefinition(h).Name, "Use"));
            var function = session.BorrowInput(image, method).Tree.Function!;
            var formatter = new TypeNameFormatter(set);
            var args = new Instantiation([formatter.GetPrimitiveType(PrimitiveTypeCode.Int32)],
                [formatter.GetPrimitiveType(PrimitiveTypeCode.UInt64)]);
            var signature = new ILSpySignature(set, args);
            var types = function.Method!.Parameters.Select(p => p.Type).ToArray();
            var expected = reader.GetMethodDefinition(method).DecodeSignature(formatter, args);
            Assert.Equal(expected.ParameterTypes.Select(t => t.SignatureIdentity),
                types.Select(t => signature.Close(t).SignatureIdentity));
            var open = new ILSpySignature(set, Instantiation.Empty);
            Assert.Throws<StructuredMethodPipeline.TranslationFailure>(() => open.Close(types[0]));
            Assert.Throws<StructuredMethodPipeline.TranslationFailure>(() => open.Close(types[2]));
            Assert.Throws<StructuredMethodPipeline.TranslationFailure>(() =>
                signature.Close(ICSharpCode.Decompiler.TypeSystem.SpecialType.UnknownType));
        }
        finally { folder.Delete(true); }
    }

    [Fact]
    public void AnalysisAndBindingShareSitesAndSeparateMutableTreesAcrossInstantiations()
    {
        string path = typeof(SharpJsCompiler).Assembly.Location;
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set, execution: true);
        var image = set.Main;
        var method = image.Metadata.MethodDefinitions.First(h =>
            image.Metadata.GetMethodDefinition(h) is { RelativeVirtualAddress: not 0 } definition &&
            definition.GetGenericParameters().Count == 1 &&
            image.Metadata.GetTypeDefinition(definition.GetDeclaringType()).GetGenericParameters().Count == 0);
        var input = session.BorrowInput(image, method);
        Assert.NotNull(input.Tree.Function);
        Assert.Contains("ILInlining", input.Tree.CompletedStages);
        Assert.Same(input, session.BorrowInput(image, method));
        Assert.Same(input, session.TakeInput(image, method, new([], [new("int32", TypeSource.Other)])));
        var next = session.TakeInput(image, method, new([], [new("string", TypeSource.Other)]));
        Assert.NotNull(next.Tree.Function);
        Assert.NotSame(input.Tree.Function, next.Tree.Function);
        Assert.NotSame(input.Tree.Function.Body, next.Tree.Function.Body);
        Assert.Same(input.Sites, next.Sites);
        Assert.Same(input.Body, next.Body);
    }

    [Fact]
    public void ProductionReaderProcessesEveryImplementationInTheCompilerAssembly()
    {
        string path = typeof(SharpJsCompiler).Assembly.Location;
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set, execution: true);
        var metadata = set.Main.Metadata;
        int methods = 0;
        foreach (var handle in metadata.MethodDefinitions)
        {
            var definition = metadata.GetMethodDefinition(handle);
            if (definition.RelativeVirtualAddress == 0) continue;
            var result = session.Read(set.Main, handle, cancellationToken: TestContext.Current.CancellationToken);
            Assert.True(result.Failure == null, result.Failure == null ? null :
                $"{metadata.GetString(definition.Name)} {handle} {result.Format()}");
            Assert.NotNull(result.Function);
            Assert.Equal(handle, result.Function.Method!.MetadataToken);
            Assert.Contains("ILInlining", result.CompletedStages);
            if (!result.CompletedStages.Contains("BlockILTransform (LoopDetection)"))
            {
                Assert.Equal(["ILReader", "SplitVariables", "ILInlining", "DetectPinnedRegions", "EarlyExpressionTransforms"], result.CompletedStages.Take(5).ToArray());
                string[] expected = result.Recovery switch
                {
                    null => [],
                    { NeedsDefiniteAssignment: true } => ["RemoveDeadVariableInit", "HighLevelStatements"],
                    _ => ["HighLevelStatements"]
                };
                Assert.Equal(expected, result.CompletedStages.Skip(5).ToArray());
            }
            methods++;
        }
        Assert.True(methods > 1000, $"Only {methods} method bodies were read.");
        TestContext.Current.TestOutputHelper?.WriteLine($"{methods} production method bodies");
    }

    [Fact]
    public void IntrinsicBindingsAreIndependentOfTheVerificationStackDepth()
    {
        var shallow = Bind(0);
        var deep = Bind(13);
        var expected = shallow.Sites[42];
        var actual = deep.Sites[42];
        Assert.Equal(expected, actual);
        Assert.Equal([0, 1], deep.Arguments[actual[0]]);
        Assert.Equal([~0, 0], deep.Arguments[actual[1]]);
        Assert.Equal([~1, ~0], deep.Arguments[actual[2]]);
        Assert.Equal(StackType.Int32, actual[2].Representation);
        foreach (var type in typeof(BoundOperation).Assembly.GetTypes().Where(type =>
            type.IsSubclassOf(typeof(BoundOperation)) || type.IsSubclassOf(typeof(TransferKind))))
            Assert.DoesNotContain(type.GetProperties(), p => p.Name.Contains("Slot", StringComparison.Ordinal) ||
                typeof(IrOp).IsAssignableFrom(p.PropertyType) || typeof(IrTerminator).IsAssignableFrom(p.PropertyType));

        static BoundMethod Bind(int depth) => new(new IrMethod
        {
            DisplayName = "Arithmetic", JsName = "Arithmetic", IsInstance = false, IsConstructor = false,
            GenericParameterCount = 0, ReturnType = new("int32", TypeSource.Other),
            ReturnMarshal = new(ValueKind.Int32, "number"), Parameters = [], Locals = [], MaxStackSlots = depth + 3,
            Blocks = [new IrBlock(0, 42, [
                new IrBinary(depth + 2, StackType.Int32, IrBinaryOp.Sub, depth, depth + 1),
                new IrBinary(depth, StackType.Int32, IrBinaryOp.Mul, depth + 2, depth),
                new IrBinary(depth, StackType.Int32, IrBinaryOp.Add, depth, depth + 2)
            ], new IrReturn(depth)) { InstructionOffsets = [42, 42, 42] }]
        }, null);
    }

    [Fact]
    public void NestedSwitchPreservesTheExactLongKeyAndTheBlockResult()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Switch", b =>
        {
            var sig = b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32());
            b.AddStaticClass("", "Switch", [new("Run", sig, Body: enc =>
            {
                enc.LoadArgument(0);
                enc.OpCode(ILOpCode.Ret);
            })], modulePath: "switch.js");
        });
        using var session = new ILAstSession(set, execution: true);
        var handle = set.Main.Metadata.MethodDefinitions.Single();
        var verified = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
            handle, new TypeNameFormatter(set), Bindings.BindingTable.Default, []);
        Assert.NotNull(verified);
        var tree = session.Read(set.Main, handle, cancellationToken: TestContext.Current.CancellationToken);
        var root = tree.Function!;
        var ret = Assert.Single(root.Descendants.OfType<IL.Leave>());
        const long key = 9007199254740993L;
        var labels = new LongSet(key);
        var selection = new IL.SwitchInstruction(new IL.LdcI8(key));
        selection.SetResultType(root.ReturnType);
        selection.Sections.Add(new IL.SwitchSection { Labels = labels, Body = new IL.LdcI4(37) });
        selection.Sections.Add(new IL.SwitchSection { Labels = labels.Invert(), Body = new IL.LdcI4(41) });
        ret.Value = new IL.IfInstruction(ret.Value.Clone(), new IL.Block { FinalInstruction = selection }, new IL.LdcI4(11));
        var visitor = new ILAstTranslation(tree, new BoundMethod(verified, null), new BindingFacts(), null);
        var method = visitor.Translate();
        Assert.Contains("SwitchInstruction", visitor.Visited);
        Assert.Contains("SwitchSection", visitor.Visited);
        var outer = Assert.IsType<ConditionalValue>(Assert.Single(method.Blocks).Exit.Children.Single());
        var guarded = Assert.IsType<OrderedValue>(outer.WhenTrue);
        var inner = Assert.IsType<ConditionalValue>(guarded.Children[^1]);
        Assert.Equal(key, Assert.IsType<BoundLoadConst>(Assert.IsType<Instruction>(inner.Test.Children[1]).Operation).Value);
        Assert.Equal(37, Literal(inner.WhenTrue));
        Assert.Equal(41, Literal(inner.WhenFalse));
        Assert.Equal(11, Literal(outer.WhenFalse));

        static int Literal(ILInstruction value) =>
            Assert.IsType<int>(Assert.IsType<BoundLoadConst>(Assert.IsType<Instruction>(value).Operation).Value);
    }
}
