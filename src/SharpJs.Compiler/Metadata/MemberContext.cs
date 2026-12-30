using System.Collections.Immutable;
using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>按调用方的作用域解码成员操作数。可达性、字段适配和验证共用同一套实参替换规则。</summary>
/// <remarks>父 TypeSpec 和 MethodSpec 的实参在调用方中解释。成员签名中的 !0 和 !!0
/// 分别来自闭合的声明类型和目标方法，不能再代入调用方的方法实参。只缓存已成功解码的签名。
/// 约束、接收者和派发依赖具体指令，不能随引用令牌缓存。</remarks>
internal sealed class MemberContext(LoadedAssembly assembly, TypeDefinitionHandle caller,
    Instantiation context, TypeNameFormatter formatter)
{
    internal LoadedAssembly Assembly { get; } = assembly;
    internal Instantiation Context { get; } = context;
    internal TypeNameFormatter Formatter { get; } = formatter;
    private MetadataReader Metadata => Assembly.Metadata;
    private Dictionary<EntityHandle, RawCall>? methods;
    private Dictionary<EntityHandle, FieldSite>? fields;
    private Dictionary<StandaloneSignatureHandle, ImmutableArray<TypeInfo>>? locals;
    private Dictionary<StandaloneSignatureHandle, MethodSignature<TypeInfo>>? indirectCalls;

    /// <summary>calli 的独立签名使用调用方泛型实参，不能借用函数指针来源方法的上下文。</summary>
    internal MethodSignature<TypeInfo> IndirectCall(StandaloneSignatureHandle signature)
    {
        indirectCalls ??= [];
        if (!indirectCalls.TryGetValue(signature, out var result))
            indirectCalls.Add(signature, result = Metadata.GetStandaloneSignature(signature).DecodeMethodSignature(Formatter, Context));
        return result;
    }

    /// <summary>框架表示检查、依赖发现和站点绑定共享同一组闭合局部类型。</summary>
    internal ImmutableArray<TypeInfo> Locals(StandaloneSignatureHandle signature)
    {
        if (signature.IsNil) return [];
        locals ??= [];
        if (!locals.TryGetValue(signature, out var types))
            locals.Add(signature, types = Metadata.GetStandaloneSignature(signature).DecodeLocalSignature(Formatter, Context));
        return types;
    }

    internal TypeInfo? TypeOperand(EntityHandle handle) =>
        handle.IsNil ? null : TokenResolver.TypeOf(Assembly, handle, Formatter, Context);

    // MethodDef、FieldDef 和 TypeDef 本身没有实参。只有同一声明类型或其外层类型
    // 才能沿用调用方的实参前缀。嵌套类的 GenericParam 表已包含外层参数。
    private TypeInfo Parent(EntityHandle handle)
    {
        var type = TokenResolver.TypeOf(Assembly, handle, Formatter, Context);
        if (handle.Kind != HandleKind.TypeDefinition || Context.TypeArgs.IsDefaultOrEmpty) return type;
        var target = (TypeDefinitionHandle)handle;
        int count = Metadata.GetTypeDefinition(target).GetGenericParameters().Count;
        if (count == 0 || count > Context.TypeArgs.Length) return type;
        for (var owner = caller; !owner.IsNil; owner = Metadata.GetTypeDefinition(owner).GetDeclaringType())
            if (owner == target)
                return Formatter.GetGenericInstantiation(type, count == Context.TypeArgs.Length
                    ? Context.TypeArgs : Context.TypeArgs[..count]);
        return type;
    }

    internal RawCall Method(EntityHandle handle)
    {
        methods ??= [];
        if (!methods.TryGetValue(handle, out var call))
            methods.Add(handle, call = DecodeMethod(handle));
        return call;
    }

    private RawCall DecodeMethod(EntityHandle handle)
    {
        bool specified = handle.Kind == HandleKind.MethodSpecification;
        ImmutableArray<TypeInfo> arguments = [];
        if (specified)
        {
            var spec = Metadata.GetMethodSpecification((MethodSpecificationHandle)handle);
            arguments = spec.DecodeSignature(Formatter, Context);
            handle = spec.Method;
        }
        if (handle.Kind == HandleKind.MethodDefinition)
        {
            var definition = Metadata.GetMethodDefinition((MethodDefinitionHandle)handle);
            var owner = Parent(definition.GetDeclaringType());
            var inst = new Instantiation(owner.Args, arguments);
            return new(owner, Metadata.GetString(definition.Name), definition.DecodeSignature(Formatter, inst),
                inst, (MethodDefinitionHandle)handle, IsSpecification: specified);
        }
        var member = Metadata.GetMemberReference((MemberReferenceHandle)handle);
        var parent = Parent(member.Parent);
        // 数组的 Args 是元素类型，没有对应的泛型声明。伪方法中的 !n / !!n 仍属于调用方。
        var context = new Instantiation(parent.Args, arguments);
        var signatureContext = TypeShapeInfo.TryGetArray(parent, out _, out _) ? Context : context;
        return new(parent, Metadata.GetString(member.Name), member.DecodeMethodSignature(Formatter, signatureContext),
            context, Member: member, IsSpecification: specified);
    }

    internal FieldSite Field(EntityHandle handle)
    {
        fields ??= [];
        if (!fields.TryGetValue(handle, out var field))
            fields.Add(handle, field = DecodeField(handle));
        return field;
    }

    private FieldSite DecodeField(EntityHandle handle)
    {
        if (handle.Kind == HandleKind.FieldDefinition)
        {
            var definition = Metadata.GetFieldDefinition((FieldDefinitionHandle)handle);
            var owner = Parent(definition.GetDeclaringType());
            return new(owner, Metadata.GetString(definition.Name),
                definition.DecodeSignature(Formatter, new(owner.Args, [])), (FieldDefinitionHandle)handle);
        }
        var member = Metadata.GetMemberReference((MemberReferenceHandle)handle);
        var parent = Parent(member.Parent);
        return new(parent, Metadata.GetString(member.Name),
            member.DecodeFieldSignature(Formatter, new(parent.Args, [])), default, member);
    }
}

/// <summary>闭合的原始调用点。直接定义保留 MethodDef，外部引用保留 MemberRef 和原始声明范围。</summary>
internal readonly record struct RawCall(TypeInfo Parent, string Name, MethodSignature<TypeInfo> Signature,
    Instantiation Context, MethodDefinitionHandle Definition = default, MemberReference? Member = null, bool IsSpecification = false)
{
    internal ImmutableArray<TypeInfo> MethodArgs => Context.MethodArgs;
    internal string FullSignature { get; } = Naming.MethodSignatureText(Signature, Parent.Display + "::" + Name);
    internal bool IsFramework => FrameworkAssembly.IsFrameworkScope(Parent);
    internal TypeDefinitionHandle DirectOwner => (TypeDefinitionHandle)Parent.Handle!.Value;

    internal string SignatureOn(LoadedAssembly assembly, TypeDefinitionHandle owner, Instantiation inst)
    {
        var qualifier = Naming.TypeWithArgs(assembly.TypeName(owner), inst.TypeArgs);
        return qualifier == Parent.Display ? FullSignature : Naming.MethodSignatureText(Signature, qualifier + "::" + Name);
    }

    // T = int 时 Set(T) 和 Set(int) 的闭合签名相同。令牌指向定义时直接使用，
    // MemberRef 则按原始形参区分重载，闭合签名留给适配、参数验证和派发。
    internal MethodSignature<TypeInfo> Declaration(TypeNameFormatter formatter) =>
        !Context.IsEmpty && Member is { } member ? member.DecodeMethodSignature(formatter, Instantiation.Empty) : Signature;

    internal MethodDefinitionHandle? Resolve(LoadedAssembly assembly, TypeDefinitionHandle owner, TypeNameFormatter formatter) =>
        Definition.IsNil ? assembly.FindMethod(owner, Name, Declaration(formatter),
            Member.HasValue ? Instantiation.Empty : Context, formatter) : Definition;
}

/// <summary>按声明类型实例化后的字段。读取、写入和取址共享同一成员身份。</summary>
internal readonly record struct FieldSite(TypeInfo Parent, string Name, TypeInfo Type, FieldDefinitionHandle Definition,
    MemberReference? Member = null)
{
    internal Instantiation Context => new(Parent.Args, []);

    internal FieldDefinitionHandle? Resolve(LoadedAssembly assembly, TypeDefinitionHandle owner, TypeNameFormatter formatter) =>
        Definition.IsNil ? assembly.FindField(owner, Name,
            !Context.IsEmpty && Member is { } member ? member.DecodeFieldSignature(formatter, Instantiation.Empty) : Type,
            formatter, Member.HasValue ? Instantiation.Empty : Context) : Definition;
}
