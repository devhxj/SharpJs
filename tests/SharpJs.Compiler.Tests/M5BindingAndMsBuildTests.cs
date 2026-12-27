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
    private static string CliDll => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
        "src", "SharpJs.Cli", "bin", "Release", "net11.0", "sharpjs.dll"));

    [Fact]
    public void BindingTable_EveryBoundEntry_HasDifferentialEvidence()
    {
        var testsRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        var corpusRoot = Path.Combine(testsRoot, "corpus");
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
        var expected = new HashSet<string>(StringComparer.Ordinal);
        var rawDifferential = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var assembly in new[] { coreSet.Main, runtime })
        foreach (var handle in assembly.Metadata.MethodDefinitions)
        foreach (var attr in AttributeDecoder.Decode(assembly, assembly.Metadata.GetMethodDefinition(handle).GetCustomAttributes(), formatter))
        {
            if (attr.FullTypeName != BindingScanner.BindingAttributeFullName) continue;
            if (attr.Arguments is not [int, string key, ..]) continue;
            if (attr.Named.GetValueOrDefault("DefaultValueFor") is string defaultType &&
                string.Equals(key, defaultType, StringComparison.Ordinal)) continue;
            Assert.True(expected.Add(key), $"Duplicate declaration {key}");
            if (WhiteList.Runtime.RawCalls.ContainsKey(key))
                rawDifferential[key] = attr.Named.GetValueOrDefault("DifferentialCase") as string ?? string.Empty;
        }
        Assert.NotEmpty(expected);
        Assert.Empty(BindingTable.Default.Entries);
        var diagnostics = new List<Diagnostic>();
        var allBindings = BindingScanner.LoadAndScan(coreSet, BindingTable.Default, formatter, diagnostics);
        Assert.Empty(diagnostics);
        Assert.Equal(expected.Order(StringComparer.Ordinal),
            allBindings.Entries.Select(e => e.FullSignature).Concat(WhiteList.Runtime.RawCalls.Keys).Order(StringComparer.Ordinal));
        Assert.Contains(allBindings.Entries, e => e.Kind == BindingKind.Compile);

        foreach (var entry in allBindings.Entries.Where(static e => e.Status == BindingStatus.Bound))
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.DifferentialCase), $"Binding '{entry.FullSignature}' is missing DifferentialCase evidence (GOAL §8 / §10.4).");
            Assert.True(caseSteps.Contains(entry.DifferentialCase), $"Binding '{entry.FullSignature}' references missing differential step '{entry.DifferentialCase}'.");
        }
        foreach (var (signature, diffCase) in rawDifferential)
        {
            Assert.False(string.IsNullOrWhiteSpace(diffCase), $"Raw stack binding '{signature}' is missing DifferentialCase evidence (GOAL §8 / §10.4).");
            Assert.True(caseSteps.Contains(diffCase), $"Raw stack binding '{signature}' references missing differential step '{diffCase}'.");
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
    public void MsBuildTargets_AfterBuildEmitsAndSkipsIncrementally()
    {
        var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var cilProj = Path.Combine(repoRoot, "src", "SharpJs.Compiler", "SharpJs.Compiler.csproj");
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

            var mapped = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --no-restore --nologo -p:SharpJsSourceMap=true");
            Assert.True(mapped.ExitCode == 0, mapped.Stdout + mapped.Stderr);
            Assert.True(File.Exists(sampleJs + ".map"), mapped.Stdout + mapped.Stderr);
            Assert.Contains("Sample.cs", File.ReadAllText(sampleJs + ".map"), StringComparison.Ordinal);
            Assert.Contains("//# sourceMappingURL=sample.js.map", File.ReadAllText(sampleJs), StringComparison.Ordinal);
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

    [Fact]
    public void IncrementalEmit_AllowsFileAndDirectoryToTradePlaces()
    {
        using var fixture = new MetadataFixture();
        var flat = fixture.WriteAssembly("Flat", b => b.AddStaticClass("", "A", [], modulePath: "a.js"));
        var nested = fixture.WriteAssembly("Nested", b => b.AddStaticClass("", "B", [], modulePath: "a.js/b.js"));
        var dir = Path.Combine(Path.GetDirectoryName(flat)!, "out");

        AssertEmitted(flat, dir);
        var keep = Path.Combine(dir, "user.txt");
        File.WriteAllText(keep, "keep");
        AssertEmitted(nested, dir);
        Assert.True(File.Exists(Path.Combine(dir, "a.js", "b.js")));
        Assert.False(File.Exists(Path.Combine(dir, "a.d.ts")));
        AssertEmitted(flat, dir);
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
    public void ScanAndEmit_DiscoverTheSameModulesInExplicitBindingAssemblies()
    {
        using var fixture = new MetadataFixture();
        var main = fixture.WriteAssembly("Main", _ => { });
        var binding = fixture.WriteAssembly("Extra", b => b.AddStaticClass("", "ExtraModule", [], modulePath: "extra.js"));
        var dir = Path.Combine(Path.GetDirectoryName(main)!, "out");
        var (code, stdout, stderr) = RunDotnet($"\"{CliDll}\" scan \"{main}\" --binding \"{binding}\"");
        Assert.True(code == 0, stderr);
        Assert.Contains("modules: 1", stdout, StringComparison.Ordinal);
        Assert.Contains("ExtraModule", stdout, StringComparison.Ordinal);
        var emit = RunDotnet($"\"{CliDll}\" emit \"{main}\" --binding \"{binding}\" --out \"{dir}\"");
        Assert.True(emit.ExitCode == 0, emit.Stderr);
        Assert.True(File.Exists(Path.Combine(dir, "extra.js")));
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
    public void IncrementalCache_PreservesBindingPrecedence()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("App", b => b.AddStaticClass("", "App", [], modulePath: "app.js"));
        var a = fixture.WriteAssembly("First", _ => { });
        var b = fixture.WriteAssembly("Second", _ => { });

        Assert.NotEqual(IncrementalCache.ComputeInputHash(set, bindingAssemblyPaths: [a, b]),
            IncrementalCache.ComputeInputHash(set, bindingAssemblyPaths: [b, a]));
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
