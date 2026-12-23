using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class ModuleTests : TranslationTest
{
    [Fact]
    public void JazorMapProjectionUsesGenericHostAstForConstructionMethodsAndProperties()
    {
        var files = CompileAndEmitAll("""
            using SharpJs.Web;
            [ESModule("collections.js")]
            public static class Collections
            {
                public static int Run()
                {
                    var map = new Map<string, int>();
                    map["item"] = 40;
                    return map["item"] + (int)map.Size;
                }
            }
            """);
        AssertScriptEqual("""
            export function Run() {
              let l0 = null;
              let s0;
              let s1;
              let s2;
              s0 = new Map;
              l0 = s0;
              s0 = l0;
              s1 = "item";
              s2 = 40;
              s0.set(s1, s2);
              s0 = l0;
              s1 = "item";
              s0 = s0.get(s1) ?? null;
              s1 = l0;
              s1 = s1.size;
              s1 = s1 | 0;
              s0 = s0 + s1 | 0;
              return s0;
            }

            """, files["collections.js"]);
        Assert.DoesNotContain("types.mjs", files.Keys);
    }

    [Fact]
    public void DecimalComparisonAndConversionDoNotEmitTheBindingClassTwice()
    {
        var files = CompileAndEmitAll("""
            using SharpJs.Web;
            [ESModule("ledger.js")]
            public static class Ledger
            {
                public static bool EqualsAmount(decimal amount, int other) => amount == other;
            }
            """);
        Assert.DoesNotContain("types.mjs", files.Keys);
        Assert.Contains("CompareDecimal(", files["bindings.mjs"]);
        Assert.Contains("export function CompareDecimal(", files["runtime.mjs"]);
    }

    [Fact]
    public void DecimalFieldDefaultImportsOnlyTheZeroFactory()
    {
        var files = CompileAndEmitAll("""
            using SharpJs.Web;
            [ESModule("ledger.js")]
            public static class Ledger
            {
                public static readonly decimal Balance;
            }
            """);

        AssertScriptEqual("""
            import { _d98990037e09c84c } from "./bindings.mjs";

            export let Balance = _d98990037e09c84c();

            """, files["ledger.js"]);
        Assert.Contains("export function _d98990037e09c84c()", files["bindings.mjs"]);
        Assert.DoesNotContain("op_Addition", files["bindings.mjs"]);
    }

    [Fact]
    public void DecimalAdditionUsesTheSignatureExportWithoutAnotherAlias()
    {
        var files = CompileAndEmitAll("""
            using SharpJs.Web;
            [ESModule("ledger.js")]
            public static class Ledger
            {
                public static decimal Add(decimal a, decimal b) => a + b;
            }
            """);

        AssertScriptEqual("""
            import { _706c89c107aeb3d3 } from "./bindings.mjs";

            export function Add(a, b) {
              return _706c89c107aeb3d3(a, b);
            }

            """, files["ledger.js"]);
    }

    [Fact]
    public void EmptyStringFieldIsInlinedWithoutImportingItsModule()
    {
        var files = CompileAndEmitAll("""
            using SharpJs.Web;
            [ESModule("strings.js")]
            public static class Strings
            {
                public static string Empty() => string.Empty;
            }
            """);

        AssertScriptEqual("""
            export function Empty() {
              return "";
            }

            """, files["strings.js"]);
        Assert.DoesNotContain("bindings.mjs", files.Keys);
    }

    [Fact]
    public void TypedRuntimeReferenceAndImplicitOperationShareOneImport()
    {
        var code = """
            using SharpJs.Runtime;
            using SharpJs.Web;

            [ESModule("app.js")]
            public static class App
            {
                public static object Start() => RuntimeModule.CreateTask();
                public static int Divide(int x, int y) => x / y;
            }
            """;

        var files = CompileAndEmitAll(code);
        AssertScriptEqual("""
            import { CreateTask, DivideInt32 } from "./runtime.mjs";

            export function Divide(x, y) {
              x = x | 0;
              y = y | 0;
              return DivideInt32(x, y);
            }
            export function Start() {
              return CreateTask();
            }

            """, files["app.js"]);
        Assert.Contains("export function CreateTask(", files["runtime.mjs"]);
        Assert.Contains("function SavePromiseCallbacks(", files["runtime.mjs"]);
        Assert.DoesNotContain("export function DelayTask(", files["runtime.mjs"]);
        Assert.DoesNotContain("types.mjs", files.Keys);
    }

    [Fact]
    public void AliasedFieldWriteCallsItsOwnersSetter()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("counter.js")]
            public static class Counter
            {
                [ESName("current")] public static int Value;
            }

            [ESModule("view.js")]
            public static class View
            {
                public static void Clear() => Counter.Value = 0;
            }
            """;

        AssertScriptEqual("""
            import { __set_current } from "./counter.js";

            export function Clear() {
              let s0;
              s0 = 0;
              __set_current(s0);
              return;
            }

            """, CompileAndEmit(code, "view.js"));
    }

    [Fact]
    public void TwoCallersShareOneNamedImport()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("math.js")]
            public static class MathModule
            {
                [ESName("square")]
                public static double Square([ESName("x")] double value) => value * value;
            }

            [ESModule("app.js")]
            public static class App
            {
                public static double Area(double side) => MathModule.Square(side);
                public static double Four() => MathModule.Square(2);
            }
            """;

        var files = CompileAndEmitAll(code);
        Assert.Equal(4, files.Count);
        AssertScriptEqual("""
            export function square(x) {
              return x * x;
            }

            """, files["math.js"]);
        AssertScriptEqual("""
            export function square(x: number): number;

            """, files["math.d.ts"]);
        AssertScriptEqual("""
            import { square } from "./math.js";

            export function Area(side) {
              return square(side);
            }
            export function Four() {
              return square(2);
            }

            """, files["app.js"]);
    }

    [Fact]
    public void OnlyAConflictingAliasGetsASuffix()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("shared.js")]
            public static class Shared
            {
                [ESName("read")]
                public static string Read(string key) => key;
            }

            [ESModule("app.js")]
            public static class App
            {
                [ESName("read")] public static string Local() => "local";
                public static string Get(string _b5f6fc235f860ec3) => Shared.Read(_b5f6fc235f860ec3);
            }
            """;

        AssertScriptEqual("""
            import { read as _b5f6fc235f860ec3$1 } from "./shared.js";

            export function Get(_b5f6fc235f860ec3) {
              return _b5f6fc235f860ec3$1(_b5f6fc235f860ec3);
            }
            export function read() {
              return "local";
            }

            """, CompileAndEmit(code, "app.js"));
    }

    [Fact]
    public void DistinctAliasesAllowOverloadedExports()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("echo.js")]
            public static class Echo
            {
                [ESName("text")] public static string Read(string s) => s;
                [ESName("number")] public static double Read(double n) => n;
                public static string Forward(string s) => Read(s);
            }
            """;

        AssertScriptEqual("""
            export function Forward(s) {
              return text(s);
            }
            export function number(n) {
              return n;
            }
            export function text(s) {
              return s;
            }

            """, CompileAndEmit(code, "echo.js"));
    }

    [Fact]
    public void FieldAliasDeterminesLiveBindingAndSetterName()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("counter.js")]
            public static class Counter
            {
                [ESName("current")] public static int Value;
            }

            [ESModule("view.js")]
            public static class View
            {
                public static int Read() => Counter.Value;
            }
            """;

        var files = CompileAndEmitAll(code);
        AssertScriptEqual("""
            export let current = 0;
            export function __set_current($v) {
              current = $v | 0;
            }

            """, files["counter.js"]);
        AssertScriptEqual("""
            import { current } from "./counter.js";

            export function Read() {
              return current;
            }

            """, files["view.js"]);
        AssertScriptEqual("""
            export let current: number;

            """, files["counter.d.ts"]);
    }

    [Fact]
    public void PropertyAliasNamesTheGetterAcrossModules()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("strings.js")]
            public static class Strings
            {
                [ESName("label")] public static string Label => "OK";
            }

            [ESModule("ui.js")]
            public static class Ui
            {
                public static string Caption() => Strings.Label;
            }
            """;

        var files = CompileAndEmitAll(code);
        AssertScriptEqual("""
            export function get_label() {
              return "OK";
            }

            """, files["strings.js"]);
        AssertScriptEqual("""
            import { get_label } from "./strings.js";

            export function Caption() {
              return get_label();
            }

            """, files["ui.js"]);
    }

    [Fact]
    public void GenericIdentityKeepsItsDeclarationTypeParameter()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("generic.js")]
            public static class Generic
            {
                public static T Identity<T>(T value) => value;
            }
            """;

        var files = CompileAndEmitAll(code);
        AssertScriptEqual("""
            export function Identity(value) {
              return value;
            }

            """, files["generic.js"]);
        AssertScriptEqual("""
            export function Identity<T0>(value: T0): T0;

            """, files["generic.d.ts"]);
    }

    [Fact]
    public void ClosedCallsUseOneErasedPublicExport()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("generic.js")]
            public static class Generic
            {
                [ESName("identity")]
                public static T Identity<T>(T value) => value;
                public static string Local(string value) => Identity(value);
            }

            [ESModule("app.js")]
            public static class App
            {
                public static double Number(double x) => Generic.Identity(x);
                public static string Text(string s) => Generic.Identity(s);
            }
            """;

        var files = CompileAndEmitAll(code);
        AssertScriptEqual("""
            export function Local(value) {
              return identity(value);
            }
            export function identity(value) {
              return value;
            }

            """, files["generic.js"]);
        AssertScriptEqual("""
            export function Local(value: string): string;
            export function identity<T0>(value: T0): T0;

            """, files["generic.d.ts"]);
        AssertScriptEqual("""
            import { identity } from "./generic.js";

            export function $Number(x) {
              return identity(x);
            }
            export function Text(s) {
              return identity(s);
            }

            """, files["app.js"]);
    }

    [Fact]
    public void PrivateGenericAliasStillDistinguishesClosedInstances()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("app.js")]
            public static class App
            {
                [ESName("copy")]
                private static T Copy<T>(T value) => value;
                public static double Numeric(double x) => Copy(x);
                public static string Text(string s) => Copy(s);
            }
            """;

        AssertScriptEqual("""
            export function Numeric(x) {
              return copy__G_float64(x);
            }
            export function Text(s) {
              return copy__G_string(s);
            }
            function copy__G_float64(value) {
              return value;
            }
            function copy__G_string(value) {
              return value;
            }

            """, CompileAndEmit(code, "app.js"));
    }

    [Fact]
    public void ExplicitSetterNameOverridesOnlyItsOwnAccessor()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("state.js")]
            public static class State
            {
                [ESName("snapshot")]
                public static string Value
                {
                    get => "ready";
                    [ESName("restore")] set { }
                }
            }

            [ESModule("app.js")]
            public static class App
            {
                public static void Reset() => State.Value = "ready";
            }
            """;

        var files = CompileAndEmitAll(code);
        AssertScriptEqual("""
            export function get_snapshot() {
              return "ready";
            }
            export function restore(value) {
              return;
            }

            """, files["state.js"]);
        AssertScriptEqual("""
            import { restore } from "./state.js";

            export function Reset() {
              let s0;
              s0 = "ready";
              restore(s0);
              return;
            }

            """, files["app.js"]);
    }

    [Fact]
    public void PruneUnreferencedPrivateFunctions()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("api.js")]
            public static class Api
            {
                public static string Greeting() => Hello();
                private static string Hello() => "你好";
                private static string Unused() => "unused";
            }
            """;

        AssertScriptEqual("""
            export function Greeting() {
              return Hello();
            }
            function Hello() {
              return "你好";
            }

            """, CompileAndEmit(code, "api.js"));
    }
}
