using SharpJs.Compiler.Modules;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class ModuleGraphTests
{
    [Theory]
    [InlineData("function read(){ return x; } read();", true)]
    [InlineData("function read(){ return x; } export { read };", false)]
    [InlineData("function read(x){ return x; } read(3);", false)]
    [InlineData("function read(){const x=1;return x;} read();", false)]
    [InlineData("const cfg = { x: 1 }; const init = cfg.x;", false)]
    [InlineData("const cfg = { [x]: 1 };", true)]
    [InlineData("const cfg = { key: x };", true)]
    [InlineData("const read = () => x; const init = read();", true)]
    [InlineData("(() => { function inner(){return x;} inner(); })();", true)]
    [InlineData("function loop(i){return i?loop(i-1):x;} loop(3);", true)]
    [InlineData("function* gen(){ yield x; } gen();", false)]
    [InlineData("function read(a=x){return a;} read();", true)]
    [InlineData("class C { static value = x; }", true)]
    [InlineData("class C { static { this.v = x; } }", true)]
    [InlineData("class C { static [x](){} }", true)]
    [InlineData("class C { v = x; }", false)]
    [InlineData("class C { v = x; } new C();", true)]
    [InlineData("class C { constructor(){ this.v=x; } } new C();", true)]
    [InlineData("class C { static get v(){return x;} } const init = C.v;", true)]
    [InlineData("class C { static read(){return x;} } C.read();", true)]
    [InlineData("class C { static read(){return x;} } const fn = C.read;", false)]
    [InlineData("try { throw 3; } catch (x) { console.log(x); }", false)]
    [InlineData("inspect();", true)]
    [InlineData("later(inspect);", false)]
    public void InitializationFollowsCallsAndReexportsWithoutEnteringDeferredBodies(string source, bool warns)
    {
        var parser = new Acornima.Parser();
        var documents = new List<ModuleDocument>
        {
            new("entry.js", parser.ParseModule("import { field as x, inspect } from './forward.js'; " + source), false, null),
            new("forward.js", parser.ParseModule("export { state as field, inspect } from './state.js';"), false, null),
            new("state.js", parser.ParseModule("import './entry.js'; export let state = 7; export function inspect(){return state;}"), false, null)
        };
        var diagnostics = new List<Diagnostic>();
        var edges = ModuleGraph.Link(documents, diagnostics, Modules.GeneratedModules.Empty);
        Assert.Equal(3, edges.Length);
        if (warns)
        {
            var warning = Assert.Single(diagnostics);
            Assert.Equal(DiagnosticIds.SyncCycleCctorTdz, warning.Id);
            Assert.Contains("entry.js", warning.Message);
            Assert.Contains("state.js", warning.Message);
        }
        else Assert.Empty(diagnostics);
    }

    private const string Entry = "sub/entry#1%.js";
    private const MethodAttributes Cctor = MethodAttributes.Private | MethodAttributes.Static |
        MethodAttributes.SpecialName | MethodAttributes.RTSpecialName;

    [Fact]
    public void PruningTracksAllImportsAndDistinguishesValuesFromPropertyKeys()
    {
        var program = new Acornima.Parser().ParseModule("""
            import { old } from "./a.js";
            import { dead as select, live as key, unused as name } from "./a.js";
            import { pick, other } from "./a.js";
            import "./a.js";
            export { other as name };
            export { forward as old } from "./a.js";
            export class Box { select() { return { name: this.select, pick, [key]: this[key] }; } }
            """);
        var documents = new List<ModuleDocument> { new("app.js", program, false, null) };
        var helpers = new SortedSet<string>(["old", "dead", "live", "unused", "pick", "other", "forward"], StringComparer.Ordinal);
        ModulePruning.Prune(documents, "a.js", helpers);
        Assert.Equal(["forward", "live", "other", "pick"], helpers.ToArray());
        var imports = Assert.Single(documents).Program.Body.OfType<Acornima.Ast.ImportDeclaration>().ToArray();
        Assert.Equal(["key", "pick", "other"], imports.SelectMany(i => i.Specifiers).Select(s => s.Local.Name));
        Assert.Single(imports, i => i.Specifiers.Count == 0);
    }

    [Theory]
    [InlineData("import { run } from './init.js'; import './lib/forward.js'; run();", "", false)]
    [InlineData("import './lib/forward.js'; import { run } from './init.js'; run();", "", true)]
    [InlineData("import './init.js?other'; import './lib/forward.js';", "", true)]
    [InlineData("import './init.js'; import './lib/forward.js';", "import '../later.js';", true)]
    [InlineData("import './init.js'; import './lib/forward.js';", "import 'external';", true)]
    [InlineData("import './init.js'; import './lib/forward.js';", "init();", true)]
    public void EmptyProducerOnlyDisappearsAfterEveryDependencyWasLoaded(string entry, string extra, bool keep)
    {
        var parser = new Acornima.Parser();
        var documents = new List<ModuleDocument>
        {
            new("app.js", parser.ParseModule(entry), false, null),
            new("lib/forward.js", parser.ParseModule("""
                import { run } from '../init.js';
                export function unused() { run(); }
                """ + extra), false, null),
            new("init.js", parser.ParseModule("register(); export function run() {}"), false, null),
            new("later.js", parser.ParseModule("later();"), false, null)
        };
        ModulePruning.PruneDependencies(documents, new HashSet<string> { "app.js" });
        var diagnostics = new List<Diagnostic>();
        var edges = ModuleGraph.Link(documents, diagnostics, new GeneratedModules(["init.js", "lib/forward.js", "later.js"]));
        Assert.Empty(diagnostics);
        Assert.Contains(new ModuleDependency("app.js", "init.js"), edges);
        Assert.Equal(keep, edges.Contains(new ModuleDependency("app.js", "lib/forward.js")));
        Assert.Equal(keep, documents.Any(d => d.Path == "lib/forward.js"));
        if (keep)
            Assert.Equal(parser.ParseModule(entry).Body.OfType<Acornima.Ast.ImportDeclaration>().Select(i => i.Source.Value),
                documents[0].Program.Body.OfType<Acornima.Ast.ImportDeclaration>().Select(i => i.Source.Value));
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void EmptyProducerKeepsAsyncOrderingAndCycleDiagnostics(bool cycle, bool asyncDependency)
    {
        var parser = new Acornima.Parser();
        var documents = new List<ModuleDocument>
        {
            new("app.js", parser.ParseModule("import './init.js'; import './bridge.js';"), false, null),
            new("bridge.js", parser.ParseModule("import './init.js';"), false, null),
            new("init.js", parser.ParseModule((cycle ? "import './app.js';" : "") +
                (asyncDependency ? "await initialize();" : "initialize();")), asyncDependency, null)
        };
        ModulePruning.PruneDependencies(documents, new HashSet<string> { "app.js" });
        var diagnostics = new List<Diagnostic>();
        var edges = ModuleGraph.Link(documents, diagnostics, new GeneratedModules(["init.js", "bridge.js"]));
        Assert.Contains(new ModuleDependency("app.js", "bridge.js"), edges);
        Assert.Equal(cycle && asyncDependency, diagnostics.Any(d => d.Id == DiagnosticIds.TlaInCycle));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ProducerClosureFollowsUsedExportsAndKeepsLiveRecursion(bool includeInitializer)
    {
        var parser = new Acornima.Parser();
        var app = parser.ParseModule("""
            import { run as execute, unused } from "./module.js";
            export function start(x) { return execute(x); }
            """);
        var module = parser.ParseModule("""
            import { log, trace } from "./logger.js";
            const limit = 2;
            const note = "evidence";
            function live(x) { return x ? run(x - 1) : helper(); }
            function cycle() { return unused(); }
            export function run(x) { return live(x); }
            export function helper() { return log(limit); }
            export function unused() { return trace(cycle(), note); }
            """ + (includeInitializer ? "\nconst effect = trace();" : ""));
        var documents = new List<ModuleDocument>
        {
            new("app.js", app, false, null), new("module.js", module, false, null),
            new("logger.js", parser.ParseModule("export function log() {} export function trace() {}"), false, null)
        };
        ModulePruning.PruneDependencies(documents, new HashSet<string> { "app.js" });
        var exported = documents[2].Program.Body.OfType<Acornima.Ast.ExportNamedDeclaration>()
            .Select(e => Assert.IsType<Acornima.Ast.FunctionDeclaration>(e.Declaration).Id!.Name);
        Assert.Equal(includeInitializer ? ["log", "trace"] : new[] { "log" }, exported);
        var body = documents[1].Program.Body;
        var export = Assert.Single(body.OfType<Acornima.Ast.ExportNamedDeclaration>());
        Assert.Equal("run", Assert.IsType<Acornima.Ast.FunctionDeclaration>(export.Declaration).Id!.Name);
        Assert.Equal(["live", "helper"], body.OfType<Acornima.Ast.FunctionDeclaration>().Select(f => f.Id!.Name));
        var constants = body.OfType<Acornima.Ast.VariableDeclaration>()
            .Select(c => Assert.IsType<Acornima.Ast.Identifier>(c.Declarations[0].Id).Name);
        Assert.Equal(includeInitializer ? ["limit", "effect"] : new[] { "limit" }, constants);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void ProducerFieldExportsFollowReadsAndPreserveInitializers(bool read, bool initialize)
    {
        var parser = new Acornima.Parser();
        var documents = new List<ModuleDocument>
        {
            new("app.js", parser.ParseModule("import { run } from './tasks.js'; export function start(){return run();}"), false, null),
            new("tasks.js", parser.ParseModule("""
                import { current as local, previous } from './state.js';
                class Cache { static callback = null; }
                function unused() { return Cache.callback ?? previous; }
                """ + (read ? "export function run(){return local;}" : "export function run(){return 1;}")), false, null),
            new("state.js", parser.ParseModule("let current = null; let previous = null; export { current, previous };" +
                (initialize ? "current = init();" : "")), false, null)
        };
        ModulePruning.PruneDependencies(documents, new HashSet<string> { "app.js" });
        var diagnostics = new List<Diagnostic>();
        ModuleGraph.Link(documents, diagnostics, new GeneratedModules(["state.js", "tasks.js"]));
        Assert.Empty(diagnostics);
        Assert.DoesNotContain("Cache", documents[1].Print(null));
        Assert.Equal(read || initialize ? 3 : 2, documents.Count);
        if (read || initialize)
        {
            var state = documents[2].Print(null);
            Assert.DoesNotContain("previous", state);
            Assert.Contains("let current", state);
            Assert.Equal(read, state.Contains("export { current }", StringComparison.Ordinal));
            Assert.Equal(initialize, state.Contains("init()", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void ForwardedProducerFieldKeepsTheOriginalImportAndLocalAlias()
    {
        var parser = new Acornima.Parser();
        var documents = new List<ModuleDocument>
        {
            new("app.js", parser.ParseModule("import { x } from './bridge.js'; export function run(){return x;}"), false, null),
            new("bridge.js", parser.ParseModule("import { value as x, unused } from './state.js'; export { x, unused };"), false, null),
            new("state.js", parser.ParseModule("let value = 1; let unused = 2; export { value, unused };"), false, null)
        };
        ModulePruning.PruneDependencies(documents, new HashSet<string> { "app.js" });
        var diagnostics = new List<Diagnostic>();
        var edges = ModuleGraph.Link(documents, diagnostics, new GeneratedModules(["state.js", "bridge.js"]));
        Assert.Empty(diagnostics);
        Assert.Equal(2, edges.Length);
        Assert.Contains("value as x", documents[1].Print(null));
        Assert.All(documents, doc => Assert.DoesNotContain("unused", doc.Print(null)));
    }

    [Theory]
    [InlineData("const dead = -1n;", false)]
    [InlineData("const dead = +1n;", true)]
    [InlineData("const dead = read();", true)]
    public void DefaultParametersKeepTheirDependenciesAndThrowingInitializersAreObservable(string initializer, bool effect)
    {
        var parser = new Acornima.Parser();
        var documents = new List<ModuleDocument>
        {
            new("app.js", parser.ParseModule("import { run } from './impl.js'; run();"), false, null),
            new("impl.js", parser.ParseModule(initializer + """
                function read() { return 1; }
                export function run(x = read()) { return x; }
                """), false, null)
        };
        ModulePruning.PruneDependencies(documents, new HashSet<string> { "app.js" });
        var body = documents[1].Program.Body;
        Assert.Equal("read", Assert.Single(body.OfType<Acornima.Ast.FunctionDeclaration>()).Id!.Name);
        Assert.Equal(effect, body.Any(n => n is Acornima.Ast.VariableDeclaration));
    }

    [Theory]
    [InlineData("new Item()", false)]
    [InlineData("new Item(), new Second()", true)]
    [InlineData("new First(), new Item()", true)]
    public void RegistrationRequiresEveryObservingClassToDisappear(string usage, bool observable)
    {
        var parser = new Acornima.Parser();
        var program = parser.ParseModule($$"""
            class Item { constructor() { register(this); } }
            class First {}
            class Second {}
            export function run() { return {{usage}}; }
            """);
        var documents = new List<ModuleDocument> { new("app.js", program, false, null) };
        var item = Assert.IsType<Acornima.Ast.ClassDeclaration>(program.Body[0]);
        var constructor = Assert.IsType<Acornima.Ast.MethodDefinition>(Assert.Single(item.Body.Body));
        var observers = new ModuleSymbol[] { new("app.js", "First"), new("app.js", "Second") };
        var owners = observers.Append(new("app.js", "Item")).ToHashSet();
        ModulePruning.PruneTypes(documents, owners, new HashSet<(ModuleSymbol, string)>(),
            registrations: new Dictionary<Acornima.Ast.MethodDefinition, ModulePruning.Registration>
            {
                [constructor] = new(observers, null)
            });
        var result = Assert.IsType<Acornima.Ast.ClassDeclaration>(documents[0].Program.Body[0]);
        Assert.Equal(observable, result.Body.Body.Contains(constructor));
    }

    [Fact]
    public void InternalTypeClosureFollowsAliasesAndStaticUsesWithoutRetainingUnusedCycles()
    {
        var parser = new Acornima.Parser();
        var documents = new List<ModuleDocument>
        {
            new("app.js", parser.ParseModule("""
                import { Target as Local, Left } from './shared.js';
                export function run() { return Local.run(); }
                """), false, null),
            new("shared.js", parser.ParseModule("""
                export class Target { static run() { return new Value(); } static unused() {} }
                class Value { f = Target.run; }
                export class Left { static a = null; static read() { return Right; } }
                class Right { static b = -3n; ref = Left; }
                """), false, null)
        };
        var owners = new[] { "Target", "Value", "Left", "Right" }.Select(n => new ModuleSymbol("shared.js", n)).ToHashSet();
        ModulePruning.PruneTypes(documents, owners, new HashSet<(ModuleSymbol, string)>
        {
            (new("shared.js", "Target"), "run"), (new("shared.js", "Target"), "unused")
        });
        var import = Assert.Single(documents[0].Program.Body.OfType<Acornima.Ast.ImportDeclaration>());
        Assert.Equal("Local", Assert.Single(import.Specifiers).Local.Name);
        var body = documents[1].Program.Body;
        Assert.Equal(2, body.Count);
        var export = Assert.IsType<Acornima.Ast.ExportNamedDeclaration>(body[0]);
        var type = Assert.IsType<Acornima.Ast.ClassDeclaration>(export.Declaration);
        var method = Assert.IsType<Acornima.Ast.MethodDefinition>(Assert.Single(type.Body.Body));
        Assert.Equal("run", Assert.IsType<Acornima.Ast.Identifier>(method.Key).Name);
        Assert.Equal("Value", Assert.IsType<Acornima.Ast.ClassDeclaration>(body[1]).Id!.Name);
    }

    [Theory]
    [InlineData("Local.live", "live,effect,unrelated")]
    [InlineData("Local['live']", "live,effect,unrelated")]
    [InlineData("Local[key]", "dead,live,effect,unrelated")]
    public void CachePruningFollowsImportAliasesAndPreservesObservableInitializers(string read, string expected)
    {
        var parser = new Acornima.Parser();
        var documents = new List<ModuleDocument>
        {
            new("app.js", parser.ParseModule($$"""
                import { Cache as Local } from './shared.js';
                export function run(key) { return {{read}}; }
                """), false, null),
            new("shared.js", parser.ParseModule("""
                export class Cache {
                    static dead = null;
                    static live;
                    static effect = init();
                    static unrelated = null;
                }
                """), false, null)
        };
        var cache = new ModuleSymbol("shared.js", "Cache");
        ModulePruning.PruneTypes(documents, new HashSet<ModuleSymbol> { cache },
            new HashSet<(ModuleSymbol, string)> { (cache, "dead"), (cache, "live"), (cache, "effect") });

        var export = Assert.IsType<Acornima.Ast.ExportNamedDeclaration>(Assert.Single(documents[1].Program.Body));
        var type = Assert.IsType<Acornima.Ast.ClassDeclaration>(export.Declaration);
        Assert.Equal(expected.Split(','), type.Body.Body.Select(member =>
            Assert.IsType<Acornima.Ast.Identifier>(Assert.IsType<Acornima.Ast.PropertyDefinition>(member).Key).Name));
    }

    [Theory]
    [InlineData("class Keep { static { fire(); } }")]
    [InlineData("class Keep { [key()]() {} }")]
    [InlineData("class Keep { static x = +1n; }")]
    [InlineData("class Keep extends base() {}")]
    public void RemovingLastTypeImportKeepsClassEvaluation(string declaration)
    {
        var parser = new Acornima.Parser();
        var documents = new List<ModuleDocument>
        {
            new("app.js", parser.ParseModule("import { Dead } from './types.js';"), false, null),
            new("types.js", parser.ParseModule("export class Dead { static field = null; }" + declaration), false, null)
        };
        var owners = new HashSet<ModuleSymbol> { new("types.js", "Dead"), new("types.js", "Keep") };
        ModulePruning.PruneTypes(documents, owners, new HashSet<(ModuleSymbol, string)>());
        Assert.Empty(Assert.IsType<Acornima.Ast.ImportDeclaration>(Assert.Single(documents[0].Program.Body)).Specifiers);
        Assert.Equal("Keep", Assert.IsType<Acornima.Ast.ClassDeclaration>(Assert.Single(documents[1].Program.Body)).Id!.Name);
    }

    [Theory]
    [InlineData("export * from './a.js';")]
    [InlineData("import * as ns from './a.js'; export { ns };")]
    public void NamespaceAccessKeepsTheCompleteExportSet(string source)
    {
        var program = new Acornima.Parser().ParseModule(source);
        var documents = new List<ModuleDocument> { new("app.js", program, false, null) };
        var helpers = new SortedSet<string>(["first", "second"], StringComparer.Ordinal);
        ModulePruning.Prune(documents, "a.js", helpers);
        Assert.Equal(["first", "second"], helpers.ToArray());
        Assert.Same(program, Assert.Single(documents).Program);
    }

    [Theory]
    [InlineData(Entry)]
    [InlineData("target.js")]
    public void TlaCycleThroughInternalTypeRejectsAllArtifacts(string awaited)
    {
        using var fixture = new MetadataFixture();
        using var set = CreateBridge(fixture, readField: false);
        var result = SharpJsCompiler.Compile(set, topLevelAwaitModules: new HashSet<string> { awaited });

        var error = Assert.Single(result.Diagnostics, d => d.Id == DiagnosticIds.TlaInCycle);
        Assert.Equal(DiagnosticSeverity.Error, error.Severity);
        Assert.Contains("target.js", error.Message, StringComparison.Ordinal);
        Assert.Contains(awaited, error.Message, StringComparison.Ordinal);
        Assert.Contains(new ModuleDependency(Entry, "target.js"), result.ModuleDependencies);
        Assert.Contains(new ModuleDependency("target.js", Entry), result.ModuleDependencies);
        Assert.Empty(result.Files);
    }

    [Fact]
    public void UnrelatedTlaImporterOfACycleIsAllowed()
    {
        using var fixture = new MetadataFixture();
        using var set = CreateBridge(fixture, readField: false);
        var result = SharpJsCompiler.Compile(set, topLevelAwaitModules: new HashSet<string> { "upstream.js" });
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains("await Promise.resolve()", result.Files.Single(f => f.RelativePath == "upstream.js").Content, StringComparison.Ordinal);
        Assert.Contains("../target.js", result.Files.Single(f => f.RelativePath == Entry).Content, StringComparison.Ordinal);
        Assert.Contains("class Bridge {", result.Files.Single(f => f.RelativePath == Entry).Content, StringComparison.Ordinal);
        Assert.Contains("./sub/entry%231%25.js", result.Files.Single(f => f.RelativePath == "target.js").Content, StringComparison.Ordinal);
    }

    [Fact]
    public async Task StaticOnlyCallEmitsOwnerAndRunsItsInitializerInNode()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("StaticOnly", b =>
        {
            var sig = b.VoidMethodSig(false, 0);
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().Int32();
            b.AddStaticClass("", "Entry",
                [new("Invoke", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(2)))],
                modulePath: "entry.mjs");
            b.AddStaticClass("", "State", [], modulePath: "state.mjs",
                staticFields: [("Counter", b.Metadata.GetOrAddBlob(field))]);
            b.AddStaticClass("", "Helper",
            [
                new("Run", sig, Body: AssemblyBuilder.RetBody),
                new(".cctor", sig, Attributes: Cctor, Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldc_i4_7);
                    enc.OpCode(ILOpCode.Stsfld);
                    enc.Token(MetadataTokens.FieldDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Ret);
                })
            ], addModuleAttr: false);
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Reachability.Types, t => t.DisplayName == "Helper");
        Assert.Contains(result.Reachability.Methods, m => m.DisplayName.Contains("Helper::void .cctor()", StringComparison.Ordinal));
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(dir);
        var runner = Path.Combine(dir, "run.mjs");
        await File.WriteAllTextAsync(runner, """
            import { Invoke } from "./entry.mjs";
            import { Counter } from "./state.mjs";
            Invoke();
            process.stdout.write(String(Counter));
            """, TestContext.Current.CancellationToken);
        var executed = await NodeHostClient.RunFileAsync(runner, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(executed.ExitCode == 0, executed.Stderr);
        Assert.Equal("7", executed.Stdout);
    }

    [Fact]
    public async Task LocalInitializerReadsModuleStorageAfterDeclarations()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("InternalRead", b =>
        {
            var sig = b.VoidMethodSig(false, 0);
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().Int32();
            b.AddStaticClass("", "Entry",
                [new("Run", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(2)))],
                modulePath: "entry.js", staticFields: [("Value", b.Metadata.GetOrAddBlob(field))]);
            b.AddStaticClass("", "Helper",
            [
                new("Run", sig, Body: AssemblyBuilder.RetBody),
                new(".cctor", sig, Attributes: Cctor, Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldsfld);
                    enc.Token(MetadataTokens.FieldDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Ldc_i4_7);
                    enc.OpCode(ILOpCode.Add);
                    enc.OpCode(ILOpCode.Stsfld);
                    enc.Token(MetadataTokens.FieldDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Ret);
                })
            ], addModuleAttr: false);
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Diagnostics, d => d.Id == DiagnosticIds.SyncCycleCctorTdz);
        var script = Assert.Single(result.Files, f => f.RelativePath == "entry.js").Content;
        var fieldPosition = script.IndexOf("let Value", StringComparison.Ordinal);
        var classPosition = script.IndexOf("class Helper", StringComparison.Ordinal);
        Assert.True(classPosition >= 0 && classPosition < fieldPosition && fieldPosition < script.LastIndexOf("Value =", StringComparison.Ordinal), script);
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(dir);
        var runner = Path.Combine(dir, "run.mjs");
        await File.WriteAllTextAsync(runner, """
            import { Run, Value } from "./entry.js";
            Run();
            Run();
            process.stdout.write(String(Value));
            """, TestContext.Current.CancellationToken);
        var executed = await NodeHostClient.RunFileAsync(runner, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(executed.ExitCode == 0, executed.Stderr);
        Assert.Equal("7", executed.Stdout);
    }

    [Fact]
    public void CctorFieldReadWithReturnPathThroughInternalTypesWarns()
    {
        using var fixture = new MetadataFixture();
        using var set = CreateBridge(fixture, readField: true);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var warning = Assert.Single(result.Diagnostics, d => d.Id == DiagnosticIds.SyncCycleCctorTdz);
        Assert.Contains(Entry, warning.Message, StringComparison.Ordinal);
        Assert.Equal(DiagnosticSeverity.Warning, warning.Severity);
        Assert.NotEmpty(result.Files);
    }

    private static AssemblySet CreateBridge(MetadataFixture fixture, bool readField) =>
        fixture.OpenSingle("ViaInternal", b =>
        {
            // entry (Bridge) -> target -> entry. Upstream only points into the cycle.
            var sig = b.VoidMethodSig(false, 0);
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().Int32();
            b.AddStaticClass("", "Entry",
            [
                new("Run", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(3))),
                new("Finish", sig, Body: AssemblyBuilder.RetBody)
            ], modulePath: Entry, staticFields: [("Value", b.Metadata.GetOrAddBlob(field))]);
            b.AddStaticClass("", "Bridge",
                [new("Forward", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(4)))],
                addModuleAttr: false);
            b.AddStaticClass("", "Target",
            [
                new("Back", sig, Body: readField ? AssemblyBuilder.RetBody : AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(2))),
                new(".cctor", sig, Attributes: Cctor, Body: enc =>
                {
                    if (readField)
                    {
                        enc.OpCode(ILOpCode.Ldsfld);
                        enc.Token(MetadataTokens.FieldDefinitionHandle(1));
                        enc.OpCode(ILOpCode.Pop);
                    }
                    enc.OpCode(ILOpCode.Ret);
                })
            ], modulePath: "target.js");
            b.AddStaticClass("", "Upstream",
                [new("Start", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(1)))],
                modulePath: "upstream.js");
        });

    [Theory]
    [InlineData("./sub/entry%231%25.js", true)]
    [InlineData("./other/../sub/entry%231%25.js", true)]
    [InlineData("./sub/entry%231%25.js?copy=1", true)]
    [InlineData("sub/entry%231%25.js", false)]
    [InlineData("../../sub/entry%231%25.js", false)]
    [InlineData("./sub/entry#1%.js", false)]
    public void RelativeImportResolvesLocalUrlWithoutTreatingPackageNamesAsPaths(string specifier, bool cyclic)
    {
        var parser = new Acornima.Parser();
        var entry = new ModuleDocument(Entry, parser.ParseModule("import '../peer.js';"), true, null);
        var peer = new ModuleDocument("peer.js", parser.ParseModule($"import '{specifier}';"), false, null);
        var errors = new List<Diagnostic>();
        var edges = ModuleGraph.Link([entry, peer], errors, Modules.GeneratedModules.Empty);
        Assert.Contains(new ModuleDependency(Entry, "peer.js"), edges);
        Assert.Equal(cyclic, edges.Contains(new ModuleDependency("peer.js", Entry)));
        Assert.Equal(cyclic, errors.Any(d => d.Id == DiagnosticIds.TlaInCycle));
    }

    [Fact]
    public void MissingPlannedModuleFailsBeforePrinting()
    {
        var document = new ModuleDocument("entry.js", new Acornima.Parser().ParseModule("import './planned.js';"), false, null);
        var errors = new List<Diagnostic>();
        ModuleGraph.Link([document], errors, new Modules.GeneratedModules(["planned.js"]));
        var error = Assert.Single(errors, d => d.Id == DiagnosticIds.UnmappedApi);
        Assert.Contains("planned.js", error.Message, StringComparison.Ordinal);
    }
}
