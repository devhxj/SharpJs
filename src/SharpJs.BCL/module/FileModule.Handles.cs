using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

[Jazor(Op.Allowed, "Microsoft.Win32.SafeHandles.SafeFileHandle")]
internal static partial class FileModule
{
    private const string RandomCase = "FileOperations.Random";

    /// <summary>一个打开操作独占一份权限和关闭状态。流和它的 SafeFileHandle 共享同一个租约。</summary>
    internal sealed class FileLease : SafeHandleModule.Resource
    {
        internal readonly FileData File;
        internal readonly string Path;
        internal readonly FileAccess Access;
        internal readonly FileShare Share;
        internal readonly FileOptions Options;

        internal FileLease(FileData file, string path, FileAccess access, FileShare share, FileOptions options)
        {
            File = file;
            Path = path;
            Access = access;
            Share = share;
            Options = options;
            file.Handles.Push(this);
        }

        protected override void ReleaseResource()
        {
            var handles = File.Handles;
            for (int i = 0; i < JsRuntime.Length(handles); i++)
                if (handles[i] == this)
                {
                    JsRuntime.SpliceRemove(handles, i, 1);
                    break;
                }
            if ((Options & FileOptions.DeleteOnClose) != 0 && Files.Get(Path) == File) Files.Delete(Path);
        }

        internal void Check()
        {
            if (Closed) throw new ObjectDisposedException("Microsoft.Win32.SafeHandles.SafeFileHandle");
        }

        internal int Read(Span<byte> destination, long offset)
        {
            Check();
            if (offset < 0) throw new ArgumentOutOfRangeException("fileOffset");
            if ((Access & FileAccess.Read) == 0) throw Denied(Path);
            if (offset >= File.Length) return 0;
            int count = Math.Min(destination.Length, File.Length - (int)offset);
            File.Bytes.AsSpan((int)offset, count).CopyTo(destination);
            return count;
        }

        internal void Write(ReadOnlySpan<byte> source, long offset)
        {
            Check();
            if (offset < 0) throw new ArgumentOutOfRangeException("fileOffset");
            if ((Access & FileAccess.Write) == 0) throw Denied(Path);
            if (source.Length == 0) return;
            if (offset > int.MaxValue - source.Length) throw new IOException(FrameworkResources.IO_StreamTooLong);
            int end = (int)offset + source.Length;
            if (end > File.Length) File.Resize(end);
            source.CopyTo(File.Bytes.AsSpan((int)offset, source.Length));
        }
    }

    [Jazor(Op.Import, "Microsoft.Win32.SafeHandles.SafeFileHandle System.IO.File::OpenHandle(string, System.IO.FileMode, System.IO.FileAccess, System.IO.FileShare, System.IO.FileOptions, int64)",
        Context = ImportContext.ResultType, DifferentialCase = RandomCase)]
    public static FileLease OpenHandle(string path, FileMode mode, FileAccess access, FileShare share, FileOptions options,
        long preallocationSize, string types)
    {
        var lease = Open(path, mode, access, share, options, preallocationSize);
        MetadataModule.TagResult(lease, types);
        return lease;
    }

    /// <summary>先检查模式、权限和现有句柄，最后才截断文件。预分配是容量提示，不改变文件长度。</summary>
    private static FileLease Open(string path, FileMode mode, FileAccess access, FileShare share, FileOptions options, long reserve)
    {
        ArgumentException.ThrowIfNullOrEmpty(path, "path");
        if (mode < FileMode.CreateNew || mode > FileMode.Append)
            throw new ArgumentOutOfRangeException("mode", FrameworkResources.ArgumentOutOfRange_Enum);
        if (access < FileAccess.Read || access > FileAccess.ReadWrite)
            throw new ArgumentOutOfRangeException("access", FrameworkResources.ArgumentOutOfRange_Enum);
        if ((share & ~(FileShare.ReadWrite | FileShare.Delete | FileShare.Inheritable)) != 0)
            throw new ArgumentOutOfRangeException("share", FrameworkResources.ArgumentOutOfRange_Enum);
        if ((options & ~(FileOptions.Asynchronous | FileOptions.DeleteOnClose | FileOptions.Encrypted |
                FileOptions.RandomAccess | FileOptions.SequentialScan | FileOptions.WriteThrough)) != 0)
            throw new ArgumentOutOfRangeException("options", FrameworkResources.ArgumentOutOfRange_Enum);
        if ((options & FileOptions.Encrypted) != 0) throw new PlatformNotSupportedException();
        if (reserve < 0) throw new ArgumentOutOfRangeException("preallocationSize");
        if (access == FileAccess.Read && mode is FileMode.Create or FileMode.CreateNew or FileMode.Truncate or FileMode.Append)
            throw new ArgumentException(SRModule.Argument_InvalidFileModeAndAccessCombo(mode.ToString(), access.ToString()), "access");
        if (mode == FileMode.Append && access != FileAccess.Write)
            throw new ArgumentException(FrameworkResources.Argument_InvalidAppendMode, "access");
        if (reserve != 0 && access == FileAccess.Read)
            throw new ArgumentException(FrameworkResources.Argument_InvalidPreallocateAccess, "access");
        if (reserve != 0 && mode is not (FileMode.Create or FileMode.CreateNew))
            throw new ArgumentException(FrameworkResources.Argument_InvalidPreallocateMode, "mode");
        string key = Key(path);
        if (Directories.Has(key)) throw Denied(key);
        if (JsRuntime.EndsWith(path, "/") || !Directories.Has(Parent(key))) throw MissingDirectory(key);
        var file = Files.Get(key);
        if (JsRuntime.IsNullish(file))
        {
            if (mode is FileMode.Open or FileMode.Truncate)
                throw new FileNotFoundException(SRModule.IO_FileNotFound_FileName(key));
            Files.Set(key, file = new FileData());
        }
        else
        {
            if (mode == FileMode.CreateNew) throw new IOException(SRModule.IO_FileExists_Name(key));
            // POSIX SafeFileHandle 将 None 投影为独占锁，其他模式为共享锁。
            // 共享写映射存活时，File.ReadAllBytes 仍能以共享读锁观察已写入的数据。
            var handles = file!.Handles;
            if (JsRuntime.Length(handles) != 0 && (share == FileShare.None || handles[0].Share == FileShare.None))
                throw new IOException(SRModule.IO_SharingViolation_File(key));
            if (mode is FileMode.Create or FileMode.Truncate) file.Resize(0);
        }
        return new FileLease(file!, key, access, share, options);
    }

    private static FileLease Active(FileLease handle)
    {
        if (handle == null) throw new ArgumentNullException("handle");
        handle.Check();
        return handle;
    }

    [Jazor(Op.Import, "int64 System.IO.RandomAccess::GetLength(Microsoft.Win32.SafeHandles.SafeFileHandle)", DifferentialCase = RandomCase)]
    public static long GetLength(FileLease handle) => Active(handle).File.Length;

    [Jazor(Op.Import, "void System.IO.RandomAccess::SetLength(Microsoft.Win32.SafeHandles.SafeFileHandle, int64)", DifferentialCase = RandomCase)]
    public static void SetLength(FileLease handle, long value)
    {
        Active(handle);
        if (value < 0) throw new ArgumentOutOfRangeException("length");
        if ((handle.Access & FileAccess.Write) == 0) throw Denied(handle.Path);
        if (value > int.MaxValue) throw new IOException(FrameworkResources.IO_StreamTooLong);
        handle.File.Resize((int)value);
    }

    [Jazor(Op.Import, "int32 System.IO.RandomAccess::Read(Microsoft.Win32.SafeHandles.SafeFileHandle, System.Span<uint8>, int64)",
        DifferentialCase = RandomCase)]
    public static int Read(FileLease handle, Span<byte> buffer, long offset) => Active(handle).Read(buffer, offset);

    [Jazor(Op.Import, "void System.IO.RandomAccess::Write(Microsoft.Win32.SafeHandles.SafeFileHandle, System.ReadOnlySpan<uint8>, int64)",
        DifferentialCase = RandomCase)]
    public static void Write(FileLease handle, ReadOnlySpan<byte> buffer, long offset) => Active(handle).Write(buffer, offset);
}
