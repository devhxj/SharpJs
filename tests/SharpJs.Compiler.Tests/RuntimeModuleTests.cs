using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using SharpJs.Runtime.Core;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class RuntimeModuleTests
{
    [Theory]
    [InlineData("import { Run } from './consumer.js'; await Promise.resolve();", true)]
    [InlineData("export { Run as Start } from './consumer.js'; await 1;", true)]
    [InlineData("export * from './consumer.js'; for await (const item of []) {}", true)]
    [InlineData("import './consumer.js'; async function later() { await 1; }", false)]
    [InlineData("export * from './consumer.js'; const later = async () => await 1;", false)]
    [InlineData("await import('./consumer.js');", false)]
    public void RuntimeAsset_OnlyStaticCyclesWithTopLevelAwaitAreRejected(string prefix, bool blocked)
    {
        const string signature = "void External::Count()";
        var bindings = new BindingTable([new BindingEntry(signature, "count", prefix + "\nexport function count() {}", "test asset")]);
        using var fixture = new MetadataFixture();
        using var set = OpenConsumer(fixture, JsNaming.HashName(signature));
        var result = SharpJsCompiler.Compile(set, bindings);
        Assert.Equal(!blocked, result.Success);
        Assert.Equal(blocked, result.Files.IsEmpty);
        Assert.Equal(blocked, result.Diagnostics.Any(d => d.Id == DiagnosticIds.TlaInCycle));
        Assert.Contains(new ModuleDependency("consumer.js", "runtime.mjs"), result.ModuleDependencies);
        Assert.Equal(!prefix.StartsWith("await import", StringComparison.Ordinal),
            result.ModuleDependencies.Contains(new ModuleDependency("runtime.mjs", "consumer.js")));
    }

    [Fact]
    public void RuntimeAndCoreProjections_DoNotHideFunctionsInInlineTemplates()
    {
        var parser = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 });
        var types = new[] { typeof(SharpJs.Web.JsRuntime), typeof(SharpJs.Web.JsBigInt), typeof(SharpJs.Web.Error) }
            .Concat(Assembly.Load("SharpJs.Bindings.Core").GetTypes());
        foreach (var type in types)
        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                     BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            if (method.GetCustomAttribute<SharpJs.Web.ESInlineAttribute>() is not { } inline) continue;
            var nodes = new Stack<Node>();
            nodes.Push(parser.ParseExpression(inline.Template, null, true));
            while (nodes.TryPop(out var node))
            {
                Assert.False(node is FunctionExpression or ArrowFunctionExpression or ClassExpression,
                    $"{type.Name}.{method.Name} embeds a function in its projection");
                foreach (var child in node.ChildNodes) nodes.Push(child);
            }
        }
    }

    [Theory]
    [InlineData("export function /*keep local name*/ count(n) { return n ? count(n - 1) : 'export function count('; }", true)]
    [InlineData("export function missing() {}", false)]
    [InlineData("export function count(", false)]
    public void ExternalBinding_UsesAnExportAliasAndRejectsMissingOrInvalidCode(string source, bool valid)
    {
        const string signature = "int32 External::Count(int32)";
        var hash = JsNaming.HashName(signature);
        var bindings = new BindingTable([new BindingEntry(signature, "count", source, "test asset")]);
        using var fixture = new MetadataFixture();
        using var set = OpenConsumer(fixture, hash);
        var result = SharpJsCompiler.Compile(set, bindings);
        if (!valid)
        {
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.UnmappedApi);
            return;
        }
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var runtime = Assert.Single(result.Files, static file => file.RelativePath == "runtime.mjs");
        var module = new Parser().ParseModule(runtime.Content);
        var alias = Assert.Single(Assert.Single(module.Body.OfType<ExportNamedDeclaration>()).Specifiers);
        Assert.Equal(hash, Assert.IsType<Identifier>(alias.Exported).Name);
        Assert.Equal("count", Assert.IsType<Identifier>(alias.Local).Name);
        Assert.Contains("export function count(", runtime.Content, StringComparison.Ordinal);
        Assert.Contains("count(n - 1)", runtime.Content, StringComparison.Ordinal);
    }

    [Fact]
    public void AllExports_HaveCilBodiesAndCompileAsAStandaloneModule()
    {
        // The bootstrap emitter initializes reachable private fields to CLR defaults.
        Assert.Null(typeof(RuntimeModule).TypeInitializer);
        Assert.All(typeof(RuntimeModule).GetFields(BindingFlags.Static | BindingFlags.Public |
            BindingFlags.NonPublic | BindingFlags.DeclaredOnly), field => Assert.True(field.IsPrivate));
        var methods = typeof(RuntimeModule).GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.DeclaredOnly);
        Assert.NotEmpty(methods);
        Assert.All(methods, static method =>
        {
            Assert.StartsWith("__sjs_", method.Name, StringComparison.Ordinal);
            Assert.NotNull(method.GetMethodBody());
        });
        Assert.All(typeof(RuntimeModule).GetMethods(BindingFlags.Static | BindingFlags.NonPublic |
            BindingFlags.Public | BindingFlags.DeclaredOnly), static method =>
        {
            Assert.NotNull(method.GetMethodBody());
            Assert.Null(method.GetCustomAttribute<SharpJs.Web.ESInlineAttribute>());
            Assert.Null(method.GetCustomAttribute<SharpJs.Web.ESImportAttribute>());
        });
        var names = methods.Select(static m => m.Name).Order(StringComparer.Ordinal).ToArray();
        using var fixture = new MetadataFixture();
        using var set = OpenConsumer(fixture, names);
        var module = CompileRuntime(set);
        Assert.Equal(names, ExportedFunctions(module));
        Assert.DoesNotContain(module.Body, static node => node is ImportDeclaration);
    }

    [Theory]
    [InlineData("__sjs_missingHelper")]
    [InlineData("__sjs_decRoundDrop")]
    [InlineData("Deref")]
    public void MissingOrPrivateHelper_ProducesDiagnosticAndNoOutput(string name)
    {
        using var fixture = new MetadataFixture();
        using var set = OpenConsumer(fixture, name);
        var result = SharpJsCompiler.Compile(set);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains(name, StringComparison.Ordinal));
        Assert.Empty(result.Files);
    }

    [Fact]
    public async Task ReferenceHelpers_KeepDependenciesPrivateAndDistinguishRegularObjects()
    {
        using var fixture = new MetadataFixture();
        using var set = OpenConsumer(fixture, "__sjs_arrElemRef", "__sjs_decStr");
        var directory = Path.GetDirectoryName(set.Main.Path)!;
        var module = CompileRuntime(set, directory);
        Assert.Equal(["__sjs_arrElemRef", "__sjs_decStr"], ExportedFunctions(module));
        var internals = module.Body.OfType<FunctionDeclaration>().Select(static f => f.Id!.Name).ToArray();
        Assert.Contains("__sjs_ref", internals);
        Assert.Contains("Deref", internals);
        Assert.DoesNotContain("__sjs_decMake", internals);
        var script = Path.Combine(directory, "probe.mjs");
        File.WriteAllText(script, """
            import { __sjs_arrElemRef, __sjs_decStr } from "./runtime.mjs";
            const values = [{v: 123n, s: 2, get() { throw new Error("unmarked object dereferenced"); }}];
            const ref = __sjs_arrElemRef(values, 0, false);
            if (ref.$isRef !== true || ref.get() !== values[0]) throw new Error("bad element reference");
            if (__sjs_decStr(values[0]) !== "1.23") throw new Error("bad decimal object");
            ref.set({v: -7n, s: 3});
            if (values[0].v !== -7n || __sjs_decStr(ref) !== "-0.007") throw new Error("bad write through reference");
            console.log("ok");
            """);
        var result = await NodeHostClient.RunFileAsync(script, directory, TestContext.Current.CancellationToken);
        Assert.True(result.ExitCode == 0, result.Stderr);
        Assert.Equal("ok", result.Stdout.Trim());
    }

    private static Acornima.Ast.Module CompileRuntime(AssemblySet set, string? output = null)
    {
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var runtime = Assert.Single(result.Files, static file => file.RelativePath == "runtime.mjs");
        if (output is not null) result.WriteTo(output);
        return new Parser().ParseModule(runtime.Content);
    }

    private static string[] ExportedFunctions(Acornima.Ast.Module module) =>
        module.Body.OfType<ExportNamedDeclaration>()
            .Select(static e => Assert.IsType<FunctionDeclaration>(e.Declaration).Id!.Name)
            .Order(StringComparer.Ordinal).ToArray();

    // Each import is reachable through a synthetic consumer. Only linkage is tested here.
    private static AssemblySet OpenConsumer(MetadataFixture fixture, params string[] exports) =>
        fixture.OpenSingle("RuntimeConsumer", b =>
        {
            var attribute = b.AddTypeRef(b.CoreLib, "SharpJs.Web", "ESImportAttribute");
            var ctor = b.AddMemberRef(attribute, ".ctor", b.VoidMethodSig(true, 0, p => p.String(), p => p.String()));
            var signature = b.VoidMethodSig(false, 0);
            var methods = exports.Select((_, i) => new AssemblyBuilder.MethodSpec("Import" + i, signature,
                MethodAttributes.Private | MethodAttributes.Static)).ToList();
            methods.Add(new("Run", signature, Body: enc =>
            {
                for (var row = 1; row <= exports.Length; row++)
                {
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(row));
                }
                enc.OpCode(ILOpCode.Ret);
            }));
            b.AddStaticClass("", "Consumer", methods, modulePath: "consumer.js");
            for (var i = 0; i < exports.Length; i++)
            {
                var blob = new BlobBuilder();
                blob.WriteUInt16(1);
                blob.WriteSerializedString("runtime.mjs");
                blob.WriteSerializedString(exports[i]);
                blob.WriteUInt16(0);
                b.Metadata.AddCustomAttribute(MetadataTokens.MethodDefinitionHandle(i + 1), ctor, b.Metadata.GetOrAddBlob(blob));
            }
        });
}
