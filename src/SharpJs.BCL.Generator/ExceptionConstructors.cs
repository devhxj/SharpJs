using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.BCL.Generator;

/// <summary>Read only explicitly mapped, public constructors in the running CoreLib.</summary>
internal static class ExceptionConstructors
{
    internal sealed record Shape(string[] Types, string? DefaultMessage, int Message, int Inner, int Parameter);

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
        // 只调用显式登记且已核实来源的 CoreLib 构造器。一次只给一个形参非空值，
        // 可区分同为 (string, string) 却次序相反的 ArgumentException 和 ArgumentNullException。
        // 参数名可被省略或重命名。不能用它推断运行时角色，也不能静默接受未知的消息加工。
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
            var values = new object?[parameters.Length];
            var sample = (Exception)constructor.Invoke(values);
            foreach (var p in parameters)
            {
                const string text = "SharpJs constructor argument";
                object value = p.ParameterType == typeof(string) ? text :
                    p.ParameterType == typeof(Exception) ? new Exception(text) :
                    throw new InvalidDataException($"Unsupported exception parameter {p} on {type}.");
                values[p.Position] = value;
                var probe = (Exception)constructor.Invoke(values);
                values[p.Position] = null;
                if (value is Exception && ReferenceEquals(probe.InnerException, value) && inner < 0)
                    inner = p.Position;
                else if (value is string && probe is ArgumentException { ParamName: text } && parameter < 0)
                    parameter = p.Position;
                else if (value is string && probe.Message == text && message < 0)
                    message = p.Position;
                else
                    throw new InvalidDataException($"Unsupported exception argument at position {p.Position} on {type}.");
            }
            return new([.. chain], sample.Message, message, inner, parameter);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }
}
