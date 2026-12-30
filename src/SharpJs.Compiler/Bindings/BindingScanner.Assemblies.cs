using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

public static partial class BindingScanner
{
    public static string? FindCoreWebPath() => FindAdjacentAssembly(CoreWebAssemblyFileName);

    public static string? FindBclPath() => FindAdjacentAssembly(BclAssemblyFileName);

    /// <summary>实际选用的平台声明与增量缓存共用一次路径选择。优先显式加载的映像，然后按引用目录顺序解析。</summary>
    internal static string? SelectWebPath(AssemblySet set) =>
        set.ResolveImage(ContractNames.WebAssembly, WebPlatform.Contract.PublicKeyToken)?.Path ?? FindCoreWebPath();

    private static string? FindAdjacentAssembly(string fileName)
    {
        // MSBuild 节点的 BaseDirectory 属于宿主。仅当单文件宿主没有独立程序集路径时才使用其部署目录。
        var directory = Path.GetDirectoryName(typeof(BindingScanner).Assembly.Location);
        var path = Path.Combine(string.IsNullOrEmpty(directory) ? AppContext.BaseDirectory : directory, fileName);
        return File.Exists(path) ? path : null;
    }

    /// <summary>平台声明优先采用应用引用。自举实现只能从工具目录加载，简单名去重不能改变其来源。</summary>
    private static IEnumerable<(LoadedAssembly Assembly, BindingDeclarations Source)> LoadAssemblies(
        AssemblySet set, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var web = SelectWebPath(set);
        if (web == null) Missing(ContractNames.WebAssembly);
        else
        {
            var platform = set.LoadFile(web);
            if (!WebProjection.HasContract(platform, formatter)) Incompatible(platform, WebPlatform.Contract);
            else
                foreach (var image in set.Assemblies)
                    ValidateReference(image, platform, diagnostics);
        }

        if (FindBclPath() is not { } path)
        {
            Missing(WhiteList.AssemblyName);
            yield break;
        }
        var library = set.LoadFile(path);
        if (library != set.FindByPath(Path.GetFullPath(path)) || !WhiteList.Contract.Accepts(library))
        {
            Incompatible(library, WhiteList.Contract);
            yield break;
        }
        yield return (library, WhiteList.Bcl);

        void Missing(string name) => diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
            $"缺少内置程序集 {name}。"));

        void Incompatible(LoadedAssembly image, AssemblyContract contract) =>
            diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                $"无法连接 {contract.Name} 契约 {contract.Version}（{image.Path}），请核对来源、版本及声明。"));
    }

    private static void ValidateReference(LoadedAssembly image, LoadedAssembly platform, List<Diagnostic> diagnostics)
    {
        foreach (var handle in image.Metadata.AssemblyReferences)
        {
            var reference = image.Metadata.GetAssemblyReference(handle);
            if (!image.Metadata.StringComparer.Equals(reference.Name, platform.Name)) continue;
            if (!AssemblyContract.Includes(platform.Metadata.GetAssemblyDefinition().Version, reference.Version) ||
                !platform.PublicKeyToken.SequenceEqual(reference.GetAssemblyName().GetPublicKeyToken()))
                diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"{image.Name} 引用的 {platform.Name} {reference.Version} 与 {platform.Path} 的契约不兼容。"));
        }
    }
}
