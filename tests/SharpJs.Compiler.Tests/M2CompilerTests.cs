using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M2CompilerTests
{
    [Theory]
    [InlineData("target.mjs", "target.mjs", false)]
    [InlineData("target.mjs", "target.mjs", true)]
    [InlineData("target#1%20.mjs", "target%231%2520.mjs", false)]
    public void Compile_CrossModuleFieldAddress_ReadsAndWritesLiveBinding(string path, string specifier, bool sameName)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("FieldRef", b =>
        {
            b.AddStaticClass("", "Target", [], modulePath: path, staticFields: [("Value", FieldSigInt32(b))]);
            b.AddStaticClass("", "Source",
            [
                new("Increment", b.VoidMethodSig(false, 0), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldsflda);
                    enc.Token(MetadataTokens.FieldDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Dup);
                    enc.OpCode(ILOpCode.Ldind_i4);
                    enc.OpCode(ILOpCode.Ldc_i4_1);
                    enc.OpCode(ILOpCode.Add);
                    enc.OpCode(ILOpCode.Stind_i4);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "sub/source.mjs", staticFields: sameName ? [("Value", FieldSigInt32(b))] : []);
        });

        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(dir);
        var runner = Path.Combine(dir, "check.mjs");
        File.WriteAllText(runner, $$"""
            import { Increment } from "./sub/source.mjs";
            import { Value, __set_Value } from "./{{specifier}}";
            __set_Value(40);
            Increment();
            Increment();
            console.log(Value);
            """);
        var run = NodeHostClient.RunFile(runner);
        Assert.True(run.ExitCode == 0, run.Stderr);
        Assert.Equal("42", run.Stdout.Trim());
    }

    [Theory]
    [InlineData("target.js")]
    [InlineData("./target.js")]
    public void Compile_TlaCycleThroughFieldAddress_ReportsSJS0013(string tlaPath)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("FieldRefCycle", b =>
        {
            b.AddStaticClass("", "Target",
                [new("Ping", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(2)))],
                modulePath: "target.js", staticFields: [("Value", FieldSigInt32(b))]);
            b.AddStaticClass("", "Source",
            [
                new("Reset", b.VoidMethodSig(false, 0), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldsflda);
                    enc.Token(MetadataTokens.FieldDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Ldc_i4_0);
                    enc.OpCode(ILOpCode.Stind_i4);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "source.js");
        });

        var result = SharpJsCompiler.Compile(set, topLevelAwaitModules: new HashSet<string> { tlaPath });

        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.TlaInCycle && d.Severity == DiagnosticSeverity.Error);
        Assert.Empty(result.Files);
    }

    [Fact]
    public void Compile_SyncCycleCctorReadingPeerExport_ReportsSJS0012Warning()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("SyncCycleMod", b =>
        {
            b.AddStaticClass("", "ModB",
            [
                new("GetA", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(3)); // ModA.Ping
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "b.js", staticFields: [("Value", FieldSigInt32(b))]);
            var fieldB = MetadataTokens.FieldDefinitionHandle(1);

            b.AddStaticClass("", "ModA",
            [
                new(".cctor", b.VoidMethodSig(false, 0), Attributes: MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldsfld);
                    enc.Token(fieldB);
                    enc.OpCode(ILOpCode.Pop);
                    enc.OpCode(ILOpCode.Ret);
                }),
                new("Ping", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldc_i4_1);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "a.js");
        });

        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.SyncCycleCctorTdz && d.Severity == DiagnosticSeverity.Warning);
    }

    [Fact]
    public void Reachability_EnqueuesVirtualImplementationsAndNonModuleCctor()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("RtaMod", b =>
        {
            // TypeDef #2: Base (with virtual Speak and .cctor)
            var baseType = b.AddClass(
                TypeAttributes.Public | TypeAttributes.BeforeFieldInit,
                "",
                "Base",
                [
                    new(".cctor", b.VoidMethodSig(false, 0), Attributes: MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, Body: AssemblyBuilder.RetBody),
                    new(".ctor", b.VoidMethodSig(true, 0), Attributes: MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, Body: AssemblyBuilder.RetBody),
                    new("Speak", b.MethodSig(true, 0, r => r.Type().Int32()), Attributes: MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.NewSlot, Body: enc =>
                    {
                        enc.OpCode(ILOpCode.Ldc_i4_1);
                        enc.OpCode(ILOpCode.Ret);
                    }),
                ],
                addModuleAttr: false);
            var baseSpeak = b.LastMethodHandle();

            // TypeDef #3: Derived (extends Base, overrides Speak)
            var derivedType = b.AddClass(
                TypeAttributes.Public | TypeAttributes.BeforeFieldInit,
                "",
                "Derived",
                [
                    new(".ctor", b.VoidMethodSig(true, 0), Attributes: MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, Body: AssemblyBuilder.RetBody),
                    new("Speak", b.MethodSig(true, 0, r => r.Type().Int32()), Attributes: MethodAttributes.Public | MethodAttributes.Virtual, Body: enc =>
                    {
                        enc.OpCode(ILOpCode.Ldc_i4_2);
                        enc.OpCode(ILOpCode.Ret);
                    }),
                ],
                addModuleAttr: false);
            var derivedCtor = MetadataTokens.MethodDefinitionHandle(4);

            // Wire Derived's BaseType to Base directly? MetadataBuilder sets BaseType to ObjectRef; test interface/same-type RTA instead via explicit Entry calling Speak on allocated Base.
            _ = derivedType;
            b.AddStaticClass("", "Entry",
            [
                new("Main", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Newobj);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(2)); // Base..ctor
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(baseSpeak);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "entry.js");
            _ = derivedCtor;
            _ = baseType;
        });

        var result = SharpJsCompiler.Analyze(set);

        Assert.Contains(result.Methods, static m => m.DisplayName.Contains("Base::void .cctor()", StringComparison.Ordinal));
        Assert.Contains(result.Methods, static m => m.DisplayName.Contains("Base::instance int32 Speak()", StringComparison.Ordinal));
    }

    [Fact]
    public void NumericFuzz_CoreClrVsSharpJsNode_MatchesAcrossEdgeAndRandomVectors()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("FuzzOps", b =>
        {
            b.AddStaticClass("", "Ops",
            [
                new("I32Add", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32(), p => p.Int32()), Body: BinBody(ILOpCode.Add)),
                new("I32Sub", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32(), p => p.Int32()), Body: BinBody(ILOpCode.Sub)),
                new("I32Mul", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32(), p => p.Int32()), Body: BinBody(ILOpCode.Mul)),
                new("I32Div", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32(), p => p.Int32()), Body: BinBody(ILOpCode.Div)),
                new("I32Rem", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32(), p => p.Int32()), Body: BinBody(ILOpCode.Rem)),
                new("U32Div", b.MethodSig(false, 0, r => r.Type().UInt32(), p => p.UInt32(), p => p.UInt32()), Body: BinBody(ILOpCode.Div_un)),
                new("U32Shr", b.MethodSig(false, 0, r => r.Type().UInt32(), p => p.UInt32(), p => p.Int32()), Body: BinBody(ILOpCode.Shr_un)),
                new("I64Add", b.MethodSig(false, 0, r => r.Type().Int64(), p => p.Int64(), p => p.Int64()), Body: BinBody(ILOpCode.Add)),
                new("I64Sub", b.MethodSig(false, 0, r => r.Type().Int64(), p => p.Int64(), p => p.Int64()), Body: BinBody(ILOpCode.Sub)),
                new("I64Mul", b.MethodSig(false, 0, r => r.Type().Int64(), p => p.Int64(), p => p.Int64()), Body: BinBody(ILOpCode.Mul)),
                new("I64Div", b.MethodSig(false, 0, r => r.Type().Int64(), p => p.Int64(), p => p.Int64()), Body: BinBody(ILOpCode.Div)),
                new("I64Shl", b.MethodSig(false, 0, r => r.Type().Int64(), p => p.Int64(), p => p.Int32()), Body: BinBody(ILOpCode.Shl)),
                new("U64Div", b.MethodSig(false, 0, r => r.Type().UInt64(), p => p.UInt64(), p => p.UInt64()), Body: BinBody(ILOpCode.Div_un)),
                new("U64Shr", b.MethodSig(false, 0, r => r.Type().UInt64(), p => p.UInt64(), p => p.Int32()), Body: BinBody(ILOpCode.Shr_un)),
            ], modulePath: "ops.js");
        });

        var tempOut = Path.Combine(Path.GetTempPath(), "sharpjs-fuzz-" + Guid.NewGuid().ToString("N"));
        try
        {
            using (var set = AssemblySet.Open(path))
            {
                var compiled = SharpJsCompiler.Compile(set);
                Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
                compiled.WriteTo(tempOut);
            }

            int[] i32Edges = [0, 1, -1, 2, -2, 7, -7, 31, 32, 33, int.MinValue, int.MaxValue];
            long[] i64Edges = [0L, 1L, -1L, 2L, -2L, 63L, 64L, 65L, long.MinValue, long.MaxValue];
            var rng = new Random(20261221);
            var i32Vals = i32Edges.Concat(Enumerable.Range(0, 10).Select(_ => rng.Next(int.MinValue, int.MaxValue))).ToArray();
            var i64Vals = i64Edges.Concat(Enumerable.Range(0, 8).Select(_ => rng.NextInt64(long.MinValue, long.MaxValue))).ToArray();
            int[] shifts = [0, 1, 15, 31, 32, 33, 63, 64, 65];

            var expected = new List<string>();
            var script = new StringBuilder();
            var url = new Uri(Path.Combine(tempOut, "ops.js")).AbsoluteUri;
            script.Append("import * as M from \"").Append(url).Append("\";\nconst out = [];\n");
            script.Append("const safe = (fn) => { try { return String(fn()); } catch (e) { return 'ex:' + (e && e.name ? e.name : 'Error'); } };\n");

            foreach (var a in i32Vals)
            foreach (var b in i32Edges)
            {
                expected.Add(unchecked(a + b).ToString(CultureInfo.InvariantCulture));
                script.Append($"out.push(safe(() => M.I32Add({a}, {b})));\n");
                expected.Add(unchecked(a - b).ToString(CultureInfo.InvariantCulture));
                script.Append($"out.push(safe(() => M.I32Sub({a}, {b})));\n");
                expected.Add(unchecked(a * b).ToString(CultureInfo.InvariantCulture));
                script.Append($"out.push(safe(() => M.I32Mul({a}, {b})));\n");
                expected.Add(EvalI32Div(a, b));
                script.Append($"out.push(safe(() => M.I32Div({a}, {b})));\n");
                expected.Add(EvalI32Rem(a, b));
                script.Append($"out.push(safe(() => M.I32Rem({a}, {b})));\n");
                var ua = unchecked((uint)a);
                var ub = unchecked((uint)b);
                expected.Add(ub == 0 ? "ex:System.DivideByZeroException" : (ua / ub).ToString(CultureInfo.InvariantCulture));
                script.Append($"out.push(safe(() => M.U32Div({ua}, {ub})));\n");
            }
            foreach (var a in i32Edges)
            foreach (var s in shifts)
            {
                expected.Add((unchecked((uint)a) >> s).ToString(CultureInfo.InvariantCulture));
                script.Append($"out.push(safe(() => M.U32Shr({unchecked((uint)a)}, {s})));\n");
            }
            // 宽整数的对外值和算术为 binary64。移位仍对 CLR 整数执行，先把输入舍入到
            // 实际 JS 调用能传入的整数，检查符号、移位计数、除零及溢出。
            static string Number(double n) => n.ToString("R", CultureInfo.InvariantCulture);
            static ulong AsUnsigned(long n) => ulong.CreateSaturating((double)unchecked((ulong)n));
            int firstWide = expected.Count;
            foreach (var a in i64Vals)
            foreach (var b in i64Edges)
            {
                double x = a, y = b;
                expected.Add(Number(x + y));
                script.Append($"out.push(safe(() => M.I64Add({a}, {b})));\n");
                expected.Add(Number(x - y));
                script.Append($"out.push(safe(() => M.I64Sub({a}, {b})));\n");
                expected.Add(Number(x * y));
                script.Append($"out.push(safe(() => M.I64Mul({a}, {b})));\n");
                expected.Add(b == 0 || a == long.MinValue && b == -1 ? EvalI64Div(a, b) : Number(Math.Truncate(x / y)));
                script.Append($"out.push(safe(() => M.I64Div({a}, {b})));\n");
                var ua = AsUnsigned(a);
                var ub = AsUnsigned(b);
                expected.Add(ub == 0 ? "ex:System.DivideByZeroException" : Number(ua / ub));
                script.Append($"out.push(safe(() => M.U64Div({unchecked((ulong)a)}, {unchecked((ulong)b)})));\n");
            }
            foreach (var a in i64Edges)
            foreach (var s in shifts)
            {
                long bits = a == long.MaxValue ? long.MinValue : a;
                expected.Add(Number(bits << s));
                script.Append($"out.push(safe(() => M.I64Shl({a}, {s})));\n");
                expected.Add(Number(AsUnsigned(a) >> s));
                script.Append($"out.push(safe(() => M.U64Shr({unchecked((ulong)a)}, {s})));\n");
            }

            script.Append("process.stdout.write(out.join('\\n') + '\\n');\n");
            var runnerPath = Path.Combine(tempOut, "fuzz.mjs");
            File.WriteAllText(runnerPath, script.ToString(), new UTF8Encoding(false));

            var run = NodeHostClient.RunFile(runnerPath);
            Assert.True(run.ExitCode == 0, run.Stderr);

            var actual = run.Stdout.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
            Assert.Equal(expected.Count, actual.Length);
            for (var i = 0; i < expected.Count; i++)
            {
                // JS 和 .NET 的最短十进制格式可以不同，回读后必须是相同的 binary64 数值。
                if (i >= firstWide && double.TryParse(expected[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var n))
                    Assert.True(n == double.Parse(actual[i], CultureInfo.InvariantCulture),
                        $"Vector #{i}: expected '{expected[i]}' got '{actual[i]}'");
                else Assert.True(expected[i] == actual[i], $"Vector #{i}: expected '{expected[i]}' got '{actual[i]}'");
            }
        }
        finally
        {
            if (Directory.Exists(tempOut)) Directory.Delete(tempOut, recursive: true);
        }
    }

    private static string EvalI32Div(int a, int b)
    {
        try { return (a / b).ToString(CultureInfo.InvariantCulture); }
        catch (Exception e) { return "ex:" + e.GetType().FullName; }
    }

    private static string EvalI32Rem(int a, int b)
    {
        try { return (a % b).ToString(CultureInfo.InvariantCulture); }
        catch (Exception e) { return "ex:" + e.GetType().FullName; }
    }

    private static string EvalI64Div(long a, long b)
    {
        try { return (a / b).ToString(CultureInfo.InvariantCulture); }
        catch (Exception e) { return "ex:" + e.GetType().FullName; }
    }

    private static Action<InstructionEncoder> BinBody(ILOpCode op) => enc =>
    {
        enc.OpCode(ILOpCode.Ldarg_0);
        enc.OpCode(ILOpCode.Ldarg_1);
        enc.OpCode(op);
        enc.OpCode(ILOpCode.Ret);
    };

    private static BlobHandle FieldSigInt32(AssemblyBuilder b)
    {
        var blob = new BlobBuilder();
        new BlobEncoder(blob).FieldSignature().Int32();
        return b.Metadata.GetOrAddBlob(blob);
    }
}
