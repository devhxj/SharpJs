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
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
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
        public static int ListEach(int x)
        {
            int total = 0;
            foreach (int item in new List<int> { x, 1, x + 2 }) total = total * 10 + item;
            return total;
        }
        public static int ListSpread(int x)
        {
            int[] source = [x, x + 1, 2];
            List<int> values = [..source, 3, ..source];
            int total = x;
            foreach (int item in values) total = total * 7 + item;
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
        public static int Narrow(int x) => (int)(float)(byte)x;
        public static int StaticLambda(int x)
        {
            System.Func<int, int> f = static n => n * 2;
            return f(x);
        }
        public static int MethodGroup(int x)
        {
            System.Func<int, int> f = Double;
            return f(x);
        }
        public static int Capture(int x)
        {
            System.Func<int, int> f = n =>
            {
                int value = n + x;
                return value * value;
            };
            return f(2);
        }
        public static int Shared(int x)
        {
            System.Action increment = () => x++;
            System.Func<int> read = () => x;
            int before = read();
            increment();
            return before * 10 + read();
        }
        public static int Repeat(int x)
        {
            System.Func<int, int> f = n => x += n;
            return f(1) + f(x) + f(3);
        }
        public static int Projection(int x)
        {
            int total = 0;
            foreach (int item in new[] { 1, x, 3 }.Select(n => n + x++))
                total = total * 7 + item;
            return total + x;
        }
        public static int Let(int x)
        {
            int total = 0;
            var q = from v in new[] { x, 1, 2, x + 1 }
                    let square = v * v
                    where square > 1
                    select v + square;
            foreach (var value in q) total = total * 7 + value;
            return total;
        }
        public static int FirstMatch(int x)
        {
            int visits = 0;
            var q = new[] { x, 3, 2, -1 }.Where(n => n > visits++).Select(n => n + visits++);
            foreach (int value in q) return value * 10 + visits;
            return visits;
        }
        readonly struct Offset(int amount)
        {
            public int Value => amount;
            public static implicit operator Offset(int n) => new(n);
            public static Offset operator +(Offset a, Offset b) => new(a.Value + b.Value);
        }
        public static int Operators(int x)
        {
            Offset a = x, b = 2;
            return (a + b).Value;
        }
        public static int LocalSum(int x)
        {
            int? first = x >= 0 ? x : null;
            int? second = x != 0 ? 2 : null;
            int? Next() => first + second;
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
        public static int ElementSum(int x)
        {
            int?[] items = [x >= 0 ? x : null, x != 0 ? 2 : null];
            int? Next() => items[0] + items[1];
            return (Next() ?? 17) * 11 + (Next() ?? 7);
        }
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
    [SharpJs.Web.Chunk("async-kernels.js")]
    public static class AsyncKernels
    {
        public static async Task<int> Ready(int x)
        {
            async Task<int> Next(int y) => await Task.FromResult(x += y);
            int a = await Next(2);
            return a * 10 + await Next(3) + x;
        }
        public static async Task<int> Delayed(int x)
        {
            async Task<int> Next(int y) { await Task.Yield(); return x += y; }
            int a = await Next(2);
            return a * 10 + await Next(3) + x;
        }
        private static async Task<int> Step(int x) { await Task.Yield(); return x + 1; }
        public static async Task<int> Forward(int x) => await Step(x);
        public static async Task<int> Observe(int x)
        {
            Task<int> task = Step(x);
            if (task.IsCompleted) return -1;
            int value = await task;
            return task.IsCompletedSuccessfully ? value : -2;
        }
        public static async Task<int> Twice(int x)
        {
            var task = Step(x);
            return await task + await task;
        }
        public static async Task<int> Pair(int x)
        {
            await Task.Yield();
            var pair = (Left: x, Right: x + 1);
            int sum = pair.Left + pair.Right;
            await Task.Yield();
            return sum;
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
if (!File.ReadAllBytes(Path.Combine(before, "Kernels.dll")).AsSpan().SequenceEqual(
        File.ReadAllBytes(Path.Combine(after, "Kernels.dll"))))
    throw new InvalidDataException("The two compilers must translate the same Kernels.dll.");

var run = await NodeHostClient.EvalModuleAsync(Environment.CurrentDirectory, $$"""
    import assert from "node:assert/strict";
    const modules = await Promise.all({{JsonSerializer.Serialize(urls)}}.map(url => import(url)));
    const asynchronous = await Promise.all({{JsonSerializer.Serialize(urls)}}.map(url => import(new URL("async-kernels.js", url))));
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
    measure("ListEach", 25000, (fn, i) => fn(i));
    measure("ListSpread", 10000, (fn, i) => fn(i));
    measure("Chars", 10000, (fn, i) => fn(strings[i & 3]));
    measure("Count", 10000, (fn, i) => fn(strings[i & 3]));
    measure("TextGuard", 1000000, (fn, i) => fn(strings[i & 3], i & 511));
    measure("Slice", 1000000, (fn, i) => fn(strings[i & 3]));
    measure("Mask", 1500000, (fn, i) => fn(bits[i & 3], i));
    measure("Nullish", 400000, (fn, i) => fn(nullable[i & 7], nullable[i >>> 3 & 7]));
    measure("Indirect", 1500000, (fn, i) => fn(i));
    measure("Select", 1500000, (fn, i) => fn(i));
    measure("Narrow", 1500000, (fn, i) => fn(i - 750000));
    measure("StaticLambda", 1500000, (fn, i) => fn(i));
    measure("MethodGroup", 1500000, (fn, i) => fn(i));
    measure("Capture", 50000, (fn, i) => fn(i));
    measure("Shared", 50000, (fn, i) => fn(i));
    measure("Repeat", 50000, (fn, i) => fn(i));
    measure("Projection", 25000, (fn, i) => fn(i));
    measure("Let", 10000, (fn, i) => fn(i - 5000));
    measure("FirstMatch", 10000, (fn, i) => fn(i - 5000));
    measure("Operators", 10000, (fn, i) => fn(i - 5000));
    measure("LocalSum", 50000, (fn, i) => fn(i - 25000));
    measure("ElementSum", 50000, (fn, i) => fn(i - 25000));
    measure("Create", 500000, (fn, i) => {
        const entry = fn(i);
        return entry.Index + entry.Code.charCodeAt(0) + (entry.Enabled ? entry.Mask : 0);
    });
    // 构造和重复调用分开测量。调用组在计时前只创建一次有可变状态的闭包。
    measure("Bind", 25000, (fn, i) => fn(i)(1));
    measure("Invoke", 1500000, (fn, i) => fn(i), false, modules.map(m => m.Bind(12)));
    // 每一轮顺序等待，避免大批并发 Promise 的排队开销掩盖单次调用和恢复的成本。
    // 除了相互比较，还独立核对期望值，避免两份实现以相同方式丢失写回或同步状态。
    async function measureAsync(name, count, expected) {
        const samples = [[], []];
        const methods = asynchronous.map(m => m[name]);
        let checksum = 0;
        for (let i = 0; i < count; i++) checksum = (checksum + expected(i)) | 0;
        for (let r = -5; r < rounds; r++) {
            for (const j of r & 1 ? [1, 0] : [0, 1]) {
                const fn = methods[j];
                let sum = 0;
                const start = performance.now();
                for (let i = 0; i < count; i++) sum = (sum + await fn(i)) | 0;
                const elapsed = performance.now() - start;
                assert.equal(sum, checksum, name);
                if (r >= 0) samples[j].push(elapsed);
            }
        }
        const [old, current] = samples.map(values => values.sort((a, b) => a - b)[rounds >> 1]);
        console.log(name.padEnd(12), count, old.toFixed(3), current.toFixed(3), (old / current).toFixed(2) + "x");
    }
    await measureAsync("Ready", 4000, i => 12 * i + 30);
    await measureAsync("Delayed", 4000, i => 12 * i + 30);
    await measureAsync("Forward", 4000, i => i + 1);
    await measureAsync("Observe", 4000, i => i + 1);
    await measureAsync("Twice", 4000, i => 2 * (i + 1));
    await measureAsync("Pair", 4000, i => 2 * i + 1);
    """);
if (run.ExitCode != 0) throw new InvalidOperationException(run.Stderr);
Console.Write(run.Stdout);
