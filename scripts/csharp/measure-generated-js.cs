#!/usr/bin/env dotnet
#:include ../../tests/Infrastructure/TestRuntime.cs
#:include ../../tests/Infrastructure/ApplicationReferences.cs
#:project ../../src/SharpJs.Compiler/SharpJs.Compiler.csproj
#:project ../../src/SharpJs.NodeHost/SharpJs.NodeHost.csproj
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
#:property CETCompat=false

using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SharpJs.Compiler;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using SharpJs.Tests;

// 用两份编译器分别执行 --emit，再用同一 LibNode 进程交替运行两组已生成的模块。
// 源码、编译、加载和校验均在计时区外。特别保留会观察到数组写回的调用方。
const string source = """
    public sealed class Options : SharpJs.Web.IShapeObject
    {
        public int Index { get; set; }
        public char Code { get; set; }
        public bool Enabled { get; set; }
        public uint Mask { get; set; }
    }
    [SharpJs.Web.Chunk("kernels.js")]
    public static class Kernels
    {
        public static int Sum(int[] data)
        {
            int total = 0;
            for (int i = 0; i < data.Length; i++) total += data[i];
            return total;
        }
        public static void Step(int[] data)
        {
            for (int i = 0; i < data.Length; i++) data[i] += 3;
        }
        public static int Guard(int[] data, int i)
        {
            if ((uint)i >= (uint)data.Length) return -1;
            data[i]++;
            return data[i];
        }
        public static int Next(int[] data, int i) => ++data[i];
        public static int Each(int x)
        {
            int total = 0;
            foreach (var item in new[] { x, 1, x + 2 }) total = total * 10 + item;
            return total;
        }
        public static int Chars(string text)
        {
            int hash = 0;
            foreach (char c in text) hash = hash * 31 + c;
            return hash;
        }
        public static int Count(string text)
        {
            int total = 0;
            for (int i = 0; i < text.Length; i++) total += text[i];
            return total;
        }
        public static int TextGuard(string text, int i) => (uint)i < (uint)text.Length ? text[i] : -1;
        public static int Slice(string text) => text.Length > 0 ? text[1..].Length : 0;
        public static bool Mask(ulong x, int bit) => (x & (1UL << bit)) != 0;
        public static int Nullish(string? first, string? second) => first?.Length ?? second?.Length ?? 0;
        public static Options Create(int index) =>
            new() { Index = index, Code = 'x', Enabled = (index & 1) != 0, Mask = uint.MaxValue };
        public static System.Func<int, int> Bind(int seed) => n => seed += n;
        static int Double(int x) => x * 2;
        static int Negate(int x) => -x;
        public static unsafe int Indirect(int x)
        {
            delegate*<int, int> f = &Double;
            return f(x);
        }
        public static unsafe int Select(int x)
        {
            delegate*<int, int> f = (x & 1) == 0 ? &Double : &Negate;
            return f(x);
        }
    }
    """;

if (args is ["--emit", var path])
{
    var directory = Directory.CreateDirectory(path).FullName;
    var assembly = Path.Combine(directory, "Kernels.dll");
    var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.CSharp15),
        "Kernels.cs", Encoding.UTF8);
    var input = CSharpCompilation.Create("Kernels", [tree], ApplicationReferences.Default,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
            optimizationLevel: OptimizationLevel.Release, deterministic: true, allowUnsafe: true));
    using (var stream = File.Create(assembly))
    {
        var emitted = input.Emit(stream);
        if (!emitted.Success) throw new InvalidOperationException(string.Join("\n", emitted.Diagnostics));
    }
    using var set = AssemblySet.Open(assembly, TestRuntime.SearchDirectories(assembly));
    var result = SharpJsCompiler.Compile(set);
    if (!result.Success) throw new InvalidOperationException(string.Join("\n", result.Diagnostics));
    result.WriteTo(directory);
    File.WriteAllText(Path.Combine(directory, "Kernels.cs"), source);
    var scripts = result.Files.Where(f => f.RelativePath.EndsWith(".js", StringComparison.Ordinal)).ToList();
    Console.WriteLine($"{scripts.Count} modules, {scripts.Sum(f => Encoding.UTF8.GetByteCount(f.Content))} bytes");
    return;
}

if (args is not ["--compare", var before, var after])
    throw new ArgumentException("Expected --emit <directory> or --compare <before> <after>.");
var urls = new[] { before, after }.Select(directory =>
{
    if (File.ReadAllText(Path.Combine(directory, "Kernels.cs")) != source)
        throw new InvalidDataException($"Different benchmark input in {directory}.");
    return new Uri(Path.GetFullPath(Path.Combine(directory, "kernels.js"))).AbsoluteUri;
}).ToArray();
if (urls[0] == urls[1]) throw new ArgumentException("Use two separate module directories.");

var run = await NodeHostClient.EvalModuleAsync(Environment.CurrentDirectory, $$"""
    import assert from "node:assert/strict";
    const modules = await Promise.all({{JsonSerializer.Serialize(urls)}}.map(url => import(url)));
    const strings = ["SharpJs!", "示例🌊", "🚲é🎸", "0123456789"].map(s => s.repeat(Math.ceil(512 / s.length)).slice(0, 512));
    const nullable = [null, "", "ab", undefined, "🌊", "alpha", null, "beta"];
    const bits = [45n, (1n << 64n) - 256n, 103910338109289n, 1n << 63n];
    const arrays = modules.map(() => Array.from({ length: 4 }, (_, n) =>
        Int32Array.from({ length: 1024 }, (_, i) => i * 65591 + n)));
    const rounds = 17;
    console.log(process.version, "5 warmups,", rounds, "measured rounds, median in ms");
    function measure(name, iterations, work, writes = false, methods = modules.map(m => m[name])) {
        const samples = [[], []];
        for (let r = -5; r < rounds; r++) {
            const results = [];
            for (const j of r & 1 ? [1, 0] : [0, 1]) {
                const fn = methods[j], data = arrays[j];
                let sum = 0;
                const start = performance.now();
                for (let i = 0; i < iterations; i++) sum = (sum + work(fn, i, data)) | 0;
                const elapsed = performance.now() - start;
                if (r >= 0) samples[j].push(elapsed);
                results[j] = sum;
            }
            assert.equal(results[0], results[1], name);
            if (writes) assert.deepEqual(arrays[0], arrays[1], name);
        }
        const [old, current] = samples.map(values => values.sort((a, b) => a - b)[rounds >> 1]);
        console.log(name.padEnd(12), iterations, old.toFixed(3), current.toFixed(3), (old / current).toFixed(2) + "x");
    }
    measure("Sum", 4000, (fn, i, data) => fn(data[i & 3]));
    measure("Step", 4000, (fn, i, data) => {
        const a = data[i & 3];
        fn(a);
        return a[i & 1023];
    }, true);
    measure("Guard", 250000, (fn, i, data) => fn(data[i & 3], i & 1023), true);
    measure("Next", 250000, (fn, i, data) => fn(data[i & 3], i & 1023), true);
    measure("Each", 500000, (fn, i) => fn(i));
    measure("Chars", 10000, (fn, i) => fn(strings[i & 3]));
    measure("Count", 10000, (fn, i) => fn(strings[i & 3]));
    measure("TextGuard", 1000000, (fn, i) => fn(strings[i & 3], i & 511));
    measure("Slice", 1000000, (fn, i) => fn(strings[i & 3]));
    measure("Mask", 1500000, (fn, i) => fn(bits[i & 3], i));
    measure("Nullish", 400000, (fn, i) => fn(nullable[i & 7], nullable[i >>> 3 & 7]));
    measure("Indirect", 1500000, (fn, i) => fn(i));
    measure("Select", 1500000, (fn, i) => fn(i));
    measure("Create", 500000, (fn, i) => {
        const entry = fn(i);
        return entry.Index + entry.Code.charCodeAt(0) + (entry.Enabled ? entry.Mask : 0);
    });
    // 构造和重复调用分开测量。调用组在计时前只创建一次有可变状态的闭包。
    measure("Bind", 25000, (fn, i) => fn(i)(1));
    measure("Invoke", 1500000, (fn, i) => fn(i), false, modules.map(m => m.Bind(12)));
    """);
if (run.ExitCode != 0) throw new InvalidOperationException(run.Stderr);
Console.Write(run.Stdout);
