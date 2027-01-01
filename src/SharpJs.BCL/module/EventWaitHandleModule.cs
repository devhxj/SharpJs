using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>未命名事件以共享 Monitor 保护信号和等待队列。零超时探测和已有信号不需要阻塞。</summary>
[Jazor(Op.Allowed, "System.Threading.WaitHandle")]
[Jazor(Op.Allowed, "System.Threading.EventWaitHandle")]
[Jazor(Op.Allowed, "System.Threading.ManualResetEvent")]
[Jazor(Op.Allowed, "System.Threading.AutoResetEvent")]
[Chunk("bcl/EventWaitHandleModule.js")]
internal static class EventWaitHandleModule
{
    private const string Probe = "Scheduling.Events";

    // Set 把信号直接授予已排队的等待者。随后执行的 Reset 或另一个 WaitOne 不能抢走它。
    internal sealed class Waiter : IWorkerShared
    {
        internal Waiter? Next;
        internal bool Granted;
    }

    internal sealed class Event : IDisposable, IWorkerShared
    {
        internal readonly object Gate = new();
        internal bool Manual;
        internal bool Signaled;
        internal bool Closed;
        internal Waiter? First;
        internal Waiter? Last;

        public void Dispose()
        {
            lock (Gate)
            {
                Closed = true;
                if (First != null) Monitor.PulseAll(Gate);
            }
        }

        internal void CheckOpen()
        {
            if (Closed) throw new ObjectDisposedException("System.Threading.WaitHandle");
        }

        internal void Unlink(Waiter waiter)
        {
            Waiter? previous = null;
            var current = First;
            while (current != null && current != waiter)
            {
                previous = current;
                current = current.Next;
            }
            if (current == null) return;
            if (previous == null) First = current.Next;
            else previous.Next = current.Next;
            if (Last == current) Last = previous;
            current.Next = null;
        }
    }

    [Jazor(Op.Import, "instance void System.Threading.AutoResetEvent::.ctor(bool)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Event Auto(bool initialState, string types) => Create(initialState, 0, types);

    [Jazor(Op.Import, "instance void System.Threading.ManualResetEvent::.ctor(bool)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Event Manual(bool initialState, string types) => Create(initialState, 1, types);

    [Jazor(Op.Import, "instance void System.Threading.EventWaitHandle::.ctor(bool, System.Threading.EventResetMode)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Event Create(bool initialState, int mode, string types)
    {
        if (mode != 0 && mode != 1) throw new ArgumentException("Invalid event reset mode.", "mode");
        var result = new Event { Manual = mode == 1, Signaled = initialState };
        MetadataModule.TagResult(result, types);
        return result;
    }

    [Jazor(Op.Import, "instance bool System.Threading.EventWaitHandle::Set()", DifferentialCase = Probe)]
    public static bool Set(Event handle)
    {
        lock (handle.Gate)
        {
            handle.CheckOpen();
            handle.Signaled = handle.Manual || handle.First == null;
            if (handle.First != null)
            {
                do
                {
                    var waiter = handle.First;
                    waiter.Granted = true;
                    handle.Unlink(waiter);
                } while (handle.Manual && handle.First != null);
                // Monitor 不指定唤醒次序。只允许 Granted 的等待者离开循环。
                Monitor.PulseAll(handle.Gate);
            }
            return true;
        }
    }

    [Jazor(Op.Import, "instance bool System.Threading.EventWaitHandle::Reset()", DifferentialCase = Probe)]
    public static bool Reset(Event handle)
    {
        lock (handle.Gate)
        {
            handle.CheckOpen();
            handle.Signaled = false;
            return true;
        }
    }

    [Jazor(Op.Import, "instance bool System.Threading.WaitHandle::WaitOne()", DifferentialCase = Probe)]
    public static bool Wait(Event handle) => WaitTimeout(handle, -1);

    [Jazor(Op.Import, "instance bool System.Threading.WaitHandle::WaitOne(System.TimeSpan)", DifferentialCase = Probe)]
    public static bool WaitInterval(Event handle, TimeSpan timeout) => WaitTimeout(handle, ThreadModule.Milliseconds(timeout));

    [Jazor(Op.Import, "instance bool System.Threading.WaitHandle::WaitOne(int32)", DifferentialCase = Probe)]
    public static bool WaitTimeout(Event handle, int millisecondsTimeout)
    {
        if (millisecondsTimeout < -1) throw new ArgumentOutOfRangeException("millisecondsTimeout");
        lock (handle.Gate)
        {
            handle.CheckOpen();
            if (handle.Signaled)
            {
                if (!handle.Manual) handle.Signaled = false;
                return true;
            }
            if (millisecondsTimeout == 0) return false;
            var waiter = new Waiter();
            if (handle.Last == null) handle.First = waiter;
            else handle.Last.Next = waiter;
            handle.Last = waiter;
            long deadline = Environment.TickCount64 + millisecondsTimeout;
            try
            {
                int remaining = millisecondsTimeout;
                while (!waiter.Granted)
                {
                    handle.CheckOpen();
                    if (remaining == 0) return false;
                    Monitor.Wait(handle.Gate, remaining);
                    if (millisecondsTimeout >= 0)
                    {
                        long left = deadline - Environment.TickCount64;
                        remaining = left > 0 ? (int)left : 0;
                    }
                }
                return true;
            }
            finally
            {
                if (!waiter.Granted) handle.Unlink(waiter);
            }
        }
    }

    [Jazor(Op.Import, "instance void System.Threading.WaitHandle::Close()", DifferentialCase = Probe)]
    [Jazor(Op.Import, "instance void System.Threading.WaitHandle::Dispose()", DifferentialCase = Probe)]
    public static void Close(Event handle) => handle.Dispose();
}
