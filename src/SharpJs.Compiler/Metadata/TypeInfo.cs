using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Text;

namespace SharpJs.Compiler.Metadata;

/// <summary>签名中类型的来源。句柄必须在产生它的元数据映像内解释。</summary>
public enum TypeSource
{
    /// <summary>Not a named type: primitive, array, pointer, by-ref, function pointer.</summary>
    Other,

    /// <summary>A TypeDef row; <see cref="TypeInfo.Handle"/> is a <see cref="TypeDefinitionHandle"/> valid in <see cref="TypeInfo.Owner"/>.</summary>
    Definition,

    /// <summary>A TypeRef row; <see cref="TypeInfo.Handle"/> is a <see cref="TypeReferenceHandle"/> valid in <see cref="TypeInfo.Owner"/>.</summary>
    Reference,

    /// <summary>An open generic parameter of the declaring type (!n).</summary>
    GenericParameter,

    /// <summary>An open generic parameter of the method (!!n).</summary>
    GenericMethodParameter,
}

/// <summary>同一映像中的方法签名缓存键。参数按顺序比较，不能用 ImmutableArray 的存储身份。</summary>
/// <remarks>保留调用约定和可变参数分界。跨映像查找成员时还要解析类型转发和原语的等价表示。</remarks>
internal readonly record struct SignatureIdentity(MethodSignature<TypeInfo> Value)
{
    public bool Equals(SignatureIdentity other) =>
        Value.Header == other.Value.Header && Value.GenericParameterCount == other.Value.GenericParameterCount &&
        Value.RequiredParameterCount == other.Value.RequiredParameterCount && Value.ReturnType == other.Value.ReturnType &&
        Value.ParameterTypes.AsSpan().SequenceEqual(other.Value.ParameterTypes.AsSpan());

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Value.Header);
        hash.Add(Value.GenericParameterCount);
        hash.Add(Value.RequiredParameterCount);
        hash.Add(Value.ReturnType);
        foreach (var type in Value.ParameterTypes.AsSpan()) hash.Add(type);
        return hash.ToHashCode();
    }
}

/// <summary>
/// A decoded type: a display name plus enough structure to resolve it back to a type definition.
/// Generic instantiations keep the handle of their generic definition and the substituted arguments.
/// </summary>
public sealed record TypeInfo(
    string Display,
    TypeSource Source,
    EntityHandle? Handle = null,
    LoadedAssembly? Owner = null,
    ImmutableArray<TypeInfo> GenericArgs = default,
    int GenericParameterIndex = -1)
{
    public static readonly TypeInfo Void = new("void", TypeSource.Other);

    /// <summary>函数指针的返回值和形参仍含有各自的程序集范围。它们不是声明类型的泛型实参。</summary>
    internal SignatureIdentity? FunctionPointer { get; init; }

    /// <summary>Generic arguments safe to enumerate: a default immutable array throws on Length, IsEmpty and enumeration.</summary>
    public ImmutableArray<TypeInfo> Args => GenericArgs.IsDefault ? ImmutableArray<TypeInfo>.Empty : GenericArgs;

    /// <summary>结构相等用于同一映像内重复解码的签名。跨映像的转发和类型等价由 FrameworkTypeInfo 解析。</summary>
    public bool Equals(TypeInfo? other) => ReferenceEquals(this, other) || other != null &&
        Source == other.Source && Display == other.Display && Handle == other.Handle && Owner == other.Owner &&
        GenericParameterIndex == other.GenericParameterIndex && FunctionPointer == other.FunctionPointer &&
        Args.AsSpan().SequenceEqual(other.Args.AsSpan());

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Source);
        hash.Add(Owner);
        hash.Add(Handle);
        hash.Add(Display);
        hash.Add(GenericParameterIndex);
        hash.Add(FunctionPointer);
        foreach (var arg in Args) hash.Add(arg);
        return hash.ToHashCode();
    }

    /// <summary>闭合实例的键保留业务类型的程序集范围。基元和框架转发声明沿用规范签名。</summary>
    /// <remarks>数组、指针和引用也必须递归编码元素，否则不同程序集的同名实参会共用静态字段。</remarks>
    internal string SignatureIdentity
    {
        get
        {
            if (FunctionPointer is { } signature) return "method " + Naming.SignatureKey(signature.Value);
            if (!IsNamed)
                return Args is [var element] ? element.SignatureIdentity + Display[element.Display.Length..] : Display;
            var scope = DeclaredAssemblyName is { } name && !FrameworkAssembly.IsFrameworkScope(this)
                ? "[" + name + "]" : "";
            return Args.IsEmpty ? scope + Display : scope + DefinitionName + Instantiation.ArgumentsKey(Args);
        }
    }

    public bool IsGenericParameter => Source is TypeSource.GenericParameter or TypeSource.GenericMethodParameter;

    public bool IsNamed => Handle is not null && Source is TypeSource.Definition or TypeSource.Reference;

    /// <summary>签名声明的程序集范围。经门面转发后的实际定义由 AssemblySet 解析。</summary>
    internal string? DeclaredAssemblyName => Source switch
    {
        TypeSource.Definition when Handle is { Kind: HandleKind.TypeDefinition } => Owner?.Name,
        TypeSource.Reference => ReferenceAssemblyName,
        _ => null
    };

    internal string? ReferenceAssemblyName => ReferenceAssembly is { } reference
        ? Owner!.Metadata.GetString(reference.Name) : null;

    internal AssemblyReference? ReferenceAssembly
    {
        get
        {
            if (Owner is not { } owner || Handle is not { Kind: HandleKind.TypeReference } handle) return null;
            var reader = owner.Metadata;
            var scope = reader.GetTypeReference((TypeReferenceHandle)handle).ResolutionScope;
            // A nested TypeRef points to its enclosing TypeRef. A chain longer
            // than the table revisits a row, so malformed cycles have no scope.
            for (int remaining = reader.TypeReferences.Count; scope.Kind == HandleKind.TypeReference && remaining > 0; --remaining)
                scope = reader.GetTypeReference((TypeReferenceHandle)scope).ResolutionScope;
            return scope.Kind == HandleKind.AssemblyReference
                ? reader.GetAssemblyReference((AssemblyReferenceHandle)scope)
                : null;
        }
    }

    /// <summary>Open metadata identity, including the arity of a constructed type.</summary>
    internal string DefinitionName => !Args.IsEmpty && Owner is { } owner && Handle is { } handle
        ? handle.Kind switch
        {
            HandleKind.TypeDefinition => owner.TypeName((TypeDefinitionHandle)handle),
            HandleKind.TypeReference => owner.ReferenceType((TypeReferenceHandle)handle).Display,
            _ => Display
        }
        : Display;
}

/// <summary>Generic arguments in scope at a method: the declaring type's and the method's own.</summary>
public sealed record Instantiation(ImmutableArray<TypeInfo> TypeArgs, ImmutableArray<TypeInfo> MethodArgs)
{
    public static readonly Instantiation Empty = new(ImmutableArray<TypeInfo>.Empty, ImmutableArray<TypeInfo>.Empty);

    public bool IsEmpty => TypeArgs.IsDefaultOrEmpty && MethodArgs.IsDefaultOrEmpty;

    public bool Equals(Instantiation? other) => other is not null &&
        TypeArgs.AsSpan().SequenceEqual(other.TypeArgs.AsSpan()) &&
        MethodArgs.AsSpan().SequenceEqual(other.MethodArgs.AsSpan());

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(TypeArgs.AsSpan().Length);
        foreach (var arg in TypeArgs.AsSpan()) hash.Add(arg);
        foreach (var arg in MethodArgs.AsSpan()) hash.Add(arg);
        return hash.ToHashCode();
    }

    /// <summary>用于方法与声明类型的单态化缓存。签名展示文本不承担程序集消歧。</summary>
    public string Key => MethodArgs.IsDefaultOrEmpty ? ArgumentsKey(TypeArgs) :
        ArgumentsKey(TypeArgs) + "::" + ArgumentsKey(MethodArgs);

    internal static string ArgumentsKey(ImmutableArray<TypeInfo> args)
    {
        if (args.IsDefaultOrEmpty) return string.Empty;
        if (args.Length == 1) return "<" + args[0].SignatureIdentity + ">";
        var builder = new StringBuilder("<");
        for (int i = 0; i < args.Length; i++)
        {
            if (i > 0) builder.Append(',');
            builder.Append(args[i].SignatureIdentity);
        }
        return builder.Append('>').ToString();
    }
}
