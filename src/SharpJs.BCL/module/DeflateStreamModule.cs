using System.IO.Compression;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>同步 RFC 1951 流。浏览器的 DecompressionStream 只提供异步读写，无法在 Stream.Read 返回前完成解码。</summary>
/// <remarks>只处理原始 DEFLATE 数据。封装层的 zlib、gzip 头和校验和由调用方处理。
/// 不按压缩比预分配输出，解码窗口大小与展开后的长度无关。</remarks>
[Jazor(Op.Allowed, "System.IO.Compression.DeflateStream")]
[Chunk("bcl/DeflateStreamModule.js")]
internal static partial class DeflateStreamModule
{
    private const string Probe = "Compression.Blocks";
    private const int WindowSize = 32768;
    private const int WindowMask = WindowSize - 1;
    private const int BufferSize = 8192;

    internal sealed class Cursor : Stream
    {
        internal Stream? Source;
        private readonly bool _leaveOpen;
        private readonly Decoder? _decoder;
        private readonly Encoder? _encoder;

        internal Cursor(Stream stream, bool decompress, bool leaveOpen, bool store)
        {
            Source = stream;
            _leaveOpen = leaveOpen;
            if (decompress) _decoder = new Decoder(stream);
            else _encoder = new Encoder(stream, store);
        }

        public override bool CanRead => _decoder != null && Source != null && Source.CanRead;
        public override bool CanWrite => _encoder != null && Source != null && Source.CanWrite;
        public override bool CanSeek => false;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();

        private void Check()
        {
            if (Source == null) throw new ObjectDisposedException("System.IO.Compression.DeflateStream");
        }

        public override void Flush()
        {
            Check();
            _encoder?.Flush();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            ValidateBufferArguments(buffer, offset, count);
            return Read(buffer.AsSpan(offset, count));
        }

        public override int Read(Span<byte> buffer)
        {
            if (_decoder == null) throw new InvalidOperationException("Cannot read from a compression stream.");
            Check();
            return _decoder.Read(buffer);
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            ValidateBufferArguments(buffer, offset, count);
            Write(buffer.AsSpan(offset, count));
        }

        public override void Write(ReadOnlySpan<byte> buffer)
        {
            if (_encoder == null) throw new InvalidOperationException("Cannot write to a decompression stream.");
            Check();
            _encoder.Write(buffer);
        }

        protected override void Dispose(bool disposing)
        {
            var stream = Source;
            if (!disposing || stream == null) return;
            Source = null;
            try { _encoder?.Finish(); }
            finally
            {
                try { if (!_leaveOpen) stream.Dispose(); }
                finally { base.Dispose(disposing); }
            }
        }
    }

    [Jazor(Op.Import, "instance void System.IO.Compression.DeflateStream::.ctor(System.IO.Stream, System.IO.Compression.CompressionMode)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Cursor Create(Stream stream, CompressionMode mode, string types) => Open(stream, mode, false, types);

    [Jazor(Op.Import, "instance void System.IO.Compression.DeflateStream::.ctor(System.IO.Stream, System.IO.Compression.CompressionMode, bool)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Cursor Open(Stream stream, CompressionMode mode, bool leaveOpen, string types)
    {
        if (stream == null) throw new ArgumentNullException("stream");
        if (mode != CompressionMode.Decompress && mode != CompressionMode.Compress)
            throw new ArgumentException("Invalid compression mode.", "mode");
        return CreateCursor(stream, mode == CompressionMode.Decompress, leaveOpen, false, types);
    }

    [Jazor(Op.Import, "instance void System.IO.Compression.DeflateStream::.ctor(System.IO.Stream, System.IO.Compression.CompressionLevel)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Cursor Compress(Stream stream, CompressionLevel level, string types) => CompressOpen(stream, level, false, types);

    [Jazor(Op.Import, "instance void System.IO.Compression.DeflateStream::.ctor(System.IO.Stream, System.IO.Compression.CompressionLevel, bool)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Cursor CompressOpen(Stream stream, CompressionLevel level, bool leaveOpen, string types)
    {
        if (stream == null) throw new ArgumentNullException("stream");
        if ((uint)level > (uint)CompressionLevel.SmallestSize) throw new ArgumentOutOfRangeException("compressionLevel");
        return CreateCursor(stream, false, leaveOpen, level == CompressionLevel.NoCompression, types);
    }

    private static Cursor CreateCursor(Stream stream, bool decompress, bool leaveOpen, bool store, string types)
    {
        if (decompress ? !stream.CanRead : !stream.CanWrite)
            throw new ArgumentException(decompress ? FrameworkResources.NotSupported_UnreadableStream :
                FrameworkResources.NotSupported_UnwritableStream, "stream");
        var cursor = new Cursor(stream, decompress, leaveOpen, store);
        MetadataModule.TagResult(cursor, types);
        return cursor;
    }

    [Jazor(Op.Import, "instance System.IO.Stream System.IO.Compression.DeflateStream::get_BaseStream()", DifferentialCase = Probe)]
    public static Stream BaseStream(Cursor cursor) => cursor.Source ??
        throw new ObjectDisposedException("System.IO.Compression.DeflateStream");
}
