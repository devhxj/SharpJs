using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class ModuleTests : TranslationTest
{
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
            import { __sjs_i32Div, __sjs_taskNew as _79d67df45a182497 } from "./runtime.mjs";

            export function Divide(x, y) {
              x = x | 0;
              y = y | 0;
              return __sjs_i32Div(x, y);
            }
            export function Start() {
              return _79d67df45a182497();
            }

            """, files["app.js"]);
        Assert.Contains("export function __sjs_taskNew(", files["runtime.mjs"]);
        Assert.Contains("function SavePromiseCallbacks(", files["runtime.mjs"]);
        Assert.DoesNotContain("__sjs_taskDelay", files["runtime.mjs"]);
        Assert.DoesNotContain("__types.js", files.Keys);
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
            import { __set_current as _b58332e92c736100 } from "./counter.js";

            export function Clear() {
              let s0;
              s0 = 0;
              _b58332e92c736100(s0);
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
            import { square as _9e0ba8b26315400a } from "./math.js";

            export function Area(side) {
              return _9e0ba8b26315400a(side);
            }
            export function Four() {
              return _9e0ba8b26315400a(2);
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
                public static string Get(string _b5f6fc235f860ec3) => Shared.Read(_b5f6fc235f860ec3);
            }
            """;

        AssertScriptEqual("""
            import { read as _b5f6fc235f860ec3$1 } from "./shared.js";

            export function Get(_b5f6fc235f860ec3) {
              return _b5f6fc235f860ec3$1(_b5f6fc235f860ec3);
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
            import { current as _a6028b3175aaa19e } from "./counter.js";

            export function Read() {
              return _a6028b3175aaa19e;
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
            import { get_label as _a79de0b2d24ad37d } from "./strings.js";

            export function Caption() {
              return _a79de0b2d24ad37d();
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
