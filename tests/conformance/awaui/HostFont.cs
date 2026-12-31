using System.Buffers.Binary;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;

/// <summary>从 Browser.App 的实现程序集读取内嵌字体。宿主准备和输入审计都核对官方包中的原始字节。</summary>
internal static class HostFont
{
    public const string Name = "AwAUI.Browser.App.NotoSans-Regular.ttf";
    private const string Digest = "f3961a9cde016d41a4879aecda1474d3a36d6bf54fa0e4643de029cc2248b0e8";

    public static byte[] Read(string assembly)
    {
        using var stream = File.OpenRead(assembly);
        using var image = new PEReader(stream);
        var reader = image.GetMetadataReader();
        var resource = reader.ManifestResources.Select(reader.GetManifestResource)
            .Single(r => r.Implementation.IsNil && reader.StringComparer.Equals(r.Name, Name));
        var directory = image.PEHeaders.CorHeader!.ResourcesDirectory;
        var data = image.GetSectionData(directory.RelativeVirtualAddress)
            .GetContent(0, directory.Size).AsSpan()[checked((int)resource.Offset)..];
        var bytes = data.Slice(4, BinaryPrimitives.ReadInt32LittleEndian(data));
        if (Convert.ToHexStringLower(SHA256.HashData(bytes)) != Digest)
            throw new InvalidDataException("Unexpected font in " + assembly);
        return bytes.ToArray();
    }
}
