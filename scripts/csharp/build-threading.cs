#!/usr/bin/env dotnet
using System.Diagnostics;
using System.IO.Compression;

// 线程运行时独立发布。普通 SharpJs SDK 构建没有 Rust、Binaryen 或 WebAssembly 依赖。
var root = Path.GetFullPath("src/SharpJs.Threading.Wasm");
var output = Directory.CreateDirectory(Path.Combine(root, "target", "release")).FullName;
var binary = Path.Combine(root, "target", "wasm32-unknown-unknown", "release", "sharpjs_threading.wasm");
var wasm = Path.Combine(output, "threading.wasm");
Run("rustc", "--version");
Run("cargo", "build", "--locked", "--release", "-Zbuild-std=core", "--target-dir", "target");
Run("wasm-opt", "--version");
Run("wasm-opt", "--all-features", "-Oz", binary, "-o", wasm);
Console.WriteLine($"cargo release {new FileInfo(binary).Length} bytes");
foreach (var name in new[] { "threading.wasm", "host.mjs", "worker.mjs", "heap.mjs", "managed.mjs", "pool.mjs" })
{
    var file = Path.Combine(output, name);
    if (file != wasm) File.Copy(Path.Combine(root, name), file, overwrite: true);
    var data = File.ReadAllBytes(file);
    var compressed = new byte[BrotliEncoder.GetMaxCompressedLength(data.Length)];
    if (!BrotliEncoder.TryCompress(data, compressed, out var size, quality: 11, window: 22))
        throw new InvalidDataException($"Brotli failed for {name}");
    File.WriteAllBytes(file + ".br", compressed.AsSpan(0, size));
    Console.WriteLine($"{name} {data.Length} bytes, Brotli {size} bytes");
    if (file == wasm && size > 10 * 1024) throw new InvalidDataException("WASM exceeds the 10 KiB budget");
}

void Run(string program, params string[] arguments)
{
    var process = new ProcessStartInfo(program) { WorkingDirectory = root, UseShellExecute = false };
    foreach (var arg in arguments) process.ArgumentList.Add(arg);
    using var child = Process.Start(process) ?? throw new InvalidOperationException(program);
    child.WaitForExit();
    if (child.ExitCode != 0) throw new InvalidOperationException($"{program} exited with code {child.ExitCode}");
}
