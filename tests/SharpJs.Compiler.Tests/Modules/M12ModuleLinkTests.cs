using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Modules;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M12ModuleLinkTests
{
    [Theory]
    [InlineData("import {missing as value} from './a.js';", "export const x=1;", "missing")]
    [InlineData("export {bad as value} from './a.js';", "export * from './b.js';", "bad")]
    [InlineData("import value from './a.js';", "export * from './b.js';", "default")]
    [InlineData("import {x} from './a.js';", "export * from './b.js';export * from './c.js';", "x")]
    public void RejectsMissingAndAmbiguousBindings(string entry, string barrel, string name)
    {
        var error = Assert.Single(Link(entry, barrel));
        Assert.Equal(DiagnosticIds.UnmappedApi, error.Id);
        Assert.Contains("main.js", error.Message);
        Assert.Contains("a.js", error.Message);
        Assert.Contains("导出 " + name, error.Message);
    }

    [Theory]
    [InlineData("export {x as value} from './b.js';")]
    [InlineData("import {x as y} from './b.js'; export {y as value};")]
    [InlineData("export * as value from './b.js';")]
    [InlineData("export * from './b.js'; export * from './d.js';")]
    [InlineData("export const {x:value}={x:1};")]
    [InlineData("export {local as value}; function local() {}")]
    [InlineData("import * as local from './b.js'; export {local as value};")]
    public void AcceptsAliasedBindingsAndSharedReexports(string barrel) =>
        Assert.Empty(Link("import {value as name} from './a.js'; import other from 'external';", barrel));

    private static ModuleDocument Document(string path, string source) =>
        new(path, new Parser().ParseModule(source), false, null);

    [Fact]
    public void ExportSpecifierCannotReplaceAPrunedImplementation()
    {
        var source = Document("a.js", "function local() {} export {local as value};");
        var pruned = source with { Program = new Acornima.Ast.Module(NodeList.From(source.Program.Body[1])) };
        List<Diagnostic> errors = [];
        ModuleGraph.Link([Document("main.js", "import {value} from './a.js';"), pruned],
            errors, GeneratedModules.Empty);
        var error = Assert.Single(errors);
        Assert.Equal(DiagnosticIds.UnmappedApi, error.Id);
        Assert.Contains("local", error.Message);
    }

    [Fact]
    public void FinalImportsKeepInitializationAndReexportsButDropAnOrphanedCycle()
    {
        List<ModuleDocument> documents = [
            Document("main.js", "import './init.js';"),
            Document("init.js", "export * from './leaf.js';"),
            Document("leaf.js", "export const v=1;"),
            Document("a.js", "import './b.js';"),
            Document("b.js", "import './a.js';")
        ];
        List<Diagnostic> errors = [];
        var edges = ModuleGraph.Link(documents, errors, new GeneratedModules(["init.js", "leaf.js", "a.js", "b.js"]));
        Assert.Empty(errors);
        Assert.Equal(["main.js", "init.js", "leaf.js"], documents.Select(d => d.Path));
        Assert.Equal([new ModuleDependency("init.js", "leaf.js"), new ModuleDependency("main.js", "init.js")], edges.ToArray());
    }

    [Fact]
    public void CrossModuleRecursionNeedsAnEntryAndUnusedImportsStillRunInitializers()
    {
        List<ModuleDocument> documents = [
            Document("main.js", "import { even as check } from './a.js'; export function test(n) { return check(n); }"),
            Document("a.js", """
                import { odd as next, deadB as skip } from './b.js';
                import { unused } from './init.js';
                export function even(n) { return n === 0 || next(n - 1); }
                export function deadA() { return skip(); }
                """),
            Document("b.js", """
                import { even as next, deadA as skip } from './a.js';
                export function odd(n) { return n !== 0 && next(n - 1); }
                export function deadB() { return skip(); }
                """),
            Document("init.js", "import { unused as ignored } from './effect.js'; export function unused() {}"),
            Document("effect.js", "export function unused() {} console.log('ready');")
        ];
        ModulePruning.PruneDependencies(documents, new HashSet<string> { "main.js" });
        List<Diagnostic> errors = [];
        var edges = ModuleGraph.Link(documents, errors, new GeneratedModules(["a.js", "b.js", "init.js", "effect.js"]));
        Assert.Empty(errors);
        Assert.Equal(5, edges.Length);
        Assert.Equal(["test", "even", "odd"], documents.SelectMany(d => d.Program.Body.OfType<ExportNamedDeclaration>())
            .Select(e => Assert.IsType<FunctionDeclaration>(e.Declaration).Id!.Name));
        Assert.Equal(["./init.js", "./effect.js"], documents.SelectMany(d => d.Program.Body.OfType<ImportDeclaration>())
            .Where(i => i.Specifiers.Count == 0).Select(i => i.Source.Value));
        Assert.IsType<NonSpecialExpressionStatement>(Assert.Single(documents[^1].Program.Body));
    }

    [Theory]
    [InlineData("static read() { return 1; }", false)]
    [InlineData("static value = 1;", false)]
    [InlineData("static value = log();", true)]
    [InlineData("static { log(); }", true)]
    [InlineData("[log()]() {}", true)]
    public void ClassEvaluationControlsTransitiveSideEffectImports(string member, bool keep)
    {
        List<ModuleDocument> documents = [
            Document("main.js", "import { unused } from './bridge.js'; export function Run() { return 1; }"),
            Document("bridge.js", "import { Api } from './api.js'; export function unused() { return Api; }"),
            Document("api.js", $"export class Api {{ {member} }}")
        ];
        ModulePruning.PruneDependencies(documents, new HashSet<string> { "main.js" });
        var imports = documents[0].Program.Body.OfType<ImportDeclaration>();
        if (keep) Assert.Empty(Assert.Single(imports).Specifiers);
        else Assert.Empty(imports);
    }

    private static List<Diagnostic> Link(string entry, string barrel)
    {
        List<Diagnostic> errors = [];
        ModuleGraph.Link([
            Document("main.js", entry), Document("a.js", barrel),
            Document("b.js", "export const x=1,value=2; export default x; export * from './a.js';"),
            Document("c.js", "export const x=2;"),
            Document("d.js", "export * from './b.js';")
        ], errors, GeneratedModules.Empty);
        return errors;
    }
}
