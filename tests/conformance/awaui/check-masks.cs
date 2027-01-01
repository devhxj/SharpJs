#!/usr/bin/env dotnet
#:project ../../../src/SharpJs.NodeHost/SharpJs.NodeHost.csproj
#:property PublishAot=false
#:property CETCompat=false
using System.Reflection;
using System.Text.Json;
using SharpJs.NodeHost;

// 计数器只触发少量字体区间。单独对照官方程序集和完整入口产出的 GlyphDigest，
// 让每一位都能被观察，包括跨 63 → 0 的范围和同一掩码中的最高位与最低位。
const string root = "tests/conformance/awaui";
const string output = root + "/native/bin/Release/wwwroot";
const string typeName = "AwAUI.Text.OpenType.Layout.GlyphDigest";
var assembly = Assembly.LoadFrom(root + "/official/bin/Release/net11.0-browser/AwAUI.Text.dll");
var type = assembly.GetType(typeName, throwOnError: true)!;
const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
var add = type.GetMethod("AddRange", flags, [typeof(int), typeof(int)])
    ?? throw new MissingMethodException(typeName, "AddRange");
var test = type.GetMethod("MayHave", flags, [typeof(int)])
    ?? throw new MissingMethodException(typeName, "MayHave");
var fields = new[] { "_m0", "_m1", "_m2" }.Select(name =>
    type.GetField(name, flags) ?? throw new MissingFieldException(typeName, name)).ToArray();

int[] starts = [0, 1, 2, 51, 52, 53, 61, 62, 63, 64, 65, 973, 1020, 32755, 64000];
// AddRange 的两端都包含在区间内。差值 -1 表示空区间，0 表示单个字形。
int[] deltas = [-1, 0, 1, 2, 10, 31, 52, 53, 61, 62, 63, 64, 65, 66, 129, 513, 1025];
var cases = (from start in starts from delta in deltas select Reference(start, start + delta)).ToArray();
object Reference(int start, int end)
{
    var digest = Activator.CreateInstance(type)!;
    add.Invoke(digest, [start, end]);
    // 期望值用十六进制字符串传入 JS，避免 JSON number 在比较前就抹掉低位。
    var masks = fields.Select(f => ((ulong)f.GetValue(digest)!).ToString("x16")).ToArray();
    int[] probes = [0, start, start + 1, end, end + 1, start ^ 63, start ^ 1024, start ^ 32768];
    var hits = probes.Select(g => (bool)test.Invoke(digest, [g])!).ToArray();
    return new { start, end, masks, probes, hits };
}

// 先按应用入口的顺序求值模块图，不对生成文件增加导出或修改加载器。
string Url(string path) => JsonSerializer.Serialize(new Uri(Path.GetFullPath(output + "/" + path)).AbsoluteUri);
var result = await NodeHostClient.EvalModuleAsync(output, $$"""
    import assert from "node:assert/strict";
    await import({{Url("browser.js")}});
    const { GlyphDigest } = await import({{Url(typeName.Replace('.', '/') + ".js")}});
    const cases = {{JsonSerializer.Serialize(cases)}};
    for (const { start, end, masks, probes, hits } of cases) {
        const digest = new GlyphDigest();
        digest.AddRange(start, end);
        const actual = [digest._m0, digest._m1, digest._m2].map(bits => {
            assert.equal(typeof bits, "bigint");
            assert.equal(bits, BigInt.asIntN(64, bits));
            return BigInt.asUintN(64, bits).toString(16).padStart(16, "0");
        });
        assert.deepEqual(actual, masks, `AddRange(${start}, ${end})`);
        const matches = probes.map(g => {
            const hit = digest.MayHave(g);
            assert.ok(typeof hit === "boolean" || hit === 0 || hit === 1);
            return Boolean(hit);
        });
        assert.deepEqual(matches, hits, `MayHave after AddRange(${start}, ${end})`);
    }
    console.log("PASS GlyphDigest", cases.length, "ranges,", cases.length * 3, "masks,",
        cases.reduce((n, c) => n + c.probes.length, 0), "queries on", process.version);
    """);
if (result.ExitCode != 0) throw new InvalidOperationException(result.Stderr);
Console.Write(result.Stdout);
