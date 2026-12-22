using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M5BindingAndMsBuildTests
{
    [Fact]
    public void BindingTable_EveryBoundEntry_HasDifferentialEvidence()
    {
        var corpusRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "corpus"));
        var caseSteps = new HashSet<string>(StringComparer.Ordinal);
        foreach (var caseFile in Directory.GetFiles(corpusRoot, "case.txt", SearchOption.AllDirectories))
        {
            string? currentModule = null;
            foreach (var raw in File.ReadAllLines(caseFile))
            {
                var line = raw.Trim();
                if (line.Length == 0 || line.StartsWith('#')) continue;
                if (line.StartsWith("module:", StringComparison.Ordinal))
                {
                    currentModule = line["module:".Length..].Trim();
                }
                else if (line.StartsWith("call ", StringComparison.Ordinal) && currentModule is not null)
                {
                    var callText = line["call ".Length..].Trim();
                    var paren = callText.IndexOf('(');
                    var methodName = paren >= 0 ? callText[..paren] : callText;
                    caseSteps.Add(currentModule + "." + methodName);
                }
            }
        }

        var corePath = BindingScanner.FindCoreBindingsPath();
        Assert.NotNull(corePath);
        using var coreSet = AssemblySet.Open(corePath);
        var (coreEntries, _) = BindingScanner.ScanAssembly(coreSet.Main, new TypeNameFormatter(coreSet));
        Assert.NotEmpty(coreEntries);

        Assert.Empty(BindingTable.Default.Entries);
        var allBindings = BindingTable.Default.Merge(coreEntries);
        Assert.Equal(88, allBindings.Entries.Count(static e => e.Status == BindingStatus.Bound));
        Assert.Equal(88, coreEntries.Count);

        foreach (var entry in allBindings.Entries.Where(static e => e.Status == BindingStatus.Bound))
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.DifferentialCase), $"Binding '{entry.FullSignature}' is missing DifferentialCase evidence (GOAL §8 / §10.4).");
            Assert.True(caseSteps.Contains(entry.DifferentialCase), $"Binding '{entry.FullSignature}' references missing differential step '{entry.DifferentialCase}'.");
        }
    }

    [Fact]
    public void Compile_ReachableJSImportExtern_ReportsSJS0009WithFullName()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("JsImportReachable", b =>
        {
            var jsImportRef = b.AddTypeRef(b.CoreLib, "System.Runtime.InteropServices.JavaScript", "JSImportAttribute");
            var jsImportCtor = b.AddMemberRef(jsImportRef, ".ctor", b.VoidMethodSig(true, 0, p => p.String(), p => p.String()));
            var attrBlob = new BlobBuilder();
            attrBlob.WriteUInt16(0x0001);
            attrBlob.WriteSerializedString("foo");
            attrBlob.WriteSerializedString("mod");

            b.AddStaticClass("", "Host",
            [
                new("NativeFoo", b.MethodSig(false, 0, r => r.Type().Int32()), Attributes: MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.PinvokeImpl, Body: null),
                new("Entry", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "host.js");
            b.Metadata.AddCustomAttribute(MetadataTokens.MethodDefinitionHandle(1), jsImportCtor, b.Metadata.GetOrAddBlob(attrBlob));
        });

        var result = SharpJsCompiler.Compile(set);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.UnmappedApi && d.Severity == DiagnosticSeverity.Error && d.Message.Contains("NativeFoo", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_UnreachableJSImportExtern_SucceedsIgnoringForeignAttribute()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("JsImportUnreachable", b =>
        {
            var jsImportRef = b.AddTypeRef(b.CoreLib, "System.Runtime.InteropServices.JavaScript", "JSImportAttribute");
            var jsImportCtor = b.AddMemberRef(jsImportRef, ".ctor", b.VoidMethodSig(true, 0, p => p.String(), p => p.String()));
            var attrBlob = new BlobBuilder();
            attrBlob.WriteUInt16(0x0001);
            attrBlob.WriteSerializedString("bar");
            attrBlob.WriteSerializedString("mod");

            b.AddStaticClass("", "Host",
            [
                new("UnusedNative", b.MethodSig(false, 0, r => r.Type().Int32()), Attributes: MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.PinvokeImpl, Body: null),
                new("Entry", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldc_i4_5);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "host.js");
            b.Metadata.AddCustomAttribute(MetadataTokens.MethodDefinitionHandle(1), jsImportCtor, b.Metadata.GetOrAddBlob(attrBlob));
        });

        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
    }

    [Fact]
    public void Compile_UnmappedConsoleWriteLine_ReportsSJS0009WithFullName()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("UnmappedConsole", b =>
        {
            var consoleRef = b.AddTypeRef(b.CoreLib, "System", "Console");
            var writeLine = b.AddMemberRef(consoleRef, "WriteLine", b.VoidMethodSig(false, 0, p => p.String()));
            b.AddStaticClass("", "LogMod",
            [
                new("Say", b.VoidMethodSig(false, 0, p => p.String()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(writeLine);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "log.js");
        });

        var result = SharpJsCompiler.Compile(set);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.UnmappedApi && d.Severity == DiagnosticSeverity.Error && d.Message.Contains("System.Console::WriteLine", StringComparison.Ordinal));
    }

    [Fact]
    public void ProjectAssetsReader_ExtractsRuntimeDirectories()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "sharpjs-assets-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var pkgDir = Path.Combine(tempDir, "pkgs", "sample", "1.0.0", "lib", "net11.0");
            Directory.CreateDirectory(pkgDir);
            File.WriteAllBytes(Path.Combine(pkgDir, "Sample.dll"), []);

            var pkgsRoot = Path.Combine(tempDir, "pkgs").Replace("\\", "\\\\");
            var assetsJson = $$"""
                {
                  "packageFolders": {
                    "{{pkgsRoot}}": {}
                  },
                  "libraries": {
                    "Sample/1.0.0": { "path": "sample/1.0.0" }
                  },
                  "targets": {
                    "net11.0": {
                      "Sample/1.0.0": {
                        "runtime": {
                          "lib/net11.0/Sample.dll": {}
                        }
                      }
                    }
                  }
                }
                """;
            var assetsPath = Path.Combine(tempDir, "project.assets.json");
            File.WriteAllText(assetsPath, assetsJson, new UTF8Encoding(false));

            var dirs = ProjectAssetsReader.GetRuntimeSearchDirectories(assetsPath);
            Assert.Contains(pkgDir, dirs);
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void MsBuildTargets_AfterBuildEmitsAndSkipsIncrementally()
    {
        var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var cilProj = Path.Combine(repoRoot, "src", "SharpJs.Compiler", "SharpJs.Compiler.csproj");
        var targetsFile = Path.Combine(repoRoot, "src", "SharpJs.Compiler", "build", "SharpJs.targets");
        var cliDll = Path.Combine(repoRoot, "src", "SharpJs.Cli", "bin", "Release", "net11.0", "sharpjs.dll");
        Assert.True(File.Exists(cliDll), $"Missing {cliDll}");

        var tempDir = Path.Combine(Path.GetTempPath(), "sharpjs-msbuild-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            File.WriteAllText(Path.Combine(tempDir, "App.csproj"), $"""
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <TargetFramework>net11.0</TargetFramework>
                    <LangVersion>15.0</LangVersion>
                    <Nullable>enable</Nullable>
                    <SharpJsCliDll>{cliDll}</SharpJsCliDll>
                  </PropertyGroup>
                  <ItemGroup>
                    <ProjectReference Include="{cilProj}" />
                  </ItemGroup>
                  <Import Project="{targetsFile}" />
                </Project>
                """, new UTF8Encoding(false));
            File.WriteAllText(Path.Combine(tempDir, "Sample.cs"), """
                using SharpJs.Web;

                [ESModule("sample.js")]
                public static class Sample
                {
                    public static int Double(int x) => x * 2;
                }
                """, new UTF8Encoding(false));

            var (exit1, out1, err1) = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --nologo");
            Assert.True(exit1 == 0, out1 + "\n" + err1);

            var emitDir = Path.Combine(tempDir, "bin", "Release", "net11.0", "sharpjs");
            var sampleJs = Path.Combine(emitDir, "sample.js");
            var sampleDts = Path.Combine(emitDir, "sample.d.ts");
            var stamp = Path.Combine(emitDir, IncrementalCache.StampFileName);
            Assert.True(File.Exists(sampleJs));
            Assert.True(File.Exists(sampleDts));
            Assert.True(File.Exists(stamp));
            var firstWrite = File.GetLastWriteTimeUtc(sampleJs);

            Thread.Sleep(50);
            var (exit2, out2, err2) = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --no-restore --nologo");
            Assert.True(exit2 == 0, out2 + "\n" + err2);
            Assert.Contains("skipped (up-to-date", out2, StringComparison.Ordinal);
            Assert.Equal(firstWrite, File.GetLastWriteTimeUtc(sampleJs));

            File.Delete(sampleJs);
            var (exit3, out3, err3) = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --no-restore --nologo");
            Assert.True(exit3 == 0, out3 + "\n" + err3);
            Assert.True(File.Exists(sampleJs));
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void RuntimeHelpers_RefUsesExplicitMarker_NotGetDuckTyping()
    {
        var refCode = RuntimeHelpers.CodeOf("__sjs_ref");
        Assert.Contains("$isRef: true", refCode, StringComparison.Ordinal);

        string[] refAwareHelpers =
        [
            "__sjs_asyncStart", "__sjs_asyncGetTask", "__sjs_asyncSetResult",
            "__sjs_asyncSetException", "__sjs_asyncAwait", "__sjs_getAwaiter",
            "__sjs_awaiterIsCompleted", "__sjs_awaiterGetResult", "__sjs_decStr",
            "__sjs_inlineArrElemRef", "__sjs_inlineArrAsReadOnlySpan", "__sjs_spanLen",
            "__sjs_spanIsEmpty", "__sjs_spanSlice1", "__sjs_spanSlice2",
            "__sjs_spanItemRef", "__sjs_spanToArray", "__sjs_spanToString",
            "__sjs_indexValue", "__sjs_indexIsFromEnd", "__sjs_indexGetOffset",
            "__sjs_rangeStart", "__sjs_rangeEnd", "__sjs_getSubArray",
        ];

        foreach (var helper in refAwareHelpers)
        {
            var code = RuntimeHelpers.CodeOf(helper);
            Assert.Contains(".$isRef ?", code, StringComparison.Ordinal);
            Assert.DoesNotContain(".get ?", code, StringComparison.Ordinal);
        }
    }

    private static (int ExitCode, string Stdout, string Stderr) RunDotnet(string args)
    {
        var start = new ProcessStartInfo("dotnet", args + " -nodeReuse:false")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        start.Environment["MSBUILDDISABLENODEREUSE"] = "1";
        using var proc = Process.Start(start)!;
        var stdoutTask = proc.StandardOutput.ReadToEndAsync();
        var stderrTask = proc.StandardError.ReadToEndAsync();
        proc.WaitForExit();
        Task.WaitAll(stdoutTask, stderrTask);
        return (proc.ExitCode, stdoutTask.Result, stderrTask.Result);
    }
}
