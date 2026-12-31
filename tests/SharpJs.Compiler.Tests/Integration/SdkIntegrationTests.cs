using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using SharpJs.Compiler.Metadata;
using Xunit;
using static SharpJs.Compiler.Tests.Infrastructure.ToolProcess;

namespace SharpJs.Compiler.Tests;

/// <summary>分别验证直接导入和 NuGet SDK 两种部署布局，业务构建都只加载编译任务。</summary>
public sealed class SdkIntegrationTests
{
    private static void CheckPackageNotices(ZipArchive archive, string package)
    {
        using var manifest = archive.GetEntry(package + ".nuspec")!.Open();
        var root = XDocument.Load(manifest).Root!;
        var ns = root.Name.Namespace;
        var metadata = root.Element(ns + "metadata")!;
        var license = metadata.Element(ns + "license")!;
        Assert.Equal("file", (string?)license.Attribute("type"));
        Assert.Equal("LICENSE", license.Value);
        Assert.Equal("Copyright (c) 2026 devhxj", metadata.Element(ns + "copyright")?.Value);
        Assert.Contains("SPDX-License-Identifier: LicenseRef-MITNC-1.1", File.ReadLines(Path.Combine(RepoRoot, "LICENSE")));
        CheckFile(license.Value, "LICENSE");
        CheckFile("licenses/Jazor-LICENSE.txt", "docs/Jazor-LICENSE.txt");
        if (package == "SharpJs.Sdk")
        {
            CheckFile("licenses/ILSpy/LICENSE", "src/SharpJs.Compiler/Ir/ILAst/LICENSE");
            CheckFile("licenses/Acornima-LICENSE.txt", "docs/Acornima-LICENSE.txt");
            CheckFile("licenses/Acornima-NOTICE.txt", "docs/Acornima-NOTICE.txt");
        }

        void CheckFile(string path, string source)
        {
            var entry = archive.GetEntry(path);
            Assert.NotNull(entry);
            using var contents = entry.Open();
            using var buffer = new MemoryStream();
            contents.CopyTo(buffer);
            Assert.Equal(File.ReadAllBytes(Path.Combine(RepoRoot, source)), buffer.ToArray());
        }
    }

    [Fact]
    public void DirectImportBuildsIncrementallyAndRegistersTheAnalyzer()
    {
        var tools = ToolDirectory("src/SharpJs.Sdk");
        var targetsFile = Path.Combine(tools, "SharpJs.targets");
        Assert.True(File.Exists(targetsFile), tools);
        Assert.False(File.Exists(Path.Combine(tools, "sharpjs.dll")));
        Assert.DoesNotContain("<Exec", File.ReadAllText(targetsFile));
        var web = Path.Combine(tools, "SharpJs.Web.dll");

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
                  </PropertyGroup>
                  <ItemGroup>
                    <Reference Include="SharpJs.Web" HintPath="{web}" />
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

                [Chunk("sample.js")]
                public static class Sample
                {
                    public static int Double(int x) => x * 2;
                    public static int Pick(int x, int y) => System.Math.Max(x, y);
                    public static int PickSmall(int x, int y) => System.Math.Max((short)x, (short)y);
                }
                """, new UTF8Encoding(false));

            var (exit1, out1, err1) = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --nologo");
            Assert.True(exit1 == 0, out1 + "\n" + err1);
            Assert.DoesNotContain("CS9057", out1 + err1);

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

            var inventory = Path.Combine(tempDir, "obj", "Release", "net11.0", "App.csproj.SharpJs.outputs");
            var files = File.ReadAllLines(inventory);
            Assert.Contains(sampleJs, files);
            Assert.Contains(sampleDts, files);
            Assert.Contains(stamp, files);
            File.SetLastWriteTimeUtc(sampleJs, firstWrite.AddMinutes(-1));
            firstWrite = File.GetLastWriteTimeUtc(sampleJs);
            var (exit2, out2, err2) = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --no-restore --nologo");
            Assert.True(exit2 == 0, out2 + "\n" + err2);
            // 构建节点在输入不变时连任务都不执行。命中内容缓存仍会打印任务消息。
            Assert.Contains("SharpJs " + Path.Combine(output, "App.dll"), out1);
            Assert.DoesNotContain("SharpJs " + Path.Combine(output, "App.dll"), out2);
            Assert.True(File.Exists(sampleJs));
            Assert.Equal(firstWrite, File.GetLastWriteTimeUtc(sampleJs));

            File.Delete(sampleJs);
            var (exit3, out3, err3) = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --no-restore --nologo");
            Assert.True(exit3 == 0, out3 + "\n" + err3);
            Assert.True(File.Exists(sampleJs));

            var binding = Path.Combine(emitDir, "bcl", "MathModule.js");
            Assert.False(File.Exists(binding));
            Assert.DoesNotContain("static Max__int32_int32", File.ReadAllText(sampleJs));
            Assert.Contains("x >= y ? x : y", File.ReadAllText(sampleJs));

            var mapped = RunDotnet($"build \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --no-restore --nologo -p:SharpJsSourceMap=true");
            Assert.True(mapped.ExitCode == 0, mapped.Stdout + mapped.Stderr);
            Assert.False(File.Exists(binding));
            Assert.DoesNotContain("static Max__int32_int32", File.ReadAllText(sampleJs));
            Assert.Contains("x >= y ? x : y", File.ReadAllText(sampleJs));
            Assert.True(File.Exists(sampleJs + ".map"), mapped.Stdout + mapped.Stderr);
            Assert.Contains("Sample.cs", File.ReadAllText(sampleJs + ".map"), StringComparison.Ordinal);
            Assert.Contains("//# sourceMappingURL=sample.js.map", File.ReadAllText(sampleJs), StringComparison.Ordinal);

            var keep = Path.Combine(emitDir, "user.js");
            File.WriteAllText(keep, "user");
            var clean = RunDotnet($"clean \"{Path.Combine(tempDir, "App.csproj")}\" -c Release --nologo");
            Assert.True(clean.ExitCode == 0, clean.Stdout + clean.Stderr);
            Assert.False(File.Exists(sampleJs));
            Assert.False(File.Exists(sampleJs + ".map"));
            Assert.False(File.Exists(stamp));
            Assert.False(File.Exists(inventory));
            Assert.Equal("user", File.ReadAllText(keep));

            // 禁用 Build 后的 CIL 编译，确保诊断来自 SDK 实际加载的分析器（含 Acornima 依赖）。
            File.WriteAllText(Path.Combine(tempDir, "Blocked.cs"), """
                using SharpJs.Web;
                [Chunk("blocked.js")]
                public static class Blocked
                {
                    public static void Wait(System.Threading.Tasks.Task task) => task.Wait();
                    [Snippet("__arg2")] private static extern int Bad(int x);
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
    public void ReferenceMembershipChangesInvalidateOutputsEvenWhenTheNewAssemblyIsOlder()
    {
        var root = Directory.CreateTempSubdirectory("sharpjs-reference-");
        try
        {
            // Csc 始终引用同一个签名来源。只有翻译器看到排在前面的实现目录，
            // 因此不能依赖入口程序集的写入时间来察觉新增、移除和重新排序。
            var tools = ToolDirectory("src/SharpJs.Sdk");
            var first = root.CreateSubdirectory("preferred implementation").FullName;
            var second = root.CreateSubdirectory("ordinary implementation").FullName;
            var app = root.CreateSubdirectory("consumer").FullName;
            var library = Path.Combine(second, "Shared.dll");
            var alternative = Path.Combine(first, "Shared.dll");
            var project = root.CreateSubdirectory("library").FullName;
            File.WriteAllText(Path.Combine(project, "Shared.csproj"), """
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup>
                </Project>
                """);
            void Implementation(string directory, int value)
            {
                File.WriteAllText(Path.Combine(project, "Shared.cs"),
                    $"public static class Shared {{ public static int Read() => {value}; }}");
                var run = RunDotnet($"build -c Release --nologo -o \"{directory}\"", project);
                Assert.True(run.ExitCode == 0, run.Stdout + run.Stderr);
            }
            Implementation(second, 3187);
            File.WriteAllText(Path.Combine(app, "App.csproj"), $"""
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <TargetFramework>net11.0</TargetFramework>
                  </PropertyGroup>
                  <ItemGroup>
                    <Reference Include="SharpJs.Web" HintPath="{Path.Combine(tools, "SharpJs.Web.dll")}" />
                    <Reference Include="Shared" HintPath="{library}" Private="false" />
                    <SharpJsReference Include="{first}" Condition="'$(PreferOrdinary)' != 'true'" />
                    <SharpJsReference Include="{second}" />
                    <SharpJsReference Include="{first}" Condition="'$(PreferOrdinary)' == 'true'" />
                  </ItemGroup>
                  <Import Project="{Path.Combine(tools, "SharpJs.targets")}" />
                </Project>
                """);
            File.WriteAllText(Path.Combine(app, "App.cs"), """
                [SharpJs.Web.Chunk("app.js")]
                public static class App { public static int Read() => Shared.Read(); }
                """);
            var bin = Path.Combine(app, "bin", "Release", "net11.0");
            var js = Path.Combine(bin, "sharpjs", "app.js");
            var dll = Path.Combine(bin, "App.dll");
            string Build(string options = "--no-restore")
            {
                var run = RunDotnet("build -c Release --nologo " + options, app);
                Assert.True(run.ExitCode == 0, run.Stdout + run.Stderr);
                Assert.False(File.Exists(Path.Combine(bin, "Shared.dll")));
                var entry = File.ReadAllText(js);
                Assert.Contains("import { Shared } from \"./Shared.js\"", entry);
                return entry + File.ReadAllText(Path.Combine(bin, "sharpjs", "Shared.js"));
            }

            var ordinary = Build("");
            Assert.Contains("3187", ordinary);
            var assembled = File.GetLastWriteTimeUtc(dll);
            Implementation(first, 9623);
            foreach (var file in Directory.EnumerateFiles(first)) File.SetLastWriteTimeUtc(file, assembled.AddDays(-1));
            var preferred = Build();
            Assert.Contains("9623", preferred);
            Assert.DoesNotContain("3187", preferred);
            Assert.Equal(ordinary, Build("--no-restore -p:PreferOrdinary=true"));
            Assert.Equal(preferred, Build());
            File.Delete(alternative);
            Assert.Equal(ordinary, Build());
            Assert.Equal(assembled, File.GetLastWriteTimeUtc(dll));
            File.WriteAllText(js, "modified after publication");
            Assert.Equal(ordinary, Build());
        }
        finally { root.Delete(recursive: true); }
    }

    [Fact]
    public void LocalSdkPackageRestoresWithoutCliAndPreservesThePreviousBuildOnDiagnostics()
    {
        var root = Directory.CreateTempSubdirectory("sharpjs-sdk-");
        try
        {
            // 只使用本轮打包的文件。独立缓存避免命中已还原的同名 SDK。
            const string version = "0.1.0-local";
            var feed = root.CreateSubdirectory("feed").FullName;
            var cache = root.CreateSubdirectory("packages").FullName;
            foreach (var name in new[] { "SharpJs.Sdk", "SharpJs.Web" })
            {
                var source = Path.Combine(RepoRoot, "src", name);
                var pack = RunDotnet($"pack \"{source}\" -c {Configuration} --no-build --nologo -p:MinVerVersionOverride={version} -o \"{feed}\"");
                Assert.True(pack.ExitCode == 0, pack.Stdout + pack.Stderr);
                using var package = ZipFile.OpenRead(Path.Combine(feed, $"{name}.{version}.nupkg"));
                CheckPackageNotices(package, name);
            }
            using (var archive = ZipFile.OpenRead(Path.Combine(feed, $"SharpJs.Sdk.{version}.nupkg")))
            {
                Assert.NotNull(archive.GetEntry("Sdk/Sdk.targets"));
                Assert.NotNull(archive.GetEntry("tools/SharpJs.targets"));
                Assert.NotNull(archive.GetEntry("tools/SharpJs.Sdk.dll"));
                Assert.NotNull(archive.GetEntry("tools/analyzers/SharpJs.Analyzer.dll"));
                Assert.DoesNotContain(archive.Entries, e => e.FullName.StartsWith("lib/", StringComparison.Ordinal) ||
                    e.Name.StartsWith("Microsoft.Build.", StringComparison.Ordinal) ||
                    e.Name is "sharpjs.dll" or "SharpJs.Manifest.dll");
            }
            File.WriteAllText(Path.Combine(root.FullName, "NuGet.Config"), """
                <configuration>
                  <packageSources><clear /><add key="local" value="./feed" /></packageSources>
                </configuration>
                """);
            var app = root.CreateSubdirectory("application with spaces").FullName;
            File.WriteAllText(Path.Combine(app, "App.csproj"), $"""
                <Project Sdk="Microsoft.NET.Sdk">
                  <Sdk Name="SharpJs.Sdk" Version="{version}" />
                  <PropertyGroup>
                    <TargetFramework>net11.0</TargetFramework>
                    <SharpJsEmitOutDir>browser output</SharpJsEmitOutDir>
                    <SharpJsSourceMap>true</SharpJsSourceMap>
                  </PropertyGroup>
                  <ItemGroup>
                    <PackageReference Include="SharpJs.Web" Version="{version}" />
                    <SharpJsTopLevelAwait Include="$(WaitForModule)" />
                  </ItemGroup>
                </Project>
                """);
            File.WriteAllText(Path.Combine(app, "Entry.cs"), """
                using SharpJs.Web;

                [Chunk("features/app.js")] public static class Entry
                {
                    public static int Larger(int a, int b) => System.Math.Max(a, b);
                }
                [Chunk("a.js")] public static class A { public static int Run() => B.Run(); }
                [Chunk("b.js")] public static class B { public static int Run() => A.Run(); }
                """);
            var output = Path.Combine(app, "browser output");
            var module = Path.Combine(output, "features", "app.js");
            var stamp = Path.Combine(output, IncrementalCache.StampFileName);
            var build = RunDotnet("build -c Release -p:WaitForModule=features/app.js", app, cache);
            Assert.True(build.ExitCode == 0, build.Stdout + build.Stderr);
            Assert.DoesNotContain("CS9057", build.Stdout + build.Stderr);
            var js = File.ReadAllText(module);
            Assert.Contains("await Promise.resolve()", js);
            Assert.Contains("a >= b ? a : b", js);
            Assert.Contains("Entry.cs", File.ReadAllText(module + ".map"));
            Assert.Contains("Larger(a: number, b: number): number", File.ReadAllText(Path.ChangeExtension(module, "d.ts")));
            var keep = Path.Combine(output, "own.js");
            File.WriteAllText(keep, "user");
            var deploy = Path.Combine(root.FullName, "deployment");
            var deployed = Path.Combine(deploy, "sharpjs", "features", "app.js");
            var publish = RunDotnet($"publish -c Release --no-build -o \"{deploy}\"", app, cache);
            Assert.True(publish.ExitCode == 0, publish.Stdout + publish.Stderr);
            Assert.Equal(js, File.ReadAllText(deployed));
            Assert.True(File.Exists(deployed + ".map"));
            Assert.True(File.Exists(Path.ChangeExtension(deployed, "d.ts")));
            Assert.False(File.Exists(Path.Combine(deploy, "sharpjs", "own.js")));
            Assert.False(File.Exists(Path.Combine(deploy, "sharpjs", IncrementalCache.StampFileName)));
            Assert.Empty(Directory.EnumerateFiles(deploy, "SharpJs.Sdk*.dll", SearchOption.AllDirectories));
            var previous = File.ReadAllText(stamp);
            var cycle = RunDotnet("build -c Release --no-restore -p:WaitForModule=a.js", app, cache);
            Assert.NotEqual(0, cycle.ExitCode);
            Assert.Contains("SJS0013", cycle.Stdout + cycle.Stderr);
            Assert.Equal(previous, File.ReadAllText(stamp));
            Assert.Equal(js, File.ReadAllText(module));

            var changed = RunDotnet("build -c Release --no-restore -p:SharpJsSourceMap=false", app, cache);
            Assert.True(changed.ExitCode == 0, changed.Stdout + changed.Stderr);
            Assert.DoesNotContain("await", File.ReadAllText(module));
            Assert.False(File.Exists(module + ".map"));

            var updated = RunDotnet($"publish -c Release --no-restore -p:SharpJsSourceMap=false -o \"{deploy}\"", app, cache);
            Assert.True(updated.ExitCode == 0, updated.Stdout + updated.Stderr);
            Assert.Equal(File.ReadAllText(module), File.ReadAllText(deployed));
            Assert.False(File.Exists(deployed + ".map"));

            var clean = RunDotnet("clean -c Release --nologo", app, cache);
            Assert.True(clean.ExitCode == 0, clean.Stdout + clean.Stderr);
            Assert.Equal([keep], Directory.GetFiles(output, "*", SearchOption.AllDirectories));
        }
        finally { root.Delete(recursive: true); }
    }
}
