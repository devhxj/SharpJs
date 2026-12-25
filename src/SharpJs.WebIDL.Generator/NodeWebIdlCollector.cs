using System.Text.Json;
using SharpJs.NodeHost;

namespace SharpJs.WebIDL.Generator;

/// <summary>
/// Runs the WebRef WebIDL collector worker in-process via embedded LibNode (no local <c>node</c> required).
/// Offline regeneration via <c>--from-inventory</c> never initializes LibNode.
/// </summary>
internal sealed class NodeWebIdlCollector(GeneratorOptions options)
{
    public async Task<WebIdlInventory> CollectAsync(CancellationToken cancellationToken)
    {
        var json = await RunNodeAsync(testCollector: false, cancellationToken);
        return JsonSerializer.Deserialize<WebIdlInventory>(json, WebIdlInventory.ReadOptions)
            ?? throw new InvalidDataException("The embedded LibNode collector returned an invalid WebIDL inventory.");
    }

    public Task<string> TestAsync(CancellationToken cancellationToken)
        => RunNodeAsync(testCollector: true, cancellationToken);

    private async Task<string> RunNodeAsync(bool testCollector, CancellationToken cancellationToken)
    {
        var nodeDir = Path.GetDirectoryName(options.NodeProjectPath)!;
        var workerFile = Path.GetFullPath(options.WorkerPath);
        if (!Directory.Exists(Path.Combine(nodeDir, "node_modules")))
            throw new InvalidOperationException(
                $"WebIDL collector dependencies are not installed in '{nodeDir}'. Run 'pnpm install --frozen-lockfile' there, or pass '--from-inventory <webidl.inventory.json>' for offline generation.");

        // 测试入口相对 --node-project 解析，--worker 只替换实际采集入口。
        var script = testCollector
            ? $"const m = await import('{ToFileUrl(Path.Combine(nodeDir, "collect.test.ts"))}');\nfor (const fn of Object.values(m)) await fn();\nprocess.stdout.write(JSON.stringify({{ tests: Object.keys(m).length }}));\n"
            : $"const m = await import('{ToFileUrl(workerFile)}');\nconst inv = await m.collectInventory({(options.SkipSpecificationProse ? "true" : "false")});\nprocess.stdout.write(JSON.stringify(inv, null, 2));\n";

        var result = await NodeHostClient.EvalModuleAsync(nodeDir, script, cancellationToken);
        if (result.ExitCode != 0)
            throw new InvalidOperationException($"Embedded LibNode WebIDL collector exited with code {result.ExitCode}:{Environment.NewLine}{result.Stderr}");
        if (!string.IsNullOrWhiteSpace(result.Stderr))
            Console.Error.Write(result.Stderr);
        return result.Stdout;
    }

    private static string ToFileUrl(string path) => new Uri(Path.GetFullPath(path)).AbsoluteUri;
}
