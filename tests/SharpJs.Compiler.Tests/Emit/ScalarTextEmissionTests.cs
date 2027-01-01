using Acornima.Ast;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>检查最终模块的表达式、常量、依赖和运行行为。两种源映射设置都使用同一份带符号的程序集。</summary>
public sealed class ScalarTextEmissionTests : TranslationTest
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task IntegerAndEnumReceiversKeepTheirStorageSemantics(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Example.dll");
            EmitAssembly(path, true, """
                using System;
                using SharpJs.Web;
                [Chunk("integer.mjs")]
                public static class Integer
                {
                    public static string Direct(int n) => n.ToString();
                    public static string Unsigned(uint n) => n.ToString();
                    public static string Wide(ulong n) => n.ToString();
                    public static string Generic(int n) => Text(n);
                    private static string Text<T>(T n) where T : struct => n.ToString();
                }
                [Chunk("storage.mjs")]
                public static class Storage
                {
                    private sealed class Cell { public int Value; }
                    public static int Calls;
                    private static int Index(int n) { Calls++; return n; }
                    public static string Element(int[] data, int n) => data[Index(n)].ToString();
                    public static string Field(int n)
                    {
                        Cell cell = n < 0 ? null : new Cell { Value = n };
                        return cell.Value.ToString();
                    }
                }
                [Chunk("alias.mjs")]
                public static class Alias
                {
                    private static string Read(ref int value) { value++; return value.ToString(); }
                    public static string Update(int n) => Read(ref n) + "/" + n.ToString();
                }
                [Chunk("enum.mjs")]
                public static class Names
                {
                    [Flags] private enum Bits : ulong { A = 1, B = 1UL << 63 }
                    public static string First = Bits.A.ToString();
                    public static string Direct(int n) => ((Bits)n).ToString();
                    private static string Name<T>(T value) where T : Enum => value.ToString();
                    public static string Generic() => Name(Bits.B);
                    private static string Text(object value) => value.ToString();
                    public static string Boxed() => Text(Bits.A | Bits.B);
                    public static string Plain() => Text(1);
                    public static string Other() => Text(DayOfWeek.Monday);
                }
                """);
            using var set = AssemblySet.Open(path, [dir.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set, sourceMap: maps);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            string FileText(string file) => Assert.Single(result.Files, f => f.RelativePath == file).Content;

            var integer = FileText("integer.mjs");
            Assert.DoesNotContain("import ", integer);
            Assert.DoesNotContain("=>", integer);
            Assert.Contains("return String(n);", integer);
            Assert.Contains("return String(n >>> 0);", integer);
            Assert.Contains("String(BigInt.asUintN(64,", integer);
            var storage = FileText("storage.mjs");
            Assert.Contains("GetArrayElement(", storage);
            Assert.DoesNotContain("GetArrayElementReference", storage);
            Assert.DoesNotContain("CreateReference", storage);
            Assert.Contains(".get()", FileText("alias.mjs"));

            var text = FileText("enum.mjs");
            var module = new Acornima.Parser().ParseModule(text);
            var tables = module.Body.OfType<VariableDeclaration>().Where(d => d.Kind == VariableDeclarationKind.Const)
                .SelectMany(d => d.Declarations).Where(d => d.Init is ObjectExpression).ToArray();
            Assert.Equal(2, tables.Length);
            var masks = tables.SelectMany(d => ((ObjectExpression)d.Init!).Properties.OfType<ObjectProperty>())
                .Where(p => p.Key is Identifier { Name: "values" })
                .SelectMany(p => Assert.IsType<ArrayExpression>(p.Value).Elements.OfType<BigIntLiteral>());
            Assert.Single(masks, n => n.Value == (System.Numerics.BigInteger.One << 63));
            Assert.Contains("EnumToString(value,", text);
            Assert.DoesNotContain("CreateReference", text);
            var runtime = string.Join('\n', result.GeneratedModules.Paths.Select(FileText));
            Assert.DoesNotContain("CreateDelegate", runtime);
            Assert.DoesNotContain("DecorateDelegate", runtime);
            Assert.DoesNotContain(".split(", runtime);
            var box = Functions(Parse(result, "bcl/EnumModule.js"))["BoxEnum"];
            Assert.Single(Nodes(box).OfType<AssignmentExpression>(), a =>
                a.Left is MemberExpression { Computed: false, Property: Identifier { Name: "EnumMap" } } &&
                a.Right is Identifier { Name: "map" });
            Assert.Equal(maps, result.Files.Any(f => f.RelativePath == "enum.mjs.map"));

            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as n from "./integer.mjs";
                import * as s from "./storage.mjs";
                import * as a from "./alias.mjs";
                import * as e from "./enum.mjs";
                assert.equal(n.Direct(-2147483648), "-2147483648");
                assert.equal(n.Generic(-3), "-3");
                assert.equal(n.Unsigned(-1), "4294967295");
                assert.equal(n.Wide(18446744073709551615n), "18446744073709551615");
                assert.equal(a.Update(6), "7/7");
                assert.throws(() => s.Element([4, 7], 1), x => x.name === "System.InvalidCastException");
                assert.equal(s.Element(Int32Array.of(4, 7), 1), "7");
                assert.throws(() => s.Element(new Int32Array(), 0), x => x.name === "System.IndexOutOfRangeException");
                assert.equal(s.Calls, 2);
                assert.equal(s.Field(9), "9");
                assert.throws(() => s.Field(-1), x => x.name === "System.NullReferenceException");
                assert.equal(e.First, "A");
                assert.equal(e.Direct(3), "3");
                assert.equal(e.Generic(), "B");
                // 最高位和最低位必须同时参与有名标志的组合。
                assert.equal(e.Boxed(), "A, B");
                assert.equal(e.Plain(), "1");
                assert.equal(e.Other(), "Monday");
                """);
        }
        finally { dir.Delete(true); }
    }
}
