using System.Xml.Linq;

namespace SharpJs.Compiler.Metadata;

internal static partial class FrameworkAssembly
{
    /// <summary>生成期与消费期共用的框架身份。目标引用包不包含实际 CoreLib，后者由生成器读取实现时提供。</summary>
    internal static readonly IReadOnlyDictionary<string, byte[]> Identities = ReadManifest();

    private static Dictionary<string, byte[]> ReadManifest()
    {
        using var stream = typeof(FrameworkAssembly).Assembly.GetManifestResourceStream("FrameworkList.xml")
            ?? throw new InvalidDataException("The target framework reference manifest is missing.");
        var result = XDocument.Load(stream).Root!.Elements("File")
            .Where(file => (string?)file.Attribute("Type") == "Managed")
            .ToDictionary(file => (string)file.Attribute("AssemblyName")!,
                file => Convert.FromHexString((string)file.Attribute("PublicKeyToken")!), StringComparer.OrdinalIgnoreCase);
        var core = typeof(object).Assembly.GetName();
        result.Add(core.Name!, core.GetPublicKeyToken()!);
        return result;
    }
}
