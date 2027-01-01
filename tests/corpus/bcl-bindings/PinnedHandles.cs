using System.Runtime.InteropServices;
using SharpJs.Web;

[Chunk("pinned-handles.js")]
public static unsafe class PinnedHandles
{
    private static GCHandle Pin(Array value) => GCHandle.Alloc(value, GCHandleType.Pinned);

    private static int ThroughPointer(GCHandle pin)
    {
        var target = (int*)pin.AddrOfPinnedObject();
        target[1] += target[0];
        return target[1];
    }

    public static int Lifetime(int mode)
    {
        if (mode == 0) return (int)default(GCHandle).AddrOfPinnedObject();
        if (mode == 1) return GCHandle.FromIntPtr(0).IsAllocated ? 1 : -1;
        if (mode == 2) return Pin(new object[1]).IsAllocated ? 1 : -1;
        if (mode == 3) return GCHandle.Alloc(null, (GCHandleType)100).IsAllocated ? 1 : -1;
        if (mode == 4)
        {
            var released = GCHandle.Alloc(new object());
            released.Free();
            released.Free();
            return -1;
        }
        if (mode is 5 or 6 or 7 or 8)
        {
            object a = new object(), b = new object();
            var handle = GCHandle.Alloc(a, mode == 7 ? GCHandleType.Weak :
                mode == 8 ? GCHandleType.WeakTrackResurrection : GCHandleType.Normal);
            try
            {
                if (mode == 5) return (int)handle.AddrOfPinnedObject();
                var copy = (GCHandle)(nint)handle;
                if (handle != copy || handle.Target != a) return -1;
                handle.Target = b;
                if (copy.Target != b) return -2;
                copy.Target = null;
                return handle.Target == null && copy.IsAllocated ? 1 : -3;
            }
            finally { handle.Free(); }
        }
        if (mode == 9 || mode == 10)
        {
            var handle = GCHandle.Alloc(null, GCHandleType.Pinned);
            try
            {
                if (handle.AddrOfPinnedObject() != 0) return -1;
                handle.Target = mode == 9 ? new byte[0] : new object[0];
                return handle.AddrOfPinnedObject() != 0 ? 1 : -2;
            }
            finally { handle.Free(); }
        }
        int[] data = [4, 8, 12];
        if (mode == 11)
        {
            GCHandle saved;
            fixed (int* outer = data)
            {
                saved = Pin(data);
                if ((int*)saved.AddrOfPinnedObject() != outer) return -1;
            }
            int result = ThroughPointer(saved);
            saved.Free();
            return saved.IsAllocated ? -2 : result + data[1];
        }
        if (mode == 12)
        {
            var pin = Pin(data);
            fixed (int* inner = &data[1])
            {
                if ((int*)pin.AddrOfPinnedObject() + 1 != inner) return -1;
                pin.Free();
                *inner = 21;
            }
            return data[1];
        }
        var first = Pin(data);
        var held = new List<GCHandle> { Pin(data) };
        var second = held[0];
        bool same = first.AddrOfPinnedObject() == second.AddrOfPinnedObject();
        first.Free();
        try
        {
            if (!same) return -1;
            if (mode == 13) return ThroughPointer(second) + data[1];
            if (mode == 14) second.Target = new int[] { 10, 13 };
            if (mode == 15) second.Target = null;
            if (mode == 16) second.Target = new string[0];
            return second.Target == null ? (second.AddrOfPinnedObject() == 0 ? 1 : -2)
                : ThroughPointer(second) + data[1];
        }
        finally { second.Free(); }
    }

    public static int Storage(int mode)
    {
        if (mode == 0)
        {
            const string text = "A\uD800B";
            var pinned = GCHandle.Alloc(text, GCHandleType.Pinned);
            try
            {
                char* chars = (char*)pinned.AddrOfPinnedObject();
                return chars[0] + chars[1] + chars[2] + chars[3];
            }
            finally { pinned.Free(); }
        }
        if (mode == 1)
        {
            long[] values = [1L, 0x100000002L];
            var pinned = Pin(values);
            try
            {
                var ints = (int*)pinned.AddrOfPinnedObject();
                ints[2] = ints[3] + 5;
                values[0] = 50;
                return ints[0] + (int)(values[1] >> 32) + (int)values[1];
            }
            finally { pinned.Free(); }
        }
        bool[] flags = [false, false, true];
        var pin = Pin(flags);
        try
        {
            var bytes = (byte*)pin.AddrOfPinnedObject();
            flags[0] = true;
            bytes[1] = bytes[2];
            return bytes[0] + (flags[1] ? 13 : -1);
        }
        finally { pin.Free(); }
    }
}
