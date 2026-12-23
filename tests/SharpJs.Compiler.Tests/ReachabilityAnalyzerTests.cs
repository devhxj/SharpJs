using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class ReachabilityAnalyzerTests
{
    [Fact]
    public void Analyze_NonGenericCalleeFromGenericType_DoesNotInheritCallerTypeArgs()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("NonGenericCallee", b =>
        {
            b.AddStaticClass("", "Plain", [new("Target", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)], addModuleAttr: false);
            var targetMethod = b.LastMethodHandle();

            var boxDef = b.AddStaticClass("", "Box", [new("Run", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.CallRetBody(targetMethod))], typeParams: ["T"], addModuleAttr: false);

            var boxTypeSpec = b.AddTypeSpec(t => t.GenericInstantiation(boxDef, 1, isValueType: false).AddArgument().Int32());
            var boxRunRef = b.AddMemberRef(boxTypeSpec, "Run", b.VoidMethodSig(false, 0));

            b.AddStaticClass("", "Entry", [new("Main", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.CallRetBody(boxRunRef))], modulePath: "entry.js");
        });

        var result = AnalyzeAll(set);

        var target = Assert.Single(result.Methods, m => m.DisplayName == "Plain::void Target()");
        Assert.True(target.Inst.IsEmpty);
        Assert.Empty(result.ExternalReferences);
    }

    [Fact]
    public void Analyze_MethodSpecDualContext_DecodesParentFromCallerAndSignatureFromSpec()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("DualContext", b =>
        {
            var holderDef = b.AddStaticClass(
                "",
                "Holder`1",
                [new("Create", b.VoidMethodSig(false, 1, p => p.GenericMethodTypeParameter(0)), Body: AssemblyBuilder.RetBody, GenericParams: ["U"])],
                typeParams: ["THolder"],
                addModuleAttr: false);

            // Inside Caller.Wrap<T0, T1>(): call Holder<!!1>::Create<uint32>(!!0)
            var holderOfCallerT1 = b.AddTypeSpec(t => t.GenericInstantiation(holderDef, 1, isValueType: false).AddArgument().GenericMethodTypeParameter(1));
            var createRef = b.AddMemberRef(holderOfCallerT1, "Create", b.VoidMethodSig(false, 1, p => p.GenericMethodTypeParameter(0)));
            var createSpec = b.AddMethodSpec(createRef, a => a.UInt32());

            b.AddStaticClass(
                "",
                "Caller",
                [new("Wrap", b.VoidMethodSig(false, 2), Body: AssemblyBuilder.CallRetBody(createSpec), GenericParams: ["T0", "T1"])],
                addModuleAttr: false);
            var wrapMethod = b.LastMethodHandle();
            var wrapSpec = b.AddMethodSpec(wrapMethod, a => a.Int32(), a => a.String());

            b.AddStaticClass("", "Entry", [new("Main", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.CallRetBody(wrapSpec))], modulePath: "entry.js");
        });

        var result = AnalyzeAll(set);

        Assert.DoesNotContain(result.ExternalReferences, r => r.Kind == "open-generic");
        var create = Assert.Single(result.Methods, m => m.DisplayName.Contains("Holder`1::", StringComparison.Ordinal) && m.DisplayName.Contains("Create", StringComparison.Ordinal));
        Assert.Equal("string", Assert.Single(create.Inst.TypeArgs).Display);
        Assert.Equal("uint32", Assert.Single(create.Inst.MethodArgs).Display);
        Assert.DoesNotContain("!!", create.DisplayName, StringComparison.Ordinal);
    }

    [Fact]
    public void Analyze_NestedGenericEnclosingTypeArgs_DoesNotDoubleCountOuterParameters()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("NestedGeneric", b =>
        {
            // TypeDef #2: Outer`1 with static method OuterHelper()
            var outer = b.AddStaticClass(
                "",
                "Outer`1",
                [new("OuterHelper", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)],
                typeParams: ["T1"],
                addModuleAttr: false);
            var outerHelper = b.LastMethodHandle();

            // TypeDef #3: Outer`1/Inner`1 (ECMA-335 II.10.7: GenericParam table carries both T1 and T2 = count 2)
            var inner = b.AddStaticClass(
                "",
                "Inner`1",
                [
                    new("InnerHelper", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody),
                    new("Run", b.VoidMethodSig(false, 0), Body: enc =>
                    {
                        enc.OpCode(System.Reflection.Metadata.ILOpCode.Call);
                        enc.Token(outerHelper);
                        enc.OpCode(System.Reflection.Metadata.ILOpCode.Call);
                        enc.Token(MetadataTokens.MethodDefinitionHandle(2));
                        enc.OpCode(System.Reflection.Metadata.ILOpCode.Ret);
                    }),
                ],
                typeParams: ["T1", "T2"],
                enclosing: outer,
                addModuleAttr: false);

            var innerSpec = b.AddTypeSpec(t =>
            {
                var inst = t.GenericInstantiation(inner, 2, isValueType: false);
                inst.AddArgument().Int32();
                inst.AddArgument().String();
            });
            var runRef = b.AddMemberRef(innerSpec, "Run", b.VoidMethodSig(false, 0));

            b.AddStaticClass("", "Entry", [new("Main", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.CallRetBody(runRef))], modulePath: "entry.js");
        });

        var result = AnalyzeAll(set);

        var outerCall = Assert.Single(result.Methods, m => m.DisplayName.Contains("OuterHelper", StringComparison.Ordinal));
        Assert.Equal(["int32"], outerCall.Inst.TypeArgs.Select(static t => t.Display));

        var innerCall = Assert.Single(result.Methods, m => m.DisplayName.Contains("InnerHelper", StringComparison.Ordinal));
        Assert.Equal(["int32", "string"], innerCall.Inst.TypeArgs.Select(static t => t.Display));
    }

    [Fact]
    public void Analyze_UnrelatedGenericTargetFromGenericCaller_ReceivesEmptyTypeArgs()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("UnrelatedGeneric", b =>
        {
            // Target`2 has more generic parameters (2) than Caller`1 (1), and is NOT an enclosing type of Caller`1.
            b.AddStaticClass("", "Target`2", [new("Ping", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)], typeParams: ["A", "B"], addModuleAttr: false);
            var pingMethod = b.LastMethodHandle();

            var caller = b.AddStaticClass("", "Caller`1", [new("Go", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.CallRetBody(pingMethod))], typeParams: ["T"], addModuleAttr: false);
            var callerSpec = b.AddTypeSpec(t => t.GenericInstantiation(caller, 1, isValueType: false).AddArgument().Int32());
            var goRef = b.AddMemberRef(callerSpec, "Go", b.VoidMethodSig(false, 0));

            b.AddStaticClass("", "Entry", [new("Main", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.CallRetBody(goRef))], modulePath: "entry.js");
        });

        var result = AnalyzeAll(set);

        var ping = Assert.Single(result.Methods, m => m.DisplayName.Contains("Target`2::", StringComparison.Ordinal));
        Assert.True(ping.Inst.IsEmpty);
    }

    [Fact]
    public void Analyze_ArrayTypeSpecCall_AttributesExternalReferenceToSystemRuntime()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("ArrayCall", b =>
        {
            var arraySpec = b.AddTypeSpec(t => t.SZArray().Int32());
            var getRef = b.AddMemberRef(arraySpec, "Get", b.MethodSig(isInstance: true, 0, r => r.Type().Int32(), p => p.Int32()));
            b.AddStaticClass("", "Entry", [new("Main", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.CallRetBody(getRef))], modulePath: "entry.js");
        });

        var result = AnalyzeAll(set);

        var external = Assert.Single(result.ExternalReferences);
        Assert.Equal("System.Runtime", external.Assembly);
        Assert.Equal("method", external.Kind);
        Assert.Contains("int32[]::Get", external.FullName, StringComparison.Ordinal);
    }

    [Fact]
    public void Analyze_InvalidLocalSignature_ReportsSJS0004()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BadLocalSig", b =>
        {
            var badLocal = b.AddStandaloneSignature([0xFF]);
            b.AddStaticClass("", "Entry", [new("Main", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody, LocalSignature: badLocal)], modulePath: "entry.js");
        });

        var result = AnalyzeAll(set);

        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticIds.InvalidIL, diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Contains("局部变量签名", diagnostic.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Analyze_InvalidStandaloneSignature_ReportsSJS0004()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BadCalliSig", b =>
        {
            var badSig = b.AddStandaloneSignature([0xFF]);
            b.AddStaticClass("", "Entry", [new("Main", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.CalliRetBody(badSig))], modulePath: "entry.js");
        });

        var result = AnalyzeAll(set);

        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticIds.InvalidIL, diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Contains("独立签名", diagnostic.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Analyze_ExportAlreadyVisited_RecordsEveryCallingModule()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("FanIn", b =>
        {
            b.AddStaticClass("", "A", [new("Run", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)], modulePath: "a.js");
            var target = b.LastMethodHandle();
            foreach (var name in new[] { "B", "C" })
                b.AddStaticClass("", name, [new("Entry", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.CallRetBody(target))], modulePath: name + ".js");
        });
        var result = AnalyzeAll(set);
        Assert.Single(result.Methods, m => m.DisplayName == "A::void Run()");
        Assert.Equal(["B.js", "C.js"], result.Edges.Where(e => e.ToModule == "a.js" && e.Member == "A::void Run()")
            .Select(e => e.FromModule));
    }

    private static ReachabilityResult AnalyzeAll(AssemblySet set)
    {
        var diagnostics = new List<Diagnostic>();
        var modules = ModuleScanner.Scan(set, new TypeNameFormatter(set), diagnostics);
        return ReachabilityAnalyzer.Analyze(set, modules, diagnostics);
    }
}
