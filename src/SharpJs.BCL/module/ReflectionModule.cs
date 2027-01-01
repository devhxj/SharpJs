using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>静态闭包内的反射信息。身份来自真实的运行时标签和程序集清单，不能依赖 JS 构造器名。</summary>
[Jazor(Op.Allowed, "System.Reflection.Assembly")]
[Jazor(Op.Allowed, "System.Reflection.AssemblyName")]
[Chunk("bcl/ReflectionModule.js")]
internal static class ReflectionModule
{
    private const string Names = "ReflectionData.Describe";
    private const string Resources = "ReflectionData.Open";

    [Snippet("(__arg1)[__arg2]")]
    private static extern ReflectedType? Lookup(ReflectionTypes types, string tag);

    private static ReflectedType Describe(object? type, ReflectionTypes types)
    {
        var tag = RuntimeModule.RuntimeTypeToken(type);
        return Lookup(types, tag) ?? throw new NotSupportedException("No reflection metadata for " + tag);
    }

    [Jazor(Op.Import, "instance string System.Type::get_FullName()", Context = ImportContext.Metadata, DifferentialCase = Names)]
    public static string FullName(object? type, ReflectionTypes types) => Describe(type, types).FullName;

    [Jazor(Op.Import, "instance string System.Type::get_Namespace()", Context = ImportContext.Metadata, DifferentialCase = Names)]
    public static string? Namespace(object? type, ReflectionTypes types) => Describe(type, types).Namespace ?? null;

    [Jazor(Op.Import, "instance string System.Type::get_AssemblyQualifiedName()", Context = ImportContext.Metadata, DifferentialCase = Names)]
    public static string QualifiedName(object? type, ReflectionTypes types)
    {
        var info = Describe(type, types);
        return info.FullName + ", " + info.Assembly.FullName;
    }

    [Jazor(Op.Import, "instance bool System.Type::get_IsGenericType()", Context = ImportContext.Metadata, DifferentialCase = Names)]
    public static bool Generic(object? type, ReflectionTypes types) => Describe(type, types).Definition != null;

    [Jazor(Op.Import, "instance bool System.Type::get_IsGenericTypeDefinition()", Context = ImportContext.Metadata, DifferentialCase = Names)]
    public static bool Open(object? type, ReflectionTypes types) =>
        Describe(type, types).Definition == RuntimeModule.RuntimeTypeToken(type);

    [Jazor(Op.Import, "instance System.Type System.Type::GetGenericTypeDefinition()", Context = ImportContext.Metadata, DifferentialCase = Names)]
    public static object Definition(object? type, ReflectionTypes types)
    {
        var info = Describe(type, types);
        if (info.Definition == null) throw new InvalidOperationException(FrameworkResources.InvalidOperation_NotGenericType);
        return RuntimeModule.TypeToken(info.Definition, info.ValueType ? 1 : 0, 0);
    }

    private static AssemblyIdentity Assembly(AssemblyIdentity identity)
    {
        MetadataModule.TagResult(identity, "System.Reflection.RuntimeAssembly|System.Reflection.Assembly|System.Object");
        return identity;
    }

    [Jazor(Op.Import, "instance System.Reflection.Assembly System.Type::get_Assembly()", Context = ImportContext.Metadata, DifferentialCase = Names)]
    public static AssemblyIdentity DeclaringAssembly(object? type, ReflectionTypes types) => Assembly(Describe(type, types).Assembly);

    [Jazor(Op.Import, "System.Reflection.Assembly System.Reflection.Assembly::GetEntryAssembly()", Context = ImportContext.Metadata, DifferentialCase = Names)]
    public static AssemblyIdentity Entry(AssemblyIdentity entry) => Assembly(entry);

    [Jazor(Op.Import, "instance string System.Reflection.Assembly::get_FullName()", DifferentialCase = Names)]
    public static string AssemblyFullName(AssemblyIdentity assembly) => assembly.FullName;

    [Jazor(Op.Import, "instance System.Reflection.AssemblyName System.Reflection.Assembly::GetName()", DifferentialCase = Names)]
    public static AssemblyIdentity GetName(AssemblyIdentity assembly)
    {
        // AssemblyName 是可变快照，连续两次查询不能返回同一个对象或污染驻留的程序集。
        var result = new AssemblyIdentity { Name = assembly.Name, FullName = assembly.FullName };
        MetadataModule.TagResult(result, "System.Reflection.AssemblyName|System.ICloneable|System.Object");
        return result;
    }

    [Jazor(Op.Import, "instance string System.Reflection.AssemblyName::get_Name()", DifferentialCase = Names)]
    public static string Name(AssemblyIdentity name) => name.Name;

    [Jazor(Op.Import, "instance string System.Reflection.AssemblyName::get_FullName()", DifferentialCase = Names)]
    public static string Identity(AssemblyIdentity name) => name.FullName;

    [Snippet("(__arg1)[__arg2]")]
    private static extern Array<EmbeddedResource>? Manifest(ManifestResources resources, string assembly);

    [Jazor(Op.Import, "instance string[] System.Reflection.Assembly::GetManifestResourceNames()", Context = ImportContext.Metadata, DifferentialCase = Resources)]
    public static string[] ResourceNames(AssemblyIdentity assembly, ManifestResources resources)
    {
        var manifest = Manifest(resources, assembly.Name);
        if (manifest == null) return System.Array.Empty<string>();
        var result = new string[JsRuntime.Length(manifest)];
        for (int i = 0; i < result.Length; i++) result[i] = manifest[i].Name;
        return result;
    }

    [Jazor(Op.Import, "instance System.IO.Stream System.Reflection.Assembly::GetManifestResourceStream(string)", Context = ImportContext.Metadata, DifferentialCase = Resources)]
    public static Stream? Stream(AssemblyIdentity assembly, string? name, ManifestResources resources)
    {
        if (assembly == null) throw new NullReferenceException();
        if (name == null) throw new ArgumentNullException("name");
        if (name.Length == 0) throw new ArgumentException(FrameworkResources.Argument_EmptyName, "name");
        var manifest = Manifest(resources, assembly.Name);
        if (manifest != null)
        {
            for (int i = 0; i < JsRuntime.Length(manifest); i++)
            {
                var item = manifest[i];
                if (item.Name == name) return new MemoryStream(ConvertModule.FromBase64String(item.Data), writable: false);
            }
        }
        return null;
    }
}
