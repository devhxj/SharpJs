namespace SharpJs.Compiler.Metadata;

/// <summary>生成清单所需的最小程序集契约。主版本隔离不兼容变更，次版本表示可用的声明集合。</summary>
/// <remarks>补丁或 Debug 构建可以更换实现和元数据行号。生产者还须从工具目录选择并逐个解析绑定签名。</remarks>
internal sealed record AssemblyContract(string Name, Version Version, byte[] PublicKeyToken)
{
    internal bool Accepts(LoadedAssembly image) =>
        image.Name == Name && image.Metadata.IsAssembly && image.PublicKeyToken.SequenceEqual(PublicKeyToken) &&
        Includes(image.Metadata.GetAssemblyDefinition().Version, Version);

    internal static bool Includes(Version offered, Version required) =>
        offered.Major == required.Major && offered.Minor >= required.Minor;
}
