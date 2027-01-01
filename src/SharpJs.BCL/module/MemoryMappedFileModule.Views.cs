using System.IO.MemoryMappedFiles;
using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class MemoryMappedFileModule
{
    /// <summary>以 4 KiB 为虚拟页粒度。借用地址指向页起点，调用者通过 PointerOffset 到达视图起点。</summary>
    internal sealed class ViewHandle : SafeHandleModule.Resource
    {
        private const int PageSize = 4096;
        private readonly FileModule.FileData? _shared;
        private readonly int _page;
        private MemoryRegion? _region;
        private int _pointers;
        internal readonly byte[] Bytes;
        internal readonly int Start;
        internal readonly int Offset;
        internal readonly int Length;

        internal ViewHandle(FileModule.FileData file, int start, int length, bool copy)
        {
            Offset = start % PageSize;
            Length = length + Offset;
            if (copy)
            {
                Bytes = new byte[Length];
                System.Array.Copy(file.Bytes, start - Offset, Bytes, 0, Length);
                Start = Offset;
            }
            else
            {
                _shared = file;
                file.SharedViews++;
                Bytes = file.Bytes;
                _page = start - Offset;
                Start = start;
            }
        }

        internal int Acquire()
        {
            Retain();
            try
            {
                _region ??= MemoryModule.Retain(Bytes);
                ++_pointers;
                return _region.Start + _page;
            }
            catch
            {
                Release();
                throw;
            }
        }

        internal void ReturnPointer()
        {
            if (_pointers == 0) throw new InvalidOperationException();
            if (--_pointers == 0)
            {
                MemoryModule.Release(_region!);
                _region = null;
            }
            Release();
        }

        protected override void ReleaseResource()
        {
            if (_shared != null) _shared.SharedViews--;
        }
    }

    internal sealed class View(FileModule.FileData file, int start, int length, MemoryMappedFileAccess access) : IDisposable
    {
        internal readonly ViewHandle Handle = new(file, start, length, access == MemoryMappedFileAccess.CopyOnWrite);
        internal readonly int Length = length;
        internal bool Closed;
        internal bool CanRead => !Closed && access != MemoryMappedFileAccess.Write;
        internal bool CanWrite => !Closed && access != MemoryMappedFileAccess.Read;

        public void Dispose()
        {
            Closed = true;
            Handle.Dispose();
        }

        internal int Index(long position, bool write)
        {
            if (Closed) throw new ObjectDisposedException("System.IO.MemoryMappedFiles.MemoryMappedViewAccessor");
            if (write && !CanWrite) throw new NotSupportedException(FrameworkResources.NotSupported_UnwritableStream);
            if (!write && !CanRead) throw new NotSupportedException(FrameworkResources.NotSupported_UnreadableStream);
            if (position < 0 || position >= Length) throw new ArgumentOutOfRangeException("position");
            return Handle.Start + (int)position;
        }
    }

    [Jazor(Op.Import, "instance Microsoft.Win32.SafeHandles.SafeMemoryMappedViewHandle System.IO.MemoryMappedFiles.MemoryMappedViewAccessor::get_SafeMemoryMappedViewHandle()",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static ViewHandle Handle(View view, string types)
    {
        MetadataModule.TagResult(view.Handle, types);
        return view.Handle;
    }

    [Jazor(Op.Import, "instance int64 System.IO.MemoryMappedFiles.MemoryMappedViewAccessor::get_PointerOffset()", DifferentialCase = Probe)]
    public static long Offset(View view) => view.Handle.Offset;

    [Jazor(Op.Import, "instance void System.IO.UnmanagedMemoryAccessor::Dispose()", DifferentialCase = Probe)]
    public static void CloseView(View view) => view.Dispose();

    [Jazor(Op.Import, "instance int64 System.IO.UnmanagedMemoryAccessor::get_Capacity()", DifferentialCase = Probe)]
    public static long Capacity(View view) => view.Length;

    [Jazor(Op.Import, "instance bool System.IO.UnmanagedMemoryAccessor::get_CanRead()", DifferentialCase = Probe)]
    public static bool CanRead(View view) => view.CanRead;

    [Jazor(Op.Import, "instance bool System.IO.UnmanagedMemoryAccessor::get_CanWrite()", DifferentialCase = Probe)]
    public static bool CanWrite(View view) => view.CanWrite;

    [Jazor(Op.Import, "instance uint8 System.IO.UnmanagedMemoryAccessor::ReadByte(int64)", DifferentialCase = Probe)]
    public static byte ReadByte(View view, long position) => view.Handle.Bytes[view.Index(position, false)];

    [Jazor(Op.Import, "instance void System.IO.UnmanagedMemoryAccessor::Write(int64, uint8)", DifferentialCase = Probe)]
    public static void WriteByte(View view, long position, byte value) => view.Handle.Bytes[view.Index(position, true)] = value;

    [Jazor(Op.Import, "instance void System.IO.MemoryMappedFiles.MemoryMappedViewAccessor::Flush()", DifferentialCase = Probe)]
    public static void Flush(View view)
    {
        // 共享写入已经在文件字节上生效。私有页永远不能回写。
        if (view.Closed) throw new ObjectDisposedException("System.IO.MemoryMappedFiles.MemoryMappedViewAccessor");
    }

    [Jazor(Op.Import, "instance uint64 System.Runtime.InteropServices.SafeBuffer::get_ByteLength()", DifferentialCase = Probe)]
    public static ulong ByteLength(ViewHandle handle) => (ulong)handle.Length;

    [Jazor(Op.Import, "instance void System.Runtime.InteropServices.SafeBuffer::AcquirePointer(uint8*&)", DifferentialCase = Probe)]
    public static void AcquirePointer(ViewHandle handle, object pointer)
    {
        JsRuntime.SetRef(pointer, JsRuntime.RawNumber(0));
        JsRuntime.SetRef(pointer, JsRuntime.RawNumber(handle.Acquire()));
    }

    [Jazor(Op.Import, "instance void System.Runtime.InteropServices.SafeBuffer::ReleasePointer()", DifferentialCase = Probe)]
    public static void ReleasePointer(ViewHandle handle) => handle.ReturnPointer();
}
