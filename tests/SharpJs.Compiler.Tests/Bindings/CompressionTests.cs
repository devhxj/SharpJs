using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>用独立 zlib 实现交叉检查 RFC 1951 双向互操作，避免编码器和解码器恰好共享同一处错误。</summary>
public sealed class CompressionTests : TranslationTest
{
    [Fact]
    public async Task StoredFixedAndDynamicBlocksInteroperateWithZlib()
    {
        var result = Compile("""
            using System;
            using System.IO;
            using System.IO.Compression;
            using SharpJs.Web;
            [Chunk("codec.js")]
            public static class Codec
            {
                public static string Encode(string data, bool store)
                {
                    byte[] bytes = Convert.FromBase64String(data);
                    using var output = new MemoryStream();
                    using (var writer = new DeflateStream(output, store ? CompressionLevel.NoCompression : CompressionLevel.Optimal, true))
                    {
                        int n = Math.Min(4, bytes.Length);
                        writer.Write(bytes, 0, n);
                        writer.Flush();
                        writer.Write(bytes, n, bytes.Length - n);
                    }
                    return Convert.ToBase64String(output.ToArray());
                }
                public static string Decode(string data, int chunk)
                {
                    AppContext.SetSwitch("System.IO.Compression.UseStrictValidation", true);
                    using var input = new MemoryStream(Convert.FromBase64String(data));
                    using var reader = new DeflateStream(input, CompressionMode.Decompress);
                    using var output = new MemoryStream();
                    byte[] buffer = new byte[chunk];
                    int n;
                    while ((n = reader.Read(buffer.AsSpan())) != 0) output.Write(buffer, 0, n);
                    return Convert.ToBase64String(output.ToArray());
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { constants, deflateRawSync, inflateRawSync } from "node:zlib";
                import { Encode, Decode } from "./codec.js";
                let seed = 7;
                function next() {
                    seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0;
                    return seed >>> 24;
                }
                const types = new Set();
                for (const length of [0, 1, 3, 16, 259, 1025, 32769, 70000]) {
                    const input = Buffer.alloc(length);
                    for (let i = 0; i < length; i++)
                        input[i] = length === 32769 ? next() : i % 1024 < 987 ? i % 19 : next();
                    const text = input.toString("base64");
                    for (const stored of [false, true]) {
                        const compressed = Buffer.from(Encode(text, stored), "base64");
                        assert.deepEqual(inflateRawSync(compressed), input);
                        if (length > 65536 && !stored) assert.ok(compressed.length < length / 2);
                    }
                    for (const options of [{ level: 0 }, { strategy: constants.Z_FIXED }, { level: 9 }]) {
                        const compressed = deflateRawSync(input, options);
                        types.add((compressed[0] >> 1) & 3);
                        const chunk = length < 1025 ? 1 : 257;
                        assert.equal(Decode(compressed.toString("base64"), chunk), text);
                    }
                }
                assert.deepEqual([...types].sort(), [0, 1, 2]);
                for (const malformed of [[7], [3, 2, 0], [1, 1, 0, 0, 0], [1, 2, 0, 253, 255, 15]]) {
                    assert.throws(() => Decode(Buffer.from(malformed).toString("base64"), 16),
                        { name: "System.IO.InvalidDataException" });
                }
                """);
        }
        finally { directory.Delete(true); }
    }
}
