using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;

namespace SharpJs.WebIDL.Generator;

/// <summary>为 WebIDL 映射器和发射器提供宿主类型、命名冲突和缓冲区转换规则。</summary>
/// <remarks>
/// <see cref="HostTypes"/> 的声明顺序决定缓冲区联合类型的隐式转换顺序。
/// 别名目标按需带命名空间，生成的内联签名仍使用短名。
/// </remarks>
internal static class WebIdlTypeCatalog
{
    private static readonly WebIdlHostTypeDescriptor[] HostTypes =
    [
        // WebIDL 的 long long 在 ECMAScript 中使用 Number，直接映射 C# long 会误用 BigInt。
        new("Number", "SharpJs.Web.Number", IdlNames: ["long long", "unsigned long long"], IsNonConst: true),
        new("BigInt", "SharpJs.Web.BigInt", IdlNames: ["bigint"], IsNonConst: true),

        // SharedArrayBuffer 和类型化数组在签名中使用短名，无需额外的全限定别名。
        new("ArrayBuffer", "SharpJs.Web.ArrayBuffer"),
        new("SharedArrayBuffer"),
        new("IBufferSource", "SharpJs.Web.IBufferSource", IdlNames: ["BufferSource"],
            ForwardingPrefixes: ["ArrayBuffer"], IncludeArrayBufferViews: true),
        new("IAllowSharedBufferSource", "SharpJs.Web.IAllowSharedBufferSource",
            IdlNames: ["AllowSharedBufferSource"],
            ForwardingPrefixes: ["ArrayBuffer", "SharedArrayBuffer"], IncludeArrayBufferViews: true),
        new("IArrayBufferView", "SharpJs.Web.IArrayBufferView", IdlNames: ["ArrayBufferView"],
            IncludeArrayBufferViews: true),
        new("DataView", IsArrayBufferView: true),
        new("Uint8Array", IsArrayBufferView: true),
        new("Uint8ClampedArray", IsArrayBufferView: true),
        new("Int8Array", IsArrayBufferView: true),
        new("Int16Array", IsArrayBufferView: true),
        new("Uint16Array", IsArrayBufferView: true),
        new("Int32Array", IsArrayBufferView: true),
        new("Uint32Array", IsArrayBufferView: true),
        new("Float16Array", IsArrayBufferView: true),
        new("Float32Array", IsArrayBufferView: true),
        new("Float64Array", IsArrayBufferView: true),
        new("BigInt64Array", IsArrayBufferView: true),
        new("BigUint64Array", IsArrayBufferView: true),

        // 限定宿主别名的命名空间，防止子命名空间的 typedef 改变绑定目标。
        new("ReadableStream", "SharpJs.Web.ReadableStream"),
        new("ImageBitmap", "SharpJs.Web.ImageBitmap"),
        new("ImageData", "SharpJs.Web.ImageData"),
        new("HTMLImageElement", "SharpJs.Web.HTMLImageElement"),
        new("HTMLVideoElement", "SharpJs.Web.HTMLVideoElement"),
        new("VideoFrame", "SharpJs.Web.VideoFrame"),
        new("HTMLCanvasElement", "SharpJs.Web.HTMLCanvasElement"),
        new("OffscreenCanvas", "SharpJs.Web.OffscreenCanvas"),
        new("GPUCanvasContext", "SharpJs.Web.GPUBufferUsage.GPUCanvasContext"),
    ];

    private static readonly Dictionary<string, string> PrimitiveTypeNames = new(StringComparer.Ordinal)
    {
        ["DOMString"] = "string",
        ["USVString"] = "string",
        ["CSSOMString"] = "string",
        ["HTMLString"] = "string",
        ["ScriptString"] = "string",
        ["ScriptURLString"] = "string",
        // ByteString 用于 HTTP 方法和标头，须保留文本语义。
        ["ByteString"] = "string",
        ["boolean"] = "bool",
        ["byte"] = "sbyte",
        ["octet"] = "byte",
        ["short"] = "short",
        ["unsigned short"] = "ushort",
        ["long"] = "int",
        ["unsigned long"] = "uint",
        ["float"] = "float",
        ["unrestricted float"] = "float",
        ["double"] = "double",
        ["unrestricted double"] = "double",
        ["DOMHighResTimeStamp"] = "double",
        ["any"] = "object",
        ["object"] = "object",
        ["void"] = "void",
        ["Function"] = "Delegate",
        ["VoidFunction"] = "Action",
    };

    private static readonly Dictionary<string, string> BclQualifiedTypeNames = new(StringComparer.Ordinal)
    {
        ["Delegate"] = "System.Delegate",
        // WebCrypto 的 BigInteger typedef 优先。此处仅为尚未注册的名称提供 BCL 映射。
        ["BigInteger"] = "System.Numerics.BigInteger",
    };

    private static readonly HashSet<string> OptionalPrimitiveTypeNames =
    [
        "int", "float", "double", "bool", "long",
        "short", "ushort", "uint", "ulong", "byte", "sbyte",
    ];

    // 已发布的联合类型保留 AsFile，其他消歧名称的访问器保留 Ref 后缀。
    private static readonly IReadOnlyDictionary<string, WebIdlTypeNameProjection> TypeNameProjections =
        new Dictionary<string, WebIdlTypeNameProjection>(StringComparer.Ordinal)
        {
            ["File"] = new("FileRef", UnionAccessorName: "File"),
            ["Document"] = new("DocumentRef"),
            ["Window"] = new("WindowRef"),
            ["History"] = new("HistoryRef"),
            ["Event"] = new("EventRef"),
            ["Location"] = new("LocationRef"),
        };

    // Global 在 System.Console 上声明扩展。生成同名 Web 类型会遮蔽扩展的接收类型。
    private static readonly HashSet<string> AuthoredHostDeclarations = ["Console"];

    private static readonly IReadOnlyDictionary<string, WebIdlHostTypeDescriptor> HostTypesByName =
        HostTypes.ToDictionary(static type => type.Name, StringComparer.Ordinal);

    private static readonly IReadOnlyDictionary<string, WebIdlHostTypeDescriptor> HostTypesByQualifiedName =
        HostTypes
            .Where(static type => type.QualifiedName is not null)
            .ToDictionary(static type => type.QualifiedName!, StringComparer.Ordinal);

    private static readonly string[] ArrayBufferViewNames = HostTypes
        .Where(static type => type.IsArrayBufferView)
        .Select(static type => type.Name)
        .ToArray();

    private static readonly IReadOnlyDictionary<string, string> IdlTypeNames = BuildIdlTypeNames();
    private static readonly IReadOnlyDictionary<string, string> QualifiedTypeNames = BuildQualifiedTypeNames();
    private static readonly IReadOnlyDictionary<string, string> UnionAccessorTypeNames = TypeNameProjections.Values
        .Where(static projection => projection.UnionAccessorName is not null)
        .ToDictionary(
            static projection => projection.CSharpName,
            static projection => projection.UnionAccessorName!,
            StringComparer.Ordinal);

    public static bool TryGetIdlTypeName(string idlName, out string inlineName)
    {
        if (IdlTypeNames.TryGetValue(idlName, out var resolved))
        {
            inlineName = resolved;
            return true;
        }

        inlineName = string.Empty;
        return false;
    }

    public static bool TryGetQualifiedTypeName(string inlineName, out string qualifiedName)
    {
        if (QualifiedTypeNames.TryGetValue(inlineName, out var resolved))
        {
            qualifiedName = resolved;
            return true;
        }

        qualifiedName = string.Empty;
        return false;
    }

    public static bool IsOptionalPrimitive(string typeName) => OptionalPrimitiveTypeNames.Contains(typeName);

    /// <summary>手写缓冲区及视图没有 WebIDL 构造器声明。与隐式转换共用同一份可接受类型清单。</summary>
    public static string? BufferGuard(string typeName)
    {
        if (!HostTypesByName.TryGetValue(typeName, out var host)) return null;
        if (host.IncludeArrayBufferViews)
        {
            var checks = new List<string> { "ArrayBuffer.isView(__arg1)" };
            foreach (var ctor in host.ForwardingPrefixes ?? [])
                checks.Add($"(typeof {ctor} === 'function' && __arg1 instanceof {ctor})");
            return "(" + string.Join(" || ", checks) + ")";
        }
        return host.IsArrayBufferView || typeName is "ArrayBuffer" or "SharedArrayBuffer"
            ? $"typeof {typeName} === 'function' && __arg1 instanceof {typeName}" : null;
    }

    /// <summary>WebIDL 序列接受普通 JS 数组，也接受相同元素存储的托管向量。可空元素仍由普通数组承载。</summary>
    public static string SequenceGuard(string element)
    {
        var code = element switch
        {
            "byte" => PrimitiveTypeCode.Byte,
            "sbyte" => PrimitiveTypeCode.SByte,
            "short" => PrimitiveTypeCode.Int16,
            "ushort" => PrimitiveTypeCode.UInt16,
            "int" => PrimitiveTypeCode.Int32,
            "uint" => PrimitiveTypeCode.UInt32,
            "long" => PrimitiveTypeCode.Int64,
            "ulong" => PrimitiveTypeCode.UInt64,
            "float" => PrimitiveTypeCode.Single,
            "double" => PrimitiveTypeCode.Double,
            _ => default
        };
        const string array = "Array.isArray(__arg1)";
        var typed = PrimitiveStorage.FromCode(code).TypedArray;
        return typed == null ? array : $"({array} || ({BufferGuard(typed)}))";
    }

    /// <summary>字典没有专有构造器。排除普通数组、所有视图和共享及非共享缓冲区。</summary>
    public static string DictionaryGuard { get; } =
        $"__arg1 != null && typeof __arg1 === 'object' && !Array.isArray(__arg1) && !{BufferGuard("IAllowSharedBufferSource")}";

    public static bool IsNonConstHostTypeName(string typeName)
        => (HostTypesByName.TryGetValue(typeName, out var hostType) && hostType.IsNonConst)
           || (HostTypesByQualifiedName.TryGetValue(typeName, out var qualifiedHostType) && qualifiedHostType.IsNonConst);

    public static IReadOnlyList<string> GetForwardingImplicitConversionTypes(string typeName)
    {
        if (!HostTypesByName.TryGetValue(typeName, out var hostType)
            || (!hostType.IncludeArrayBufferViews && hostType.ForwardingPrefixes is null))
        {
            return [];
        }

        if (hostType.ForwardingPrefixes is null)
        {
            return ArrayBufferViewNames;
        }

        var conversions = new List<string>(hostType.ForwardingPrefixes);
        if (hostType.IncludeArrayBufferViews)
        {
            conversions.AddRange(ArrayBufferViewNames);
        }

        return conversions;
    }

    public static string ProjectTypeName(string pascalName)
        => TypeNameProjections.TryGetValue(pascalName, out var projection)
            ? projection.CSharpName
            : pascalName;

    public static string GetUnionAccessorTypeName(string projectedTypeName)
        => UnionAccessorTypeNames.TryGetValue(projectedTypeName, out var accessorName) ? accessorName : projectedTypeName;

    public static bool IsAuthoredHostDeclaration(string projectedName)
        => AuthoredHostDeclarations.Contains(projectedName);

    private static IReadOnlyDictionary<string, string> BuildIdlTypeNames()
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in PrimitiveTypeNames) result[pair.Key] = pair.Value;

        foreach (var hostType in HostTypes)
        {
            if (hostType.IdlNames is null) continue;
            foreach (var idlName in hostType.IdlNames) result[idlName] = hostType.Name;
        }

        return result;
    }

    private static IReadOnlyDictionary<string, string> BuildQualifiedTypeNames()
    {
        var result = new Dictionary<string, string>(BclQualifiedTypeNames, StringComparer.Ordinal);
        foreach (var hostType in HostTypes)
        {
            if (hostType.QualifiedName is not null) result[hostType.Name] = hostType.QualifiedName;
        }

        return result;
    }

    private sealed record WebIdlHostTypeDescriptor(
        string Name,
        string? QualifiedName = null,
        IReadOnlyList<string>? IdlNames = null,
        bool IsNonConst = false,
        bool IsArrayBufferView = false,
        IReadOnlyList<string>? ForwardingPrefixes = null,
        bool IncludeArrayBufferViews = false);

    private sealed record WebIdlTypeNameProjection(
        string CSharpName,
        string? UnionAccessorName = null);
}
