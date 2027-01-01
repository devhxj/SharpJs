using System.Reflection;
using System.Text.Json;
using System.Xml.Linq;

namespace SharpJs.Compiler.Metadata;

internal static partial class FrameworkAssembly
{
    /// <summary>生成期与消费期共用的框架身份。引用包提供契约，运行时清单补全转发后的实现映像。</summary>
    internal static readonly IReadOnlyDictionary<string, byte[]> Identities = ReadManifest();

    private static Dictionary<string, byte[]> ReadManifest()
    {
        using var stream = typeof(FrameworkAssembly).Assembly.GetManifestResourceStream("FrameworkList.xml")
            ?? throw new InvalidDataException("The target framework reference manifest is missing.");
        var result = XDocument.Load(stream).Root!.Elements("File")
            .Where(file => (string?)file.Attribute("Type") == "Managed")
            .ToDictionary(file => (string)file.Attribute("AssemblyName")!,
                file => Convert.FromHexString((string)file.Attribute("PublicKeyToken")!), StringComparer.OrdinalIgnoreCase);
        // System.Runtime 门面可能把不同类型转发到不同实现（例如 CoreLib 和 Private.Uri）。
        // 只接受当前共享框架清单声明的托管资产，不能枚举进程目录或信任任意业务 DLL。
        var directory = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory, "Microsoft.NETCore.App.deps.json")));
        var root = manifest.RootElement;
        var target = root.GetProperty("runtimeTarget").GetProperty("name").GetString()!;
        foreach (var library in root.GetProperty("targets").GetProperty(target).EnumerateObject())
        {
            if (!library.Value.TryGetProperty("runtime", out var assets)) continue;
            foreach (var asset in assets.EnumerateObject())
            {
                var name = Path.GetFileNameWithoutExtension(asset.Name);
                if (result.ContainsKey(name)) continue;
                var identity = AssemblyName.GetAssemblyName(Path.Combine(directory, Path.GetFileName(asset.Name)));
                if (identity.Name != name || identity.GetPublicKeyToken() is not { Length: > 0 } token ||
                    identity.Version != Version.Parse(asset.Value.GetProperty("assemblyVersion").GetString()!))
                    throw new InvalidDataException($"Invalid shared framework identity: {asset.Name}.");
                result.Add(name, token);
            }
        }
        return result;
    }
}
