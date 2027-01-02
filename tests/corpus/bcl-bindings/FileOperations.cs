using SharpJs.Web;

[Chunk("file-operations.js")]
public static partial class FileOperations
{
    // CoreCLR 和 JS 各自在工作目录创建唯一的相对路径。不向比较结果泄露目录名。
    private static string Unique() => "sharpjs-io-" + Guid.NewGuid().ToString("N");

    public static string Files(int mode)
    {
        string root = Unique();
        Directory.CreateDirectory(root);
        string path = root + "/a";
        try
        {
            switch (mode)
            {
                case 0: return File.Exists(path) + "/" + File.Exists(root) + "/" + Directory.Exists(path);
                case 1:
                    byte[] original = [0, 1, 2, 254, 255];
                    File.WriteAllBytes(path, original);
                    original[1] = 99;
                    var copy = File.ReadAllBytes(path);
                    copy[2] = 100;
                    return Convert.ToBase64String(File.ReadAllBytes(root + "/./a"));
                case 2:
                    File.WriteAllBytes(path, new byte[] { 1, 2, 3, 4 }.AsSpan(1, 2));
                    return Convert.ToBase64String(File.ReadAllBytes(path)) + "/" + File.Exists(path + "/");
                case 3:
                    File.WriteAllText(path, "中\u0000文🐱");
                    return File.ReadAllText(path) + "/" + File.ReadAllBytes(path).Length;
                case 4:
                    File.WriteAllBytes(path, new byte[] { 255, 254, 65, 0, 45, 78 });
                    return File.ReadAllText(path);
                case 5: File.WriteAllText(path, null); return File.ReadAllBytes(path).Length.ToString();
                case 6: File.Delete(path); File.WriteAllText(path, "text"); File.Delete(path); return File.Exists(path).ToString();
                case 7: return File.ReadAllText(path);
                case 8: File.WriteAllText(path + "/sub", "x"); break;
                case 9: File.ReadAllBytes(root); break;
                case 10: File.Delete(root); break;
                case 11: return File.Exists(null) + "/" + File.Exists("") + "/" + File.Exists("\0");
                case 12: File.WriteAllBytes(path, (byte[])null!); break;
                case 13: File.ReadAllBytes(""); break;
                case 14: throw new UnauthorizedAccessException("test");
                case 15: throw new DirectoryNotFoundException("test");
            }
            return "unexpected";
        }
        finally { Directory.Delete(root, true); }
    }

    public static int Directories(int mode)
    {
        string root = Unique();
        string child = root + "/child";
        var folder = Directory.CreateDirectory(child);
        try
        {
            // Windows 文件系统不区分大小写且返回反斜线。此处用全不冲突的小写名称测通配符与递归，
            // 浏览器虚拟文件系统的大小写敏感行为由 Node 单元测试单独验证。
            File.WriteAllText(root + "/a.ttf", "a");
            File.WriteAllText(root + "/c.bin", "b");
            File.WriteAllText(root + "/none", "c");
            File.WriteAllText(child + "/b.ttf", "d");
            File.WriteAllText(child + "/file", "e");
            if (mode == 0) return folder.FullName == Path.GetFullPath(child) && Directory.Exists(child + "/") ? 1 : 0;
            if (mode == 1) { Directory.Delete(child); return 0; }
            if (mode == 2) { Directory.Delete(child, true); return Directory.Exists(child) || File.Exists(child + "/file") ? 0 : 1; }
            if (mode == 3) return Directory.Exists("\0") || Directory.Exists(null) || Directory.Exists("") ? 0 : 1;
            if (mode == 4) { Directory.CreateDirectory(root + "/a.ttf"); return 0; }
            var pattern = mode switch
            {
                5 => "*.ttf", 6 => "*.*", 7 => "?.ttf", 8 => "child/*", 9 => "a.*", 10 => "*.",
                11 => "a?.ttf", 12 => "not-found", 13 => null!, _ => "*"
            };
            int result = 0;
            foreach (string raw in Directory.EnumerateFiles(root, pattern, mode == 14 ? SearchOption.TopDirectoryOnly :
                mode == 15 ? (SearchOption)7 : SearchOption.AllDirectories))
            {
                string name = raw.Replace(Path.DirectorySeparatorChar, '/');
                result += name == root + "/a.ttf" ? 1 : name == root + "/c.bin" ? 2 :
                    name == root + "/none" ? 4 : name == child + "/b.ttf" ? 8 : name == child + "/file" ? 16 : 100;
            }
            return result;
        }
        finally { Directory.Delete(root, true); }
    }

    private static string ReadStream(Stream stream)
    {
        byte[] bytes = new byte[3];
        int count = stream.Read(bytes, 1, 2);
        return count + "/" + Convert.ToBase64String(bytes) + "/" + stream.Position + "/" + stream.Length;
    }

    public static string Streams(int mode)
    {
        string path = Unique();
        try
        {
            File.WriteAllBytes(path, new byte[] { 1, 2, 3, 4 });
            if (mode is 0 or 1)
            {
                using var source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                if (mode == 0) return ReadStream(source);
                source.WriteByte(1);
            }
            if (mode is 2 or 3 or 4)
            {
                using var append = new FileStream(path, FileMode.Append);
                if (mode == 3) append.Position = 1;
                if (mode == 4) append.SetLength(1);
                append.WriteByte(6);
                return append.Position + "/" + append.CanRead + "/" + append.CanWrite;
            }
            if (mode == 5)
            {
                using var reader = new FileStream(path, FileMode.Open, FileAccess.Read);
                reader.Seek(-2, SeekOrigin.End);
                using var copy = new MemoryStream();
                reader.CopyTo(copy);
                return Convert.ToBase64String(copy.ToArray());
            }
            using var file = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
            switch (mode)
            {
                case 6:
                    file.Position = 6;
                    file.Write(new byte[] { 3, 5, 7 }, 1, 2);
                    file.Flush();
                    file.Seek(-4, SeekOrigin.Current);
                    return ReadStream(file);
                case 7:
                    file.Position = 3;
                    file.SetLength(2);
                    return file.Length + "/" + file.Position;
                case 8: file.Dispose(); return file.CanRead + "/" + file.CanWrite + "/" + file.CanSeek;
                case 9: file.Dispose(); return file.Length.ToString();
                case 10: file.Seek(-1, SeekOrigin.Begin); break;
                case 11: file.Position = -4; break;
                case 12: return file.Read(new byte[1], 0, 2).ToString();
                case 13:
                    var handle = file.SafeFileHandle;
                    RandomAccess.Write(handle, new byte[] { 8, 9 }, 1);
                    return ReferenceEquals(handle, file.SafeFileHandle) + "/" + ReadStream(file);
                case 14: return file.Name == Path.GetFullPath(path) ? "yes" : "no";
                case 15:
                    using (var other = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        file.Write(new byte[] { 8, 7 }.AsSpan());
                        file.Flush();
                        return ReadStream(other);
                    }
                case 16:
                    using (var other = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
                        return "unexpected";
                case 17:
                    byte[] exact = new byte[4];
                    file.ReadExactly(exact);
                    return Convert.ToBase64String(exact) + "/" + file.ReadByte();
            }
            return "unexpected";
        }
        finally { File.Delete(path); }
    }

    public static string Random(int mode)
    {
        string path = Unique();
        try
        {
            File.WriteAllBytes(path, new byte[] { 10, 20, 30, 40, 50 });
            using var handle = File.OpenHandle(path, FileMode.Open, FileAccess.ReadWrite,
                FileShare.ReadWrite | FileShare.Delete, FileOptions.RandomAccess);
            byte[] read = [1, 2, 3, 4, 5];
            switch (mode)
            {
                case 0:
                    int got = RandomAccess.Read(handle, read.AsSpan(1, 3), 3);
                    return got + "/" + Convert.ToBase64String(read) + "/" + RandomAccess.GetLength(handle);
                case 1: return RandomAccess.Read(handle, read, 77).ToString();
                case 2: RandomAccess.Write(handle, read.AsSpan(1, 2), 7); break;
                case 3: RandomAccess.SetLength(handle, 2); RandomAccess.SetLength(handle, 5); break;
                case 4: handle.Dispose(); handle.Close(); return handle.IsClosed.ToString();
                case 5: handle.Dispose(); return RandomAccess.GetLength(handle).ToString();
                case 6: return RandomAccess.Read(handle, read, -1).ToString();
                case 7: RandomAccess.SetLength(handle, -1); break;
                case 8: return RandomAccess.GetLength(null!).ToString();
                case 9:
                    File.Delete(path);
                    File.WriteAllText(path, "new");
                    return RandomAccess.GetLength(handle) + "/" + File.ReadAllText(path);
                case 10:
                    using (var other = File.OpenHandle(path, FileMode.CreateNew, FileAccess.Write)) return "unexpected";
                case 11:
                    using (var other = File.OpenHandle(path, FileMode.Create, FileAccess.Read)) return "unexpected";
                case 12:
                    using (var other = File.OpenHandle(path, (FileMode)19)) return "unexpected";
                case 13:
                    using (var other = File.OpenHandle(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite, FileOptions.None, -1)) return "unexpected";
                case 14:
                    using (var other = File.OpenHandle(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite, FileOptions.None, 32)) return "unexpected";
            }
            handle.Dispose();
            return Convert.ToBase64String(File.ReadAllBytes(path));
        }
        finally { File.Delete(path); }
    }
}
