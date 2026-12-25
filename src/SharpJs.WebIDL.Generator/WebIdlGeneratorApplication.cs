using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

/// <summary>协调采集和再生成。离线模式只读清单，既不加载 LibNode 也不重写输入清单。</summary>
internal static class WebIdlGeneratorApplication
{
    public static Task<int> RunAsync(string[] args, CancellationToken cancellationToken)
        => RunAsync(GeneratorOptions.Parse(args, RepositoryLayout.Discover(AppContext.BaseDirectory)), cancellationToken);

    public static async Task<int> RunAsync(GeneratorOptions options, CancellationToken cancellationToken)
    {
        if (options.TestCollector)
        {
            Console.WriteLine(await new NodeWebIdlCollector(options).TestAsync(cancellationToken));
            return 0;
        }

        WebIdlInventory inventory;
        if (options.InputInventoryPath is { } inputInventoryPath)
        {
            inventory = await ReadInventoryAsync(inputInventoryPath, cancellationToken);
        }
        else
        {
            inventory = await new NodeWebIdlCollector(options).CollectAsync(cancellationToken);
            await new InventoryArtifactGenerator(options).WriteAsync(inventory, cancellationToken);
        }

        var previewEmitter = new PreviewBindingEmitter(options);
        await previewEmitter.EmitAsync(inventory, cancellationToken);

        Console.WriteLine($"Generated bindings for {inventory.Stats.FileCount} WebIDL files.");
        return 0;
    }

    private static async Task<WebIdlInventory> ReadInventoryAsync(string inventoryPath, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(inventoryPath);
        var inventory = await JsonSerializer.DeserializeAsync<WebIdlInventory>(
            stream,
            WebIdlInventory.ReadOptions,
            cancellationToken);
        return inventory ?? throw new InvalidOperationException($"The inventory file '{inventoryPath}' is invalid.");
    }
}
