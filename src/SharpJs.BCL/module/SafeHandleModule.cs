using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>托管资源的拥有者持有初始引用，临时借用者在释放前阻止底层资源被关闭。</summary>
[Chunk("bcl/SafeHandleModule.js")]
internal static class SafeHandleModule
{
    internal abstract class Resource : IDisposable
    {
        private bool _disposed;
        private int _references = 1;
        internal bool Closed => _references == 0;

        internal void Retain()
        {
            if (Closed) throw new ObjectDisposedException("System.Runtime.InteropServices.SafeHandle");
            _references++;
        }

        internal void Release()
        {
            if (Closed) throw new ObjectDisposedException("System.Runtime.InteropServices.SafeHandle");
            if (--_references == 0) ReleaseResource();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Release();
        }

        protected abstract void ReleaseResource();
    }

    [Jazor(Op.Import, "instance bool System.Runtime.InteropServices.SafeHandle::get_IsClosed()", DifferentialCase = "FileOperations.Random")]
    public static bool IsClosed(Resource handle) => handle.Closed;

    [Jazor(Op.Import, "instance void System.Runtime.InteropServices.SafeHandle::Dispose()", DifferentialCase = "FileOperations.Random")]
    [Jazor(Op.Import, "instance void System.Runtime.InteropServices.SafeHandle::Close()", DifferentialCase = "FileOperations.Random")]
    public static void Dispose(Resource handle) => handle.Dispose();
}
