using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using Disguiser.Cil.Bindings;
using Disguiser.Cil.Diagnostics;
using Disguiser.Cil.Il;
using Disguiser.Cil.Ir;
using Disguiser.Cil.Metadata;
using Disguiser.Cil.Modules;
using Disguiser.Cil.Reachability;
using Xunit;

namespace Disguiser.Cil.Tests;

public sealed class M3ExceptionTests
{
    [Fact]
    public void Node_NewExceptionWithInner_SetsErrorCauseAndTypeChain()
    {
        var exceptionsDll = LocateCorpusDll("exceptions", "Exceptions.dll");
        using var set = AssemblySet.Open(exceptionsDll);
        var compiled = DisguiserCompiler.Compile(set);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));

        var tempOut = Path.Combine(Path.GetTempPath(), "disguiser-m3-cause-" + Guid.NewGuid().ToString("N"));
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
                import { __dsg_newEx, __dsg_exInner, __dsg_exMessage } from "./runtime.mjs";
                const inner = __dsg_newEx("System.ArgumentException", "inner-msg", null);
                const outer = __dsg_newEx("System.InvalidOperationException", "outer-msg", inner);
                if (!(outer instanceof Error)) throw new Error("outer is not Error");
                if (outer.cause !== inner) throw new Error("outer.cause mismatch");
                if (__dsg_exInner(outer) !== inner) throw new Error("exInner mismatch");
                if (__dsg_exInner(inner) !== null) throw new Error("inner should have null InnerException");
                if (__dsg_exMessage(outer) !== "outer-msg") throw new Error("outer message mismatch");
                if (!outer.$types.includes("System.SystemException")) throw new Error("missing SystemException");
                if (!outer.$types.includes("System.Exception")) throw new Error("missing Exception");
                if (!outer.$types.includes("System.Object")) throw new Error("missing Object");
                const ovf = __dsg_newEx("System.OverflowException", "ovf", null);
                if (!ovf.$types.includes("System.ArithmeticException")) throw new Error("OverflowException missing ArithmeticException");
                const sysEx = __dsg_newEx("System.SystemException", "sys", null);
                if (sysEx.$types.filter(t => t === "System.SystemException").length !== 1) throw new Error("duplicate SystemException");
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
            //   fault sets local state=10; normal leave returns 1; throw bubbles out unless fault runs before escaping.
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

        var result = DisguiserCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));

        var tempOut = Path.Combine(Path.GetTempPath(), "disguiser-m3-fault-" + Guid.NewGuid().ToString("N"));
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
                let threw = false;
                try { M.Run(1); } catch { threw = true; }
                if (!threw) throw new Error("expected exception to propagate from fault");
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
            var body = IlReader.Read(asm.PE.GetMethodBody(mDef.RelativeVirtualAddress));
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
                Assert.All(diagnostics, static d => Assert.StartsWith("DSG", d.Id, StringComparison.Ordinal));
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
        var start = new ProcessStartInfo("node", $"\"{scriptPath}\"")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        using var proc = Process.Start(start)!;
        var stdout = proc.StandardOutput.ReadToEnd();
        var stderr = proc.StandardError.ReadToEnd();
        proc.WaitForExit();
        return (proc.ExitCode, stdout, stderr);
    }
}
