using System.Collections.Immutable;
using System.Reflection;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class ModuleScannerTests
{
    [Fact]
    public void Scan_ValidStaticModule_ReturnsSingleModuleWithoutDiagnostics()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("ValidMod", b =>
            b.AddStaticClass("", "Greetings", [new("Hello", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)], modulePath: "greetings.js"));

        var diagnostics = new List<Diagnostic>();
        var modules = ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        var module = Assert.Single(modules);
        Assert.Equal("Greetings", module.TypeName);
        Assert.Equal("greetings.js", module.OutputPath);
        Assert.Empty(diagnostics);
    }

    [Fact]
    public void Scan_AttributeWithoutArguments_ReportsSJS0001()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("NoArgMod", b =>
            b.AddStaticClass("", "NoPath", [], omitModuleArg: true));

        var diagnostics = new List<Diagnostic>();
        var modules = ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        var module = Assert.Single(modules);
        Assert.Equal(string.Empty, module.OutputPath);
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal(DiagnosticIds.ModuleWithoutPath, diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void Scan_AttributeWithEmptyPath_ReportsSJS0001()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("EmptyPathMod", b =>
            b.AddStaticClass("", "EmptyPath", [], modulePath: ""));

        var diagnostics = new List<Diagnostic>();
        ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal(DiagnosticIds.ModuleWithoutPath, diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void Scan_AttributeWithWhitespacePath_ReportsSJS0001()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BlankPathMod", b =>
            b.AddStaticClass("", "BlankPath", [], modulePath: "   "));

        var diagnostics = new List<Diagnostic>();
        ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal(DiagnosticIds.ModuleWithoutPath, diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void Scan_NonStaticClass_ReportsSJS0002()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("NonStaticMod", b =>
            b.AddClass(TypeAttributes.Public | TypeAttributes.BeforeFieldInit, "", "InstanceMod", [], modulePath: "inst.js"));

        var diagnostics = new List<Diagnostic>();
        ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal(DiagnosticIds.ModuleNotStaticClass, diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void Scan_DuplicateOutputPath_ReportsSJS0003()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("DupPathMod", b =>
        {
            b.AddStaticClass("", "Alpha", [], modulePath: "same.js");
            b.AddStaticClass("", "Beta", [], modulePath: "same.js");
        });

        var diagnostics = new List<Diagnostic>();
        var modules = ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        Assert.Equal(2, modules.Count);
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal(DiagnosticIds.DuplicateModulePath, diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Contains("same.js", diagnostic.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Scan_MalformedModuleAttributeBlob_ReportsSJS0006AndSJS0001()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BadAttrMod", b =>
            b.AddStaticClass("", "Broken", [], rawModuleAttrBlob: [0xFF, 0xFF]));

        var diagnostics = new List<Diagnostic>();
        ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        Assert.Equal(2, diagnostics.Count);
        Assert.Contains(diagnostics, d => d.Id == DiagnosticIds.UndecodableAttribute && d.Severity == DiagnosticSeverity.Warning);
        Assert.Contains(diagnostics, d => d.Id == DiagnosticIds.ModuleWithoutPath && d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void Scan_UnrelatedMalformedAttribute_IsIgnoredWithoutDiagnostics()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("OtherAttrMod", b =>
            b.AddStaticClass("", "Clean", [], modulePath: "clean.js", rawOtherAttrBlob: [0x00, 0x00]));

        var diagnostics = new List<Diagnostic>();
        var modules = ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        Assert.Single(modules);
        Assert.Empty(diagnostics);
    }

    [Fact]
    public void Scan_ExportedGenericMethod_ReportsSJS0007Warning()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("GenericExportMod", b =>
            b.AddStaticClass("", "GenericExport", [new("Echo", b.VoidMethodSig(false, 1, t => t.GenericMethodTypeParameter(0)), Body: AssemblyBuilder.RetBody, GenericParams: ["T"])], modulePath: "g.js"));

        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var modules = ModuleScanner.Scan(set, formatter, diagnostics);
        var result = ReachabilityAnalyzer.Analyze(set, modules, diagnostics);

        var warning = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticIds.ExportedGenericMethod, warning.Id);
        Assert.Equal(DiagnosticSeverity.Warning, warning.Severity);
        Assert.Contains("GenericExport::Echo", warning.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Scan_NormalizedDuplicatePaths_ReportsSJS0003()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("NormDupMod", b =>
        {
            b.AddStaticClass("", "Alpha", [], modulePath: "a.js");
            b.AddStaticClass("", "Beta", [], modulePath: "./a.js");
            b.AddStaticClass("", "Gamma", [], modulePath: @"sub\b.js");
            b.AddStaticClass("", "Delta", [], modulePath: "sub/b.js");
        });

        var diagnostics = new List<Diagnostic>();
        var modules = ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        Assert.Equal(4, modules.Count);
        Assert.Equal(2, diagnostics.Count);
        Assert.All(diagnostics, d =>
        {
            Assert.Equal(DiagnosticIds.DuplicateModulePath, d.Id);
            Assert.Equal(DiagnosticSeverity.Error, d.Severity);
        });
        Assert.Contains(diagnostics, d => d.Message.Contains("a.js", StringComparison.Ordinal));
        Assert.Contains(diagnostics, d => d.Message.Contains("sub/b.js", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("lib/a.js", "./lib/a.d.ts", "lib/a.d.ts")]
    [InlineData("a.mjs", "a.d.mts", "a.d.mts")]
    [InlineData("a", "a.js", "a.d.ts")]
    [InlineData("a.js", "a.js/b.js", "a.js")]
    [InlineData("a.d.ts/b.js", "a.js", "a.d.ts")]
    public void Compile_CollidingOutputs_ReportsSJS0003BeforeEmission(string first, string second, string conflict)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("OutputCollision", b =>
        {
            b.AddStaticClass("", "First", [], modulePath: first);
            b.AddStaticClass("", "Second", [], modulePath: second);
        });

        var result = SharpJsCompiler.Compile(set);

        Assert.False(result.Success);
        var diagnostic = Assert.Single(result.Diagnostics, static d => d.Id == DiagnosticIds.DuplicateModulePath);
        Assert.Contains(conflict, diagnostic.Message, StringComparison.Ordinal);
        Assert.Empty(result.Files);
    }

    [Theory]
    [InlineData("feature.mjs/sub.js")]
    [InlineData("library.mjs/sub.js")]
    [InlineData("feature.mjs")]
    [InlineData("library.mjs")]
    [InlineData("feature.d.mts")]
    [InlineData("library.d.mts")]
    [InlineData("runtime.d.mts")]
    [InlineData("runtime.d.mts/app.js")]
    public void UserPathsAreOnlyReservedWhenOwnedByAGeneratedModule(string path)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("UserPaths", b => b.AddStaticClass("", "Entry", [], modulePath: path));
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Files, file => file.RelativePath == path);
        Assert.False(result.GeneratedModules.Contains(path));
    }

    [Theory]
    [InlineData("./ runtime.mjs")]
    [InlineData("a\tb.js")]
    [InlineData("\na.js")]
    [InlineData("runtime.mjs/child.js")]
    [InlineData("../escape.js")]
    [InlineData("sub/../../escape.js")]
    [InlineData("/abs.js")]
    [InlineData("C:/abs.js")]
    [InlineData("runtime.mjs")]
    [InlineData(".sharpjs.hash")]
    public void Scan_UnsafeOrReservedModulePath_ReportsSJS0001(string badPath)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BadPathMod", b =>
            b.AddStaticClass("", "Bad", [], modulePath: badPath));

        var diagnostics = new List<Diagnostic>();
        var modules = ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        var module = Assert.Single(modules);
        Assert.Equal(string.Empty, module.OutputPath);
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal(DiagnosticIds.ModuleWithoutPath, diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void Scan_CaseOnlyDifference_UsesPlatformPathComparison()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("CaseMod", b =>
        {
            b.AddStaticClass("", "First", [], modulePath: "Lib/First.js");
            b.AddStaticClass("", "Second", [], modulePath: "lib/first.js");
        });
        var diagnostics = new List<Diagnostic>();
        ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);

        if (OperatingSystem.IsWindows())
            Assert.Equal(DiagnosticIds.DuplicateModulePath, Assert.Single(diagnostics).Id);
        else
            Assert.Empty(diagnostics);
    }

    [Fact]
    public void CompilationResult_WriteTo_RejectsPathTraversal()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "sharpjs-write-guard-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var result = new CompilationResult
            {
                Reachability = null!,
                Files = [new EmittedFile("../outside.js", "export const x = 1;")],
                Diagnostics = ImmutableArray<Diagnostic>.Empty,
            };

            Assert.Throws<InvalidOperationException>(() => result.WriteTo(tempDir));
            Assert.False(File.Exists(Path.GetFullPath(Path.Combine(tempDir, "../outside.js"))));
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }
}
