using System.Diagnostics;
using Acornima;
using Acornima.Ast;
using Microsoft.Playwright;

/// <summary>在真实分包器和浏览器中检查跨入口的属性名。只在延迟页出现的字符串也必须约束首屏。</summary>
internal static class BrowserMemberChecks
{
    internal static async Task Run(IBrowser browser, string directory)
    {
        string stage = Directory.CreateTempSubdirectory("awaui-members-").FullName;
        try
        {
            using var msbuild = Process.Start(new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = directory,
                ArgumentList = { "msbuild", "WorkspaceApp", "-p:Configuration=Release", "-getProperty:ESBuildBinaryPath" },
                RedirectStandardOutput = true
            })!;
            string tool = (await msbuild.StandardOutput.ReadToEndAsync()).Trim();
            await msbuild.WaitForExitAsync();
            if (msbuild.ExitCode != 0 || !File.Exists(tool)) throw new InvalidDataException("Cannot locate esbuild.");

            var names = new BrowserMembers();
            var parser = new Parser(new ParserOptions
            {
                EcmaVersion = EcmaVersion.ES2022,
                OnNode = (Node node, in OnNodeContext _) => names.Inspect(node)
            });
            const string main = """
                import { host } from "./host.js";
                class Component {
                    _internal = 1;
                    get_Value() { return this._internal; }
                    _callback = 2;
                    $field = 3;
                    $slot = 4;
                    _data = 5;
                    $标签 = 6;
                }
                const item = new Component();
                export async function read() {
                    const page = await import("./page.js");
                    return [host(item), ...page.read(item)];
                }
                """;
            const string deferred = """
                export function read(item) {
                    const data = { _data: 7 };
                    return [item.get_Value(), item["$field"], item[`$slot`], item._data, data._data, item["$标签"]];
                }
                """;
            const string host = "export function host(item) { return item._callback; }";
            parser.ParseModule(main);
            parser.ParseModule(deferred);
            names.InspectHost(host);
            File.WriteAllText(Path.Join(stage, "main.js"), main);
            File.WriteAllText(Path.Join(stage, "page.js"), deferred);
            File.WriteAllText(Path.Join(stage, "host.js"), host);
            var renamed = await names.Bundle(tool, stage, ["main.js"]);
            if (!renamed.SetEquals(["_internal", "get_Value"]))
                throw new InvalidDataException("Unexpected renamed properties: " + string.Join(", ", renamed));

            await using var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            const string origin = "https://bundle.test/";
            var scripts = Directory.GetFiles(Path.Join(stage, "dist"), "*.js").ToDictionary(file => origin + Path.GetFileName(file));
            await page.RouteAsync("**/*", route => route.Request.Url == origin
                ? route.FulfillAsync(new() { ContentType = "text/html", Body = "<!doctype html>" })
                : route.FulfillAsync(new() { ContentType = "text/javascript", Path = scripts[route.Request.Url] }));
            await page.GotoAsync(origin);
            var actual = await page.EvaluateAsync<int[]>("async () => (await import('./main.js')).read()");
            if (!actual.SequenceEqual([2, 1, 3, 4, 5, 7, 6])) throw new InvalidDataException("Changed component or host keys.");
            Console.WriteLine("PASS cross-page member names, host callbacks and literal keys.");
        }
        finally
        {
            Directory.Delete(stage, recursive: true);
        }
    }
}
