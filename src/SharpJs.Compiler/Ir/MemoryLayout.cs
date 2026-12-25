using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Ir;

// Managed sizeof on the 64-bit target. Marshal.SizeOf would use interop
// widths (notably four bytes for bool) and load the input assembly.
internal readonly record struct MemoryLayout(int Size, int Alignment)
{
    private static readonly Dictionary<string, int> Widths = new(StringComparer.Ordinal)
    {
        ["System.Boolean"] = 1, ["System.Byte"] = 1, ["System.SByte"] = 1,
        ["System.Char"] = 2, ["System.Int16"] = 2, ["System.UInt16"] = 2,
        ["System.Int32"] = 4, ["System.UInt32"] = 4, ["System.Single"] = 4,
        ["System.Int64"] = 8, ["System.UInt64"] = 8, ["System.Double"] = 8,
        ["System.IntPtr"] = 8, ["System.UIntPtr"] = 8
    };

    internal static int ElementSize(string tag) => Widths.GetValueOrDefault(tag);

    internal static MemoryLayout? Resolve(AssemblySet set, LoadedAssembly owner, TypeInfo type,
        TypeNameFormatter formatter, int depth = 0)
    {
        var width = ElementSize(TypePlan.RuntimeTypeTag(type));
        if (width != 0) return new(width, width);
        if (type.Display.EndsWith('*') || type.Display.EndsWith('&') || type.Display.EndsWith(']')) return new(8, 8);
        if (depth >= 64 || !TypePlan.TryResolve(set, owner, type, out var assembly, out var handle)) return null;
        if (!TypePlan.IsValueTypeDefinition(set, assembly, handle, formatter)) return new(8, 8);
        var definition = assembly.Metadata.GetTypeDefinition(handle);
        var kind = definition.Attributes & TypeAttributes.LayoutMask;
        if (kind == TypeAttributes.AutoLayout && TypePlan.EnumStorage(set, type, formatter) == null) return null;
        var layout = definition.GetLayout();
        int pack = layout.PackingSize == 0 ? 8 : layout.PackingSize;
        int size = 0, alignment = 1;
        foreach (var fieldHandle in definition.GetFields())
        {
            var field = assembly.Metadata.GetFieldDefinition(fieldHandle);
            if ((field.Attributes & FieldAttributes.Static) != 0) continue;
            var fieldType = field.DecodeSignature(formatter, new Instantiation(type.Args, []));
            if (Resolve(set, assembly, fieldType, formatter, depth + 1) is not { } member) return null;
            int boundary = Math.Min(pack, member.Alignment);
            alignment = Math.Max(alignment, boundary);
            long offset = kind == TypeAttributes.ExplicitLayout ? field.GetOffset() : Align(size, boundary);
            if (offset < 0 || offset + member.Size > int.MaxValue) return null;
            size = Math.Max(size, (int)offset + member.Size);
        }
        long total = layout.Size > 0 ? Math.Max(layout.Size, size) : Align(size, alignment);
        if (TypeShape.TryGetInlineArrayLength(assembly, handle, formatter, out var length))
            total *= length;
        return total <= int.MaxValue ? new((int)Math.Max(1, total), alignment) : null;
    }

    private static long Align(int offset, int boundary) => ((long)offset + boundary - 1) / boundary * boundary;
}
