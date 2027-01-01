using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

[Jazor(Op.Allowed, "System.IO.FileStream")]
internal static partial class FileModule
{
    private const string StreamCase = "FileOperations.Streams";

    /// <summary>按句柄读写的托管 Stream。位置属于流，RandomAccess 不改变它。
    /// 直接写入内存缓冲区，没有需要另行提交的宿主写缓存。</summary>
    internal sealed class FileCursor : Stream
    {
        internal readonly FileLease Handle;
        private readonly long _appendStart;
        private long _position;

        internal FileCursor(FileLease handle, bool append)
        {
            Handle = handle;
            _appendStart = append ? handle.File.Length : 0;
            _position = _appendStart;
        }

        public override bool CanRead => !Handle.Closed && (Handle.Access & FileAccess.Read) != 0;
        public override bool CanWrite => !Handle.Closed && (Handle.Access & FileAccess.Write) != 0;
        public override bool CanSeek => !Handle.Closed;
        public override long Length { get { Check(); return Handle.File.Length; } }
        public override long Position
        {
            get { Check(); return _position; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("value");
                Seek(value, SeekOrigin.Begin);
            }
        }

        private void Check()
        {
            if (Handle.Closed) throw new ObjectDisposedException(null, FrameworkResources.ObjectDisposed_StreamClosed);
        }

        public override void Flush() => Check();

        public override long Seek(long offset, SeekOrigin origin)
        {
            Check();
            long position = origin switch
            {
                SeekOrigin.Begin => offset,
                SeekOrigin.Current => _position + offset,
                SeekOrigin.End => Handle.File.Length + offset,
                _ => throw new ArgumentException(FrameworkResources.Argument_InvalidSeekOrigin, "origin")
            };
            if (position < 0) throw new IOException(FrameworkResources.IO_SeekBeforeBegin);
            if (position < _appendStart) throw new IOException(FrameworkResources.IO_SeekAppendOverwrite);
            return _position = position;
        }

        public override void SetLength(long value)
        {
            if (value < 0) throw new ArgumentOutOfRangeException("value");
            Check();
            if (!CanWrite) throw new NotSupportedException(FrameworkResources.NotSupported_UnwritableStream);
            if (value < _appendStart) throw new IOException(FrameworkResources.IO_SetLengthAppendTruncate);
            FileModule.SetLength(Handle, value);
            if (_position > value) _position = value;
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            ValidateBufferArguments(buffer, offset, count);
            return Read(buffer.AsSpan(offset, count));
        }

        public override int Read(Span<byte> buffer)
        {
            Check();
            if (!CanRead) throw new NotSupportedException(FrameworkResources.NotSupported_UnreadableStream);
            int read = Handle.Read(buffer, _position);
            _position += read;
            return read;
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            ValidateBufferArguments(buffer, offset, count);
            Write(buffer.AsSpan(offset, count));
        }

        public override void Write(ReadOnlySpan<byte> buffer)
        {
            Check();
            if (!CanWrite) throw new NotSupportedException(FrameworkResources.NotSupported_UnwritableStream);
            Handle.Write(buffer, _position);
            _position += buffer.Length;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) Handle.Dispose();
            base.Dispose(disposing);
        }
    }

    [Jazor(Op.Import, "instance void System.IO.FileStream::.ctor(string, System.IO.FileMode, System.IO.FileAccess, System.IO.FileShare)",
        Context = ImportContext.ResultType, DifferentialCase = StreamCase)]
    public static FileCursor OpenStream(string path, FileMode mode, FileAccess access, FileShare share, string types)
    {
        var cursor = new FileCursor(Open(path, mode, access, share, FileOptions.None, 0), mode == FileMode.Append);
        MetadataModule.TagResult(cursor, types);
        return cursor;
    }

    [Jazor(Op.Import, "instance void System.IO.FileStream::.ctor(string, System.IO.FileMode, System.IO.FileAccess)",
        Context = ImportContext.ResultType, DifferentialCase = StreamCase)]
    public static FileCursor OpenStreamWithAccess(string path, FileMode mode, FileAccess access, string types) =>
        OpenStream(path, mode, access, FileShare.Read, types);

    [Jazor(Op.Import, "instance void System.IO.FileStream::.ctor(string, System.IO.FileMode)",
        Context = ImportContext.ResultType, DifferentialCase = StreamCase)]
    public static FileCursor OpenStreamDefault(string path, FileMode mode, string types) =>
        OpenStreamWithAccess(path, mode, mode == FileMode.Append ? FileAccess.Write : FileAccess.ReadWrite, types);

    [Jazor(Op.Import, "instance string System.IO.FileStream::get_Name()", DifferentialCase = StreamCase)]
    public static string Name(FileCursor stream) => stream.Handle.Path;

    [Jazor(Op.Import, "instance Microsoft.Win32.SafeHandles.SafeFileHandle System.IO.FileStream::get_SafeFileHandle()",
        Context = ImportContext.ResultType, DifferentialCase = StreamCase)]
    public static FileLease StreamHandle(FileCursor stream, string types)
    {
        stream.Handle.Check();
        MetadataModule.TagResult(stream.Handle, types);
        return stream.Handle;
    }
}
