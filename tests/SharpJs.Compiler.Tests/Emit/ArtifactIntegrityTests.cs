using System.Reflection.PortableExecutable;
using System.Text.Json;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>验证从还原目标选择到缓存发布的输入、所有权及失败边界。</summary>
public sealed class ArtifactIntegrityTests : TranslationTest
{
    [Fact]
    public async Task FailingModuleCachesItsWrappedErrorAndRunsOnce()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Init
            {
                [Snippet("globalThis.initialize()")]
                private static extern void Initialize();
                static Init() { Initialize(); }
                public static int Get() => 42;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var script = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("throw CreateTypeInitializationError(", script);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                const cause = new Error("init");
                let count = 0;
                globalThis.initialize = () => { ++count; throw cause; };
                const first = await import("./probe.js").catch(e => e);
                const again = await import("./probe.js").catch(e => e);
                assert.equal(first.name, "System.TypeInitializationException");
                assert.equal(first.cause, cause);
                assert.equal(first, again);
                assert.equal(count, 1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IndirectReadWarnsOnlyWhenTheStaticConstructorCallsTheHelper(bool eager)
    {
        var result = Compile($$"""
            using SharpJs.Web;
            [Chunk("entry.js")]
            public static class Entry
            {
                public static int State = {{(eager ? "Load()" : "1")}};
                public static int Read() => Load();
                private static int Load() => Lookup.Read();
            }
            [Chunk("lookup.js")]
            public static class Lookup
            {
                public static int Field = 3;
                public static int Read() => Field;
                public static int Back() => Entry.State;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Equal(eager, result.Diagnostics.Any(d => d.Id == Diagnostics.DiagnosticIds.SyncCycleCctorTdz));
        var entry = Assert.Single(result.Files, f => f.RelativePath == "entry.js").Content;
        Assert.Contains("from \"./lookup.js\"", entry);
        Assert.Contains("export let State", entry);
    }

    [Fact]
    public void AssetsSelectOneFrameworkAndPreferRuntimeImplementations()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "project.assets.json");
            var fallback = Directory.CreateDirectory(Path.Combine(directory.FullName, "fallback"));
            string Asset(string name, DirectoryInfo? root = null)
            {
                var file = Path.Combine((root ?? directory).FullName, "pkg", name);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                File.WriteAllText(file, name);
                return Path.GetFullPath(file);
            }

            var old = Asset("net10.0/Widget.dll");
            var current = Asset("net11.0/Widget.dll");
            var common = Asset("shared/Other.dll", fallback);
            var linux = Asset("linux/Widget.dll");
            var win = Asset("win/Widget.dll");
            var arm = Asset("arm/Widget.dll");
            File.WriteAllText(path, $$"""
                {
                  "packageFolders": { "missing-package-root": {}, {{JsonSerializer.Serialize(directory.FullName)}}: {}, {{JsonSerializer.Serialize(fallback.FullName)}}: {} },
                  "libraries": { "App/1": {}, "Pkg/1": { "path": "pkg" } },
                  "targets": {
                    "net10.0": { "Pkg/1": { "runtime": { "net10.0/Widget.dll": {} } } },
                    "net11.0": {
                      "App/1": {}, "Missing/1": {},
                      "Pkg/1": {
                        "runtime": { "net11.0/Widget.dll": {}, "shared/Other.dll": {}, "_._": {}, "no.dll": {} },
                        "runtimeTargets": {
                          "win/Widget.dll": { "rid": "win-x64", "assetType": "runtime" },
                          "linux/Widget.dll": { "rid": "linux-x64", "assetType": "runtime" },
                          "arm/Widget.dll": { "rid": "linux-x64", "assetType": "native" },
                          "absent.dll": { "assetType": "runtime" }, "unknown.dll": {}
                        }
                      }
                    },
                    "net11.0/linux-arm64": { "Pkg/1": { "runtime": { "arm/Widget.dll": {} } } }
                  }
                }
                """);

            string[] Read(string tfm, string? rid = null) => [.. ProjectAssetsReader.GetRuntimeAssemblyPaths(path, tfm, rid)];
            Assert.Contains("target framework", Assert.Throws<InvalidDataException>(() => ProjectAssetsReader.GetRuntimeAssemblyPaths(path)).Message);
            Assert.Throws<InvalidDataException>(() => Read("net9.0"));
            Assert.Equal([old], Read("net10.0"));
            Assert.Equal(new[] { current, common }.Order(ModuleOutputPath.Comparer), Read("net11.0"));
            Assert.Equal([linux, common], Read("net11.0", "linux-x64"));
            Assert.Equal([win, common], Read("net11.0", "win-x64"));
            Assert.Equal([arm], Read("net11.0", "linux-arm64"));
            Assert.Equal(Path.GetDirectoryName(linux), ProjectAssetsReader.GetRuntimeSearchDirectories(path, "net11.0", "linux-x64")[0]);

            File.WriteAllText(path, """{"targets":{"net11.0":{}}}""");
            Assert.Empty(ProjectAssetsReader.GetRuntimeAssemblyPaths(path));
            File.WriteAllText(path, """{"packageFolders":{}}""");
            Assert.Empty(ProjectAssetsReader.GetRuntimeAssemblyPaths(path));
            File.WriteAllText(path, """{"packageFolders":{}, "libraries":{}}""");
            Assert.Empty(ProjectAssetsReader.GetRuntimeAssemblyPaths(path));
            Assert.Empty(ProjectAssetsReader.GetRuntimeAssemblyPaths(""));
            Assert.Empty(ProjectAssetsReader.GetRuntimeAssemblyPaths(path + ".missing"));
        }
        finally { directory.Delete(true); }
    }

    [Theory]
    [InlineData("unownedDirectory")]
    [InlineData("fileParent")]
    [InlineData("stampDirectory")]
    public void FailedPublishRestoresEveryFileAndThePriorDigest(string failure)
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var dir = root.FullName;
            var result = Compile("""
                [SharpJs.Web.Chunk("entry.js")]
                public static class Api { public static int Value() => 5; }
                """);
            Assert.True(result.Success);
            CompilationResult Files(params EmittedFile[] files) =>
                new() { Files = [.. files], Reachability = result.Reachability, Diagnostics = [] };
            IncrementalCache.Publish(dir, Files(new("entry.js", "old"), new("removed/sub.js", "old child")), "good");
            var stamp = Path.Combine(dir, IncrementalCache.StampFileName);
            var prior = File.ReadAllBytes(stamp);
            var blocked = Path.Combine(dir, "blocked");
            var own = failure == "unownedDirectory" ? Path.Combine(Directory.CreateDirectory(blocked).FullName, "keep") : blocked;
            File.WriteAllText(own, "mine");
            if (failure == "stampDirectory")
            {
                File.Delete(stamp);
                Directory.CreateDirectory(stamp);
            }
            var final = failure switch
            {
                "unownedDirectory" => "blocked",
                "fileParent" => "blocked/child",
                _ => "unrelated"
            };
            var update = Files(new("entry.js", "new"), new("removed", "new parent"), new(final, "next"));
            Assert.ThrowsAny<IOException>(() => IncrementalCache.Publish(dir, update, "bad"));
            Assert.Equal("old", File.ReadAllText(Path.Combine(dir, "entry.js")));
            Assert.Equal("old child", File.ReadAllText(Path.Combine(dir, "removed", "sub.js")));
            Assert.Equal("mine", File.ReadAllText(own));
            Assert.False(File.Exists(Path.Combine(dir, "unrelated")));
            Assert.Empty(root.GetDirectories(".sharpjs-*"));
            if (failure != "stampDirectory")
            {
                Assert.Equal(prior, File.ReadAllBytes(stamp));
                Assert.True(IncrementalCache.IsUpToDate(dir, "good"));
            }
        }
        finally { root.Delete(true); }
    }

    [Fact]
    public void SourceMapUsesUnambiguousRelativeNamesAcrossBuildRoots()
    {
        static string Render(string directory)
        {
            var writer = new SourceMapWriter();
            Assert.Null(writer.Serialize("test.js", ""));
            writer.Mark(0, new(directory + "/left/A B.cs", 1, 2));
            writer.Mark(3, new(directory + "/right/A B.cs", 3, 1));
            writer.Mark(6, new("generated/C#1.cs", 8, 2));
            writer.Mark(9, new(directory + "/other/Unique.cs", 4, 1));
            return writer.Serialize("mod/test.js", "a;\nb;\nc;\nd;")!;
        }
        var map = Render("/tmp/first/repo");
        Assert.Equal(map, Render("C:\\work\\second"));
        using var doc = JsonDocument.Parse(map);
        Assert.Equal(["./left/A%20B.cs", "./right/A%20B.cs", "generated/C%231.cs", "./Unique.cs"],
            doc.RootElement.GetProperty("sources").EnumerateArray().Select(static item => item.GetString()));
    }

    [Theory]
    [InlineData("\r\n")]
    [InlineData("\r")]
    [InlineData("\n")]
    [InlineData("\u2028")]
    [InlineData("\u2029")]
    public void SourceMappingCountsUtf16ColumnsAndEcmaScriptLineBreaks(string separator)
    {
        const string first = "'\U0001D11E';";
        var writer = new SourceMapWriter();
        var origin = new SourcePosition("src/Caller.cs", 1, 1);
        writer.Mark(first.Length, origin);
        var next = first.Length + 4 + separator.Length;
        writer.Mark(next, origin with { Line = 2 });
        writer.Mark(next + 1, origin with { Line = 10 });
        writer.Mark(next + 5 + separator.Length, origin with { Line = 3 });
        using var doc = JsonDocument.Parse(writer.Serialize("calls.js", first + "a();" + separator +
            "\tb();" + separator + "c();")!);
        // The two marks before b() resolve to the same token. Keep the first source position.
        Assert.Equal("KAAA;CACA;AACA", doc.RootElement.GetProperty("mappings").GetString());
    }

    [Fact]
    public void MalformedCodeViewUsesTheImageDigestAndCannotMaskChanges()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var bytes = File.ReadAllBytes(typeof(ArtifactIntegrityTests).Assembly.Location);
            using var pe = new PEReader(new MemoryStream(bytes));
            var entry = Assert.Single(pe.ReadDebugDirectory(), e => e.Type == DebugDirectoryEntryType.CodeView);
            var file = Path.Combine(dir.FullName, "App.dll");
            string Hash(byte marker)
            {
                bytes[entry.DataPointer] = marker;
                File.WriteAllBytes(file, bytes);
                using var set = AssemblySet.Open(file);
                return IncrementalCache.ComputeInputHash(set, sourceMap: true);
            }
            Assert.NotEqual(Hash(0), Hash(1));
        }
        finally { dir.Delete(true); }
    }
}
