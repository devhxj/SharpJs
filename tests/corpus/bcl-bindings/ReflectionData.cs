using System.Reflection;
using SharpJs.Web;

[Chunk("reflection-data.js")]
public static class ReflectionData
{
    private sealed class Outer<T>
    {
        internal sealed class Inner<U>;
        internal sealed class Leaf;
    }

    private static string Generic(Type type) => type.IsGenericType
        ? (type.IsGenericTypeDefinition ? "open/" : "closed/") + type.GetGenericTypeDefinition().FullName
        : "other/" + type.FullName;

    public static string Describe(int mode)
    {
        if (mode == 0) return typeof(ReflectionData).FullName!;
        if (mode == 1) return typeof(Dictionary<string, List<int[]>>).FullName!;
        if (mode == 2) return typeof(Outer<int>.Inner<long>).AssemblyQualifiedName!;
        if (mode == 3) return typeof(Outer<int>.Leaf).Namespace ?? "(global)";
        if (mode == 4) return typeof(int).Assembly.GetName().Name!;
        if (mode == 5) return typeof(Uri).Assembly.FullName!;
        if (mode == 6) return typeof(int[]).AssemblyQualifiedName!;
        if (mode == 7) return Generic(typeof(Outer<>.Inner<>));
        if (mode == 8) return Generic(typeof(Outer<bool>.Inner<string>));
        if (mode == 9) return Generic(typeof(int));
        if (mode == 10) return Generic(typeof(List<int>[]));
        if (mode == 11) return typeof(string).GetGenericTypeDefinition().Name;
        if (mode == 12) return Generic(new Outer<long>.Leaf().GetType());
        if (mode == 13) return typeof(KeyValuePair<int, int>).GetGenericTypeDefinition().IsValueType ? "value" : "ref";
        if (mode == 14) return typeof(List<int>).GetGenericTypeDefinition() == typeof(List<>) ? "same" : "different";
        if (mode == 15) return typeof(int[,][]).Namespace!;
        if (mode == 16) return Assembly.GetEntryAssembly()!.GetName().Name!.Length > 0 ? "entry" : "missing";
        if (mode == 17) return ReferenceEquals(typeof(object).Assembly, typeof(int).Assembly) ? "same" : "different";
        if (mode == 18) return ((Type)null!).FullName!;
        var assembly = typeof(ReflectionData).Assembly;
        if (mode == 19) return ReferenceEquals(assembly.GetName(), assembly.GetName()) ? "same" : "different";
        return assembly.GetName().FullName!;
    }

    private sealed class WriteOnly : MemoryStream
    {
        public override bool CanRead => false;
    }

    public static int Copy(int mode)
    {
        using var source = new WriteOnly();
        using var output = new MemoryStream();
        source.CopyTo(output, mode);
        return (int)output.Length;
    }

    public static string Open(int mode)
    {
        var assembly = typeof(ReflectionData).Assembly;
        if (mode == 0)
        {
            var names = assembly.GetManifestResourceNames();
            names[0] = "broken";
            return string.Join("|", assembly.GetManifestResourceNames());
        }
        string? key = mode switch
        {
            1 => "tests.Payload.txt",
            2 => "__proto__",
            3 => "constructor",
            4 => null,
            5 => "",
            _ => "Tests.Payload.txt"
        };
        using var stream = assembly.GetManifestResourceStream(key!);
        if (stream == null) return "missing";
        if (mode == 6) stream.WriteByte(1);
        if (mode == 7)
        {
            using var other = assembly.GetManifestResourceStream(key!)!;
            stream.Position = 1;
            return stream.ReadByte() + "/" + other.ReadByte() + "/" + stream.Position;
        }
        if (mode == 8)
        {
            using var output = new MemoryStream();
            stream.CopyTo(output);
            return Convert.ToBase64String(output.ToArray());
        }
        return stream.Length + "/" + stream.CanRead + "/" + stream.CanSeek + "/" + stream.CanWrite;
    }
}
