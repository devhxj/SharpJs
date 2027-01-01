using Microsoft.CodeAnalysis;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>在独立 PE 中嵌入同名类型和资源，检查实际发射及模块图，避免共享大语料掩盖依赖。</summary>
public sealed class ReflectionMetadataTests : TranslationTest
{
    [Fact]
    public async Task ResourceKeysAreScopedByAssemblyAndConstantLookupsDoNotPullOtherBytes()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var left = Library("Left", 17, "left");
            var right = Library("Right", 42, "right");
            var path = Path.Combine(dir.FullName, "Root.dll");
            EmitAssembly(path, true, [left, right], """
                extern alias left;
                extern alias right;
                using System;
                using System.Reflection;
                using SharpJs.Web;
                [Chunk("metadata.js")]
                public static class Probe
                {
                    public static string Names()
                    {
                        var a = typeof(left::N.Item);
                        var b = typeof(right::N.Item);
                        if (a == b || a.Assembly == b.Assembly || a.FullName != b.FullName) return "wrong";
                        if (Assembly.GetEntryAssembly() != typeof(Probe).Assembly) return "entry";
                        return a.Assembly.GetName().Name + "/" + b.Assembly.GetName().Name;
                    }
                    public static int Pair(int ManifestResources)
                    {
                        using var a = typeof(left::N.Item).Assembly.GetManifestResourceStream("payload");
                        using var b = typeof(right::N.Item).Assembly.GetManifestResourceStream("payload");
                        return ManifestResources + a.ReadByte() * 100 + b.ReadByte();
                    }
                }
                [Chunk("other.js")]
                public static class Other
                {
                    public static string[] All() => typeof(right::N.Item).Assembly.GetManifestResourceNames();
                    public static int Read()
                    {
                        using var stream = typeof(left::N.Item).Assembly.GetManifestResourceStream("payload");
                        return stream.ReadByte();
                    }
                }
                """);
            using var set = AssemblySet.Open(path, [dir.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set, sourceMap: true);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var table = Assert.Single(result.Files, f => f.Content.Contains("export const ManifestResources ="));
            Assert.NotEqual("metadata.js", table.RelativePath);
            Assert.DoesNotContain(Convert.ToBase64String("unused bytes"u8), table.Content);
            Assert.DoesNotContain("System.Private.CoreLib.Strings.resources", table.Content);
            Assert.Equal(1, table.Content.Split(Convert.ToBase64String([17, 0, 255])).Length - 1);
            Assert.DoesNotContain("ManifestResources", Assert.Single(result.Files, f => f.RelativePath == "other.d.ts").Content);
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Names, Pair } from "./metadata.js";
                import { All, Read } from "./other.js";
                assert.equal(Names(), "Left/Right");
                assert.equal(Pair(9), 1751);
                assert.equal(Read(), 17);
                assert.deepEqual(All(), ["payload", "other"]);
                """);
        }
        finally { dir.Delete(true); }

        MetadataReference Library(string name, byte first, string alias)
        {
            var path = Path.Combine(dir.FullName, name + ".dll");
            var source = CreateCompilation(name, [], "namespace N { public sealed class Item {} }");
            using (var output = File.Create(path))
            {
                var emitted = source.Emit(output, manifestResources:
                [
                    new ResourceDescription("payload", () => new MemoryStream([first, 0, 255]), true),
                    new ResourceDescription("other", () => new MemoryStream("unused bytes"u8.ToArray()), true)
                ]);
                Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics));
            }
            return MetadataReference.CreateFromFile(path, new MetadataReferenceProperties(aliases: [alias]));
        }
    }

    [Fact]
    public async Task NestedArgumentsReuseAssemblyIdentitiesAndPreserveArraySuffixes()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("names.js")]
            public static class Probe
            {
                public static string Describe(int mode)
                {
                    Type type = mode switch {
                        0 => typeof(Dictionary<int, int>),
                        1 => typeof(List<Dictionary<int, int>[,]>[]),
                        2 => typeof(KeyValuePair<int, List<int[]>[]>),
                        _ => typeof(Dictionary<,>)
                    };
                    return type.AssemblyQualifiedName;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var table = Assert.Single(result.Files, file => file.RelativePath == "metadata.js").Content;
        // 每个 int 实参沿用相同程序集身份。重复的参数仍有各自的位置和分隔符。
        Assert.Equal(1, table.Split(typeof(int).Assembly.FullName!).Length - 1);
        var expected = new[] { typeof(Dictionary<int, int>), typeof(List<Dictionary<int, int>[,]>[]),
            typeof(KeyValuePair<int, List<int[]>[]>), typeof(Dictionary<,>) }.Select(type => type.AssemblyQualifiedName);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, $$"""
                import assert from "node:assert/strict";
                import { Describe } from "./names.js";
                assert.deepEqual([0, 1, 2, 3].map(Describe), {{System.Text.Json.JsonSerializer.Serialize(expected)}});
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void HandlesAloneDoNotEmitReflectionTables()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("types.js")]
            public static class Probe
            {
                public static bool Same(object value) => value?.GetType() == typeof(int);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Files, f => f.RelativePath == "metadata.js");
        Assert.DoesNotContain(result.Files, f => f.Content.Contains("export const ReflectionTypes ="));
    }
}
