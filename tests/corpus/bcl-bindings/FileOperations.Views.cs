using System.IO.MemoryMappedFiles;

public static partial class FileOperations
{
    public static unsafe string Views(int mode)
    {
        string path = Unique();
        try
        {
            byte[] data = new byte[mode == 10 ? 0 : 8200];
            if (data.Length > 0)
            {
                data[4099] = 21;
                data[4100] = 54;
            }
            File.WriteAllBytes(path, data);
            using var file = new FileStream(path, FileMode.Open,
                mode is 2 or 3 or 19 ? FileAccess.ReadWrite : FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var access = mode switch
            {
                2 or 3 or 19 => MemoryMappedFileAccess.ReadWrite,
                12 => MemoryMappedFileAccess.Write,
                _ => MemoryMappedFileAccess.Read
            };
            var viewAccess = mode switch
            {
                1 or 4 => MemoryMappedFileAccess.CopyOnWrite,
                2 or 3 or 14 => MemoryMappedFileAccess.ReadWrite,
                _ => MemoryMappedFileAccess.Read
            };
            long capacity = mode switch { 9 => -1, 11 => 1, 13 => 9000, 19 => 9000, _ => 0 };
            using var mapping = MemoryMappedFile.CreateFromFile(file, mode == 15 ? "" : null, capacity,
                access, HandleInheritability.None, leaveOpen: mode != 7);
            if (mode == 19) return file.Length.ToString();
            if (mode == 16) mapping.Dispose();
            long start = mode switch { 17 => -1, 18 => 9900, _ => 4099 };
            long length = mode switch { 20 => 0, 21 => -1, 22 => data.Length, _ => 7 };
            using var view = mapping.CreateViewAccessor(start, length, viewAccess);
            var handle = view.SafeMemoryMappedViewHandle;
            if (mode is 5 or 20)
                return view.CanRead + "/" + view.CanWrite + "/" + view.Capacity + "/" +
                    (handle.ByteLength >= (ulong)view.Capacity + (ulong)view.PointerOffset);
            if (mode == 6) { view.Write(0, (byte)99); return "unexpected"; }
            if (mode == 7) { mapping.Dispose(); return file.CanRead + "/" + view.ReadByte(0); }
            if (mode == 8) { view.Dispose(); return view.ReadByte(0).ToString(); }
            if (mode == 23) return view.ReadByte(7).ToString();
            if (mode == 24) { view.Dispose(); view.Flush(); return "unexpected"; }
            if (mode == 25) { mapping.Dispose(); return file.CanRead + "/" + view.ReadByte(0); }
            byte* first = null;
            byte* second = null;
            try
            {
                handle.AcquirePointer(ref first);
                handle.AcquirePointer(ref second);
                if (first != second || first == null) return "invalid";
                var bytes = new Span<byte>(first + view.PointerOffset, (int)view.Capacity);
                if (mode is 1 or 2) bytes[0] = 42;
                if (mode is 3 or 4) view.Write(0, (byte)83);
                if (mode == 26)
                {
                    view.Dispose();
                    return bytes[1] + "/" + handle.IsClosed;
                }
                view.Flush();
                return bytes[0] + "/" + bytes[1] + "/" + view.ReadByte(0) + "/" + File.ReadAllBytes(path)[4099];
            }
            finally
            {
                if (second != null) handle.ReleasePointer();
                if (first != null) handle.ReleasePointer();
            }
        }
        finally { File.Delete(path); }
    }
}
