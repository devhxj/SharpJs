using System.Reflection;
using System.Text.RegularExpressions;
using ICSharpCode.Decompiler.CSharp;
using ICSharpCode.Decompiler.IL;
using ICSharpCode.Decompiler.IL.Transforms;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>
/// Exhaustive reflection and implementation-anchor checks for the M9 ILAst matrix.
/// The matrix is intentionally data-driven: adding an ILSpy node, transform, filter,
/// or visitor override changes one of the assertions below until docs/M9-NODES.md is
/// updated in the same change.
/// </summary>
public sealed class ILAstNodeMatrixTests
{
    private static readonly string Root = FindRoot();
    private static readonly string CompilerRoot = Path.Combine(Root, "src", "SharpJs.Compiler");
    private const string TransformPlan = "Ir/Decompiler/ILSpyTransformPlan.cs";
    private const string ValueTransforms = "Ir/Decompiler/ILSpyValueTransforms.cs";
    private const string Pipeline = "Ir/Decompiler/ILAstPipeline.cs";

    private sealed record SourceAnchor(string Path, string[] Tokens);
    private sealed record NodeSpec(string Node, string Strategy, SourceAnchor[] Anchors);
    private sealed record MechanismSpec(string Id, string Family, string Strategy, SourceAnchor[] Anchors);

    private static SourceAnchor A(string path, params string[] tokens) => new(path, tokens);

    private static readonly NodeSpec[] NodeMatrix = BuildNodeMatrix();
    private static readonly MechanismSpec[] MechanismMatrix = BuildMechanismMatrix();
    private static readonly IReadOnlyDictionary<string, string> TransformStrategies = BuildTransformStrategies();

    [Fact]
    public void ReflectedILSpyInstructionSurfaceMatchesNodeMatrixExactly()
    {
        var visitorNodes = ReflectedVisitorNodes();
        var concreteNodes = typeof(ILInstruction).Assembly.GetTypes()
            .Where(type => type.Namespace == "ICSharpCode.Decompiler.IL" &&
                !type.IsAbstract && typeof(ILInstruction).IsAssignableFrom(type))
            .Select(type => type.Name)
            .ToHashSet(StringComparer.Ordinal);

        Assert.Equal(100, visitorNodes.Count);
        Assert.Equal(["InvalidBranch", "InvalidExpression"], NodeMatrix
            .Where(spec => spec.Strategy == "PipelineReject").Select(spec => spec.Node).Order().ToArray());
        Assert.Equal(98, NodeMatrix.Count(spec => spec.Strategy is "Translate" or "Statement" or "Call" or "Contextual" or "Indirect" or "Export"));
        Assert.Equal(
            visitorNodes.OrderBy(name => name, StringComparer.Ordinal).ToArray(),
            concreteNodes.OrderBy(name => name, StringComparer.Ordinal).ToArray());

        var registered = NodeMatrix.Select(spec => spec.Node).ToArray();
        Assert.Equal(registered.Length, registered.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(
            visitorNodes.OrderBy(name => name, StringComparer.Ordinal).ToArray(),
            registered.OrderBy(name => name, StringComparer.Ordinal).ToArray());
    }

    [Fact]
    public void EveryNodeStrategyIsBackedByProductionCodeAndDetectsImplementationChanges()
    {
        var overrides = ProductionVisitorOverrides();
        var registered = NodeMatrix.ToDictionary(spec => spec.Node, StringComparer.Ordinal);
        var pipeline = ReadSource(Pipeline);

        foreach (var spec in NodeMatrix)
        {
            Assert.NotEmpty(spec.Anchors);
            foreach (var anchor in spec.Anchors) AssertAnchorExists(anchor);

            switch (spec.Strategy)
            {
                case "PipelineReject":
                    Assert.False(overrides.Contains(spec.Node),
                        $"{spec.Node} now has a production visitor override; update docs/M9-NODES.md and this matrix.");
                    Assert.Contains(spec.Node, pipeline);
                    break;
                case "Export":
                case "Indirect":
                    break;
                default:
                    Assert.True(overrides.Contains(spec.Node),
                        $"{spec.Node} is registered as {spec.Strategy} but has no production Visit{spec.Node} override.");
                    break;
            }
        }

        foreach (var name in overrides)
        {
            Assert.True(registered.TryGetValue(name, out var spec),
                $"Production visitor override Visit{name} is missing from the M9 node matrix.");
            Assert.NotEqual("Reject", spec.Strategy);
            Assert.NotEqual("PipelineReject", spec.Strategy);
        }
    }

    [Fact]
    public void DocumentedMechanismRegistryMatchesCodeMatrixExactly()
    {
        var documented = DocumentedMechanismIds();
        var registered = MechanismMatrix.Select(spec => spec.Id).ToArray();

        Assert.Equal(145, registered.Length);
        Assert.Equal(registered.Length, registered.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(
            documented.OrderBy(id => id, StringComparer.Ordinal).ToArray(),
            registered.OrderBy(id => id, StringComparer.Ordinal).ToArray());
    }

    [Fact]
    public void EveryMechanismStrategyHasLiveProductionAnchorsAndExclusions()
    {
        Assert.Contains("GetILTransforms", ReadSource(TransformPlan));
        foreach (var path in new[] { Pipeline, TransformPlan, ValueTransforms })
            Assert.DoesNotContain("GetAstTransforms", ReadSource(path));

        foreach (var spec in MechanismMatrix)
        {
            Assert.NotEmpty(spec.Anchors);
            foreach (var anchor in spec.Anchors) AssertAnchorExists(anchor);
        }
    }

    [Fact]
    public void UpstreamInternalStagesMustResolveBeforeExecution()
    {
        var stages = CSharpDecompiler.GetILTransforms();
        var policy = Ir.ILAstPipeline.ResolvePrivateStages(stages);
        var stage = Assert.Single(policy, row => row.Value == Ir.ILAstPipeline.StageUse.Normal).Key;
        var missing = Assert.Throws<InvalidOperationException>(() =>
            Ir.ILAstPipeline.ResolvePrivateStages(stages.Where(t => t.GetType() != stage)));
        Assert.Contains(stage.FullName!, missing.Message);
        var unexpected = Assert.Throws<InvalidOperationException>(() =>
            Ir.ILAstPipeline.ResolvePrivateStages(stages.Append(new OtherTransform())));
        Assert.Contains(typeof(OtherTransform).FullName!, unexpected.Message);
    }

    private sealed class OtherTransform : IILTransform
    {
        public void Run(ILFunction function, ILTransformContext context) => throw new NotSupportedException();
    }

    [Fact]
    public void ReflectedTransformPipelineMatchesDocumentedTransformStrategies()
    {
        var documented = DocumentedTransformRows();
        Assert.Equal(
            TransformStrategies.Keys.OrderBy(name => name, StringComparer.Ordinal).ToArray(),
            documented.OrderBy(name => name, StringComparer.Ordinal).ToArray());

        var topLevel = CSharpDecompiler.GetILTransforms()
            .Select(transform => transform.GetType().Name)
            .ToHashSet(StringComparer.Ordinal);
        var nested = CSharpDecompiler.GetILTransforms()
            .OfType<BlockILTransform>()
            .SelectMany(transform => transform.PreOrderTransforms.Concat(transform.PostOrderTransforms))
            .Select(transform => transform.GetType().Name)
            .ToHashSet(StringComparer.Ordinal);
        var raw = topLevel.Concat(nested).ToHashSet(StringComparer.Ordinal);
        var ast = CSharpDecompiler.GetAstTransforms()
            .Select(transform => transform.GetType().Name)
            .ToHashSet(StringComparer.Ordinal);

        var normal = Ir.ILAstPipeline.PlanStages(false).ToHashSet(StringComparer.Ordinal);
        var conservative = Ir.ILAstPipeline.PlanStages(true).ToHashSet(StringComparer.Ordinal);
        var executionExcluded = topLevel.Except(normal).ToHashSet(StringComparer.Ordinal);
        var conservativeExcluded = topLevel.Intersect(normal).Except(conservative).ToHashSet(StringComparer.Ordinal);
        Assert.Contains("UsingTransform", normal);
        Assert.Contains("LockTransform", normal);
        Assert.DoesNotContain("LockTransform", conservative);
        Assert.Contains("HighLevelStatements", normal);
        Assert.DoesNotContain("UsingTransform", conservative);
        Assert.DoesNotContain("HighLevelStatements", conservative);

        foreach (var name in raw)
        {
            Assert.True(TransformStrategies.ContainsKey(name),
                $"Reflected ILSpy transform {name} is missing from docs/M9-NODES.md and the test matrix.");
            var expected = topLevel.Contains(name)
                ? executionExcluded.Contains(name) ? "Excluded"
                    : conservativeExcluded.Contains(name) ? "Conditional" : "Enabled"
                : "Nested";
            Assert.Equal(expected, TransformStrategies[name]);
        }

        foreach (var name in ast)
        {
            Assert.True(TransformStrategies.ContainsKey(name),
                $"Reflected ILSpy C# AST transform {name} is missing from docs/M9-NODES.md and the test matrix.");
            Assert.Equal("ReferenceOnly", TransformStrategies[name]);
        }

        foreach (var (name, strategy) in TransformStrategies)
        {
            switch (strategy)
            {
                case "Enabled":
                    Assert.Contains(name, topLevel);
                    Assert.DoesNotContain(name, executionExcluded);
                    Assert.DoesNotContain(name, conservativeExcluded);
                    break;
                case "Conditional":
                    Assert.Contains(name, topLevel);
                    Assert.Contains(name, conservativeExcluded);
                    Assert.DoesNotContain(name, executionExcluded);
                    break;
                case "Excluded":
                    Assert.Contains(name, topLevel);
                    Assert.Contains(name, executionExcluded);
                    break;
                case "Nested":
                    Assert.Contains(name, nested);
                    break;
                case "Configured":
                    Assert.Contains(name, ReadSource(name == "NullCoalescingTransform" ? TransformPlan : ValueTransforms));
                    break;
                case "NotInRawPipeline":
                    Assert.DoesNotContain(name, raw);
                    Assert.DoesNotContain(name, ast);
                    break;
                case "ReferenceOnly":
                    Assert.Contains(name, ast);
                    break;
                default:
                    throw new InvalidOperationException($"Unknown transform strategy '{strategy}' for {name}.");
            }
        }
    }

    [Fact]
    public void M9NodesDocumentMirrorsEveryNodeAndMechanismRow()
    {
        var document = ReadDocument("M9-NODES.md");
        var nodeRows = Regex.Matches(document, @"^\| `([^`]+)` \| (\w+) \|", RegexOptions.Multiline)
            .ToDictionary(match => match.Groups[1].Value, match => match.Groups[2].Value, StringComparer.Ordinal);
        var mechanismRows = Regex.Matches(document, @"^\| ([A-Z]\d{2}) \| ([A-Z]) \| (\w+) \|", RegexOptions.Multiline)
            .ToDictionary(match => match.Groups[1].Value,
                match => (match.Groups[2].Value, match.Groups[3].Value), StringComparer.Ordinal);

        Assert.Equal(NodeMatrix.Length, nodeRows.Count);
        Assert.Equal(MechanismMatrix.Length, mechanismRows.Count);
        Assert.All(NodeMatrix, spec => Assert.True(nodeRows.GetValueOrDefault(spec.Node) == spec.Strategy,
            $"{spec.Node} should have strategy {spec.Strategy}"));
        Assert.All(MechanismMatrix, spec => Assert.True(
            mechanismRows.GetValueOrDefault(spec.Id) == (spec.Family, spec.Strategy),
            $"{spec.Id} should have strategy {spec.Strategy}"));
    }

    private static HashSet<string> ReflectedVisitorNodes()
    {
        var generic = typeof(ILVisitor<,>);
        var visitor = generic.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.Name.StartsWith("Visit", StringComparison.Ordinal) && method.GetParameters().Length == 2)
            .Select(method => method.GetParameters()[0].ParameterType)
            .Where(type => typeof(ILInstruction).IsAssignableFrom(type))
            .Select(type => type.Name)
            .ToHashSet(StringComparer.Ordinal);

        var single = typeof(ILVisitor<>).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.Name.StartsWith("Visit", StringComparison.Ordinal) && method.GetParameters().Length == 1)
            .Select(method => method.GetParameters()[0].ParameterType)
            .Where(type => typeof(ILInstruction).IsAssignableFrom(type))
            .Select(type => type.Name)
            .ToHashSet(StringComparer.Ordinal);

        Assert.True(visitor.SetEquals(single), "ILVisitor<T> and ILVisitor<C,T> expose different instruction nodes.");
        return visitor;
    }

    private static HashSet<string> ProductionVisitorOverrides()
    {
        return typeof(Ir.ILAstTranslation).GetNestedTypes(BindingFlags.NonPublic)
            .SelectMany(type => type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic))
            .Where(method => method.Name.StartsWith("Visit", StringComparison.Ordinal) && method.GetBaseDefinition() != method)
            .Select(method => method.GetParameters()[0].ParameterType.Name)
            .ToHashSet(StringComparer.Ordinal);
    }

    private static HashSet<string> DocumentedMechanismIds()
    {
        var document = ReadDocument("ILSPY-ALGORITHM-REVIEW.md");
        return document.Split('\n').Where(line => Regex.IsMatch(line, @"^\| [A-Z]\d{2} "))
            .SelectMany(line => Regex.Matches(line.Split('|')[1], @"[A-Z]\d{2}\b"))
            .Select(match => match.Value).ToHashSet(StringComparer.Ordinal);
    }

    private static HashSet<string> DocumentedTransformRows()
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var line in ReadDocument("ILSPY-ALGORITHM-REVIEW.md").ReplaceLineEndings("\n").Split('\n'))
        {
            if (!Regex.IsMatch(line, @"^\| (?:I\d{2}|A\d{2}) ")) continue;
            var firstCell = line.Split('|')[1];
            foreach (Match match in Regex.Matches(firstCell, @"`([A-Za-z][A-Za-z0-9]*)`"))
                names.Add(match.Groups[1].Value);
        }
        return names;
    }

    private static void AssertAnchorExists(SourceAnchor anchor)
    {
        var path = Path.Combine(CompilerRoot, anchor.Path);
        Assert.True(File.Exists(path), $"Missing production anchor file {anchor.Path}.");
        var source = File.ReadAllText(path);
        foreach (var token in anchor.Tokens)
        {
            if (anchor.Path == TransformPlan && TransformStrategies.TryGetValue(token, out var strategy) && strategy == "Nested")
                Assert.Contains(token, Ir.ILAstPipeline.Stages);
            else Assert.Contains(token, source);
        }
    }

    private static string ReadSource(string relativePath) =>
        File.ReadAllText(Path.Combine(CompilerRoot, relativePath));

    private static string ReadDocument(string name) =>
        File.ReadAllText(Path.Combine(Root, "docs", name));

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "SharpJs.slnx"))) return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("Could not locate the repository root from the test output directory.");
    }

    private static NodeSpec[] BuildNodeMatrix()
    {
        var list = new List<NodeSpec>();
        const string expressions = "Ir/Decompiler/ILAstExpressions.cs";
        const string calls = "Ir/Decompiler/ILAstCalls.cs";
        const string statements = "Ir/Decompiler/ILAstStatements.cs";
        const string switches = "Ir/Decompiler/ILAstSwitch.cs";

        void Add(string node, string strategy, params SourceAnchor[] anchors) => list.Add(new(node, strategy, anchors));
        void Expression(string node, params string[] extra) =>
            Add(node, "Translate", A(expressions, [node, .. extra]));
        void Call(string node, params string[] extra) =>
            Add(node, "Call", A(calls, [node, .. extra]));
        void Statement(string node, params string[] extra) =>
            Add(node, "Statement", A(statements, [node, .. extra]));

        Expression("AddressOf", "Read");
        Add("Arglist", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitArglist"));
        Add("Await", "Export", A("Ir/Decompiler/RecoveredBody.cs", "IL.Await", "BoundSuspend"), A("Emit/Methods/JsEmitter.Method.cs", "AwaitExpression"));
        Expression("BinaryNumericInstruction", "Apply");
        Expression("BitNot", "Unary");
        Add("Block", "Contextual", A(statements, "VisitBlock"), A(switches, "VisitBlock"));
        Add("BlockContainer", "Contextual", A(statements, "VisitBlockContainer"), A(switches, "VisitBlockContainer"));
        Expression("Box", "Unary");
        Statement("Branch", "targets");
        Call("Call", "Call");
        Add("CallIndirect", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitCallIndirect"));
        Call("CallVirt", "Call");
        Expression("CastClass", "Unary");
        Add("Ckfinite", "Translate", A("Ir/Decompiler/ILAstExpressions.cs", "VisitCkfinite"));
        Expression("Comp", "Test");
        Expression("Conv", "Operation");
        Add("Cpblk", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitCpblk"));
        Add("DebugBreak", "Statement", A("Ir/Decompiler/ILAstStatements.cs", "VisitDebugBreak"));
        Add("DeconstructInstruction", "Translate", A("Ir/Decompiler/ILAstHighLevel.cs", "DeconstructInstruction"));
        Add("DeconstructResultInstruction", "Indirect", A("Ir/Decompiler/ILAstHighLevel.cs", "DeconstructResultInstruction"));
        Add("DefaultValue", "Translate", A("Ir/Decompiler/ILAstExpressions.cs", "VisitDefaultValue"));
        Add("DynamicBinaryOperatorInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicBinaryOperatorInstruction"));
        Add("DynamicCompoundAssign", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicCompoundAssign"));
        Add("DynamicConvertInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicConvertInstruction"));
        Add("DynamicGetIndexInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicGetIndexInstruction"));
        Add("DynamicGetMemberInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicGetMemberInstruction"));
        Add("DynamicInvokeConstructorInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicInvokeConstructorInstruction"));
        Add("DynamicInvokeInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicInvokeInstruction"));
        Add("DynamicInvokeMemberInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicInvokeMemberInstruction"));
        Add("DynamicIsEventInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicIsEventInstruction"));
        Add("DynamicLogicOperatorInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicLogicOperatorInstruction"));
        Add("DynamicSetIndexInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicSetIndexInstruction"));
        Add("DynamicSetMemberInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicSetMemberInstruction"));
        Add("DynamicUnaryOperatorInstruction", "Translate", A("Ir/Decompiler/ILAstDynamic.cs", "VisitDynamicUnaryOperatorInstruction"));
        Add("ExpressionTreeCast", "Translate", A("Ir/Decompiler/ILAstExpressionTrees.cs", "VisitExpressionTreeCast"));
        Add("GetPinnableReference", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitGetPinnableReference"));
        Add("IfInstruction", "Contextual", A(statements, "VisitIfInstruction"), A(expressions, "VisitIfInstruction"));
        Statement("ILFunction", "Body");
        Add("Initblk", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitInitblk"));
        Add("InvalidBranch", "PipelineReject", A(Pipeline, "InvalidBranch", "Invalid"));
        Add("InvalidExpression", "PipelineReject", A(Pipeline, "InvalidExpression", "Invalid"));
        Expression("IsInst", "Unary");
        Add("LdcDecimal", "Translate", A("Ir/Decompiler/ILAstExpressions.cs", "VisitLdcDecimal"));
        Expression("LdcF4");
        Expression("LdcF8");
        Expression("LdcI4");
        Expression("LdcI8");
        Call("LdElema", "Apply");
        Call("LdElemaInlineArray", "Apply");
        Call("LdFlda", "Apply");
        Call("LdFtn", "BoundLoadFunction");
        Call("LdLen", "Expand");
        Expression("LdLoc", "Variable");
        Expression("LdLoca", "Variable");
        Add("LdMemberToken", "Translate", A("Ir/Decompiler/ILAstExpressions.cs", "VisitLdMemberToken"));
        Expression("LdNull");
        Call("LdObj", "Memory");
        Expression("LdObjIfRef", "Read");
        Call("LdsFlda", "Operation");
        Expression("LdStr");
        Add("LdStrUtf8", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitLdStrUtf8"));
        Add("LdTypeToken", "Translate", A("Ir/Decompiler/ILAstExpressions.cs", "VisitLdTypeToken"));
        Add("LdVirtDelegate", "Translate", A("Ir/Decompiler/ILAstHighLevel.cs", "LdVirtDelegate"));
        Call("LdVirtFtn", "Unary");
        Statement("Leave", "targets");
        Add("LocAlloc", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitLocAlloc"));
        Add("LocAllocSpan", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitLocAllocSpan"));
        Add("LockInstruction", "Statement", A("Ir/Decompiler/ILAstResources.cs", "VisitLockInstruction"));
        Add("MakeRefAny", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitMakeRefAny"));
        Add("MatchInstruction", "Translate", A("Ir/Decompiler/ILAstHighLevel.cs", "MatchInstruction"));
        Call("NewArr", "Apply");
        Call("NewObj", "Call");
        Statement("Nop", "Group");
        Add("NullableRewrap", "Translate", A("Ir/Decompiler/ILAstNullable.cs", "VisitNullableRewrap"));
        Add("NullableUnwrap", "Translate", A("Ir/Decompiler/ILAstNullable.cs", "VisitNullableUnwrap"));
        Expression("NullCoalescingInstruction", "Lazy");
        Add("NumericCompoundAssign", "Translate", A("Ir/Decompiler/ILAstHighLevel.cs", "NumericCompoundAssign"));
        Add("PinnedRegion", "Statement", A("Ir/Decompiler/ILAstMemory.cs", "VisitPinnedRegion"));
        Add("RefAnyType", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitRefAnyType"));
        Add("RefAnyValue", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitRefAnyValue"));
        Statement("Rethrow", "BoundRethrow");
        Add("SizeOf", "Translate", A("Ir/Decompiler/ILAstMemory.cs", "VisitSizeOf"));
        Add("StLoc", "Contextual", A(statements, "Effect"), A(switches, "VisitStLoc"));
        Call("StObj", "Memory");
        Add("StringToInt", "Indirect", A(switches, "Selector", "StringToInt"), A(statements, "VisitSwitchInstruction"));
        Add("SwitchInstruction", "Contextual", A(statements, "VisitSwitchInstruction"), A(switches, "VisitSwitchInstruction"));
        Add("SwitchSection", "Indirect", A(statements, "VisitSwitchInstruction", "SwitchSection"), A(switches, "VisitSwitchInstruction", "SwitchSection"));
        Add("ThreeValuedBoolAnd", "Translate", A("Ir/Decompiler/ILAstNullable.cs", "VisitThreeValuedBoolAnd"));
        Add("ThreeValuedBoolOr", "Translate", A("Ir/Decompiler/ILAstNullable.cs", "VisitThreeValuedBoolOr"));
        Call("Throw", "Expand");
        Statement("TryCatch", "Clauses");
        Add("TryCatchHandler", "Indirect", A(statements, "VisitTryCatch", "TryCatchHandler"));
        Statement("TryFault", "Search");
        Statement("TryFinally", "Cleanup");
        Expression("Unbox", "Unary");
        Expression("UnboxAny", "Unary");
        Add("UserDefinedCompoundAssign", "Translate", A("Ir/Decompiler/ILAstHighLevel.cs", "UserDefinedCompoundAssign"));
        Add("UserDefinedLogicOperator", "Translate", A("Ir/Decompiler/ILAstHighLevel.cs", "UserDefinedLogicOperator"));
        Add("UsingInstruction", "Statement", A("Ir/Decompiler/ILAstResources.cs", "UsingInstruction"));
        Add("YieldReturn", "Export", A("Ir/Decompiler/RecoveredBody.cs", "IL.YieldReturn", "BoundSuspend"), A("Emit/Methods/JsEmitter.Method.cs", "YieldExpression"));

        return [.. list];
    }

    private static MechanismSpec[] BuildMechanismMatrix()
    {
        var list = new List<MechanismSpec>();
        const string pipeline = Pipeline;
        const string statements = "Ir/Decompiler/ILAstStatements.cs";
        const string expressions = "Ir/Decompiler/ILAstExpressions.cs";
        const string translation = "Ir/Decompiler/ILAstTranslation.cs";
        const string regions = "Ir/Decompiler/ILAstRegions.cs";
        const string switches = "Ir/Decompiler/ILAstSwitch.cs";
        const string lowerer = "Emit/Expressions/StructuredExpressionLowerer.cs";
        const string calls = "Emit/Expressions/StructuredExpressionLowerer.Calls.cs";
        const string semantics = "Emit/Expressions/StructuredExpressionLowerer.Semantics.cs";

        void Add(string id, string family, string strategy, string path, params string[] tokens) =>
            list.Add(new(id, family, strategy, [A(path, tokens)]));

        Add("R01", "R", "Guard", pipeline, "ILReader", "Invalid");
        Add("R02", "R", "Guard", regions, "Region", "ControlFlowGraph");
        Add("R03", "R", "Guard", translation, "Dictionary<IL.ILVariable, ILVariable>", "variables");
        Add("R04", "R", "Guard", pipeline, "RunTransforms", "Invalid");
        Add("R05", "R", "Guard", pipeline, "Track", "completed");
        Add("R06", "R", "Guard", translation, "Snapshot", "prefix");
        Add("R07", "R", "Guard", translation, "Site", "source.OriginalMembers.TryGetValue",
            "original.Equals(member)", "if (!matchedMember) continue");
        Add("R08", "R", "Guard", pipeline, "OriginalRanges", "ReferencedMember");

        Add("D01", "D", "Delegated", pipeline, "RunTransforms");
        Add("D02", "D", "Delegated", translation, "variables", "Variable");
        Add("D03", "D", "Delegated", translation, "Variable", "Addressed");
        Add("D04", "D", "Identity", translation, "Dictionary<IL.ILVariable, ILVariable>", "AddressCount");
        Add("D05", "D", "Delegated", pipeline, "RemoveDeadVariableInit");
        Add("D06", "D", "Guard", expressions, "Test", "Snapshot");
        Add("D07", "D", "Preserved", statements, "VisitTryCatch", "Exceptions");
        Add("D08", "D", "Preserved", statements, "VisitTryFinally", "VisitTryFault");
        Add("D09", "D", "Preserved", statements, "Clauses", "VisitTryCatch");

        Add("F01", "F", "Translate", statements, "VisitBranch", "VisitLeave");
        Add("F02", "F", "Translate", regions, "Region", "ControlFlowGraph");
        Add("F03", "F", "Translate", statements, "sharedExit", "VisitSwitchInstruction");
        Add("F04", "F", "Translate", regions, "targets", "Exit");
        Add("F05", "F", "Translate", statements, "VisitIfInstruction", "Choice");
        Add("F06", "F", "Translate", statements, "ContainerBody", "BeforeStep");
        Add("F07", "F", "Translate", switches, "Selector", "SwitchInstruction");
        Add("F08", "F", "Translate", switches, "StringToInt", "Map");
        Add("F09", "F", "Translate", statements, "VisitSwitchInstruction", "SwitchSection");
        Add("F10", "F", "Translate", statements, "ContainerBody", "BeforeStep");

        Add("E01", "E", "Translate", lowerer, "ExpressionUse", "ConvertTo");
        Add("E02", "E", "Translate", lowerer, "CompareInt32", "TryBooleanComparison");
        Add("E03", "E", "Translate", semantics, "RenderBinary", "RenderConv");
        Add("E04", "E", "Translate", lowerer, "DirectStructStorage", "Clone");
        Add("E05", "E", "Translate", semantics, "BoundLoadElem", "BoundStoreElem");
        Add("E06", "E", "Translate", lowerer, "KnownNonNull", "LowerBoolean");
        Add("E07", "E", "Translate", lowerer, "Translate", "LowerCondition");
        Add("E08", "E", "Translate", calls, "TranslateOptionalAccess", "ChainExpression");
        Add("E09", "E", "Translate", "Emit/Methods/JsEmitter.StatementTransforms.cs", "Update");
        Add("E10", "E", "Boundary", calls, "NullableUnwrap", "TranslateOptionalAccess");
        Add("E11", "E", "Boundary", expressions, "Test", "LazyTest");
        Add("E12", "E", "Boundary", statements, "Effect");

        Add("C01", "C", "Translate", calls, "Arguments");
        Add("C02", "C", "Translate", calls, "TranslateTarget", "PrototypeCall");
        Add("C03", "C", "Translate", calls, "BoundNewObj", "FactoryName");
        Add("C04", "C", "Translate", calls, "TranslateCall", "BoundCall");
        Add("C05", "C", "Translate", calls, "TranslateDelegate", "InvocationAdapter");
        Add("C06", "C", "Boundary", "Ir/ILAst/Analysis/BindingFacts.cs", "Observe");
        Add("C07", "C", "Boundary", "Bindings/InlineTemplate.cs", "Analyze");

        Add("S01", "S", "Translate", "Ir/ILAst/Model/ControlFlow.cs", "Flow", "Choice");
        Add("S02", "S", "Translate", "Ir/Decompiler/TargetTransforms.cs", "PlaceDeclarations");
        Add("S03", "S", "Translate", "Ir/ILAst/Analysis/AssignVariableNames.cs", "AssignVariableNames");
        Add("S04", "S", "Translate", statements, "scopes", "VisitBlockContainer");
        Add("S05", "S", "Translate", "Metadata/SourceSymbols.cs", "SourceSymbols");
        Add("S06", "S", "Translate", translation, "Origin", "OriginalRanges");

        Add("H01", "H", "Translate", "Ir/ILAst/Recovery/LocalFunctions.cs", "LocalFunctionUseSites.Prove");
        Add("H02", "H", "Translate", "Ir/ILAst/Recovery/MethodUseSites.cs", "CapturedVariables");
        Add("H03", "H", "Translate", "Ir/Decompiler/ILAstCalls.cs", "DelegateValue");
        Add("H04", "H", "Translate", "Ir/Binding/LocalFunctionVerification.cs", "AnalyzeForwarders");
        Add("H05", "H", "Translate", "Ir/ILAst/Transforms/CopyPropagation.cs", "CoalesceInitializers");
        Add("H06", "H", "Translate", "Ir/ILAst/Transforms/CopyPropagation.cs", "BoundStoreField");
        Add("H07", "H", "Translate", "Ir/ILAst/Recovery/PatternStatementTransform.cs", "MatchArrayIteration");
        Add("H08", "H", "Boundary", "Ir/ILAst/Analysis/ProtocolAnalysis.cs", "ProtocolSite");
        Add("H09", "H", "Boundary", "Ir/ILAst/Recovery/HighLevelLoopTransform.cs", "TryUsing");
        Add("H10", "H", "Boundary", semantics, "BoundArrayElemRef", "BoundNewArray");

        Add("P01", "P", "Export", "Ir/Decompiler/RecoveredBody.cs", "IL.Await");
        Add("P02", "P", "Boundary", "Ir/ILAst/Analysis/ProtocolAnalysis.cs", "ProtocolAnalysis");
        Add("P03", "P", "Boundary", "Ir/ILAst/Analysis/ProtocolAnalysis.cs", "ProtocolSite");
        Add("P04", "P", "Export", "Ir/Decompiler/RecoveredBody.cs", "IL.YieldReturn");
        Add("P05", "P", "Boundary", "Emit/Modules/JsEmitter.Module.cs", "plan.Initializers", "InvokeInitializer", "HasTopLevelAwait");

        var iSpecs = new (string Strategy, string[] Tokens)[]
        {
            ("Enabled", ["GetILTransforms"]),
            ("Mixed", ["GetILTransforms", "RemoveDeadVariableInit", "CopyPropagation"]),
            ("Enabled", ["GetILTransforms", "ILInlining"]),
            ("Mixed", ["GetILTransforms", "ExpandNestedConditionals", "ReduceNestingTransform"]),
            ("Enabled", ["GetILTransforms"]),
            ("Mixed", ["DetectPinnedRegions", "IntroduceRefReadOnlyModifierOnLocals", "IntroduceNativeIntTypeOnLocals", "IntroduceScopedModifierOnLocals"]),
            ("Excluded", ["YieldReturnDecompiler"]),
            ("Excluded", ["AsyncAwaitDecompiler"]),
            ("Excluded", ["DetectCatchWhenConditionBlocks"]),
            ("Mixed", ["GetILTransforms", "HighLevelLoopTransform"]),
            ("Excluded", ["LdLocaDupInitObjTransform"]),
            ("Conditional", ["EarlyExpressionTransforms"]),
            ("Enabled", ["GetILTransforms"]),
            ("Conditional", ["RemoveDeadVariableInit"]),
            ("Enabled", ["GetILTransforms"]),
            ("Enabled", ["GetILTransforms"]),
            ("Conditional", ["SwitchDetection"]),
            ("Conditional", ["SwitchOnStringTransform"]),
            ("Excluded", ["SwitchOnNullableTransform"]),
            ("Enabled", ["GetILTransforms"]),
            ("Excluded", ["IntroduceRefReadOnlyModifierOnLocals"]),
            ("Enabled", ["BlockILTransform"]),
            ("Nested", ["LoopDetection"]),
            ("Enabled", ["GetILTransforms"]),
            ("Conditional", ["PatternMatchingTransform"]),
            ("Enabled", ["BlockILTransform"]),
            ("Nested", ["ConditionDetection"]),
            ("Nested", ["LockTransform"]),
            ("Nested", ["UsingTransform"]),
            ("Nested", ["CachedDelegateInitialization"]),
            ("Nested", ["CachedReadOnlySpanInitialization"]),
            ("Nested", ["StatementTransform"]),
            ("Enabled", ["ILInlining"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("Mixed", ["NullCoalescingTransform", "StatementTransform"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("NotInRawPipeline", ["GetILTransforms"]),
            ("Excluded", ["ProxyCallReplacer"]),
            ("Excluded", ["FixRemainingIncrements"]),
            ("Conditional", ["ExpandNestedConditionals"]),
            ("Excluded", ["CopyPropagation"]),
            ("Excluded", ["DelegateConstruction"]),
            ("Excluded", ["LocalFunctionDecompiler"]),
            ("Excluded", ["TransformDisplayClassUsage"]),
            ("Conditional", ["HighLevelLoopTransform"]),
            ("Conditional", ["ReduceNestingTransform"]),
            ("Enabled", ["GetILTransforms"]),
            ("Excluded", ["IntroduceDynamicTypeOnLocals"]),
            ("Excluded", ["IntroduceNativeIntTypeOnLocals"]),
            ("Excluded", ["IntroduceScopedModifierOnLocals"]),
            ("Excluded", ["AssignVariableNames"]),
        };
        Assert.Equal(62, iSpecs.Length);
        for (var index = 0; index < iSpecs.Length; index++)
        {
            var id = $"I{index + 1:00}";
            list.Add(new(id, "I", iSpecs[index].Strategy, [A(TransformPlan, iSpecs[index].Tokens)]));
        }

        for (var index = 1; index <= 16; index++)
        {
            var id = $"A{index:00}";
            list.Add(new(id, "A", "ReferenceOnly", [A(TransformPlan, "GetILTransforms")]));
        }

        return [.. list];
    }

    private static IReadOnlyDictionary<string, string> BuildTransformStrategies()
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ControlFlowSimplification"] = "Enabled",
            ["RemoveInfeasiblePathTransform"] = "Enabled",
            ["SplitVariables"] = "Enabled",
            ["RemoveDeadVariableInit"] = "Conditional",
            ["CopyPropagation"] = "Excluded",
            ["ILInlining"] = "Enabled",
            ["InlineReturnTransform"] = "Enabled",
            ["ExpandNestedConditionals"] = "Conditional",
            ["ReduceNestingTransform"] = "Conditional",
            ["RemoveRedundantReturn"] = "Enabled",
            ["DetectPinnedRegions"] = "Conditional",
            ["IntroduceRefReadOnlyModifierOnLocals"] = "Excluded",
            ["IntroduceNativeIntTypeOnLocals"] = "Excluded",
            ["IntroduceScopedModifierOnLocals"] = "Excluded",
            ["YieldReturnDecompiler"] = "Excluded",
            ["AsyncAwaitDecompiler"] = "Excluded",
            ["DetectCatchWhenConditionBlocks"] = "Excluded",
            ["DetectExitPoints"] = "Enabled",
            ["LoopDetection"] = "Nested",
            ["HighLevelLoopTransform"] = "Conditional",
            ["LdLocaDupInitObjTransform"] = "Excluded",
            ["EarlyExpressionTransforms"] = "Conditional",
            ["ExpressionTransforms"] = "NotInRawPipeline",
            ["DynamicCallSiteTransform"] = "Enabled",
            ["DynamicIsEventAssignmentTransform"] = "NotInRawPipeline",
            ["IntroduceDynamicTypeOnLocals"] = "Excluded",
            ["SwitchDetection"] = "Conditional",
            ["SwitchOnStringTransform"] = "Conditional",
            ["SwitchOnNullableTransform"] = "Excluded",
            ["NullableLiftingStatementTransform"] = "NotInRawPipeline",
            ["BlockILTransform"] = "Enabled",
            ["PatternMatchingTransform"] = "Conditional",
            ["RemoveUnconstrainedGenericReferenceTypeCheck"] = "NotInRawPipeline",
            ["ConditionDetection"] = "Nested",
            ["LockTransform"] = "Nested",
            ["UsingTransform"] = "Nested",
            ["CachedDelegateInitialization"] = "Nested",
            ["ProxyCallReplacer"] = "Excluded",
            ["DelegateConstruction"] = "Excluded",
            ["LocalFunctionDecompiler"] = "Excluded",
            ["TransformDisplayClassUsage"] = "Excluded",
            ["CachedReadOnlySpanInitialization"] = "Nested",
            ["IndexRangeTransform"] = "NotInRawPipeline",
            ["StatementTransform"] = "Nested",
            ["TransformAssignment"] = "NotInRawPipeline",
            ["DeconstructionTransform"] = "NotInRawPipeline",
            ["FixRemainingIncrements"] = "Excluded",
            ["NullCoalescingTransform"] = "Configured",
            ["NullPropagationStatementTransform"] = "NotInRawPipeline",
            ["TransformArrayInitializers"] = "Configured",
            ["TransformCollectionAndObjectInitializers"] = "Configured",
            ["TransformExpressionTrees"] = "NotInRawPipeline",
            ["NamedArgumentTransform"] = "Configured",
            ["UserDefinedLogicTransform"] = "NotInRawPipeline",
            ["InterpolatedStringTransform"] = "NotInRawPipeline",
            ["AssignVariableNames"] = "Excluded",
            ["PatternStatementTransform"] = "ReferenceOnly",
            ["RewriteVisualBasicWithEventsInInitializeComponent"] = "ReferenceOnly",
            ["RenameVisualBasicAnonymousTypes"] = "ReferenceOnly",
            ["ReplaceMethodCallsWithOperators"] = "ReferenceOnly",
            ["AddCheckedBlocks"] = "ReferenceOnly",
            ["PrettifyAssignments"] = "ReferenceOnly",
            ["IntroduceUnsafeModifier"] = "ReferenceOnly",
            ["DeclareVariables"] = "ReferenceOnly",
            ["TransformFieldAndConstructorInitializers"] = "ReferenceOnly",
            ["FixNameCollisions"] = "ReferenceOnly",
            ["IntroduceUsingDeclarations"] = "ReferenceOnly",
            ["IntroduceQueryExpressions"] = "ReferenceOnly",
            ["CombineQueryExpressions"] = "ReferenceOnly",
            ["NormalizeBlockStatements"] = "ReferenceOnly",
            ["FlattenSwitchBlocks"] = "ReferenceOnly",
            ["AddXmlDocumentationTransform"] = "ReferenceOnly",
        };
        return map;
    }
}
