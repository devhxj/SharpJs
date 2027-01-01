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
using static SharpJs.Compiler.Tests.Infrastructure.ToolProcess;

namespace SharpJs.Compiler.Tests;

public sealed class M5BindingAndMsBuildTests
{
    private static void AssertPublished(PublicationResult result, bool skipped = false)
    {
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Equal(skipped, result.Skipped);
    }

    [Fact]
    public void PublishTopLevelAwaitTracksModulesInCacheAndRejectsUnknownEntries()
    {
        using var fixture = new MetadataFixture();
        var main = fixture.WriteAssembly("Acyclic", b =>
            b.AddStaticClass("", "Entry", [], modulePath: "entry.js"));
        var dir = Path.Combine(Path.GetDirectoryName(main)!, "output");
        var input = new ApplicationInput(main, []);
        Assert.Throws<InvalidDataException>(() => input.Publish(dir, ["../bad.js"]));
        var file = Path.Combine(dir, "entry.js");
        AssertPublished(input.Publish(dir, []));
        Assert.DoesNotContain("await", File.ReadAllText(file));
        AssertPublished(input.Publish(dir, ["./entry.js"]));
        var text = File.ReadAllText(file);
        Assert.Contains("await Promise.resolve()", text);
        AssertPublished(input.Publish(dir, ["entry.js"]), skipped: true);
        var missing = input.Publish(dir, ["missing.js"]);
        Assert.False(missing.Success);
        Assert.Contains(missing.Diagnostics, d => d.Id == "SJS0001");
        Assert.Equal(text, File.ReadAllText(file));
    }

    [Fact]
    public void PublishTlaCycleStopsBeforePublishingAnyArtifacts()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var application = Path.Combine(directory.FullName, "Cycle.dll");
            var output = Path.Combine(directory.FullName, "js");
            Infrastructure.TranslationTest.EmitAssembly(application, """
                [SharpJs.Web.Chunk("a.js")] public static class A
                {
                    public static int Left() => B.Right();
                }
                [SharpJs.Web.Chunk("b.js")] public static class B
                {
                    public static int Right() => A.Left();
                }
                """);
            var input = new ApplicationInput(application, [TestRuntime.Directory]);
            var cycle = input.Publish(output, ["a.js", "b.js"]);
            Assert.False(cycle.Success);
            Assert.Contains(cycle.Diagnostics, d => d.Id == "SJS0013");
            Assert.False(Directory.Exists(output));
            AssertPublished(input.Publish(output, []));
            Assert.True(File.Exists(Path.Combine(output, "a.js")));
            Assert.True(File.Exists(Path.Combine(output, "b.js")));
        }
        finally { directory.Delete(true); }
    }

    private static string ManifestDll => Path.Combine(ToolDirectory("scripts/SharpJs.Manifest"), "SharpJs.Manifest.dll");

    [Theory]
    [InlineData("--framework")]
    public void ManifestRejectsRetiredOptions(string option)
    {
        var result = RunDotnet($"\"{ManifestDll}\" {option}");
        Assert.Equal(1, result.ExitCode);
        Assert.Contains($"unknown option {option}", result.Stderr);
    }

    [Fact]
    public void PublishUsesOnlyExplicitlySuppliedImplementations()
    {
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        var file = Path.Combine(dir, "Compare.dll");
        Infrastructure.TranslationTest.EmitAssembly(file, """
            [SharpJs.Web.Chunk("app.js")] public static class Compare
            {
                public static int Larger(int a, int b) => System.Math.Max(a, b);
            }
            """);
        var output = Path.Combine(dir, "js");
        var missing = new ApplicationInput(file, []).Publish(output, []);
        Assert.False(missing.Success);
        Assert.Contains(missing.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi);
        Assert.False(Directory.Exists(output));
        AssertPublished(new ApplicationInput(file, [TestRuntime.Directory]).Publish(output, []));
        Assert.Contains("a >= b ? a : b", File.ReadAllText(Path.Combine(dir, "js", "app.js")));
    }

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
                var (code, stdout, stderr) = RunDotnet($"\"{ManifestDll}\" {flag} System.Collections.Generic.List`1 --out \"{dir.FullName}\"");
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
        // 线程差分需要显式共享的 WASM 内存和独立 Worker，不能通过进程内的单个 Node 上下文运行。
        var threadingRoot = Path.Combine(testsRoot, "conformance", "threading");
        foreach (var probe in Directory.EnumerateFiles(threadingRoot, "*Probe.cs"))
            caseSteps.Add("threading:" + Path.GetFileName(probe));

        var bclPath = BindingScanner.FindBclPath();
        Assert.NotNull(bclPath);
        using var bclSet = AssemblySet.Open(bclPath);
        var formatter = new TypeNameFormatter(bclSet);
        var assembly = bclSet.Main;
        var expected = new HashSet<(string? Scope, string Signature)>();
        var candidates = new List<OptimizationCandidate>();
        var exclusions = new List<OptimizationExclusion>();
        var rawStackSignatures = new HashSet<string>(StringComparer.Ordinal);
        var operations = new Dictionary<RuntimeOp, int>();
        var metadataQueries = new HashSet<RuntimeOp>();
        var inline = new Dictionary<RuntimeOp, int>();
        foreach (var handle in assembly.Metadata.MethodDefinitions)
        foreach (var attr in AttributeDecoder.Decode(assembly, assembly.Metadata.GetMethodDefinition(handle).GetCustomAttributes(), formatter))
        {
            if (attr.FullTypeName != BindingDeclarationReader.AttributeName) continue;
            var op = Assert.IsType<int>(attr.Arguments[0]);
            string key;
            if (attr.Arguments is [_, int id, var signature])
            {
                var operation = (RuntimeOp)id;
                var token = MetadataTokens.GetToken(handle);
                if ((SharpJs.BCL.Contracts.Op)op == SharpJs.BCL.Contracts.Op.Inline)
                {
                    Assert.Null(signature);
                    Assert.True(BindingScanner.TryReadInlineAttribute(assembly, handle, formatter, out var template));
                    int arity = assembly.Metadata.GetMethodDefinition(handle).DecodeSignature(formatter, Instantiation.Empty).ParameterTypes.Length;
                    Assert.True(InlineTemplate.TryParse(template, arity, out _, out var error), error);
                    inline.Add(operation, arity);
                    continue;
                }
                if ((SharpJs.BCL.Contracts.Op)op == SharpJs.BCL.Contracts.Op.Compile &&
                    assembly.Metadata.GetMethodDefinition(handle).RelativeVirtualAddress == 0)
                {
                    Assert.NotNull(signature);
                    Assert.True(metadataQueries.Add(operation));
                }
                else Assert.True(operations.TryAdd(operation, token) || operations[operation] == token);
                if (signature == null)
                {
                    Assert.Equal(SharpJs.BCL.Contracts.Op.Import, (SharpJs.BCL.Contracts.Op)op);
                    continue;
                }
                key = Assert.IsType<string>(signature);
            }
            else key = Assert.IsType<string>(attr.Arguments[1]);
            var scope = attr.Named.GetValueOrDefault("TargetAssembly") as string;
            if ((SharpJs.BCL.Contracts.Op)op == SharpJs.BCL.Contracts.Op.Discard)
            {
                exclusions.Add(new(key, scope, attr.Named.GetValueOrDefault("Note") as string));
                continue;
            }
            if (attr.Named.GetValueOrDefault("Optimize") is int operationCode)
            {
                candidates.Add(new(key, scope, (ScalarRewrite)operationCode, Assert.IsType<string>(attr.Named["DifferentialCase"]),
                    ProducerMethod.Read(assembly, assembly.Metadata.GetMethodDefinition(handle), formatter)));
                if ((SharpJs.BCL.Contracts.Op)op == SharpJs.BCL.Contracts.Op.Inline) continue;
            }
            if (attr.Named.GetValueOrDefault("DefaultValueFor") is string defaultType &&
                string.Equals(key, defaultType, StringComparison.Ordinal)) continue;
            Assert.True(expected.Add((scope, key)), $"Duplicate declaration {key} in {scope}");
            if (attr.Named.GetValueOrDefault("RawStack") is true) rawStackSignatures.Add(key);
        }
        Assert.NotEmpty(expected);
        Assert.NotEmpty(inline);
        Assert.Equal(Enum.GetValues<RuntimeOp>().Order(), operations.Keys.Concat(inline.Keys).Concat(metadataQueries).Order());
        Assert.Empty(BindingTable.Default.Entries);
        var diagnostics = new List<Diagnostic>();
        var allBindings = BindingScanner.LoadBuiltIns(bclSet, diagnostics);
        Assert.Equal(metadataQueries.Order(), allBindings.Entries
            .Where(e => e.Kind == BindingKind.Compile && !allBindings.Operations.ContainsKey(e.RuntimeOperation!.Value))
            .Select(e => e.RuntimeOperation!.Value).Distinct().Order());
        Assert.Equal(inline.OrderBy(p => p.Key), allBindings.InlineOperations.ToDictionary(p => p.Key, p => p.Value.Arity).OrderBy(p => p.Key));
        Assert.Equal(operations.OrderBy(p => p.Key), allBindings.Operations.ToDictionary(p => p.Key, p => p.Value.Token).OrderBy(p => p.Key));
        Assert.Empty(diagnostics);
        var actual = allBindings.Entries.Select(e => (e.TargetAssembly, e.FullSignature));
        Assert.Equal(expected.Order(), actual.Order());
        Assert.NotEmpty(rawStackSignatures);
        Assert.Equal(rawStackSignatures.Order(), allBindings.Entries.Where(e => e.RawStack).Select(e => e.FullSignature).Order());
        var optimizations = WhiteList.CreateOptimizations();
        Assert.NotEmpty(candidates);
        // 仅要求生成表与声明逐条一致。所有候选都获准时，排除表允许为空。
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
        var input = new ApplicationInput(dll, [TestRuntime.Directory]);
        void Run(bool enabled, bool skip = false) =>
            AssertPublished(input.Publish(output, [], sourceMap: enabled), skip);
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
        // 拼接可以完全内联。先用确实需要运行时的模块验证自举文件和用户文件能在同一目录共存。
        var modules = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..",
            "corpus", "two-modules", "bin", "Release", "net11.0", "TwoModules.dll"));
        AssertPublished(new ApplicationInput(modules, [TestRuntime.Directory]).Publish(dir, [], incremental: incremental));
        var helper = Path.Combine(dir, "bcl", "DelegateModule.js");
        Assert.True(File.Exists(helper));
        var own = Path.Combine(dir, "bcl", "mine.mjs");
        File.WriteAllText(own, "export default 1;");
        AssertPublished(new ApplicationInput(greetings, [TestRuntime.Directory]).Publish(dir, [], sourceMap: true, incremental: incremental));
        Assert.False(File.Exists(helper));
        var stamp = Path.Combine(dir, IncrementalCache.StampFileName);
        var initial = File.ReadAllLines(stamp);
        Assert.DoesNotContain(initial, path => path.StartsWith("bcl/", StringComparison.Ordinal));
        Assert.Contains("features/greetings.js.map", initial);
        var failure = new ApplicationInput(invalid, []).Publish(dir, []);
        Assert.False(failure.Success);
        Assert.Contains(failure.Diagnostics, d => d.Id == DiagnosticIds.NoModules);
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
    public void AnalyzeAndPublishReportTheSameMissingModuleDiagnostic()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("Empty", _ => { });
        var dir = Path.Combine(Path.GetDirectoryName(path)!, "out");
        var input = new ApplicationInput(path, []);
        using var set = input.Open();
        var analysis = SharpJsCompiler.Analyze(set);
        var publication = input.Publish(dir, []);
        Assert.False(publication.Success);
        Assert.Contains(publication.Diagnostics, d => d.Id == DiagnosticIds.NoModules);
        Assert.Equal(analysis.Diagnostics.ToArray(), publication.Diagnostics.ToArray());
        Assert.False(Directory.Exists(dir));
    }

    [Fact]
    public void AnalyzeAndPublishResolvePackageBodiesFromTheSameAssetsFile()
    {
        var project = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..",
            "conformance", "real-library", "RealLibrary"));
        var directory = Directory.CreateTempSubdirectory("sharpjs-assets-");
        try
        {
            // 仅复制入口，避免测试误用构建目录中与入口并排的依赖 DLL。
            var path = Path.Combine(directory.FullName, "RealLibrary.dll");
            File.Copy(Path.Combine(project, "bin", "Release", "net11.0", "RealLibrary.dll"), path);
            var assets = Path.Combine(project, "obj", "project.assets.json");
            var output = Path.Combine(directory.FullName, "modules");
            var input = new ApplicationInput(path, [TestRuntime.Directory], assets);
            using var set = input.Open();
            var analysis = SharpJsCompiler.Analyze(set);
            Assert.DoesNotContain(analysis.Diagnostics, d => d.Severity == DiagnosticSeverity.Error);
            Assert.Contains(analysis.Methods, method => method.Assembly.Name == "Fastenshtein");
            Assert.False(Directory.Exists(output));
            var publication = input.Publish(output, []);
            AssertPublished(publication);
            Assert.Contains(publication.MethodTranslations, method => method.Assembly == "Fastenshtein");
            Assert.True(File.Exists(Path.Combine(output, "real-library.js")));
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void AnalyzeReportsTheDynamicTargetsAndClosedMethodsUsedByCompilation()
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..",
            "corpus", "m12-types", "bin", "Release", "net11.0", "m12-types.dll"));
        using var set = new ApplicationInput(path, [TestRuntime.Directory]).Open();
        var analysis = SharpJsCompiler.Analyze(set);
        Assert.DoesNotContain(analysis.Diagnostics, d => d.Severity == DiagnosticSeverity.Error);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = result.Reachability.Methods;
        Assert.Contains(methods, m => m.Reason == "dynamic" && m.DisplayName.Contains("Counter::instance int32 Add("));
        Assert.Contains(methods, m => !m.Inst.IsEmpty);
        Assert.Equal(methods.Select(m => (m.Assembly.Name, m.DisplayName, m.Inst.Key, m.Reason)),
            analysis.Methods.Select(m => (m.Assembly.Name, m.DisplayName, m.Inst.Key, m.Reason)));
    }

    [Fact]
    public void ManifestRejectsBindingRegistration()
    {
        using var fixture = new MetadataFixture();
        var main = fixture.WriteAssembly("Main", b => b.AddStaticClass("", "Entry", [], modulePath: "main.js"));
        var dir = Path.Combine(Path.GetDirectoryName(main)!, "out");
        var (code, _, stderr) = RunDotnet($"\"{ManifestDll}\" System.String --binding \"{main}\" --out \"{dir}\"");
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
        AssertPublished(new ApplicationInput(dll, []).Publish(dir, [], incremental: incremental));
    }
}
