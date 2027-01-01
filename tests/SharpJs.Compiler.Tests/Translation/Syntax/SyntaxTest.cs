using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

/// <summary>每个语法样本独立编译一次，对照整个入口模块和同一份 IL 在 CoreCLR 上的结果。</summary>
/// <remarks>
/// 样本提供 Probe 的成员。64 位整数通过十进制文本无损传输，再由 JS 恢复 bigint。
/// 两端均按输入顺序调用，保留调用间的静态状态。不同样本使用独立的加载上下文和模块目录。
/// </remarks>
public abstract partial class SyntaxTest : TranslationTest
{
    private static string WrapMembers(string members) => $$"""
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Threading.Tasks;

            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                {{members}}
            }
            """;

    /// <summary>附加文件与入口合并编译。每个附加模块同时固定源码、相对路径和完整 JS，覆盖双向导入和别名。</summary>
    protected static Task Check(string members, ReadOnlySpan<byte> expectedJs, int[] inputs,
        params (string Source, string Path, string Script)[] modules) =>
        CompareProgram(WrapMembers(members), Encoding.UTF8.GetString(expectedJs), inputs, "Probe", modules);

    /// <summary>边界样本可独立校验 CLR 的结果。JS 的对照值始终取自同一 CIL 的真实执行。</summary>
    protected static Task Check(string members, ReadOnlySpan<byte> expectedJs, CheckedInputs numbers) =>
        CompareProgram(WrapMembers(members), Encoding.UTF8.GetString(expectedJs), numbers.Inputs, "Probe", [], numbers.Verify);

    /// <summary>命名空间及文件级声明需要传入完整编译单元和入口类型的元数据名。</summary>
    /// <remarks>JS 基线以 UTF-8 字面量存入数据段，避免数千个模块耗尽程序集的用户字符串堆。</remarks>
    protected static Task CheckProgram(string source, ReadOnlySpan<byte> expectedJs, int[] inputs, string entryType) =>
        CompareProgram(source, Encoding.UTF8.GetString(expectedJs), inputs, entryType, []);

    private static async Task CompareProgram(string source, string expectedJs, int[] inputs, string entryType,
        (string Source, string Path, string Script)[] modules, Action<int, object?>? verify = null)
    {
        Assert.NotEmpty(inputs);
        var dir = Directory.CreateTempSubdirectory("sharpjs-syntax-");
        try
        {
            var path = Path.Combine(dir.FullName, "Example.dll");
            EmitAssembly(path, [source, .. modules.Select(m => m.Source)]);
            using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            // 格式或命名变化也会导致文本断言失败，仍需报告同一次发射是否改变了行为。
            await Assert.MultipleAsync(
                () =>
                {
                    var module = Assert.Single(result.Files, file => file.RelativePath == "probe.js");
                    AssertScriptEqual(expectedJs, module.Content);
                    foreach (var (_, relativePath, script) in modules)
                        AssertScriptEqual(script, Assert.Single(result.Files, file => file.RelativePath == relativePath).Content);
                    return Task.CompletedTask;
                },
                async () =>
                {
                    var expected = await RunManaged(path, entryType, inputs);
                    if (verify != null)
                        for (int i = 0; i < inputs.Length; i++)
                        {
                            Assert.Null(expected[i].Exception);
                            verify(inputs[i], expected[i].Value);
                        }
                    await Execute(dir, result, $$"""
                        import { Run } from "./probe.js";
                        import assert from "node:assert/strict";
                        const inputs = {{JsonSerializer.Serialize(inputs)}};
                        const expected = {{JsonSerializer.Serialize(expected)}};
                        for (const [i, x] of inputs.entries()) {
                            const { Value, Exception, Asynchronous, Wide } = expected[i];
                            const label = `Run(${x})`;
                            if (!Asynchronous && Exception !== null) {
                                assert.throws(() => Run(x), { name: Exception }, label);
                                continue;
                            }
                            const result = Run(x);
                            assert.strictEqual(result instanceof Promise, Asynchronous, label);
                            if (Exception !== null)
                                await assert.rejects(result, { name: Exception }, label);
                            else
                                assert.strictEqual(Asynchronous ? await result : result, Wide ? BigInt(Value) : Value, label);
                        }
                        """);
                });
        }
        finally { dir.Delete(true); }
    }

    private sealed record Outcome(object? Value, string? Exception, bool Asynchronous = false, bool Wide = false);

    private static async Task<Outcome[]> RunManaged(string path, string entryType, int[] inputs)
    {
        var context = new AssemblyLoadContext(null, isCollectible: true);
        try
        {
            // 从流加载，避免 Windows 在上下文卸载完成前锁住临时文件。
            using var image = File.OpenRead(path);
            var type = context.LoadFromStream(image).GetType(entryType, throwOnError: true)!;
            var run = type.GetMethod("Run", BindingFlags.Static | BindingFlags.Public, [typeof(int)])!;
            // 若 Release 已把待测语法擦成原样返回参数，JS 与 CLR 一致也无法检验该语法。
            // 固定异常、固定结果和类型边界测试仍可保留，前提是实际操作进入了 IL。
            var il = run.GetMethodBody()!.GetILAsByteArray();
            Assert.False(il is [(byte)ILOpCode.Ldarg_0, (byte)ILOpCode.Ret],
                "Run compiled to ldarg.0, ret. Observe the operation in the sample result.");
            var results = new Outcome[inputs.Length];
            for (var i = 0; i < inputs.Length; i++)
            {
                // 引用类型的重载运算符会直接收到 null。该输入可能抛异常，后续输入仍须
                // 在同一模块上继续验证。只拆除反射包装，测试准备和调用基础设施错误照常失败。
                object? value;
                try { value = run.Invoke(null, [inputs[i]]); }
                catch (TargetInvocationException ex) when (ex.InnerException != null)
                {
                    results[i] = new(null, ex.InnerException.GetType().FullName);
                    continue;
                }
                // await 数值也能成功，统一等待会掩盖同步方法返回 Promise 以及异步方法同步抛错。
                if (value is long or ulong or Int128 or UInt128)
                    results[i] = new(((IFormattable)value).ToString(null, System.Globalization.CultureInfo.InvariantCulture), null, Wide: true);
                else if (value is not Task<int> task) results[i] = new(value, null);
                else
                {
                    try { results[i] = new(await task, null, true); }
                    catch (Exception ex) { results[i] = new(null, ex.GetType().FullName, true); }
                }
            }
            return results;
        }
        finally { context.Unload(); }
    }
}
