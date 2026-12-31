using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M3ExceptionTests
{
    [Fact]
    public void Node_NewExceptionWithInner_SetsErrorCauseAndTypeChain()
    {
        var exceptionsDll = LocateCorpusDll("exceptions", "Exceptions.dll");
        using var set = AssemblySet.Open(exceptionsDll);
        var compiled = SharpJsCompiler.Compile(set);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));

        var tempOut = Path.Combine(Path.GetTempPath(), "sharpjs-m3-cause-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempOut);
        try
        {
            foreach (var file in compiled.Files)
            {
                var full = Path.Combine(tempOut, file.RelativePath.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                File.WriteAllText(full, file.Content, new UTF8Encoding(false));
            }

            var script = """
                import { Read } from "./bcl/MetadataModule.js";
                import { GetInnerException, GetExceptionMessage } from "./bcl/ExceptionModule.js";
                import { ThrowNested } from "./exception-constructors.js";
                let outer;
                try { ThrowNested(); } catch (e) { outer = e; }
                if (!(outer instanceof Error)) throw new Error("outer is not Error");
                const inner = outer.cause;
                if (inner.message !== "inner-msg") throw new Error("outer.cause mismatch");
                if (GetInnerException(outer) !== inner) throw new Error("exInner mismatch");
                const sysEx = inner.cause;
                if (GetInnerException(sysEx) !== null) throw new Error("root should have null InnerException");
                if (GetExceptionMessage(outer) !== "outer-msg") throw new Error("outer message mismatch");
                if (!Read(outer).Types.includes("System.SystemException")) throw new Error("missing SystemException");
                if (!Read(outer).Types.includes("System.Exception")) throw new Error("missing Exception");
                if (!Read(outer).Types.includes("System.Object")) throw new Error("missing Object");
                if (!Read(inner).Types.includes("System.ArithmeticException")) throw new Error("OverflowException missing ArithmeticException");
                if (Read(sysEx).Types.filter(t => t === "System.SystemException").length !== 1) throw new Error("duplicate SystemException");
                process.stdout.write("ok\n");
                """;
            var runnerPath = Path.Combine(tempOut, "check.mjs");
            File.WriteAllText(runnerPath, script, new UTF8Encoding(false));

            var (exitCode, stdout, stderr) = RunNode(runnerPath);
            Assert.True(exitCode == 0, stderr);
            Assert.Equal("ok", stdout.Trim());
        }
        finally
        {
            if (Directory.Exists(tempOut)) Directory.Delete(tempOut, recursive: true);
        }
    }

    [Fact]
    public void Node_FaultRegion_RunsOnThrowAndSkippedOnLeave()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("FaultMod", b =>
        {
            // static int Run(int shouldThrow):
            // A normal leave keeps Trace at 1. A fault sets Trace to 2 before propagation.
            //   Observe side effect via static field Trace.
            b.AddStaticClass("", "Faults",
            [
                new("Run", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()), Body: enc =>
                {
                    var traceField = MetadataTokens.FieldDefinitionHandle(1);
                    var exLabel = enc.DefineLabel();
                    var tryStart = enc.DefineLabel();
                    var tryEnd = enc.DefineLabel();
                    var faultStart = enc.DefineLabel();
                    var faultEnd = enc.DefineLabel();
                    var done = enc.DefineLabel();

                    enc.MarkLabel(tryStart);
                    enc.OpCode(ILOpCode.Ldc_i4_1);
                    enc.OpCode(ILOpCode.Stsfld);
                    enc.Token(traceField);
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.Branch(ILOpCode.Brfalse_s, exLabel);
                    enc.OpCode(ILOpCode.Ldnull);
                    enc.OpCode(ILOpCode.Throw);
                    enc.MarkLabel(exLabel);
                    enc.Branch(ILOpCode.Leave_s, done);
                    enc.MarkLabel(tryEnd);

                    enc.MarkLabel(faultStart);
                    enc.OpCode(ILOpCode.Ldc_i4_2);
                    enc.OpCode(ILOpCode.Stsfld);
                    enc.Token(traceField);
                    enc.OpCode(ILOpCode.Endfinally);
                    enc.MarkLabel(faultEnd);

                    enc.MarkLabel(done);
                    enc.OpCode(ILOpCode.Ldsfld);
                    enc.Token(traceField);
                    enc.OpCode(ILOpCode.Ret);

                    enc.ControlFlowBuilder!.AddFaultRegion(tryStart, tryEnd, faultStart, faultEnd);
                }),
            ], modulePath: "faults.js", staticFields: [("Trace", FieldSigInt32(b))]);
        });

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));

        var scriptText = result.Files.Single(f => f.RelativePath == "faults.js").Content;
        Assert.DoesNotContain("$pc", scriptText);
        Assert.Contains("catch (", scriptText);
        Assert.Contains(result.MethodTranslations, m => m.VisitedNodes.Contains("TryFault") && m.Structured);
        var tempOut = Path.Combine(Path.GetTempPath(), "sharpjs-m3-fault-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempOut);
        try
        {
            foreach (var file in result.Files)
            {
                var full = Path.Combine(tempOut, file.RelativePath.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                File.WriteAllText(full, file.Content, new UTF8Encoding(false));
            }
            var script = """
                import * as M from "./faults.js";
                const ok = M.Run(0);
                if (ok !== 1) throw new Error("expected fault skipped on leave (1), got " + ok);
                let error;
                try { M.Run(1); } catch (e) { error = e; }
                if (error?.name !== "System.NullReferenceException") throw new Error("wrong error after fault");
                if (M.Trace !== 2) throw new Error("expected fault to set Trace=2 on throw, got " + M.Trace);
                process.stdout.write("ok\n");
                """;
            var runnerPath = Path.Combine(tempOut, "check.mjs");
            File.WriteAllText(runnerPath, script, new UTF8Encoding(false));

            var (exitCode, stdout, stderr) = RunNode(runnerPath);
            Assert.True(exitCode == 0, stderr);
            Assert.Equal("ok", stdout.Trim());
        }
        finally
        {
            if (Directory.Exists(tempOut)) Directory.Delete(tempOut, recursive: true);
        }
    }

    [Fact]
    public void GraphCases_ExceptionRegionMethods_LowerWithoutUnhandledExceptions()
    {
        var graphCasesDll = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "conformance", "il-reader", "corpus", "GraphCases", "bin", "Release", "net11.0", "GraphCases.dll"));
        Assert.True(File.Exists(graphCasesDll), $"Missing {graphCasesDll}");

        using var set = AssemblySet.Open(graphCasesDll);
        var formatter = new TypeNameFormatter(set);
        var asm = set.Assemblies[0];
        var md = asm.Metadata;
        var moduleByType = new Dictionary<(int, int), ModuleRecord>();
        var loweredWithRegions = 0;

        foreach (var mh in md.MethodDefinitions)
        {
            var mDef = md.GetMethodDefinition(mh);
            if (mDef.RelativeVirtualAddress == 0) continue;
            var body = new IlMethodBody(asm, mh);
            if (body.ExceptionRegions.IsDefaultOrEmpty) continue;

            var diagnostics = new List<Diagnostic>();
            var ir = IrBuilder.Build(set, null, asm, moduleByType, mh, formatter, BindingTable.Default, diagnostics);
            if (ir is not null)
            {
                Assert.Equal(body.ExceptionRegions.Length, ir.ExceptionRegions.Length);
                loweredWithRegions++;
            }
            else
            {
                Assert.NotEmpty(diagnostics);
                Assert.All(diagnostics, static d => Assert.StartsWith("SJS", d.Id, StringComparison.Ordinal));
            }
        }

        Assert.True(loweredWithRegions > 0, "Expected at least one GraphCases exception-region method to lower cleanly.");
    }

    private static string LocateCorpusDll(string folder, string dllName)
        => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "corpus", folder, "bin", "Release", "net11.0", dllName));

    private static BlobHandle FieldSigInt32(AssemblyBuilder b)
    {
        var blob = new BlobBuilder();
        new BlobEncoder(blob).FieldSignature().Int32();
        return b.Metadata.GetOrAddBlob(blob);
    }

    private static (int ExitCode, string Stdout, string Stderr) RunNode(string scriptPath)
    {
        var result = NodeHostClient.RunFile(scriptPath);
        return (result.ExitCode, result.Stdout, result.Stderr);
    }
}
