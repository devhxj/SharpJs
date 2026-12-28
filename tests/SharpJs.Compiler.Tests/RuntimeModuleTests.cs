using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using SharpJs.Runtime;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class RuntimeModuleTests
{
    [Fact]
    public void BootstrapContractIsInternalToTheRuntime()
    {
        foreach (var type in new[] { typeof(SharpJs.Bindings.JazorAttribute), typeof(SharpJs.Bindings.Op) })
        {
            Assert.Same(typeof(RuntimeModule).Assembly, type.Assembly);
            Assert.True(type.IsNotPublic);
        }
    }

    [Fact]
    public void OperationIdentityCannotBeReassignedToAnotherExport()
    {
        var table = new BindingDeclarations();
        table.RegisterOperation(Ir.RuntimeOp.DivI4, 0x06000001);
        table.RegisterOperation(Ir.RuntimeOp.DivI4, 0x06000001);
        Assert.Throws<InvalidDataException>(() => table.RegisterOperation(Ir.RuntimeOp.DivI4, 0x06000002));
        Assert.Equal(0x06000001, table.Operations[Ir.RuntimeOp.DivI4]);
    }

    [Fact]
    public void CompileRequiresCallSiteSemanticsAndImportsUseTheDeclaringMethod()
    {
        using var set = AssemblySet.Open(typeof(RuntimeModule).Assembly.Location);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
        Assert.Empty(diagnostics);
        foreach (var row in WhiteList.Runtime.Members)
        {
            Assert.True(bindings.TryGet(row.Signature, out var entry), row.Signature);
            if (row.Kind == BindingKind.Compile)
            {
                // 每个接管点都应有可指出的编译器工作。只有导出名或协议身份的实现用 Import。
                Assert.True(row.Operation switch
                {
                    Ir.RuntimeOp.NewException => entry.ExceptionConstructor != null,
                    Ir.RuntimeOp.AsyncBuilderStart or Ir.RuntimeOp.AsyncBuilderAwait =>
                        SignatureTemplate.TryParse(row.Signature, true, out var target) &&
                        target.Parameters is [.., { Suffix: "&" }],
                    Ir.RuntimeOp.ObjectString => row.RawStack,
                    _ => false
                }, row.Signature);
                Assert.Null(entry.SelfHosted);
            }
            else if (row.Kind == BindingKind.Import)
            {
                var implementation = Assert.IsType<SelfHostedBinding>(entry.SelfHosted);
                Assert.True(implementation.IsRuntime);
                Assert.Equal(WhiteList.RuntimePath, implementation.ModulePath);
                Assert.Equal(row.Token, implementation.Token);
                Assert.Equal(typeof(RuntimeModule).Module.ResolveMethod(row.Token)!.Name, implementation.ExportName);
            }
        }
    }

    [Theory]
    [InlineData("import { Run } from './consumer.js'; await Promise.resolve();", true)]
    [InlineData("export { Run as Start } from './consumer.js'; await 1;", true)]
    [InlineData("export * from './consumer.js'; for await (const item of []) {}", true)]
    [InlineData("import './consumer.js'; async function later() { await 1; }", false)]
    [InlineData("export * from './consumer.js'; const later = async () => await 1;", false)]
    [InlineData("await import('./consumer.js');", false)]
    public void ModuleGraph_OnlyStaticCyclesWithTopLevelAwaitAreRejected(string prefix, bool blocked)
    {
        var parser = new Parser();
        var builder = new ModuleDocument.Builder();
        foreach (var statement in parser.ParseModule(prefix).Body) builder.Add(statement);
        var entry = new ModuleDocument("consumer.js",
            parser.ParseModule("import './worker.js'; export function Run() {}"), false, null, null);
        var diagnostics = new List<Diagnostic>();
        var edges = ModuleGraph.Link([entry, builder.Build("worker.js")], diagnostics, Modules.GeneratedModules.Defaults);
        Assert.Equal(blocked, diagnostics.Any(d => d.Id == DiagnosticIds.TlaInCycle));
        Assert.Contains(new ModuleDependency("consumer.js", "worker.js"), edges);
        Assert.Equal(!prefix.StartsWith("await import", StringComparison.Ordinal),
            edges.Contains(new ModuleDependency("worker.js", "consumer.js")));
    }

    [Fact]
    public void RuntimeAndCoreProjections_DoNotHideFunctionsInInlineTemplates()
    {
        var parser = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 });
        var types = new[] { typeof(SharpJs.Web.BigInt), typeof(SharpJs.Web.Error) }
            .Concat(typeof(RuntimeModule).Assembly.GetTypes())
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

    [Fact]
    public void ExternalMethodWithoutAnImplementationCannotProduceADanglingCall()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("NoBody", b =>
        {
            var signature = b.VoidMethodSig(false, 0);
            b.AddStaticClass("", "External", [new("Count", signature)], addModuleAttr: false);
            b.AddStaticClass("", "Consumer",
                [new("Run", signature, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(1)))],
                modulePath: "consumer.js");
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains("External::Count"));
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
            Assert.True(char.IsUpper(method.Name[0]), method.Name);
            Assert.NotNull(method.GetMethodBody());
        });
        Assert.All(typeof(RuntimeModule).GetMethods(BindingFlags.Static | BindingFlags.NonPublic |
            BindingFlags.Public | BindingFlags.DeclaredOnly), static method =>
        {
            Assert.NotNull(method.GetMethodBody());
            Assert.Null(method.GetCustomAttribute<SharpJs.Web.ESInlineAttribute>());
            Assert.Null(method.GetCustomAttribute<SharpJs.Web.ESNameAttribute>());
            Assert.DoesNotContain("__sjs_", method.Name, StringComparison.Ordinal);
        });
        var names = methods.Select(static m => m.Name)
            .Order(StringComparer.Ordinal).ToArray();
        using var fixture = new MetadataFixture();
        using var set = OpenConsumer(fixture);
        var module = CompileRuntime(set, names);
        Assert.Equal(names, ExportedFunctions(module));
        Assert.DoesNotContain(module.Body, static node => node is ImportDeclaration);
    }

    [Theory]
    [InlineData("MissingHelper")]
    [InlineData("RoundDecimalDigits")]
    [InlineData("CheckDelegateTypes")]
    public void MissingOrPrivateHelper_ProducesDiagnosticAndNoOutput(string name)
    {
        using var fixture = new MetadataFixture();
        using var set = OpenConsumer(fixture);
        var diagnostics = new List<Diagnostic>();
        Assert.Null(BuildRuntime(set, [name], diagnostics));
        Assert.Contains(diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains(name, StringComparison.Ordinal));
    }

    [Fact]
    public async Task ReferenceHelpers_KeepDependenciesPrivateAndDistinguishRegularObjects()
    {
        using var fixture = new MetadataFixture();
        using var set = OpenConsumer(fixture);
        var directory = Path.GetDirectoryName(set.Main.Path)!;
        var module = CompileRuntime(set, ["GetArrayElementReference", "DecimalToString"], directory);
        Assert.Equal(["DecimalToString", "GetArrayElementReference"], ExportedFunctions(module));
        var internals = module.Body.OfType<FunctionDeclaration>().Select(static f => f.Id!.Name).ToArray();
        Assert.Contains("CreateReference", internals);
        Assert.Contains("Deref", internals);
        Assert.DoesNotContain("CreateDecimal", internals);
        var script = Path.Combine(directory, "probe.mjs");
        File.WriteAllText(script, """
            import { GetArrayElementReference, DecimalToString } from "./runtime.mjs";
            const values = [{v: 123n, s: 2, get() { throw new Error("unmarked object dereferenced"); }}];
            const ref = GetArrayElementReference(values, 0, false);
            if (ref.$isRef !== true || ref.get() !== values[0]) throw new Error("bad element reference");
            if (DecimalToString(values[0]) !== "1.23") throw new Error("bad decimal object");
            ref.set({v: -7n, s: 3});
            if (values[0].v !== -7n || DecimalToString(ref) !== "-0.007") throw new Error("bad write through reference");
            console.log("ok");
            """);
        var result = await NodeHostClient.RunFileAsync(script, directory, TestContext.Current.CancellationToken);
        Assert.True(result.ExitCode == 0, result.Stderr);
        Assert.Equal("ok", result.Stdout.Trim());
    }

    private static ModuleDocument? BuildRuntime(AssemblySet set, string[] names, List<Diagnostic> diagnostics)
    {
        var formatter = new TypeNameFormatter(set);
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
        var catalog = Modules.ModuleCatalog.Discover(set, formatter, diagnostics, bindings);
        using var pipeline = new Ir.StructuredMethodPipeline(set, bindings);
        return JsEmitter.EmitRuntime(set, formatter, bindings, catalog, pipeline, diagnostics,
            new Ir.IrBuilder.LoweringScope(), new SortedSet<string>(names, StringComparer.Ordinal));
    }

    private static Acornima.Ast.Module CompileRuntime(AssemblySet set, string[] names, string? output = null)
    {
        var diagnostics = new List<Diagnostic>();
        var runtime = BuildRuntime(set, names, diagnostics);
        Assert.Empty(diagnostics);
        Assert.NotNull(runtime);
        var text = runtime.Print(null);
        if (output is not null) File.WriteAllText(Path.Combine(output, runtime.Path), text);
        return new Parser().ParseModule(text);
    }

    private static string[] ExportedFunctions(Acornima.Ast.Module module) =>
        module.Body.OfType<ExportNamedDeclaration>()
            .Where(static e => e.Declaration is not null)
            .Select(static e => Assert.IsType<FunctionDeclaration>(e.Declaration).Id!.Name)
            .Order(StringComparer.Ordinal).ToArray();

    private static AssemblySet OpenConsumer(MetadataFixture fixture) =>
        fixture.OpenSingle("RuntimeConsumer", b => b.AddStaticClass("", "Consumer", [], modulePath: "consumer.js"));
}
