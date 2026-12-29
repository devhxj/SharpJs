using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>核对真实 JS 的操作数、调用目标和依赖。四种配置与语言差分共用输入。</summary>
public sealed class ComparerTests : TranslationTest
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task OnlyImmediateProvenScalarConsumersDropTheFactory(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "ScalarComparers", optimize, maps, "generics");
            var functions = Functions(Parse(result, "probe.js"));
            foreach (var type in new[] { "int8", "uint8", "int16", "uint16", "int32", "uint32", "char", "int64", "uint64", "string" })
            {
                var equal = functions["Equal__G_" + type];
                if (optimize)
                {
                    Assert.Empty(Nodes(equal).OfType<CallExpression>());
                    Assert.True(Assert.Single(Nodes(equal).OfType<ReturnStatement>()).Argument is
                        BinaryExpression { Operator: Operator.StrictEquality, Left: Identifier { Name: "a" }, Right: Identifier { Name: "b" } });
                }
                else Assert.Single(Calls(Assert.Single(Calls(equal, "EqualityComparerEquals")), "EqualityComparerDefault"));
            }
            foreach (var type in new[] { "int8", "uint8", "int16", "uint16", "int32", "uint32" })
            {
                var hash = functions["Hash__G_" + type];
                if (optimize)
                    Assert.True(Assert.Single(Nodes(hash).OfType<ReturnStatement>()).Argument is
                        BinaryExpression { Operator: Operator.BitwiseOr, Left: Identifier, Right: NumericLiteral { Value: 0 } });
                else Assert.Single(Calls(Assert.Single(Calls(hash, "EqualityComparerHash")), "EqualityComparerDefault"));
            }
            foreach (var type in new[] { "float32", "float64", "bool", "System_2ENullable_3Cint32_3E" })
                Assert.Single(Calls(functions["Equal__G_" + type], "EqualityComparerEquals"));
            foreach (var type in new[] { "char", "int64", "float64", "System_2ENullable_3Cint32_3E" })
                Assert.Single(Calls(functions["Hash__G_" + type], "EqualityComparerHash"));
            Assert.Equal([1d, 2d, 3d], Calls(functions["Run"], "Mark").Select(c => Assert.IsType<NumericLiteral>(c.Arguments[0]).Value));
            if (optimize)
                Assert.Contains(Nodes(functions["Run"]).OfType<BinaryExpression>(), b => b is
                    { Operator: Operator.StrictEquality, Left: CallExpression { Callee: Identifier { Name: "Mark" } },
                        Right: CallExpression { Callee: Identifier { Name: "Mark" } } });
            await Expect(dir, result, 69);

            var records = CompileCase(dir, "RecordObject", optimize, maps);
            var entry = Parse(records, "probe.js");
            var compares = Nodes(entry).OfType<MethodDefinition>().Where(m => m.Key is Identifier { Name: "Equals__Item" or "Equals__Cell" }).ToArray();
            Assert.Equal(2, compares.Length);
            Assert.Equal(optimize ? 0 : 3, compares.Sum(m => Calls(m, "EqualityComparerEquals").Count()));
            if (optimize)
                Assert.Equal(3, compares.SelectMany(Nodes).OfType<BinaryExpression>().Count(b => b is
                    { Operator: Operator.StrictEquality, Left: MemberExpression, Right: MemberExpression }));
            await Expect(dir, records, 0);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task ClosedDispatchUsesTheRealClassAndInterfaceSlots(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "ComparerDispatch", optimize, maps, "generics");
            var module = Parse(result, "probe.js");
            var functions = Functions(module);
            var classes = Nodes(module).OfType<ClassDeclaration>().ToArray();
            var user = Assert.Single(classes, c => c.Id!.Name.EndsWith("_2FParity", StringComparison.Ordinal));
            var parent = Assert.Single(classes, c => c.Id!.Name == Assert.IsType<Identifier>(user.SuperClass).Name);
            var methods = Methods(parent);
            Assert.Contains("$ctor__", methods);
            Assert.DoesNotContain(methods, name => name.StartsWith("$new", StringComparison.Ordinal));
            var slots = Methods(user);
            foreach (var method in new[] { "ViaBase", "ViaInterface", "ViaDelegate" })
            {
                var function = functions[method];
                var prefix = method == "ViaBase" ? "$v$" : "$i$";
                var bridges = Nodes(function).OfType<CallExpression>().Select(c => c.Callee)
                    .OfType<MemberExpression>().Select(m => m.Property).OfType<Identifier>()
                    .Where(id => id.Name.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
                Assert.Equal(2, bridges.Length);
                Assert.All(bridges, bridge => Assert.Contains(bridge.Name, slots));
                Assert.Single(Calls(function, "EqualityComparerEquals"));
                Assert.Single(Calls(function, "EqualityComparerHash"));
            }
            var constrained = functions["ViaConstraint__G_Entry_2FCounter"];
            Assert.Empty(Calls(constrained, "EqualityComparerEquals"));
            Assert.Empty(Calls(constrained, "EqualityComparerHash"));
            Assert.Empty(Calls(constrained, "Box"));
            Assert.Equal(2, MemberCalls(constrained, "get").Count());
            var nullReceiver = functions["NullReceiver"];
            var marks = Calls(nullReceiver, "Mark").ToArray();
            Assert.Equal(5, marks.Length);
            var checks = Calls(nullReceiver, "EnsureNotNull").ToArray();
            Assert.Equal(2, checks.Length);
            Assert.True(marks[1].End < checks[0].Start && marks[3].End < checks[1].Start);
            await Expect(dir, result, 57);
            var variants = CompileCase(dir, "ComparerVariance", optimize, maps, "generics");
            var item = Assert.Single(Nodes(Parse(variants, "probe.js")).OfType<ClassDeclaration>(),
                c => c.Id!.Name.EndsWith("_2FItem", StringComparison.Ordinal));
            Assert.Contains("$objectEquals", Methods(item));
            Assert.Contains("$equals:Entry/Item", Methods(item));
            await Expect(dir, variants, 61);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task CustomKeyCallbacksReceiveTheOriginalReceiverAndSeparateArguments(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "CustomComparers", optimize, maps, "collections");
            var module = Parse(result, "probe.js");
            var bridges = Nodes(module).OfType<ClassDeclaration>().SelectMany(Methods).ToHashSet();
            var factories = Nodes(module).OfType<CallExpression>().Where(c => c.Callee is Identifier id &&
                id.Name.StartsWith("WithComparer", StringComparison.Ordinal)).ToArray();
            Assert.NotEmpty(factories);
            foreach (var call in factories)
            {
                Assert.Equal(5, call.Arguments.Count);
                var equal = Assert.IsType<StringLiteral>(call.Arguments[^2]).Value;
                var hash = Assert.IsType<StringLiteral>(call.Arguments[^1]).Value;
                Assert.Contains(equal, bridges);
                Assert.Contains(hash, bridges);
                Assert.NotEqual(equal, hash);
            }
            var runtime = Functions(Parse(result, "bcl/RuntimeModule.js"));
            Assert.Single(Calls(runtime["ValueArgument"], "Clone"));
            Assert.Single(Calls(runtime["ValueArgument"], "IsBox"));
            var keys = Functions(Parse(result, "bcl/KeyCollectionModule.js"));
            Assert.Empty(Calls(keys["AttachKeyComparer"], "Clone"));
            Assert.Single(Calls(keys["KeySlot"], "ValueHash"));
            Assert.Contains(Nodes(keys["KeySlot"]).OfType<CallExpression>(), c =>
                c.Callee is MemberExpression { Computed: true } && c.Arguments.Count == 2);
            await Expect(dir, result, 52);
            var ordinal = CompileCase(dir, "OrdinalComparers", optimize, maps, "collections");
            var compare = Functions(Parse(ordinal, "bcl/StringComparerModule.js"))["Compare"];
            Assert.Equal(2, Calls(compare, "OrdinalUpper").Count());
            Assert.Empty(MemberCalls(compare, "toLowerCase"));
            await Expect(dir, ordinal, 46);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task EnumBaseMethodsReceiveBoxesAfterArgumentEvaluation(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "EnumFlags", optimize, maps, "enums");
            var functions = Functions(Parse(result, "probe.js"));
            foreach (var suffix in new[] { "E", "High", "Wide" })
            {
                var generic = functions["Generic__G_Entry_2F" + suffix];
                Assert.Empty(Calls(generic, "CreateReference"));
                Assert.Empty(MemberCalls(generic, "get"));
                var tables = Calls(generic, "BoxEnum").Select(c => Assert.IsType<Identifier>(c.Arguments[1]).Name).ToArray();
                Assert.Equal(2, tables.Length);
                Assert.Equal(tables[0], tables[1]);
                Assert.Single(Calls(generic, "EnumHasFlag"));
            }
            var mutation = functions["Mutate__G_Entry_2FE"];
            var change = Assert.Single(Calls(mutation, "Replace__G_Entry_2FE"));
            Assert.Single(Calls(change, "CreateReference"));
            var read = Assert.Single(Calls(mutation, "BoxEnum"), c => c.Arguments[0] is Identifier { Name: "receiver" });
            Assert.True(change.End < read.Start);
            Assert.Empty(Calls(functions["Matches"], "BoxEnum"));
            await Execute(dir, result, """
                import { Run } from "./probe.js";
                import assert from "node:assert/strict";
                for (const x of [-1, 0, 1, 2, 3, 4]) assert.equal(Run(x), (x & 2) >>> 1);
                """);
        }
        finally { dir.Delete(true); }
    }

    private static string[] Methods(ClassDeclaration type) => Nodes(type).OfType<MethodDefinition>()
        .Select(m => m.Key switch { Identifier id => id.Name, StringLiteral text => text.Value, _ => "" }).ToArray();
}
