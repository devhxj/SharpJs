using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>浏览器模块实例的内存文件。只在本应用创建的目录中查找，名称不映射到 URL 或系统文件。</summary>
/// <remarks>目录项与已打开文件分开保存。删除名称后旧句柄仍能读取原数据，同名重建获得独立存储。
/// 应用重载后数据失效，外部内容须由宿主先取得权限再通过普通文件写入接口提供。</remarks>
[Chunk("bcl/FileModule.js")]
internal static partial class FileModule
{
    private const string FilesCase = "FileOperations.Files";
    private const string DirectoryCase = "FileOperations.Directories";
    private static Map<string, FileData>? _files;
    private static Set<string>? _directories;
    private static Map<string, FileData> Files => _files ??= new Map<string, FileData>();
    private static Set<string> Directories => _directories ??= new Set<string>().Add("/");

    /// <summary>文件长度与缓冲容量独立，所有打开方式共享同一份有效数据。</summary>
    internal sealed class FileData
    {
        internal byte[] Bytes = System.Array.Empty<byte>();
        internal int Length;
        internal int SharedViews;
        internal readonly Array<FileLease> Handles = new();

        internal void Resize(int length)
        {
            if (length > Bytes.Length)
            {
                // 已借出的指针不能随缓冲区搬迁。不可扩容时保留原文件和现有映射。
                if (SharedViews != 0) throw new IOException("Cannot relocate a mapped file.");
                int capacity = Bytes.Length <= int.MaxValue / 2 ? Bytes.Length * 2 : int.MaxValue;
                var next = new byte[Math.Max(length, capacity)];
                System.Array.Copy(Bytes, next, Length);
                Bytes = next;
            }
            else if (length < Length)
            {
                // 截断后重新扩展不能暴露已删除的数据，包括 seek 越过文件尾产生的间隙。
                System.Array.Clear(Bytes, length, Length - length);
            }
            Length = length;
        }
    }

    private static string Key(string path)
    {
        string full = Path.GetFullPath(path);
        return full.Length > 1 && JsRuntime.EndsWith(full, "/") ? JsRuntime.SliceText(full, 0, full.Length - 1) : full;
    }

    private static string Parent(string key)
    {
        int index = JsRuntime.LastIndexOf(key, "/");
        return index <= 0 ? "/" : JsRuntime.SliceText(key, 0, index);
    }

    private static DirectoryNotFoundException MissingDirectory(string path) =>
        new(SRModule.IO_PathNotFound_Path(path));

    private static UnauthorizedAccessException Denied(string path) =>
        new(SRModule.UnauthorizedAccess_IODenied_Path(path));

    [Jazor(Op.Import, "bool System.IO.File::Exists(string)", DifferentialCase = FilesCase)]
    public static bool Exists(string? path) =>
        path != null && path.Length != 0 && !JsRuntime.Includes(path, "\0") &&
        !JsRuntime.EndsWith(path, "/") && Files.Has(Key(path));

    [Jazor(Op.Import, "void System.IO.File::Delete(string)", DifferentialCase = FilesCase)]
    public static void Delete(string path)
    {
        string key = Key(path);
        if (Directories.Has(key)) throw Denied(key);
        if (!Directories.Has(Parent(key)) || JsRuntime.EndsWith(path, "/")) throw MissingDirectory(key);
        Files.Delete(key);
    }

    [Jazor(Op.Import, "uint8[] System.IO.File::ReadAllBytes(string)", DifferentialCase = FilesCase)]
    public static byte[] ReadAllBytes(string path)
    {
        using var handle = Open(path, FileMode.Open, FileAccess.Read, FileShare.Read, FileOptions.None, 0);
        var file = handle.File;
        var result = new byte[file.Length];
        System.Array.Copy(file.Bytes, result, result.Length);
        return result;
    }

    [Jazor(Op.Import, "void System.IO.File::WriteAllBytes(string, uint8[])", DifferentialCase = FilesCase)]
    public static void WriteAllBytes(string path, byte[] bytes)
    {
        if (bytes == null) throw new ArgumentNullException("bytes");
        WriteSpan(path, bytes);
    }

    [Jazor(Op.Import, "void System.IO.File::WriteAllBytes(string, System.ReadOnlySpan<uint8>)", DifferentialCase = FilesCase)]
    public static void WriteSpan(string path, ReadOnlySpan<byte> bytes)
    {
        using var handle = Open(path, FileMode.Create, FileAccess.Write, FileShare.Read, FileOptions.None, 0);
        handle.Write(bytes, 0);
    }

    [Jazor(Op.Import, "string System.IO.File::ReadAllText(string)", DifferentialCase = FilesCase)]
    public static string ReadAllText(string path)
    {
        // StreamReader 同时处理 BOM、跨块解码和不完整的末尾输入。
        using var reader = new StreamReader(new MemoryStream(ReadAllBytes(path), writable: false));
        return reader.ReadToEnd();
    }

    [Jazor(Op.Import, "void System.IO.File::WriteAllText(string, string)", DifferentialCase = FilesCase)]
    public static void WriteAllText(string path, string? text) =>
        WriteAllBytes(path, System.Text.Encoding.UTF8.GetBytes(text ?? ""));
}
