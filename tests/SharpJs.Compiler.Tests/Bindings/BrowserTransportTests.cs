using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>验证浏览器可用的 Fetch 与控制台通道。HTTP 仅访问测试进程在回环地址上提供的资源。</summary>
public sealed class BrowserTransportTests : TranslationTest
{
    [Fact]
    public async Task FetchReadsTheBodyChecksStatusAndAbortsPendingRequests()
    {
        var result = Compile("""
            using System;
            using System.Net.Http;
            using System.Threading.Tasks;
            using SharpJs.Web;
            [Chunk("request.js")]
            public static class Request
            {
                public static async Task<int> Read(string root, int action)
                {
                    using var http = new HttpClient();
                    http.BaseAddress = new Uri(root);
                    var path = action == 1 ? "not-found" : action is 2 or 3 ? "slow" : "a b";
                    var pending = http.GetByteArrayAsync(new Uri(path, UriKind.Relative));
                    if (action == 2) http.CancelPendingRequests();
                    if (action == 3) http.Dispose();
                    try
                    {
                        var bytes = await pending.ConfigureAwait(false);
                        return bytes.Length * 1000 + bytes[1] + bytes[2];
                    }
                    catch (HttpRequestException e) when (e.Message.Contains("404"))
                    {
                        return pending.IsFaulted ? 404 : -1;
                    }
                    catch (TaskCanceledException)
                    {
                        if (!pending.IsCanceled) return -2;
                        if (action == 3) return 3;
                        return (await http.GetByteArrayAsync("a b")).Length;
                    }
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.MethodTranslations, m => m.Assembly == "System.Net.Sockets");
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { createServer } from "node:http";
                import { once } from "node:events";
                import { Read } from "./request.js";
                const paths = [];
                const server = createServer((request, response) => {
                  paths.push(request.url);
                  if (request.url === "/base/slow") return;
                  if (request.url === "/base/not-found") response.writeHead(404);
                  response.end(Buffer.from([0, 128, 255]));
                });
                server.listen(0, "127.0.0.1");
                await once(server, "listening");
                const root = "http://127.0.0.1:" + server.address().port + "/base/";
                try {
                  assert.equal(await Read(root, 0), 3383);
                  assert.equal(await Read(root, 1), 404);
                  assert.equal(await Read(root, 2), 3);
                  assert.equal(await Read(root, 3), 3);
                  assert.deepEqual(paths.filter(p => p !== "/base/slow"), ["/base/a%20b", "/base/not-found", "/base/a%20b"]);
                } finally {
                  server.close();
                  server.closeAllConnections();
                }
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task ErrorWriterDoesNotInterceptOtherVirtualCalls()
    {
        var result = Compile("""
            using System;
            using System.IO;
            using System.Text;
            using SharpJs.Web;
            [Chunk("writer.js")]
            public static class Writers
            {
                private sealed class Capture : TextWriter
                {
                    public int Length;
                    public override Encoding Encoding => Encoding.UTF8;
                    public override void WriteLine(string value) => Length = value.Length;
                }
                private static void Line(TextWriter writer, string value) => writer.WriteLine(value);
                public static int Write(string value)
                {
                    var target = new Capture();
                    Line(target, value);
                    Line(Console.Error, value);
                    Line(Console.Error, null);
                    Line(TextWriter.Null, value);
                    return target.Length;
                }
                public static void Null() => Line(null, "bad");
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import * as writers from "./writer.js";
                const saved = console.error;
                const lines = [];
                try {
                  console.error = (...args) => lines.push(args);
                  assert.equal(writers.Write("%s"), 2);
                  assert.throws(writers.Null, { name: "System.NullReferenceException" });
                  assert.deepEqual(lines, [["%s"], [""]]);
                } finally { console.error = saved; }
                """);
        }
        finally { directory.Delete(true); }
    }
}
