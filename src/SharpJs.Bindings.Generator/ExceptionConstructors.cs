using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Bindings.Generator;

/// <summary>Read only explicitly mapped, public constructors in the running CoreLib.</summary>
internal static class ExceptionConstructors
{
    internal sealed record Shape(string[] Types, string DefaultMessage, int Message, int Inner, int Parameter);

    public static IDictionary<string, Shape> Read(LoadedAssembly core, TypeNameFormatter formatter,
        IEnumerable<string> signatures)
    {
        var pending = signatures.ToHashSet(StringComparer.Ordinal);
        var result = new SortedDictionary<string, Shape>(StringComparer.Ordinal);
        var reader = core.Metadata;
        var module = typeof(Exception).Module;
        // 后续 ResolveMethod 使用当前进程的令牌空间，必须先确认扫描的是同一映像。
        if (BindingDeclarations.ModuleVersionId(core) != module.ModuleVersionId)
            throw new InvalidDataException("CoreLib metadata does not match the running framework.");
        foreach (var handle in reader.MethodDefinitions)
        {
            var method = reader.GetMethodDefinition(handle);
            if (!reader.StringComparer.Equals(method.Name, ".ctor") ||
                (method.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public) continue;
            var owner = core.TypeName(method.GetDeclaringType());
            var key = Naming.MethodSignatureText(method.DecodeSignature(formatter, Instantiation.Empty), owner + "::.ctor");
            if (!pending.Remove(key)) continue;
            if (module.ResolveMethod(MetadataTokens.GetToken(handle)) is not ConstructorInfo { DeclaringType: { } type } ctor ||
                type.Assembly != typeof(Exception).Assembly || !type.IsAssignableTo(typeof(Exception)) || type.IsAbstract)
                throw new InvalidDataException($"Expected a concrete CoreLib exception for {key}.");
            result.Add(key, Describe(ctor, type));
        }
        if (pending.Count != 0)
            throw new InvalidDataException($"Unknown exception constructors: {string.Join(", ", pending)}");
        return result;
    }

    private static Shape Describe(ConstructorInfo constructor, Type type)
    {
        var chain = new List<string>();
        for (var current = type; current != null; current = current.BaseType)
            chain.Add(current.FullName!);
        var parameters = constructor.GetParameters();
        var message = -1;
        var inner = -1;
        var parameter = -1;
        foreach (var p in parameters)
        {
            if (p.ParameterType == typeof(string) && p.Name == "message" && message < 0) message = p.Position;
            else if (p.ParameterType == typeof(Exception) && inner < 0) inner = p.Position;
            else if (p.ParameterType == typeof(string) && p.Name == "paramName" && parameter < 0) parameter = p.Position;
            else throw new InvalidDataException($"Unsupported exception parameter {p} on {type}.");
        }

        // A null message and a parameterless call need not yield the same text.
        // No user or producer assembly is loaded or executed by this probe.
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
            var sample = (Exception)constructor.Invoke(new object?[parameters.Length]);
            return new([.. chain], sample.Message, message, inner, parameter);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }
}
