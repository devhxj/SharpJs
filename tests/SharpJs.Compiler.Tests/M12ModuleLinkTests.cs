using Acornima;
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
    public void AcceptsAliasedBindingsAndSharedReexports(string barrel) =>
        Assert.Empty(Link("import {value as name} from './a.js'; import other from 'external';", barrel));

    private static List<Diagnostic> Link(string entry, string barrel)
    {
        static ModuleDocument Document(string path, string source) =>
            new(path, new Parser().ParseModule(source), false, null, null);
        List<Diagnostic> errors = [];
        ModuleGraph.Analyze([
            Document("main.js", entry), Document("a.js", barrel),
            Document("b.js", "export const x=1,value=2; export default x; export * from './a.js';"),
            Document("c.js", "export const x=2;"),
            Document("d.js", "export * from './b.js';")
        ], errors, GeneratedModules.Defaults);
        return errors;
    }
}
