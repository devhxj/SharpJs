using System.IO.MemoryMappedFiles;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>文件映射与视图各自拥有生命周期。共享视图直接读写文件缓冲，私有视图在创建时复制其可见窗口。</summary>
/// <remarks>JS 不提供进程间命名映射或可执行页。指针只在 SharpJs 的地址空间中有效，视图一经建立
/// 就能独立存活。已关闭的映射不能再创建新视图。</remarks>
[Jazor(Op.Allowed, "System.IO.MemoryMappedFiles.MemoryMappedFile")]
[Jazor(Op.Allowed, "System.IO.MemoryMappedFiles.MemoryMappedViewAccessor")]
[Jazor(Op.Allowed, "Microsoft.Win32.SafeHandles.SafeMemoryMappedViewHandle")]
[Chunk("bcl/MemoryMappedFileModule.js")]
internal static partial class MemoryMappedFileModule
{
    private const string Probe = "FileOperations.Views";

    internal sealed class Mapping(FileModule.FileLease file, int capacity, MemoryMappedFileAccess access,
        bool leaveOpen) : IDisposable
    {
        internal readonly FileModule.FileLease File = file;
        internal readonly int Capacity = capacity;
        internal readonly MemoryMappedFileAccess Access = access;
        internal bool Closed;

        public void Dispose()
        {
            if (Closed) return;
            Closed = true;
            if (!leaveOpen) File.Dispose();
        }
    }

    [Jazor(Op.Import, "System.IO.MemoryMappedFiles.MemoryMappedFile System.IO.MemoryMappedFiles.MemoryMappedFile::CreateFromFile(System.IO.FileStream, string, int64, System.IO.MemoryMappedFiles.MemoryMappedFileAccess, System.IO.HandleInheritability, bool)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Mapping Create(FileModule.FileCursor stream, string? name, long capacity, MemoryMappedFileAccess access,
        HandleInheritability inheritability, bool leaveOpen, string types)
    {
        if (stream == null) throw new ArgumentNullException("fileStream");
        if (name != null && name.Length == 0) throw new ArgumentException(FrameworkResources.Argument_MapNameEmptyString);
        if (capacity < 0) throw new ArgumentOutOfRangeException("capacity", FrameworkResources.ArgumentOutOfRange_PositiveOrDefaultCapacityRequired);
        CheckAccess(access);
        if (access == MemoryMappedFileAccess.Write)
            throw new ArgumentException(FrameworkResources.Argument_NewMMFWriteAccessNotAllowed, "access");
        var length = stream.Length;
        if (capacity == 0 && length == 0) throw new ArgumentException(FrameworkResources.Argument_EmptyFile);
        if (inheritability is not (HandleInheritability.None or HandleInheritability.Inheritable))
            throw new ArgumentOutOfRangeException("inheritability");
        if (capacity == 0) capacity = length;
        if (access == MemoryMappedFileAccess.Read && capacity > length)
            throw new ArgumentException(FrameworkResources.Argument_ReadAccessWithLargeCapacity);
        if (capacity < length) throw new ArgumentOutOfRangeException("capacity", FrameworkResources.ArgumentOutOfRange_CapacityGEFileSizeRequired);
        if (name != null) throw new PlatformNotSupportedException(FrameworkResources.PlatformNotSupported_NamedMaps);
        if (capacity > int.MaxValue) throw new IOException(FrameworkResources.IO_StreamTooLong);
        if (capacity > length) stream.SetLength(capacity);
        var mapping = new Mapping(stream.Handle, (int)capacity, access, leaveOpen);
        MetadataModule.TagResult(mapping, types);
        return mapping;
    }

    [Jazor(Op.Import, "instance void System.IO.MemoryMappedFiles.MemoryMappedFile::Dispose()", DifferentialCase = Probe)]
    public static void Dispose(Mapping mapping) => mapping.Dispose();

    private static void CheckAccess(MemoryMappedFileAccess access)
    {
        if (access < MemoryMappedFileAccess.ReadWrite || access > MemoryMappedFileAccess.ReadWriteExecute)
            throw new ArgumentOutOfRangeException("access");
        if (access is MemoryMappedFileAccess.ReadExecute or MemoryMappedFileAccess.ReadWriteExecute)
            throw new PlatformNotSupportedException("Executable memory mappings are not available.");
    }

    private static FileAccess RequiredAccess(MemoryMappedFileAccess access) => access switch
    {
        MemoryMappedFileAccess.Write => FileAccess.Write,
        MemoryMappedFileAccess.ReadWrite => FileAccess.ReadWrite,
        _ => FileAccess.Read
    };

    [Jazor(Op.Import, "instance System.IO.MemoryMappedFiles.MemoryMappedViewAccessor System.IO.MemoryMappedFiles.MemoryMappedFile::CreateViewAccessor(int64, int64, System.IO.MemoryMappedFiles.MemoryMappedFileAccess)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static View OpenView(Mapping mapping, long offset, long size, MemoryMappedFileAccess access, string types)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException("offset");
        if (size < 0) throw new ArgumentOutOfRangeException("size", FrameworkResources.ArgumentOutOfRange_PositiveOrDefaultSizeRequired);
        CheckAccess(access);
        if (offset > mapping.Capacity) throw new ArgumentOutOfRangeException("offset");
        if (size > mapping.Capacity - offset) throw new UnauthorizedAccessException();
        if (mapping.Closed) throw new ObjectDisposedException("Microsoft.Win32.SafeHandles.SafeMemoryMappedFileHandle");
        if (size == 0) size = mapping.Capacity - offset;
        FileAccess required = RequiredAccess(access);
        if ((required & RequiredAccess(mapping.Access) & mapping.File.Access) != required)
            throw new UnauthorizedAccessException();
        var view = new View(mapping.File.File, (int)offset, (int)size, access);
        MetadataModule.TagResult(view, types);
        return view;
    }
}
