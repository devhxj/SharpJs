using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Tooling;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M5BindingAndMsBuildTests
{
    private static string CliDll => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
        "src", "SharpJs.Cli", "bin", "Release", "net11.0", "sharpjs.dll"));

    [Fact]
    public void ManifestCli_ExpandsBaseMembersOnlyOnRequestAndWritesStableFiles()
    {
        var dir = Directory.CreateTempSubdirectory("sharpjs-manifest-cli-");
        try
        {
            var path = Path.Combine(dir.FullName, "module", "ListT1Module.cs");
            Run("");
            Assert.DoesNotContain("System.Object::GetType()", File.ReadAllText(path));
            Run("--include-inherited");
            var files = dir.GetFiles("*", SearchOption.AllDirectories).ToDictionary(f => f.FullName, f => File.ReadAllBytes(f.FullName));
            Assert.Equal(2, files.Count);
            Assert.Contains("// 继承自 System.Object", File.ReadAllText(path));
            Assert.Contains("System.Object::GetType()", File.ReadAllText(path));
            Run("--include-inherited");
            foreach (var (file, bytes) in files) Assert.Equal(bytes, File.ReadAllBytes(file));

            void Run(string flag)
            {
                var (code, stdout, stderr) = RunDotnet($"\"{CliDll}\" manifest {flag} System.Collections.Generic.List`1 --out \"{dir.FullName}\"");
                Assert.True(code == 0, stdout + stderr);
            }
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public void BindingTable_EveryBoundEntry_HasDifferentialEvidence()
    {
        var testsRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        var corpusRoot = Path.Combine(testsRoot, "corpus");
        var caseSteps = new HashSet<string>(StringComparer.Ordinal);
        foreach (var caseFile in Directory.GetFiles(corpusRoot, "case.txt", SearchOption.AllDirectories))
        foreach (var step in Differential.CaseFile.Load(Path.GetDirectoryName(caseFile)!).Steps)
            if (!step.IsField) caseSteps.Add(step.Module + "." + step.Member);
        var languageRoot = Path.Combine(testsRoot, "conformance", "language");
        foreach (var raw in File.ReadAllLines(Path.Combine(languageRoot, "cases.txt")))
        {
            var rel = raw.Trim();
            if (rel.Length == 0 || rel.StartsWith('#')) continue;
            Assert.True(File.Exists(Path.Combine(languageRoot, rel)), $"Missing language differential case '{rel}'.");
            caseSteps.Add("language:" + rel);
        }

        var corePath = BindingScanner.FindCoreBindingsPath();
        Assert.NotNull(corePath);
        using var coreSet = AssemblySet.Open(corePath);
        var formatter = new TypeNameFormatter(coreSet);
        var runtime = coreSet.LoadFile(BindingScanner.FindCoreRuntimePath()!);
        var expected = new HashSet<(string? Scope, string Signature)>();
        var candidates = new List<OptimizationCandidate>();
        var exclusions = new List<OptimizationExclusion>();
        var rawStackSignatures = new HashSet<string>(StringComparer.Ordinal);
        var operations = new Dictionary<Ir.RuntimeOp, int>();
        foreach (var assembly in new[] { coreSet.Main, runtime })
        foreach (var handle in assembly.Metadata.MethodDefinitions)
        foreach (var attr in AttributeDecoder.Decode(assembly, assembly.Metadata.GetMethodDefinition(handle).GetCustomAttributes(), formatter))
        {
            if (attr.FullTypeName != BindingDeclarationReader.AttributeName) continue;
            var op = Assert.IsType<int>(attr.Arguments[0]);
            string key;
            if (attr.Arguments is [_, int id, var signature])
            {
                Assert.Same(runtime, assembly);
                var operation = (Ir.RuntimeOp)id;
                var token = MetadataTokens.GetToken(handle);
                Assert.True(operations.TryAdd(operation, token) || operations[operation] == token);
                if (signature == null)
                {
                    Assert.Equal(SharpJs.Bindings.Op.Import, (SharpJs.Bindings.Op)op);
                    continue;
                }
                key = Assert.IsType<string>(signature);
            }
            else key = Assert.IsType<string>(attr.Arguments[1]);
            var scope = attr.Named.GetValueOrDefault("TargetAssembly") as string;
            if ((SharpJs.Bindings.Op)op == SharpJs.Bindings.Op.Discard)
            {
                exclusions.Add(new(key, scope, attr.Named.GetValueOrDefault("Note") as string));
                continue;
            }
            if (attr.Named.GetValueOrDefault("Optimize") is string expression)
            {
                candidates.Add(new(key, scope, expression, Assert.IsType<string>(attr.Named["DifferentialCase"]),
                    BindingDeclarations.ModuleVersionId(assembly), MetadataTokens.GetToken(handle)));
                if ((SharpJs.Bindings.Op)op == SharpJs.Bindings.Op.Inline) continue;
            }
            if (attr.Named.GetValueOrDefault("DefaultValueFor") is string defaultType &&
                string.Equals(key, defaultType, StringComparison.Ordinal)) continue;
            Assert.True(expected.Add((scope, key)), $"Duplicate declaration {key} in {scope}");
            if (attr.Named.GetValueOrDefault("RawStack") is true) rawStackSignatures.Add(key);
        }
        Assert.NotEmpty(expected);
        Assert.Equal(operations.OrderBy(p => p.Key), WhiteList.Runtime.Operations.OrderBy(p => p.Key));
        Assert.Equal(Enum.GetValues<Ir.RuntimeOp>().Order(), operations.Keys.Order());
        Assert.Empty(BindingTable.Default.Entries);
        var diagnostics = new List<Diagnostic>();
        var allBindings = BindingScanner.LoadBuiltIns(coreSet, diagnostics);
        Assert.Empty(diagnostics);
        var actual = allBindings.Entries.Select(e => (e.TargetAssembly, e.FullSignature));
        Assert.Equal(expected.Order(), actual.Order());
        Assert.NotEmpty(rawStackSignatures);
        Assert.Equal(rawStackSignatures.Order(), allBindings.Entries.Where(e => e.RawStack).Select(e => e.FullSignature).Order());
        var optimizations = WhiteList.CreateOptimizations();
        Assert.NotEmpty(candidates);
        Assert.NotEmpty(exclusions);
        Assert.Equal(candidates.OrderBy(c => c.Signature), optimizations.Candidates.OrderBy(c => c.Signature));
        Assert.Equal(exclusions.OrderBy(e => e.Signature), optimizations.Exclusions.OrderBy(e => e.Signature));
        Assert.All(optimizations.Candidates, c => Assert.Contains(c.DifferentialCase, caseSteps));
        Assert.All(allBindings.Entries.Where(e => e.Kind == BindingKind.Import), e => Assert.Null(e.InlineTemplate));
        Assert.All(allBindings.Entries.Where(e => e.Status == BindingStatus.Refused), e =>
        {
            Assert.Equal(BindingKind.Reject, e.Kind);
            Assert.False(string.IsNullOrWhiteSpace(e.FidelityNote));
        });
        Assert.Contains(allBindings.Entries, e => e.Kind == BindingKind.Compile);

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
    public void Compile_ConsoleWriteLineInWrongAssembly_DoesNotUseThePlatformBinding()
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
            var alternate = Path.Combine(tempDir, "pkgs", "sample", "1.0.0", "lib", "NET11.0");
            var distinct = !Directory.Exists(alternate);
            if (distinct)
            {
                Directory.CreateDirectory(alternate);
                File.WriteAllBytes(Path.Combine(alternate, "sample.dll"), []);
            }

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
                          "lib/net11.0/Sample.dll": {},
                          "lib/NET11.0/sample.dll": {}
                        }
                      }
                    }
                  }
                }
                """;
            var assetsPath = Path.Combine(tempDir, "project.assets.json");
            File.WriteAllText(assetsPath, assetsJson, new UTF8Encoding(false));

            var dirs = ProjectAssetsReader.GetRuntimeSearchDirectories(assetsPath);
            Assert.Contains(pkgDir, dirs, OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
            if (distinct)
            {
                Assert.Contains(alternate, dirs);
                Assert.Equal(2, ProjectAssetsReader.GetRuntimeAssemblyPaths(assetsPath).Count);
            }
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void ApplicationProjectsKeepCompilerDependenciesOutOfRestoreAndOutput()
    {
        var tests = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        var projects = ToolingContract.Corpus.DiscoverCases(Path.Combine(tests, "corpus"))
            .Append(Path.Combine(tests, "conformance", "large-app", "LargeApp"))
            .Append(Path.Combine(tests, "conformance", "real-library", "RealLibrary"));
        foreach (var directory in projects)
        {
            // 单查应用 DLL 的 AssemblyRef 会漏掉未使用的传递引用，恢复图和输出都要检查。
            using var assets = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory, "obj", "project.assets.json")));
            var dependencies = assets.RootElement.GetProperty("libraries").EnumerateObject()
                .Select(property => property.Name.Split('/')[0])
                .Where(name => name.StartsWith("SharpJs.", StringComparison.OrdinalIgnoreCase));
            Assert.Equal(["SharpJs.Web"], dependencies);
            var output = Path.Combine(directory, "bin", "Release", $"net{Environment.Version.Major}.0");
            Assert.Equal(["SharpJs.Web.dll"], Directory.EnumerateFiles(output, "SharpJs.*.dll").Select(Path.GetFileName));
        }
    }

    [Fact]
    public void MsBuildTargets_AfterBuildEmitsAndSkipsIncrementally()
    {
        var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var webProj = Path.Combine(repoRoot, "src", "SharpJs.Web", "SharpJs.Web.csproj");
        var targetsFile = Path.Combine(repoRoot, "src", "SharpJs.Compiler", "build", "SharpJs.targets");
        var cliDll = CliDll;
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
                    <DebugType>embedded</DebugType>
                    <SharpJsCliDll>{cliDll}</SharpJsCliDll>
                  </PropertyGroup>
                  <ItemGroup>
                    <ProjectReference Include="{webProj}" />
                  </ItemGroup>
                  <Target Name="RecordApplicationReferences" BeforeTargets="CoreCompile">
                    <WriteLinesToFile File="$(IntermediateOutputPath)references.txt"
                                      Lines="@(ReferencePathWithRefAssemblies->'%(Filename)%(Extension)')" Overwrite="true" />
                  </Target>
                  <Import Project="{targetsFile}" />
                </Project>
                """, new UTF8Encoding(false));
            File.WriteAllText(Path.Combine(tempDir, "Sample.cs"), """
                using SharpJs.Web;

                [ESModule("sample.js")]
                public static class Sample
                {
                    public static int Double(int x) => x * 2;
                    public static int Pick(int x, int y) => System.Math.Max(x, y);
                    public static int PickSmall(int x, int y) => System.Math.Max((short)x, (short)y);
                }
                """, new UTF8Encoding(false));

            var (exit1, out1, err1) = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --nologo");
            Assert.True(exit1 == 0, out1 + "\n" + err1);

            // 即使源码未使用工具类型，传给 Csc 的引用和复制到应用目录的依赖也必须隔离。
            var references = File.ReadLines(Path.Combine(tempDir, "obj", "Release", "net11.0", "references.txt"));
            Assert.Equal(["SharpJs.Web.dll"], references.Where(name => name.StartsWith("SharpJs.", StringComparison.Ordinal)));
            var output = Path.Combine(tempDir, "bin", "Release", "net11.0");
            Assert.Equal(["SharpJs.Web.dll"], Directory.EnumerateFiles(output, "SharpJs.*.dll").Select(Path.GetFileName));
            var emitDir = Path.Combine(output, "sharpjs");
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

            var binding = Path.Combine(emitDir, "clr", "MathModule.js");
            Assert.False(File.Exists(binding));
            Assert.DoesNotContain("static Max__int32_int32", File.ReadAllText(sampleJs));
            Assert.Contains("x >= y ? x : y", File.ReadAllText(sampleJs));
            var plain = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --no-restore --nologo -p:SharpJsWhitelistOptimizations=false");
            Assert.True(plain.ExitCode == 0, plain.Stdout + plain.Stderr);
            Assert.False(File.Exists(binding));
            Assert.Contains("static Max__int32_int32", File.ReadAllText(sampleJs));

            var mapped = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --no-restore --nologo -p:SharpJsSourceMap=true");
            Assert.True(mapped.ExitCode == 0, mapped.Stdout + mapped.Stderr);
            Assert.False(File.Exists(binding));
            Assert.DoesNotContain("static Max__int32_int32", File.ReadAllText(sampleJs));
            Assert.True(File.Exists(sampleJs + ".map"), mapped.Stdout + mapped.Stderr);
            Assert.Contains("Sample.cs", File.ReadAllText(sampleJs + ".map"), StringComparison.Ordinal);
            Assert.Contains("//# sourceMappingURL=sample.js.map", File.ReadAllText(sampleJs), StringComparison.Ordinal);

            // 禁用 Build 后的 CIL 编译，确保诊断来自 SDK 实际加载的分析器（含 Acornima 依赖）。
            File.WriteAllText(Path.Combine(tempDir, "Blocked.cs"), """
                using SharpJs.Web;
                [ESModule("blocked.js")]
                public static class Blocked
                {
                    public static void Wait(System.Threading.Tasks.Task task) => task.Wait();
                    [ESInline("__arg2")] private static extern int Bad(int x);
                }
                """);
            var check = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --no-restore --nologo -p:SharpJsEnabled=false");
            var diagnostics = check.Stdout + check.Stderr;
            Assert.NotEqual(0, check.ExitCode);
            Assert.Contains("SJS0009", diagnostics);
            Assert.Contains("SJS0015", diagnostics);
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void IncrementalCache_CleanStaleOutputs_RemovesDeletedFilesAndEmptyDirs()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "sharpjs-stale-clean-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var subDir = Path.Combine(tempDir, "sub");
            Directory.CreateDirectory(subDir);
            var keepJs = Path.Combine(tempDir, "keep.js");
            var oldJs = Path.Combine(tempDir, "old.js");
            var oldDts = Path.Combine(subDir, "old.d.ts");
            File.WriteAllText(keepJs, "export const keep = 1;");
            File.WriteAllText(oldJs, "export const old = 1;");
            File.WriteAllText(oldDts, "export declare const old: number;");

            IncrementalCache.WriteStamp(tempDir, "abc123", ["keep.js", "old.js", "sub/old.d.ts"]);
            IncrementalCache.CleanStaleOutputs(tempDir, ["keep.js"]);

            Assert.True(File.Exists(keepJs));
            Assert.False(File.Exists(oldJs));
            Assert.False(File.Exists(oldDts));
            Assert.False(Directory.Exists(subDir));
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void IncrementalEmit_TracksPdbAvailabilityAndMapMode()
    {
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        var corpus = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..",
            "corpus", "greetings", "bin", "Release", "net11.0"));
        var dll = Path.Combine(dir, "Greetings.dll");
        var pdb = Path.Combine(dir, "Greetings.pdb");
        File.Copy(Path.Combine(corpus, "Greetings.dll"), dll);
        var output = Path.Combine(dir, "out");
        var map = Path.Combine(output, "features", "greetings.js.map");
        var args = $"\"{CliDll}\" emit \"{dll}\" --framework --incremental --out \"{output}\"";
        void Run(bool enabled, bool skip = false)
        {
            var result = RunDotnet(args + (enabled ? " --source-map" : ""));
            Assert.True(result.ExitCode == 0, result.Stdout + result.Stderr);
            Assert.Contains(skip ? "skipped" : "emitted", result.Stdout, StringComparison.Ordinal);
        }
        Run(true);
        Assert.False(File.Exists(map));
        File.Copy(Path.Combine(corpus, "Greetings.pdb"), pdb);
        Run(true);
        Assert.True(File.Exists(map));
        Run(true, skip: true);
        File.Delete(pdb);
        Run(true);
        Assert.False(File.Exists(map));
        File.Copy(Path.Combine(corpus, "Greetings.pdb"), pdb);
        Run(true);
        Assert.True(File.Exists(map));
        Run(false);
        Assert.False(File.Exists(map));
        Assert.DoesNotContain("sourceMappingURL", File.ReadAllText(Path.Combine(output, "features", "greetings.js")), StringComparison.Ordinal);
        Run(false, skip: true);
        File.Delete(pdb);
        Run(false);
        Run(false, skip: true);
        File.Copy(Path.Combine(corpus, "Greetings.pdb"), pdb);
        Run(false);
        Run(false, skip: true);
        Assert.False(File.Exists(map));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Emit_TracksOnlyItsOwnModulesAcrossModesAndKeepsLastSuccessfulCompilation(bool incremental)
    {
        using var fixture = new MetadataFixture();
        var main = fixture.WriteAssembly("Simple", b => b.AddStaticClass("", "App", [], modulePath: "app.js"));
        var invalid = fixture.WriteAssembly("Invalid", _ => { });
        var dir = Path.Combine(Path.GetDirectoryName(main)!, "out");
        var greetings = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..",
            "corpus", "greetings", "bin", "Release", "net11.0", "Greetings.dll"));
        var options = incremental ? " --incremental" : "";
        var emit = RunDotnet($"\"{CliDll}\" emit \"{greetings}\" --out \"{dir}\" --framework --source-map{options}");
        Assert.True(emit.ExitCode == 0, emit.Stdout + emit.Stderr);
        var stamp = Path.Combine(dir, IncrementalCache.StampFileName);
        var initial = File.ReadAllLines(stamp);
        Assert.Contains("clr/StringModule.js", initial);
        Assert.Contains("features/greetings.js.map", initial);
        var own = Path.Combine(dir, "clr", "mine.mjs");
        File.WriteAllText(own, "export default 1;");
        var failure = RunDotnet($"\"{CliDll}\" emit \"{invalid}\" --out \"{dir}\"");
        Assert.NotEqual(0, failure.ExitCode);
        Assert.Contains("SJS0005", failure.Stderr);
        Assert.Equal(initial, File.ReadAllLines(stamp));
        Assert.All(initial.Skip(1), path => Assert.True(File.Exists(Path.Combine(dir, path))));
        AssertEmitted(main, dir, incremental: false);
        Assert.Equal(["", "app.d.ts", "app.js"], File.ReadAllLines(stamp));
        Assert.All(initial.Skip(1), path => Assert.False(File.Exists(Path.Combine(dir, path))));
        Assert.False(Directory.Exists(Path.Combine(dir, "features")));
        AssertEmitted(greetings, dir);
        Assert.False(File.Exists(Path.Combine(dir, "app.js")));
        Assert.False(File.Exists(Path.Combine(dir, "app.d.ts")));
        Assert.Equal("export default 1;", File.ReadAllText(own));
    }

    [Fact]
    public void OutputManifestDoesNotNormalizeInvalidRecordsOrFollowLinks()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var dir = root.CreateSubdirectory("out").FullName;
            var mine = Path.Combine(dir, "mine.js");
            File.WriteAllText(mine, "keep");
            var stamp = Path.Combine(dir, IncrementalCache.StampFileName);
            File.WriteAllLines(stamp, ["", " mine.js ", "sub/../mine.js", "./mine.js", "bad\0path", mine, ".sharpjs.hash"]);
            Assert.Equal(0, IncrementalCache.CleanStaleOutputs(dir, []));
            Assert.Equal("keep", File.ReadAllText(mine));
            if (OperatingSystem.IsWindows()) return; // 创建链接需要开发人员模式或额外权限。
            var peer = root.CreateSubdirectory("peer");
            var other = Path.Combine(peer.FullName, "lib.js");
            File.WriteAllText(other, "original");
            Directory.CreateSymbolicLink(Path.Combine(dir, "linked"), peer.FullName);
            File.CreateSymbolicLink(Path.Combine(dir, "alias.js"), other);
            string[] paths = ["linked/lib.js", "alias.js"];
            IncrementalCache.WriteStamp(dir, "abc", paths);
            Assert.False(IncrementalCache.IsUpToDate(dir, "abc"));
            Assert.Equal(0, IncrementalCache.CleanStaleOutputs(dir, []));
            foreach (var path in paths)
                Assert.Throws<InvalidOperationException>(() => new OutputDirectory(dir).Write([new EmittedFile(path, "changed")]));
            Assert.Equal("original", File.ReadAllText(other));
            File.Delete(stamp);
            File.WriteAllLines(other, ["", "mine.js"]);
            File.CreateSymbolicLink(stamp, other);
            Assert.Equal(0, IncrementalCache.CleanStaleOutputs(dir, []));
            Assert.True(File.Exists(mine));
        }
        finally { root.Delete(true); }
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void Emit_AllowsFileAndDirectoryToTradePlaces(bool first, bool second)
    {
        using var fixture = new MetadataFixture();
        var flat = fixture.WriteAssembly("Flat", b => b.AddStaticClass("", "A", [], modulePath: "a.js"));
        var nested = fixture.WriteAssembly("Nested", b => b.AddStaticClass("", "B", [], modulePath: "a.js/b.js"));
        var dir = Path.Combine(Path.GetDirectoryName(flat)!, "out");

        AssertEmitted(flat, dir, first);
        var keep = Path.Combine(dir, "user.txt");
        File.WriteAllText(keep, "keep");
        AssertEmitted(nested, dir, second);
        Assert.True(File.Exists(Path.Combine(dir, "a.js", "b.js")));
        Assert.False(File.Exists(Path.Combine(dir, "a.d.ts")));
        AssertEmitted(flat, dir, first);
        Assert.True(File.Exists(Path.Combine(dir, "a.js")));
        Assert.True(File.Exists(Path.Combine(dir, "a.d.ts")));
        Assert.Equal("keep", File.ReadAllText(keep));
    }

    [Fact]
    public void IncrementalEmit_FullEmitCannotLeaveAFalseCacheHit()
    {
        using var fixture = new MetadataFixture();
        string Write(string name) => fixture.WriteAssembly(name, b =>
            b.AddStaticClass("", "M", [new(name, b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)], modulePath: "shared.js"));
        var a = Write("First");
        var b = Write("Second");
        var dir = Path.Combine(Path.GetDirectoryName(a)!, "out");
        var js = Path.Combine(dir, "shared.js");
        AssertEmitted(a, dir);
        AssertEmitted(b, dir, incremental: false);
        Assert.Contains("function Second(", File.ReadAllText(js), StringComparison.Ordinal);
        AssertEmitted(a, dir);
        Assert.Contains("function First(", File.ReadAllText(js), StringComparison.Ordinal);
    }

    [Fact]
    public void ScanAndEmitReportTheSameMissingModuleDiagnostic()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("Empty", _ => { });
        var dir = Path.Combine(Path.GetDirectoryName(path)!, "out");
        var scan = RunDotnet($"\"{CliDll}\" scan \"{path}\"");
        var emit = RunDotnet($"\"{CliDll}\" emit \"{path}\" --out \"{dir}\"");
        Assert.Equal(1, scan.ExitCode);
        Assert.Equal(1, emit.ExitCode);
        Assert.Contains(DiagnosticIds.NoModules, emit.Stderr);
        Assert.Contains(emit.Stderr.Trim(), scan.Stdout);
        Assert.False(Directory.Exists(dir));
    }

    [Fact]
    public void ScanAndEmitResolvePackageBodiesFromTheSameAssetsFile()
    {
        var project = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..",
            "conformance", "real-library", "RealLibrary"));
        var directory = Directory.CreateTempSubdirectory("sharpjs-assets-cli-");
        try
        {
            // 仅复制入口，避免测试误用构建目录中与入口并排的依赖 DLL。
            var path = Path.Combine(directory.FullName, "RealLibrary.dll");
            File.Copy(Path.Combine(project, "bin", "Release", "net11.0", "RealLibrary.dll"), path);
            var assets = Path.Combine(project, "obj", "project.assets.json");
            var report = Path.Combine(directory.FullName, "references.txt");
            var output = Path.Combine(directory.FullName, "modules");
            var args = $"\"{path}\" --framework --assets \"{assets}\"";
            var scan = RunDotnet($"\"{CliDll}\" scan {args} --verbose --out \"{report}\"");
            Assert.True(scan.ExitCode == 0, scan.Stdout + scan.Stderr);
            Assert.Contains(File.ReadLines(report), line =>
                line.StartsWith("  [Fastenshtein] ", StringComparison.Ordinal) && line.Contains(" # "));
            Assert.False(Directory.Exists(output));
            var emit = RunDotnet($"\"{CliDll}\" emit {args} --verbose --out \"{output}\"");
            Assert.True(emit.ExitCode == 0, emit.Stdout + emit.Stderr);
            Assert.Contains("assembly=Fastenshtein ", emit.Stdout);
            Assert.True(File.Exists(Path.Combine(output, "real-library.js")));
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void ScanReportsTheDynamicTargetsAndClosedMethodsUsedByCompilation()
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..",
            "corpus", "m12-types", "bin", "Release", "net11.0", "m12-types.dll"));
        var scan = RunDotnet($"\"{CliDll}\" scan \"{path}\" --framework --verbose");
        Assert.True(scan.ExitCode == 0, scan.Stdout + scan.Stderr);
        using var set = AssemblySet.Open(path, [Path.GetDirectoryName(path)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set, whitelistOptimizations: false);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = result.Reachability.Methods;
        Assert.Contains(methods, m => m.Reason == "dynamic" && m.DisplayName.Contains("Counter::instance int32 Add("));
        Assert.Contains(methods, m => !m.Inst.IsEmpty);
        Assert.Equal(methods.Select(m => $"  [{m.Assembly.Name}] {m.DisplayName} {m.Inst.Key} # {m.Reason}"),
            scan.Stdout.ReplaceLineEndings("\n").Split('\n').Where(line => line.Contains(" # ")));
    }

    [Theory]
    [InlineData("scan")]
    [InlineData("emit")]
    [InlineData("manifest")]
    public void CliRejectsBindingRegistration(string command)
    {
        using var fixture = new MetadataFixture();
        var main = fixture.WriteAssembly("Main", b => b.AddStaticClass("", "Entry", [], modulePath: "main.js"));
        var dir = Path.Combine(Path.GetDirectoryName(main)!, "out");
        var operand = command == "manifest" ? "System.String" : $"\"{main}\"";
        var output = command == "scan" ? "" : $" --out \"{dir}\"";
        var (code, _, stderr) = RunDotnet($"\"{CliDll}\" {command} {operand} --binding \"{main}\"{output}");
        Assert.NotEqual(0, code);
        Assert.Contains("--binding", stderr, StringComparison.Ordinal);
        Assert.False(Directory.Exists(dir));
    }

    [Fact]
    public void IncrementalEmit_RestoresEditedOutputEvenWhenLengthAndTimeAreUnchanged()
    {
        using var fixture = new MetadataFixture();
        var main = fixture.WriteAssembly("App", b => b.AddStaticClass("", "M",
            [new("Run", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)], modulePath: "app.js"));
        var dir = Path.Combine(Path.GetDirectoryName(main)!, "out");
        AssertEmitted(main, dir);
        var output = Path.Combine(dir, "app.js");
        var original = File.ReadAllBytes(output);
        var time = File.GetLastWriteTimeUtc(output);
        File.WriteAllBytes(output, new byte[original.Length]);
        File.SetLastWriteTimeUtc(output, time);
        AssertEmitted(main, dir);
        Assert.Equal(original, File.ReadAllBytes(output));
    }

    [Fact]
    public void IncrementalCache_IncompleteStampDoesNotSkipEmission()
    {
        using var fixture = new MetadataFixture();
        var main = fixture.WriteAssembly("App", _ => { });
        var dir = Path.GetDirectoryName(main)!;
        File.WriteAllText(Path.Combine(dir, IncrementalCache.StampFileName), "hash\n");
        Assert.False(IncrementalCache.IsUpToDate(dir, "hash"));
    }

    [Fact]
    public void IncrementalCache_DistinguishesEntryAssembliesInSameDirectory()
    {
        using var fixture = new MetadataFixture();
        using var a = fixture.OpenSingle("First", b => b.AddStaticClass("", "A", [], modulePath: "a.js"));
        using var b = fixture.OpenSingle("Second", b => b.AddStaticClass("", "B", [], modulePath: "b.js"));

        Assert.NotEqual(IncrementalCache.ComputeInputHash(a), IncrementalCache.ComputeInputHash(b));
    }

    [Fact]
    public void IncrementalCache_TracksTransitiveDllFromReferenceDirectory()
    {
        using var main = new MetadataFixture();
        using var refs = new MetadataFixture();
        var path = main.WriteAssembly("App", b =>
        {
            b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("First"), new Version(1, 0, 0, 0), default, default, 0, default);
            b.AddStaticClass("", "App", [], modulePath: "app.js");
        });
        var first = refs.WriteAssembly("First", b =>
            b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("Second"), new Version(1, 0, 0, 0), default, default, 0, default));
        refs.WriteAssembly("Second", _ => { });
        using var set = AssemblySet.Open(path, [Path.GetDirectoryName(first)!]);
        var original = IncrementalCache.ComputeInputHash(set);
        refs.WriteAssembly("Unused", _ => { });
        Assert.Equal(original, IncrementalCache.ComputeInputHash(set));
        refs.WriteAssembly("Second", b => b.AddStaticClass("", "Changed", [], addModuleAttr: false));
        Assert.NotEqual(original, IncrementalCache.ComputeInputHash(set));
        Assert.Single(set.Assemblies);
    }

    [Fact]
    public void IncrementalCache_ComputeInputHash_ChangesWhenReferencedRuntimeDllChanges()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("HashApp", b =>
            b.AddStaticClass("", "M", [], modulePath: "m.js"));

        var tempDir = Path.Combine(Path.GetTempPath(), "sharpjs-assets-hash-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var pkgRoot = Path.Combine(tempDir, "pkgs");
            var depDir = Path.Combine(pkgRoot, "dep.pkg", "1.0.0", "lib", "net11.0");
            Directory.CreateDirectory(depDir);
            var depDll = Path.Combine(depDir, "Dep.dll");
            File.WriteAllBytes(depDll, [10, 20, 30]);

            var assetsPath = Path.Combine(tempDir, "project.assets.json");
            var escapedPkgRoot = pkgRoot.Replace("\\", "\\\\");
            File.WriteAllText(assetsPath, $$"""
                {
                  "version": 3,
                  "packageFolders": { "{{escapedPkgRoot}}": {} },
                  "libraries": {
                    "Dep.Pkg/1.0.0": { "type": "package", "path": "dep.pkg/1.0.0" }
                  },
                  "targets": {
                    "net11.0": {
                      "Dep.Pkg/1.0.0": {
                        "runtime": {
                          "lib/net11.0/Dep.dll": {}
                        }
                      }
                    }
                  }
                }
                """);

            var hash1 = IncrementalCache.ComputeInputHash(set, assetsPath);
            File.WriteAllBytes(depDll, [10, 20, 31]);
            var hash2 = IncrementalCache.ComputeInputHash(set, assetsPath);

            Assert.NotEqual(hash1, hash2);
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }

    private static void AssertEmitted(string dll, string dir, bool incremental = true)
    {
        var args = $"\"{CliDll}\" emit \"{dll}\" --out \"{dir}\"" + (incremental ? " --incremental" : "");
        var (code, stdout, stderr) = RunDotnet(args);
        Assert.True(code == 0, stdout + "\n" + stderr);
        Assert.Contains("emitted", stdout, StringComparison.Ordinal);
    }

    private static (int ExitCode, string Stdout, string Stderr) RunDotnet(string args)
    {
        var start = new ProcessStartInfo("dotnet", args.StartsWith("build ", StringComparison.Ordinal) ? args + " -nodeReuse:false" : args)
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
