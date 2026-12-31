using Microsoft.CodeAnalysis;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using SharpJs.Tests;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>按真实模块说明符加载第三方声明。编译器只提供导入，外部实现由测试宿主提供。</summary>
public sealed class ExternalModuleTests : TranslationTest
{
    [Theory]
    [MemberData(nameof(ExternalModuleCases.Invalid), MemberType = typeof(ExternalModuleCases))]
    public void RejectsInvalidExternalDeclarationsBeforeEmission(string declaration, string code)
    {
        var result = Compile(ExternalModuleCases.WithEntry(declaration));
        Assert.Empty(result.Files);
        Assert.NotEmpty(result.Diagnostics);
        Assert.All(result.Diagnostics, d => Assert.Equal(code, d.Id));
    }

    private const string Declarations = """
        using System;
        using SharpJs.Web;
        #pragma warning disable CS0626
        [Chunk(Import = "./vendor/my #mod.mjs")]
        public static class Bridge
        {
            [Wire("default")] public static extern int Measure(int n);
            [Wire("count")] public static extern int Count { get; }
            [Wire("add")] public static extern int Sum(params object[] items);
            [Wire("echo")] public static extern T Identity<T>(T x);
            [Wire("call")] public static extern uint Run(Func<uint, uint> callback, uint arg);
            public static extern int Unused();
        }
        [Chunk(Import = "@local/plugin")]
        public static class Plugin
        {
            [Wire("add")] public static extern int Add(int value);
            [Wire("char")] public static extern char Read(char value);
        }
        """;
    private const string Application = """
        using System;
        using SharpJs.Web;
        internal sealed class Helper
        {
            public int Use(int x) => Plugin.Add(x) + Bridge.Measure(x);
        }
        [Chunk("pages/app.js")]
        public static class Api
        {
            public static int add(int x) => Bridge.Sum(1, x, 3);
            public static int use(int count) => new Helper().Use(count) + Bridge.Count;
            public static int hits() => Bridge.Count;
            public static int direct(int n) { Func<int, int> f = Bridge.Measure; return f(n); }
            public static char letter(char c) => Plugin.Read(c);
            public static uint echo(uint n) => Bridge.Identity(n);
            public static uint callback(uint n) => Bridge.Run(x => x, n);
        }
        """;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DirectAndIndirectImportsShareTheFinalBinding(bool library)
    {
        var dir = Directory.CreateTempSubdirectory("sharpjs-esm-");
        try
        {
            var app = Path.Combine(dir.FullName, "Application.dll");
            if (library)
            {
                var libraryPath = Path.Combine(dir.FullName, "Declarations.dll");
                EmitAssembly(libraryPath, Declarations);
                EmitAssembly(app, false, [MetadataReference.CreateFromFile(libraryPath)], Application);
            }
            else EmitAssembly(app, Declarations, Application);
            using var set = AssemblySet.Open(app, [dir.FullName, TestRuntime.Directory]);
            // 单独验证方法时没有模块发现阶段，必须按需读取同一份外部声明。
            Assert.True(set.Main.TryFindType("Api", out var owner));
            var reader = set.Main.Metadata;
            var echo = Assert.Single(reader.GetTypeDefinition(owner).GetMethods(),
                h => reader.StringComparer.Equals(reader.GetMethodDefinition(h).Name, "echo"));
            var diagnostics = new List<Diagnostics.Diagnostic>();
            var method = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
                echo, new TypeNameFormatter(set), Bindings.BindingTable.Default, diagnostics);
            Assert.Empty(diagnostics);
            Assert.NotNull(method);
            var call = Assert.Single(method.Blocks.SelectMany(b => b.Ops).OfType<IrCall>());
            var target = Assert.IsType<IrHostCallTarget>(call.Target);
            Assert.Equal("./vendor/my #mod.mjs", target.Member.Import);
            Assert.Equal("echo", target.Member.Name);
            Assert.Equal(Emit.ValueKind.UInt32, target.Web!.Result.Kind);

            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var js = Assert.Single(result.Files, f => f.RelativePath == "pages/app.js").Content;
            var types = Assert.Single(result.Files, f => f.RelativePath == "pages/app.d.ts").Content;
            Assert.Contains("default as $default", js);
            Assert.Contains("count as count$1", js);
            Assert.Contains("add as add$1", js);
            Assert.Contains("add as add$2", js);
            Assert.Contains("../vendor/my%20%23mod.mjs", js);
            Assert.DoesNotContain("Unused", js);
            Assert.DoesNotContain("Bridge", types);
            Assert.Contains("export function letter(c: string): string;", types);
            Assert.DoesNotContain(result.Files, f => f.RelativePath.Contains("vendor") || f.RelativePath.Contains("plugin"));
            Assert.DoesNotContain(result.ModuleDependencies, d => d.ToModule.Contains("vendor") || d.ToModule.Contains("plugin"));
            result.WriteTo(dir.FullName);
            var vendor = dir.CreateSubdirectory("vendor");
            var package = dir.CreateSubdirectory("node_modules/@local/plugin");
            var token = TestContext.Current.CancellationToken;
            await File.WriteAllTextAsync(Path.Combine(package.FullName, "package.json"),
                """{"type":"module","exports":"./index.js"}""", token);
            await File.WriteAllTextAsync(Path.Combine(package.FullName, "index.js"), """
                export const add = n => n + 100;
                export const char = c => c.toLowerCase();
                """, token);
            await File.WriteAllTextAsync(Path.Combine(vendor.FullName, "my #mod.mjs"), """
                import assert from "node:assert/strict";
                export let count = 0;
                export default function measure(n) { count++; return n * 2; }
                export function add(...values) { return values.reduce((a, b) => a + b, 0); }
                export function call(fn, arg) {
                    assert.equal(arg, 4294967295);
                    const value = fn(arg);
                    assert.equal(value, arg);
                    return value;
                }
                export function echo(x) { assert.equal(x, 4294967295); return x; }
                """, token);
            var file = Path.Combine(dir.FullName, "app.mjs");
            await File.WriteAllTextAsync(file, """
                import * as p from "./pages/app.js";
                import assert from "node:assert/strict";
                assert.deepEqual(Object.keys(p), ["add","callback","direct","echo","hits","letter","use"]);
                assert.equal(p.add(2), 6);
                assert.equal(p.hits(), 0);
                assert.equal(p.use(5), 116);
                assert.equal(p.direct(7), 14);
                assert.equal(p.hits(), 2);
                assert.equal(p.letter("X"), "x");
                assert.equal(p.echo(4294967295), 4294967295);
                assert.equal(p.callback(4294967295), 4294967295);
                """, token);
            var run = await NodeHostClient.RunFileAsync(file, cancellationToken: token);
            Assert.True(run.ExitCode == 0, run.Stderr);
        }
        finally { dir.Delete(true); }
    }
}
