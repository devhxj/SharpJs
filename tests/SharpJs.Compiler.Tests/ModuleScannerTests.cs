using System.Reflection;
using SharpJs.Compiler.Diagnostics;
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
}
