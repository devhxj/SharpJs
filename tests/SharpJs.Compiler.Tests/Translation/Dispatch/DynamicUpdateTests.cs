using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class DynamicUpdateTests : TranslationTest
{
    [Theory]
    [InlineData("items[0]++", "DynamicUnary", "DynamicBinary")]
    [InlineData("items[0] += 7", "DynamicBinary", "DynamicUnary")]
    public void CompoundIndexPlansOnlyTheRequiredArithmetic(string update, string expected, string unused)
    {
        var result = CompileApplication($$"""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Run(int n)
                {
                    dynamic items = new[] { n };
                    {{update}};
                    return (int)items[0];
                }
            }
            """, set =>
        {
            using var session = new ILAstSession(set, execution: true);
            Assert.True(set.Main.TryFindType("Probe", out var type));
            var method = Assert.Single(set.Main.Metadata.GetTypeDefinition(type).GetMethods());
            var tree = session.Read(set.Main, method, cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(tree.Function);
            var operations = tree.Dependencies.Helpers(new(set, Instantiation.Empty)).Select(op => op.ToString()).ToArray();
            Assert.Contains(expected, operations);
            Assert.DoesNotContain(unused, operations);
            Assert.Contains("DynamicGetIndex", operations);
            Assert.Contains("DynamicSetIndex", operations);
            return SharpJsCompiler.Compile(set);
        });
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.DoesNotContain(unused, js);
        Assert.Single(Calls(Functions(Parse(result, "probe.js"))["Run"], expected));
    }

    [Fact]
    public async Task GetterSetterAndCheckedArithmeticFollowCilEvaluationOrder()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                private static int log;
                private static int Trace(int n) { log = log * 10 + n; return 0; }
                private sealed class Item
                {
                    private int x = 5;
                    public int Value { get { Trace(2); return x; } set { Trace(4); x = value; } }
                    public int this[int i] { get { Trace(2); return x+i; } set { Trace(4); x = value; } }
                }
                private static dynamic Get() { Trace(1); return new Item(); }
                public static int Step()
                {
                    log = 0;
                    int old = Get().Value++;
                    return log*10+old;
                }
                public static int Down()
                {
                    log = 0;
                    int next = --Get()[Trace(3)];
                    return log*10+next;
                }
                public static int Order()
                {
                    log = 0;
                    int sum = Get()[Trace(3)] += Trace(6)+1;
                    return log*10+sum;
                }
                public static int Overflow()
                {
                    dynamic x = int.MaxValue;
                    try { checked { x += 1; } }
                    catch (OverflowException) { return 3; }
                    return 4;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var functions = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "Down", "Order" })
        {
            Assert.Single(Calls(functions[name], "DynamicGetIndex"));
            Assert.Single(Calls(functions[name], "DynamicSetIndex"));
            Assert.Single(Calls(functions[name], "Get"));
        }
        Assert.Single(Calls(functions["Step"], "DynamicGetMember"));
        Assert.Single(Calls(functions["Step"], "DynamicSetMember"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Step(), 1245);
                assert.equal(p.Down(), 13244);
                assert.equal(p.Order(), 132646);
                assert.equal(p.Overflow(), 3);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public Task LocalUpdatesAndShortCircuitTestsPreserveBinderTypes() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int hits;
            private static bool SideEffect() { hits++; return true; }
            public static int And(int x)
            {
                hits = 0;
                dynamic first = x > 0;
                if (first && SideEffect()) return 10 + hits;
                return hits;
            }
            public static int Or(int x)
            {
                hits = 0;
                dynamic first = x > 0;
                return (first || SideEffect()) ? 20 + hits : 0;
            }
            public static int Update(int x)
            {
                dynamic item = x;
                int old = (int)item++;
                int increased = (int)item;
                return old * 100 + increased * 10 + (int)--item;
            }
            public static int Logical(int x)
            {
                dynamic first = x != 0;
                dynamic other = x < 0;
                dynamic either = first || other;
                return (bool)either ? ((bool)!other ? 2 : 1) : 0;
            }
            public static int RejectInteger(int x)
            {
                dynamic candidate = x;
                try { return candidate ? 1 : 0; }
                catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException) { return -7; }
            }
            public static int Checked(int x)
            {
                dynamic item = x;
                checked { item += 3; item *= 4; item -= 1; }
                return (int)item;
            }
            public static int Modify(int x)
            {
                dynamic item = x;
                item *= 3;
                item -= 4;
                item /= 2;
                item %= 5;
                item |= 4;
                item ^= 2;
                item &= 7;
                item <<= 3;
                item >>= 1;
                return (int)item;
            }
        }
        """, [-3, -1, 0, 1, 4], module =>
    {
        var functions = Functions(module);
        Assert.Single(Calls(functions["And"], "DynamicIsFalse"));
        Assert.Single(Calls(functions["Logical"], "DynamicIsTrue"));
        Assert.Single(Calls(functions["And"], "SideEffect"));
        Assert.Single(Calls(functions["Or"], "SideEffect"));
        Assert.Single(Calls(functions["RejectInteger"], "DynamicIsTrue"));
        var modify = functions["Modify"];
        Assert.Empty(MemberCalls(modify, "get"));
        Assert.Empty(MemberCalls(modify, "set"));
        Assert.Equal(["Multiply", "Subtract", "Divide", "Modulo", "Or", "ExclusiveOr", "And", "LeftShift", "RightShift"],
            Calls(modify, "DynamicBinary").Select(call => Assert.IsType<StringLiteral>(call.Arguments[2]).Value));
        var checkedCalls = Calls(functions["Checked"], "DynamicBinary").ToArray();
        Assert.Equal(3, checkedCalls.Length);
        Assert.All(checkedCalls, call => Assert.Equal(1, Assert.IsType<NumericLiteral>(call.Arguments[3]).Value));
    });

    [Fact]
    public Task DynamicComputationKeepsTheOriginalStorageAndEvaluationOrder() => CompareExports("""
        public sealed class Cell
        {
            public dynamic Value { get; set; }
            public dynamic Field;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int order;
            static Cell Get(Cell cell) { order = order * 10 + 1; return cell; }
            static int Change(Cell cell) { order = order * 10 + 2; cell.Value = 100; return 3; }
            public static int Property(int x)
            {
                order = 0;
                var cell = new Cell { Value = x };
                Get(cell).Value *= Change(cell);
                return order * 100 + (int)cell.Value;
            }
            public static int Field(int x) { var c = new Cell { Field = x }; c.Field *= 3; return (int)c.Field; }
            public static int Element(int x) { dynamic[] list = { x }; list[0] *= 2; return (int)list[0]; }
            public static int Member(int x)
            {
                dynamic c = new Cell { Field = x };
                int old = (int)c.Field++;
                c.Field *= 3;
                return old * 10 + (int)c.Field;
            }
            public static int Index(int x)
            {
                dynamic items = new int[] { x };
                int old = (int)items[0]--;
                items[0] *= 2;
                return old * 100 + (int)items[0];
            }
        }
        """, [-4, 0, 3, 7], module =>
    {
        var functions = Functions(module);
        var property = functions["Property"];
        Assert.Single(Calls(property, "Get"));
        Assert.Single(Calls(property, "Change"));
        Assert.Empty(MemberCalls(property, "get"));
        Assert.Empty(MemberCalls(property, "set"));
        var writes = MemberCalls(property, "set_Value").ToArray();
        Assert.Equal(2, writes.Length);
        Assert.Single(Calls(writes[1], "DynamicBinary"));
        Assert.Equal(2, MemberCalls(property, "get_Value").Count());
        Assert.Single(Calls(functions["Field"], "DynamicBinary"));
        Assert.Empty(Calls(functions["Field"], "DynamicSetMember"));
        Assert.Single(Calls(functions["Element"], "DynamicBinary"));
        Assert.Empty(Calls(functions["Element"], "DynamicSetIndex"));
        Assert.Equal(2, Calls(functions["Index"], "DynamicSetIndex").Count());
        Assert.Equal(2, Calls(functions["Member"], "DynamicSetMember").Count());
    });

    [Fact]
    public Task CompoundAccessKeepsItsSetterWithoutASeparateAssignment() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private sealed class Cell
            {
                private int current = 12;
                public int this[int index] { get => current + index; set => current = value - index; }
                public int Count { get => current; set => current = value; }
                public int Read { get => current; set => current = value; }
            }
            public static int Run(int x)
            {
                dynamic view = new Cell();
                int after = view[3] += x;
                int doubled = view.Count *= 2;
                return (int)view.Read * 100 + after + doubled;
            }
        }
        """, [-2, 0, 5], module =>
    {
        var methods = Nodes(module).OfType<MethodDefinition>().Select(m => Assert.IsType<Identifier>(m.Key).Name);
        Assert.Contains("set_Item", methods);
        Assert.Contains("set_Count", methods);
        Assert.DoesNotContain("set_Read", methods);
        var run = Functions(module)["Run"];
        Assert.Single(Calls(run, "DynamicSetIndex"));
        Assert.Single(Calls(run, "DynamicSetMember"));
    });
}
