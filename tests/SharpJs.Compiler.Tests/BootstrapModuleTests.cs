using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.BCL;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class BootstrapModuleTests : TranslationTest
{
    [Fact]
    public void BootstrapContractIsInternalToBcl()
    {
        foreach (var type in new[] { typeof(SharpJs.BCL.Contracts.JazorAttribute), typeof(SharpJs.BCL.Contracts.Op), typeof(SharpJs.BCL.Contracts.RuntimeOp) })
        {
            Assert.Same(typeof(RuntimeModule).Assembly, type.Assembly);
            Assert.True(type.IsNotPublic);
        }
    }

    [Fact]
    public void OperationIdentityCannotBeReassignedToAnotherExport()
    {
        var table = new BindingDeclarations();
        var method = new ModuleExport(0x06000001, "ops.js", "divide");
        table.RegisterOperation(Ir.RuntimeOp.DivI4, method);
        table.RegisterOperation(Ir.RuntimeOp.DivI4, method with { });
        foreach (var conflict in new[] { method with { Token = 0x06000002 }, method with { ModulePath = "other.js" },
            method with { ExportName = "other" } })
            Assert.Throws<InvalidDataException>(() => table.RegisterOperation(Ir.RuntimeOp.DivI4, conflict));
        Assert.Same(method, table.Operations[Ir.RuntimeOp.DivI4]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task OperationAndMemberUseTheSameDeclaredExportAndShareStaticState(bool optimize)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var producer = Path.Combine(directory.FullName, "Producer.dll");
            ProducerFixture.Emit(producer, """
                using SharpJs.BCL.Contracts;
                using SharpJs.Web;
                [ESModule("custom/numbers.js")]
                static class Arithmetic
                {
                    private static readonly Accumulator State = new Accumulator();
                    private sealed class Accumulator
                    {
                        private int count = StateSource.Initial();
                        public int Step() => ++count;
                    }
                    [ESName("divide")]
                    [Jazor(Op.Import, RuntimeOp.DivI4)]
                    [Jazor(Op.Import, "int32 Gate::Read(int32, int32)", TargetAssembly = "Example")]
                    private static int Apply(int x, int y) => StateSource.Combine(x, y) + State.Step();
                    public static int Unused() => 123;
                }
                [ESModule("support/state.js")]
                static class StateSource
                {
                    public static int Initial() => 40;
                    public static int Combine(int x, int y) => x - y;
                    public static int Unused() => 777;
                }
                """);
            var result = CompileApplication("""
                [SharpJs.Web.ESModule("runtime.mjs")]
                public static class Program
                {
                    public static int divide() => 1;
                    public static int Operation(int x, int y) => x / y;
                    public static int Member(int x, int y) => Gate.Read(x, y);
                }
                static class Gate { public static int Read(int x, int y) => -1; }
                """, set => ProducerFixture.CompileWithProducer(set, producer, optimize));
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Contains(new ModuleDependency("runtime.mjs", "custom/numbers.js"), result.ModuleDependencies);
            Assert.Contains(new ModuleDependency("custom/numbers.js", "support/state.js"), result.ModuleDependencies);
            var app = Parse(result, "runtime.mjs");
            var alias = ImportedName(app, "./custom/numbers.js", "divide");
            Assert.NotEqual("divide", alias);
            Assert.Single(Calls(Functions(app)["Member"], alias));
            Assert.Single(Calls(Functions(app)["Operation"], alias));
            Assert.DoesNotContain("DivideInt32", DependencyFunctions(result));
            Assert.DoesNotContain("Unused", DependencyFunctions(result));
            var implementation = Parse(result, "custom/numbers.js");
            Assert.Single(implementation.Body.OfType<ClassDeclaration>());
            Assert.Contains("divide", Functions(implementation).Keys);
            Assert.DoesNotContain("Apply", Functions(implementation).Keys);
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { Operation, Member, divide } from "./runtime.mjs";
                assert.equal(divide(), 1);
                assert.equal(Operation(12, 3), 50);
                assert.equal(Member(12, 3), 51);
                assert.equal(Operation(12, 3), 52);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task BindingCallingInternalTypeCanCallBackIntoModule()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var application = Path.Combine(directory.FullName, "BindingBridge.dll");
            var producer = Path.Combine(directory.FullName, "Producer.dll");
            EmitAssembly(application, """
                [SharpJs.Web.ESModule("entry.mjs")]
                public static class Entry
                {
                    public static int Call() => Api.Read();
                    public static int Result() => 7;
                }
                static class Api { public static int Read() => -1; }
                """);
            // 回调需要生产者引用入口。业务程序集只调用自己的 API，无权提供白名单声明。
            ProducerFixture.Emit(producer, [Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(application)], """
                using SharpJs.BCL.Contracts;
                static class Polyfill
                {
                    [Jazor(Op.Import, "int32 Api::Read()", "read", "bridge/polyfill.js", TargetAssembly = "BindingBridge")]
                    private static int Read() => Helper.Invoke();
                }
                static class Helper { public static int Invoke() => Entry.Result(); }
                """);
            using var set = AssemblySet.Open(application, [directory.FullName, AssemblySet.FrameworkDirectory]);
            var result = ProducerFixture.CompileWithProducer(set, producer);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Contains(new ModuleDependency("entry.mjs", "bridge/polyfill.js"), result.ModuleDependencies);
            Assert.Contains(new ModuleDependency("bridge/polyfill.js", "entry.mjs"), result.ModuleDependencies);
            var module = Parse(result, "bridge/polyfill.js");
            Assert.Contains("read", Functions(module).Keys);
            Assert.EndsWith("_Helper", Assert.Single(module.Body.OfType<ClassDeclaration>()).Id!.Name);
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { Call } from "./entry.mjs";
                assert.equal(Call(), 7);
                """);
            var blocked = ProducerFixture.CompileWithProducer(set, producer,
                topLevelAwaitModules: new HashSet<string> { "entry.mjs" });
            Assert.Empty(blocked.Files);
            Assert.Contains(blocked.Diagnostics, d => d.Id == DiagnosticIds.TlaInCycle &&
                d.Message.Contains("bridge/polyfill.js", StringComparison.Ordinal));
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void GeneratedPathConflictsOnlyWhenTheApplicationRequestsTheImplementation()
    {
        var result = Compile("""
            [SharpJs.Web.ESModule("bcl/NumericModule.js")]
            public static class App { public static int Run(int x, int y) => x / y; }
            """);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.DuplicateModulePath);
        Assert.Empty(result.Files);
    }

    [Fact]
    public void CompileRequiresCallSiteSemanticsAndImportsUseTheDeclaringMethod()
    {
        using var set = AssemblySet.Open(typeof(RuntimeModule).Assembly.Location);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
        Assert.Empty(diagnostics);
        var entries = bindings.Entries.ToDictionary(e => (e.TargetAssembly, e.FullSignature));
        foreach (var row in WhiteList.Bcl.Members)
        {
            Assert.True(entries.TryGetValue((row.TargetAssembly, row.Signature), out var entry), row.Signature);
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
                var declaration = Assert.IsType<ModuleExport>(row.Implementation);
                Assert.Equal(declaration.ModulePath, implementation.ModulePath);
                Assert.Equal(declaration.Token, implementation.Token);
                Assert.Equal(declaration.ExportName, implementation.ExportName);
                if (row.Operation is { } operation) Assert.Same(bindings.Operations[operation], implementation);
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
        var edges = ModuleGraph.Link([entry, builder.Build("worker.js")], diagnostics, Modules.GeneratedModules.Empty);
        Assert.Equal(blocked, diagnostics.Any(d => d.Id == DiagnosticIds.TlaInCycle));
        Assert.Contains(new ModuleDependency("consumer.js", "worker.js"), edges);
        Assert.Equal(!prefix.StartsWith("await import", StringComparison.Ordinal),
            edges.Contains(new ModuleDependency("worker.js", "consumer.js")));
    }

    [Fact]
    public void ProjectionsDoNotHideFunctionsInInlineTemplates()
    {
        var parser = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 });
        var types = new[] { typeof(SharpJs.Web.BigInt), typeof(SharpJs.Web.Error) }
            .Concat(typeof(RuntimeModule).Assembly.GetTypes());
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
    public void AllOperationsCompileFromTheirDeclaredMethodsInTheOrdinaryModuleGraph()
    {
        // 在友元测试映像中给每个实现建立一个真实 CIL 调用点。仅检查完整闭包，不执行这些占位实参。
        var methods = WhiteList.Bcl.Operations.Values.Distinct().ToDictionary(e => e,
            e => Assert.IsAssignableFrom<MethodInfo>(typeof(RuntimeModule).Module.ResolveMethod(e.Token)));
        var roots = methods.Select(pair =>
        {
            var method = pair.Value;
            Assert.NotNull(method.GetMethodBody());
            Assert.Null(method.GetCustomAttribute<SharpJs.Web.ESInlineAttribute>());
            var owner = method.DeclaringType!;
            var module = Assert.IsType<SharpJs.Web.ESModuleAttribute>(owner.GetCustomAttribute<SharpJs.Web.ESModuleAttribute>());
            Assert.Equal(module.Export, pair.Key.ModulePath);
            var args = string.Join(", ", method.GetParameters().Select(p => p.IsOut ? "out _" : "default"));
            return $"public static void Invoke{method.MetadataToken}() => {owner.FullName}.{method.Name}({args});";
        });
        var result = CompileInternalCalls(string.Join("\n", roots));
        var modules = methods.Keys.GroupBy(e => e.ModulePath).ToArray();
        Assert.True(modules.Length > 1);
        foreach (var group in modules)
        {
            var functions = Parse(result, group.Key).Body.OfType<ExportNamedDeclaration>()
                .Select(e => e.Declaration).OfType<FunctionDeclaration>().Select(f => f.Id!.Name).ToHashSet();
            Assert.All(group, export => Assert.Contains(export.ExportName, functions));
        }
    }

    [Fact]
    public async Task ReferenceHelpersKeepDependenciesPrivateAndDistinguishRegularObjects()
    {
        var result = CompileInternalCalls("""
            public static object Element(object array, object index) =>
                SharpJs.BCL.ArrayModule.GetArrayElementReference(array, index, false);
            public static string Format(object value) => SharpJs.BCL.DecimalModule.DecimalToString(value);
            """);
        var array = Functions(Parse(result, "bcl/ArrayModule.js"));
        Assert.Contains("GetArrayElementReference", array.Keys);
        Assert.Contains("ElementRef", array.Keys);
        var runtime = Functions(Parse(result, "bcl/RuntimeModule.js"));
        Assert.Contains("Deref", runtime.Keys);
        Assert.Contains("CreateReference", runtime.Keys);
        Assert.DoesNotContain("CreateDecimal", Functions(Parse(result, "bcl/DecimalModule.js")).Keys);
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import { Element, Format } from "./consumer.js";
                const values = [{v: 123n, s: 2, get() { throw new Error("unmarked object dereferenced"); }}];
                const ref = Element(values, 0);
                if (ref.$isRef !== true || ref.get() !== values[0]) throw new Error("bad element reference");
                if (Format(values[0]) !== "1.23") throw new Error("bad decimal object");
                ref.set({v: -7n, s: 3});
                if (values[0].v !== -7n || Format(ref) !== "-0.007") throw new Error("bad write through reference");
                """);
        }
        finally { directory.Delete(true); }
    }

    private static CompilationResult CompileInternalCalls(string body)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Calls.dll");
            ProducerFixture.Emit(path, $$"""
                [SharpJs.Web.ESModule("consumer.js")]
                public static class Consumer
                {
                    {{body}}
                }
                """);
            using var set = AssemblySet.Open(path, [directory.FullName, AssemblySet.FrameworkDirectory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            return result;
        }
        finally { directory.Delete(true); }
    }
}
