using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class VerifiedSemanticsTests
{
    [Fact]
    public void SemanticViewProjectsBoundOperationsAndTransfersWithoutSlots()
    {
        var method = new IrMethod
        {
            DisplayName = "Probe", JsName = "Probe", IsInstance = false, IsConstructor = false,
            GenericParameterCount = 0, ReturnType = new("int32", TypeSource.Other),
            ReturnMarshal = new(ValueKind.Int32, "number"), Parameters = [], Locals = [], MaxStackSlots = 8,
            Blocks = [
                new IrBlock(0, 0, [
                    new IrLoadArg(3, StackType.Int32, 0, "left", false),
                    new IrLoadConst(7, StackType.Int32, 5)
                ], new IrBranchIf(7, true, 1, 2)) { InstructionOffsets = [0, 4], TerminatorOffset = 8 },
                new IrBlock(1, 10, [
                    new IrLoadArg(2, StackType.Int32, 1, "right", false)
                ], new IrReturn(2)) { InstructionOffsets = [10], TerminatorOffset = 12 },
                new IrBlock(2, 20, [], new IrReturn(null))
            ]
        };

        var semantics = VerifiedMethodSemantics.Read(method);
        Assert.Equal(3, semantics.BlockCount);
        Assert.True(semantics.TryGetBlock(0, out var entry));
        Assert.Equal(0, entry.Id);
        Assert.Equal(0, entry.StartOffset);
        Assert.Equal(2, entry.OperationCount);
        Assert.Equal(8, entry.TerminatorOffset);

        var operations = new List<BoundOperation>();
        foreach (var operation in entry.Operations) operations.Add(operation);
        Assert.Collection(operations,
            operation => Assert.Equal(new BoundLoadArg(StackType.Int32, 0, "left", false), operation),
            operation => Assert.Equal(new BoundLoadConst(StackType.Int32, 5), operation));
        Assert.Equal(operations[1], entry.OperationAt(1));

        var branch = entry.Transfer;
        Assert.Equal(VerifiedTransferKind.Branch, branch.Kind);
        Assert.True(branch.BranchWhenTrue);
        Assert.Equal(1, branch.TrueBlockId);
        Assert.Equal(2, branch.FalseBlockId);
        Assert.Equal(StackType.Int32, branch.ConditionType);

        Assert.True(semantics.TryGetBlock(1, out var returned));
        var valueReturn = returned.Transfer;
        Assert.Equal(VerifiedTransferKind.Return, valueReturn.Kind);
        Assert.True(valueReturn.HasValue);
        Assert.False(semantics.BlockStartsInRange(1, 11, 20));
        Assert.True(semantics.BlockStartsInRange(1, 10, 20));
        Assert.Equal([0, 1, 2], EnumerateIds(semantics));

        static int[] EnumerateIds(VerifiedMethodSemantics semantics)
        {
            var ids = new List<int>();
            foreach (var block in semantics.Blocks) ids.Add(block.Id);
            return [.. ids];
        }
    }

    [Fact]
    public void OnlyTheUnconditionalInputOfAConditionalTemplateMayMoveInsideIt()
    {
        var call = new Acornima.Parser().ParseExpression("read()");
        foreach (var source in new[] { "(__arg1 ?? null) !== null", "__arg1 ? 1 : 2", "typeof __arg1?.next === 'function'", "!!__arg1" })
        {
            Assert.True(InlineTemplate.TryParse(source, 1, out var template, out var error), error);
            Assert.False(template.NeedsSnapshot(1, 0));
            Assert.IsNotType<Acornima.Ast.CallExpression>(template.Expand([call]));
        }
        foreach (var source in new[] { "guard && __arg1", "guard ? __arg1 : null", "__arg1 ?? __arg1", "guard?.[__arg1]" })
        {
            Assert.True(InlineTemplate.TryParse(source, 1, out var template, out var error), error);
            Assert.True(template.NeedsSnapshot(1, 0));
        }
    }

    [Fact]
    public void InlineMemberReadsOnlyElideAnImmediatelyAvailablePlainField()
    {
        var parser = new Acornima.Parser();
        Assert.True(InlineTemplate.TryParse("__arg1.task", 1, out var read, out var error), error);
        Acornima.Ast.Expression Project(string fields) => read.Expand([parser.ParseExpression("({" + fields + "})")]);
        var task = Assert.IsType<Acornima.Ast.Identifier>(Project("task: work, arity: 1, key: 'k'"));
        Assert.Equal("work", task.Name);
        Assert.IsType<Acornima.Ast.ArrowFunctionExpression>(Project("task: () => work()"));
        foreach (var fields in new[]
        {
            "other: 1", "task: work, other: mark()", "task: work, ...extras",
            "[name]: 1, task: work", "get task() { return work; }", "task() { return this; }",
            "task: work, task: 0", "task: receiver.work", "__proto__: null, task: work"
        })
            Assert.IsType<Acornima.Ast.MemberExpression>(Project(fields));
        var local = new Acornima.Ast.Identifier("saved");
        Assert.Same(local, Assert.IsType<Acornima.Ast.MemberExpression>(read.Expand([local])).Object);
        Assert.True(InlineTemplate.TryParse("__arg1.bind(null, __arg2)", 2, out var bind, out error), error);
        Assert.False(bind.NeedsSnapshot(2, 0));
        Assert.True(bind.NeedsSnapshot(2, 1));
        foreach (var source in new[] { "__arg1(__arg2)", "__arg1.call(__arg2, __arg1)", "__arg2.bind(null, __arg1)" })
        {
            Assert.True(InlineTemplate.TryParse(source, 2, out var indirect, out error), error);
            Assert.True(indirect.NeedsSnapshot(2, 0));
        }
    }

    [Fact]
    public void InlineWritesToMembersKeepValuesAndWritesToParametersKeepPrivateBindings()
    {
        Assert.True(InlineTemplate.TryParse("__arg1[__arg2] = __arg3", 3, out var set, out var error), error);
        Assert.True(set.NeedsSnapshot(3, 2));
        var target = new Acornima.Ast.Identifier("target");
        var value = new Acornima.Ast.Identifier("value");
        var write = Assert.IsType<Acornima.Ast.AssignmentExpression>(set.Expand([target, JsEmitter.Literal("x"), value]));
        Assert.Same(target, Assert.IsType<Acornima.Ast.MemberExpression>(write.Left).Object);
        Assert.Same(value, write.Right);

        Assert.True(InlineTemplate.TryParse("__arg1 = __arg2", 2, out var assign, out error), error);
        var call = Assert.IsType<Acornima.Ast.CallExpression>(assign.Expand([target, value]));
        Assert.IsType<Acornima.Ast.ArrowFunctionExpression>(call.Callee);
    }

    [Fact]
    public void BindingProofsRemainSlotSensitiveAtTheVerificationBoundary()
    {
        Assert.True(InlineTemplate.TryParse("(__arg1).length | 0", 1, out var template, out var error), error);
        Assert.True(VerifiedBindingFacts.Read(LengthMethod(template, 0, 0)).StringLength);
        Assert.False(VerifiedBindingFacts.Read(LengthMethod(template, 0, 0, checkNull: false)).ChecksStringReceiver);
        Assert.False(VerifiedBindingFacts.Read(LengthMethod(template, 1, 0)).StringLength);
        Assert.False(VerifiedBindingFacts.Read(LengthMethod(template, 0, 1)).StringLength);
        Assert.True(VerifiedBindingFacts.Read(LengthMethod(template, 0, 0, resultId: 17, target: 17)).StringLength);
        Assert.False(VerifiedBindingFacts.Read(LengthMethod(template, 0, 0, resultId: 17)).StringLength);
        Assert.False(VerifiedBindingFacts.Read(LengthMethod(template, 0, 0, target: 1)).StringLength);

        using var assembly = LoadedAssembly.Open(typeof(SharpJsCompiler).Assembly.Location);
        var handle = assembly.Metadata.MethodDefinitions.First(
            candidate => assembly.Metadata.GetMethodDefinition(candidate).RelativeVirtualAddress != 0);
        var entry = new BindingEntry(
            "instance int32 System.String::get_Length()", "length", "",
            SelfHosted: new SelfHostedBinding(assembly, handle, 0, "length", "length.js"));
        var facts = new BindingFacts();
        facts.Observe(entry, LengthMethod(template, 0, 0, assembly, handle));
        var second = entry with { FullSignature = "int32 Other::Size(string)" };
        facts.Observe(second, LengthMethod(template, 0, 0, assembly, handle));
        Assert.True(facts.For(entry).StringLength);
        Assert.True(facts.For(second).StringLength);
        Assert.False(facts.For(entry with { }).StringLength);
        Assert.False(facts.HasOrdinalEquality);

        static IrMethod LengthMethod(InlineTemplate template, int loadSlot, int callArg,
            LoadedAssembly? assembly = null, MethodDefinitionHandle handle = default, int resultId = 2, int target = 2,
            bool checkNull = true) => new()
        {
            DisplayName = "get_Length", JsName = "get_Length", IsInstance = false, IsConstructor = false,
            GenericParameterCount = 0, ReturnType = new("int32", TypeSource.Other),
            ReturnMarshal = new(ValueKind.Int32, "number"), Locals = [], MaxStackSlots = 8,
            Parameters = [new(0, "value", new("string", TypeSource.Other), StackType.Object,
                new(ValueKind.String, "string"), false, false, false)],
            Assembly = assembly, MethodHandle = handle,
            Blocks = [
                new IrBlock(0, 0, [
                    new IrLoadArg(loadSlot, StackType.Object, 0, "value", false)
                ], new IrBranchIf(loadSlot, true, target, 1, StackType.Object)) { InstructionOffsets = [0] },
                checkNull ? new IrBlock(1, 2, [
                    new IrNewException(0, [typeof(NullReferenceException).FullName!], null, null, null, null),
                    new IrThrow(0)
                ], new IrReturn(null)) { InstructionOffsets = [2, 3] } :
                    new IrBlock(1, 2, [], new IrJump(resultId)) { InstructionOffsets = [] },
                new IrBlock(resultId, 4, [
                    new IrLoadArg(loadSlot, StackType.Object, 0, "value", false),
                    new IrCall(0, StackType.Int32, new IrInlineCallTarget(template), [callArg], false)
                ], new IrReturn(0)) { InstructionOffsets = [4, 6] }
            ]
        };
    }

    [Fact]
    public void ExceptionPlanUsesBoundSemanticsAndClauseRanges()
    {
        var region = new IrExceptionRegion(0, ExceptionRegionKind.Catch, 0, 10, 20, 10, 1, -1, -1, null);
        var safe = new IrMethod
        {
            DisplayName = "Safe", JsName = "Safe", IsInstance = false, IsConstructor = false,
            GenericParameterCount = 0, ReturnType = new("void", TypeSource.Other),
            ReturnMarshal = new(ValueKind.Void, "void"), Parameters = [], Locals = [], MaxStackSlots = 4,
            ExceptionRegions = [region],
            Blocks = [
                new IrBlock(0, 0, [
                    new IrLoadArg(0, StackType.Int32, 0, "value", false)
                ], new IrReturn(null)) { InstructionOffsets = [0] },
                new IrBlock(1, 20, [], new IrReturn(null))
            ]
        };
        var safePlan = MethodStructurer.PlanExceptionScopes(safe, hasFilters: true);
        Assert.False(safePlan.Register);
        Assert.False(safePlan.SearchBeforeCleanup);
        Assert.Empty(safePlan.Frames);

        var unsafeMethod = new IrMethod
        {
            DisplayName = "Unsafe", JsName = "Unsafe", IsInstance = false, IsConstructor = false,
            GenericParameterCount = 0, ReturnType = new("void", TypeSource.Other),
            ReturnMarshal = new(ValueKind.Void, "void"), Parameters = [], Locals = [], MaxStackSlots = 4,
            ExceptionRegions = [region],
            Blocks = [
                new IrBlock(0, 0, [
                    new IrBinary(0, StackType.Int32, IrBinaryOp.Add, 0, 0)
                ], new IrReturn(null)) { InstructionOffsets = [0] },
                new IrBlock(1, 20, [], new IrReturn(null))
            ]
        };
        var plan = MethodStructurer.PlanExceptionScopes(unsafeMethod, hasFilters: true);
        Assert.True(plan.Register);
        Assert.Contains(0, plan.Frames);
        Assert.Empty(MethodStructurer.PlanExceptionScopes(unsafeMethod, hasFilters: false).Frames);
    }

    [Fact]
    public void ProtocolAnalysisUsesSemanticCallsAndTransfers()
    {
        var method = new IrMethod
        {
            DisplayName = "Await", JsName = "Await", IsInstance = false, IsConstructor = false,
            GenericParameterCount = 0, ReturnType = new("int32", TypeSource.Other),
            ReturnMarshal = new(ValueKind.Int32, "number"), Parameters = [], Locals = [], MaxStackSlots = 4,
            Blocks = [
                new IrBlock(0, 0, [
                    new IrRuntimeCall(0, StackType.Int32, RuntimeOp.AwaiterIsCompleted, [0])
                ], new IrBranchIf(0, true, 2, 1)) {
                    InstructionOffsets = [0],
                    Origins = [new SourcePosition("probe.cs", 7, 3)],
                    TerminatorOffset = 2,
                    TerminatorOrigin = new SourcePosition("probe.cs", 7, 9)
                },
                new IrBlock(1, 4, [], new IrReturn(null)),
                new IrBlock(2, 8, [
                    new IrRuntimeCall(0, StackType.Int32, RuntimeOp.AwaiterGetResult, [])
                ], new IrReturn(0)) { InstructionOffsets = [8] }
            ]
        };
        var sites = ProtocolAnalysis.Collect(method);
        var test = Assert.Single(sites, site => site.Kind == "await.test");
        Assert.Equal(0, test.Block);
        Assert.Equal(0, test.Offset);
        Assert.Equal(2, test.Target);
        Assert.Equal(7, test.Line);
        var result = Assert.Single(sites, site => site.Kind == "await.result");
        Assert.Equal(2, result.Block);
        Assert.Equal(8, result.Offset);
        Assert.Null(result.Line);

        var filter = new IrMethod
        {
            DisplayName = "Filter", JsName = "Filter", IsInstance = false, IsConstructor = false,
            GenericParameterCount = 0, ReturnType = new("void", TypeSource.Other),
            ReturnMarshal = new(ValueKind.Void, "void"), Parameters = [], Locals = [], MaxStackSlots = 4,
            ExceptionRegions = [
                new IrExceptionRegion(4, ExceptionRegionKind.Filter, 0, 4, 8, 4, 1, 0, 0, null)
            ],
            Blocks = [
                new IrBlock(0, 0, [new IrEndFilter(0)], new IrReturn(null)) { InstructionOffsets = [0] },
                new IrBlock(1, 8, [], new IrReturn(null))
            ]
        };
        var filterSites = ProtocolAnalysis.Collect(filter);
        var accept = Assert.Single(filterSites, site => site.Kind == "filter.accept");
        Assert.Equal(1, accept.Target);
        Assert.Equal(4, accept.Clause);
        Assert.Contains(filterSites, site => site.Kind == "filter.decision");
        Assert.Contains(filterSites, site => site.Kind == "filter.reject" && site.Target == null);
    }

    [Theory]
    [InlineData(IrCmpKind.Ge, true)]
    [InlineData(IrCmpKind.Le, false)]
    public void IntegerSelectionRequiresTheExactReturnOnEachEdge(IrCmpKind comparison, bool greater)
    {
        var type = new TypeInfo("int32", TypeSource.Other);
        var marshal = new MarshalSpec(ValueKind.Int32, "number");
        IrLoadArg Arg(int slot, int index) => new(slot, StackType.Int32, index, index == 0 ? "x" : "y", false);
        IrBlock Exit(int id, int index) => new(id, id, [Arg(0, index)], new IrReturn(0));
        var yes = Exit(9, 0);
        var no = Exit(6, 1);
        var branch = new IrBranchCmp(0, 1, StackType.Int32, comparison, yes.Id, no.Id);
        VerifiedBindingFacts Read(IrBlock left, IrBlock right, IrBranchCmp test) => VerifiedBindingFacts.Read(new IrMethod
        {
            DisplayName = "Choose", JsName = "Choose", IsInstance = false, IsConstructor = false,
            GenericParameterCount = 0, ReturnType = type, ReturnMarshal = marshal, Locals = [], MaxStackSlots = 2,
            Parameters = [new(0, "x", type, StackType.Int32, marshal, false, false, false),
                          new(1, "y", type, StackType.Int32, marshal, false, false, false)],
            Blocks = [new IrBlock(0, 0, [Arg(0, 0), Arg(1, 1)], test), right, left]
        });
        Assert.Equal(greater ? ScalarRewrite.SelectGreater : ScalarRewrite.SelectLesser, Read(yes, no, branch).Rewrite);
        Assert.Equal(default, Read(yes, no, branch with { TrueBlockId = 1 }));
        Assert.Equal(default, Read(yes, no, branch with { FalseBlockId = yes.Id }));
        Assert.Equal(default, Read(yes, no, branch with { LeftSlot = 1 }));
        Assert.Equal(default, Read(yes, no, branch with { Kind = IrCmpKind.Eq }));
        foreach (var invalid in new IrBlock[]
        {
            yes with { Ops = [] },
            yes with { Ops = [new IrLoadConst(0, StackType.Int32, 0)] },
            yes with { Ops = [new IrStoreLocal(0, 0, StackType.Int32, false), Arg(0, 0)] },
            yes with { Ops = [Arg(1, 0)] },
            yes with { Ops = [Arg(0, 0) with { NeedsClone = true }] },
            yes with { Terminator = new IrJump(no.Id) },
            yes with { Terminator = new IrReturn(1) }
        })
            Assert.Equal(default, Read(invalid, no, branch));
    }

    [Theory]
    [InlineData(IrBinaryOp.Ceq, IrCmpKind.Eq)]
    [InlineData(IrBinaryOp.Cgt, IrCmpKind.Gt)]
    [InlineData(IrBinaryOp.CgtUn, IrCmpKind.GtUn)]
    [InlineData(IrBinaryOp.Clt, IrCmpKind.Lt)]
    [InlineData(IrBinaryOp.CltUn, IrCmpKind.LtUn)]
    [InlineData(IrBinaryOp.Sub, null)]
    [InlineData(IrBinaryOp.And, null)]
    public void OnlyComparisonResultsAreNormalizedRegardlessOfTheOperandWidth(IrBinaryOp op, IrCmpKind? comparison)
    {
        var binary = new BoundBinary(StackType.Int64, op, false);
        var left = new Instruction(new BoundLoadConst(StackType.Int64, -1L), StackType.Int64, [], null);
        var right = new Instruction(new BoundLoadConst(StackType.Int64, 1L), StackType.Int64, [], null);
        var expression = new Instruction(binary, binary.Representation, [left, right], null);
        Assert.Equal(comparison, binary.ComparisonKind);
        Assert.Equal(comparison.HasValue ? StackType.Int32 : StackType.Int64, expression.ResultType);
        Assert.Equal(comparison.HasValue, BooleanFacts.IsNormalized(expression));
    }
}
