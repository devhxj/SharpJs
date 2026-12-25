using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>Structural facts shared by the framework inventory and CIL lowering.</summary>
internal static class TypeShape
{
    public static bool IsDelegate(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
    {
        var parent = assembly.Metadata.GetTypeDefinition(handle).BaseType;
        return !parent.IsNil && TokenResolver.TypeOf(assembly, parent, formatter, Instantiation.Empty).Display
            is "System.MulticastDelegate" or "System.Delegate";
    }

    public static bool IsInlineArray(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
        => TryGetInlineArrayLength(assembly, handle, formatter, out _);

    public static bool TryGetInlineArrayLength(LoadedAssembly assembly, TypeDefinitionHandle handle,
        TypeNameFormatter formatter, out int length)
    {
        var attributes = assembly.Metadata.GetTypeDefinition(handle).GetCustomAttributes();
        foreach (var attribute in AttributeDecoder.Decode(assembly, attributes, formatter,
                     "System.Runtime.CompilerServices.InlineArrayAttribute"))
        {
            if (attribute is { ArgumentsComplete: true, Arguments: [int value] } && value > 0)
            {
                length = value;
                return true;
            }
        }
        length = 0;
        return false;
    }
}
