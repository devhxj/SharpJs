using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M12TypeSystemTests : TranslationTest
{
    private static readonly string DirectoryPath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory, "../../../../corpus/m12-types"));

    private static readonly Lazy<CompilationResult> Compiled = new(() =>
    {
        var result = Compile(File.ReadAllText(Path.Combine(DirectoryPath, "TypeScenarios.cs")));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result;
    });

    [Fact]
    public void CompleteTypeModuleMatchesGolden()
    {
        const string path = "type-scenarios.js";
        var file = Assert.Single(Compiled.Value.Files, f => f.RelativePath == path);
        AssertScriptEqual(File.ReadAllText(Path.Combine(DirectoryPath, "golden", path)), file.Content);
        var companion = Assert.Single(Compiled.Value.Files, f => f.RelativePath == "Item.js");
        AssertScriptEqual(File.ReadAllText(Path.Combine(DirectoryPath, "golden", "Item.js")), companion.Content);
        // ILSpy 恢复出的常量由 Decimal 声明模块创建。入口不再导入 CIL 中原始的构造器。
        var module = Parse(Compiled.Value, path);
        var declaration = Assert.Single(module.Body.OfType<Acornima.Ast.ImportDeclaration>(),
            import => import.Source.Value == "./bcl/DecimalModule.js");
        Assert.Equal("DecimalConstant", Assert.Single(declaration.Specifiers).Local.Name);
        Assert.Single(Calls(Functions(module)["ExactDecimal"], "DecimalConstant"));
    }

    [Fact]
    public void IdentityAndMonitorUseRealRecoveredInstructions()
    {
        var methods = Compiled.Value.MethodTranslations.Where(t => t.Assembly == "Example").ToArray();
        Assert.Contains(methods, t => t.Method.Contains(" RuntimeType(") && t.VisitedNodes.Contains("LdTypeToken"));
        Assert.Contains(methods, t => t.Method.Contains(" ExactDecimal(") && t.VisitedNodes.Contains("LdcDecimal"));
        Assert.Contains(methods, t => t.Method.Contains(" Locked(") && t.VisitedNodes.Contains("LockInstruction"));
        Assert.Contains(methods, t => t.Method.Contains(" Matrix(") && t.VisitedNodes.Contains("LdElema"));
        Assert.All(methods, t => Assert.True(t.Structured, t.Method));
    }

    [Fact]
    public async Task MetadataHandlesAndFiniteChecksAgreeWithCoreClr()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("CilChecks", b =>
        {
            var methodHandle = b.AddTypeRef(b.CoreLib, "System", "RuntimeMethodHandle");
            var fieldHandle = b.AddTypeRef(b.CoreLib, "System", "RuntimeFieldHandle");
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().Int32();
            var fieldSig = b.Metadata.GetOrAddBlob(field);
            var numeric = b.MethodSig(false, 0, r => r.Type().Double(), p => p.Double());
            var comparison = b.MethodSig(false, 0, r => r.Type().Boolean());
            AssemblyBuilder.MethodSpec Compare(string name, int row, bool fields = false, bool negate = false) =>
                new(name, comparison, Body: enc =>
            {
                EntityHandle Member(int index) => fields ? MetadataTokens.FieldDefinitionHandle(index)
                    : MetadataTokens.MethodDefinitionHandle(index);
                var handle = fields ? fieldHandle : methodHandle;
                var op = b.AddMemberRef(handle, negate ? "op_Inequality" : "op_Equality",
                    b.MethodSig(false, 0, r => r.Type().Boolean(), p => p.Type(handle, true), p => p.Type(handle, true)));
                enc.OpCode(ILOpCode.Ldtoken);
                enc.Token(Member(1));
                enc.OpCode(ILOpCode.Ldtoken);
                enc.Token(Member(row));
                enc.Call(op);
                enc.OpCode(ILOpCode.Ret);
            });
            b.AddStaticClass("", "Probes",
            [
                new("Finite", numeric, Body: enc =>
                {
                    enc.LoadArgument(0);
                    enc.OpCode(ILOpCode.Ckfinite);
                    enc.OpCode(ILOpCode.Ret);
                }),
                new("Stop", b.VoidMethodSig(false, 0), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Break);
                    enc.OpCode(ILOpCode.Ret);
                }),
                Compare("Same", 1), Compare("Different", 2), Compare("NotSame", 2, negate: true),
                Compare("SameField", 1, fields: true), Compare("OtherField", 2, fields: true),
                Compare("DistinctFields", 2, fields: true, negate: true)
            ], modulePath: "checks.mjs", staticFields: [("First", fieldSig), ("Second", fieldSig)]);
        });
        var type = System.Reflection.Assembly.Load(File.ReadAllBytes(path)).GetType("Probes", true)!;
        var finite = type.GetMethod("Finite")!.CreateDelegate<Func<double, double>>();
        string[] checks = ["Same", "Different", "NotSame", "SameField", "OtherField", "DistinctFields"];
        var identities = checks.Select(name => type.GetMethod(name)!.CreateDelegate<Func<bool>>()()).ToArray();
        Assert.Equal([true, false, true, true, false, true], identities);
        Assert.Equal(1.25, finite(1.25));
        foreach (var n in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
            Assert.Throws<OverflowException>(() => finite(n));

        var directory = Path.GetDirectoryName(path)!;
        using var set = AssemblySet.Open(path, [directory, TestRuntime.Directory]);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        foreach (var name in new[] { "LdMemberToken", "Ckfinite", "DebugBreak" })
            Assert.Contains(result.MethodTranslations, m => m.VisitedNodes.Contains(name));
        Assert.Contains("debugger;", Assert.Single(result.Files, f => f.RelativePath == "checks.mjs").Content);
        result.WriteTo(directory);
        var file = Path.Combine(directory, "run.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, """
            import { Same, Different, NotSame, SameField, OtherField, DistinctFields, Finite } from "./checks.mjs";
            const probe = x => { try { return Finite(x); } catch (e) { return e.name; } };
            process.stdout.write(JSON.stringify([Same(), Different(), NotSame(), SameField(), OtherField(),
                DistinctFields(), ...[1.25, NaN, Infinity, -Infinity].map(probe)]));
            """, token);
        var run = await NodeHostClient.RunFileAsync(file, cancellationToken: token);
        Assert.True(run.ExitCode == 0, run.Stderr);
        Assert.Equal("""[true,false,true,true,false,true,1.25,"System.OverflowException","System.OverflowException","System.OverflowException"]""", run.Stdout);
    }
}
