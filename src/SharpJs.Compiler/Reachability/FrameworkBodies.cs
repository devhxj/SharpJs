using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Reachability;

/// <summary>本次闭包内实际需要的框架方法、字段与实例布局。</summary>
/// <remarks>
/// 同一方法的闭合实参可能有完全不同的表示。队列、验证和发射都用映像、句柄与闭合上下文查询。
/// 静态方法不要求拥有实例布局。只有需要读写实例的操作才申请布局，避免为 JS 原生载体另造 CLR 对象。
/// </remarks>
internal sealed class FrameworkBodies
{
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle, string), string?> decisions = [];
    private readonly HashSet<(LoadedAssembly, TypeDefinitionHandle, string)> owners = [];
    private readonly HashSet<(LoadedAssembly, TypeDefinitionHandle, string)> layouts = [];
    private readonly HashSet<(LoadedAssembly, FieldDefinitionHandle, string)> fields = [];

    internal bool HasOwner(LoadedAssembly assembly, TypeDefinitionHandle type, string key) =>
        owners.Contains((assembly, type, key));

    internal bool HasLayout(LoadedAssembly assembly, TypeDefinitionHandle type, string key) =>
        layouts.Contains((assembly, type, key));

    internal bool HasField(LoadedAssembly assembly, FieldDefinitionHandle field, string key) =>
        fields.Contains((assembly, field, key));

    internal bool Contains(LoadedAssembly assembly, MethodDefinitionHandle method, Instantiation inst) =>
        decisions.TryGetValue((assembly, method, inst.Key), out var reason) && reason == null;

    internal string? Limitation(LoadedAssembly assembly, MethodDefinitionHandle method, Instantiation inst) =>
        decisions.GetValueOrDefault((assembly, method, inst.Key));

    internal bool Register(AssemblySet set, BindingTable? bindings, LoadedAssembly assembly,
        MethodDefinitionHandle handle, Instantiation inst, TypeNameFormatter formatter)
    {
        var key = (assembly, handle, inst.Key);
        if (decisions.TryGetValue(key, out var previous)) return previous == null;
        var method = assembly.Metadata.GetMethodDefinition(handle);
        var limitation = Check(set, bindings, assembly, handle, method, inst, formatter);
        decisions.Add(key, limitation);
        if (limitation != null) return false;
        owners.Add((assembly, method.GetDeclaringType(), new Instantiation(inst.TypeArgs, []).Key));
        return true;
    }

    internal bool RegisterField(AssemblySet set, BindingTable? bindings, LoadedAssembly assembly,
        FieldDefinitionHandle handle, Instantiation inst, TypeNameFormatter formatter)
    {
        var reader = assembly.Metadata;
        var field = reader.GetFieldDefinition(handle);
        var owner = field.GetDeclaringType();
        if ((field.Attributes & FieldAttributes.Static) == 0)
            return RegisterLayout(set, bindings, assembly, owner, inst, formatter);
        // ThreadStatic、RVA 和原生存储不能退化成 JS 类字段。RVA 数据由专用指令读取。
        if (assembly.IsReferenceImage || field.GetRelativeVirtualAddress() != 0 ||
            field.GetCustomAttributes().Any(a => assembly.AttributeTypeName(reader.GetCustomAttribute(a).Constructor) ==
                typeof(ThreadStaticAttribute).FullName) ||
            !HasFieldRepresentation(set, bindings, assembly, field.DecodeSignature(formatter, inst), formatter)) return false;
        owners.Add((assembly, owner, inst.Key));
        fields.Add((assembly, handle, inst.Key));
        return true;
    }

    /// <summary>只有闭合且全部实例字段可以直接复制的托管布局才由普通类发射器持有。</summary>
    internal bool RegisterLayout(AssemblySet set, BindingTable? bindings, LoadedAssembly assembly,
        TypeDefinitionHandle handle, Instantiation inst, TypeNameFormatter formatter)
    {
        var key = (assembly, handle, inst.Key);
        if (layouts.Contains(key)) return true;
        var reader = assembly.Metadata;
        var type = reader.GetTypeDefinition(handle);
        var owner = assembly.DefinitionType(handle) with { GenericArgs = inst.TypeArgs };
        if (assembly.IsReferenceImage || (type.Attributes & (TypeAttributes.Abstract | TypeAttributes.Import)) != 0 ||
            (type.Attributes & TypeAttributes.LayoutMask) == TypeAttributes.ExplicitLayout ||
            type.GetGenericParameters().Count != inst.TypeArgs.Length || TypeFacts.IsOpenGeneric(inst.TypeArgs) ||
            type.BaseType.IsNil || TypeShapeInfo.PrimitiveCode(owner) != default ||
            bindings?.IsRuntimeInterceptedType(owner.Display, framework: true, assembly.Name) == true ||
            TypeFacts.IsInlineArray(set, owner, formatter) || NullableTypeInfo.IsNullable(owner) ||
            FrameworkTypeInfo.IsValueTuple(owner)) return false;
        var parent = TokenResolver.TypeOf(assembly, type.BaseType, formatter, inst);
        if (!FrameworkAssembly.IsFramework(set, parent) || parent.Display is not ("System.Object" or "System.ValueType"))
            return false;
        var instance = type.GetFields().Where(f => (reader.GetFieldDefinition(f).Attributes & FieldAttributes.Static) == 0).ToArray();
        if (instance.Any(f => !HasDirectRepresentation(set, reader.GetFieldDefinition(f).DecodeSignature(formatter, inst), formatter)))
            return false;
        foreach (var field in instance) fields.Add((assembly, field, key.Item3));
        layouts.Add(key);
        owners.Add(key);
        return true;
    }

    private static bool HasDirectRepresentation(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
    {
        if (TypeShapeInfo.IsSZArray(type, out var element) || TypeShapeInfo.IsByReference(type, out element))
            return HasDirectRepresentation(set, element, formatter);
        return TypeShapeInfo.PrimitiveCode(type) is not (0 or PrimitiveTypeCode.TypedReference) ||
            TypeFacts.EnumStorage(set, type, formatter) != null;
    }

    /// <summary>静态字段允许保存已验证布局的值类型，发射器会为其生成同一闭合类型的字段对象。</summary>
    /// <remarks>
    /// 标量和枚举沿用直接表示。值类型字段需要先登记字段所属类型的布局，确保实例字段、复制和构造器都走同一套 IR。
    /// 引用类型、数组和开放泛型仍需宿主或绑定适配，避免把 CLR 私有对象布局猜测成 JavaScript 对象。
    /// </remarks>
    private bool HasFieldRepresentation(AssemblySet set, BindingTable? bindings, LoadedAssembly assembly,
        TypeInfo type, TypeNameFormatter formatter)
    {
        if (HasDirectRepresentation(set, type, formatter)) return true;
        if (!type.IsNamed || type.Owner is null || !TypeFacts.TryResolve(set, assembly, type, out var fieldAssembly, out var definition) ||
            !FrameworkAssembly.IsFramework(fieldAssembly) || !TypeFacts.IsValueTypeDefinition(set, fieldAssembly, definition, formatter))
            return false;
        return RegisterLayout(set, bindings, fieldAssembly, definition, new(type.Args, []), formatter);
    }

    private string? Check(AssemblySet set, BindingTable? bindings, LoadedAssembly assembly, MethodDefinitionHandle handle,
        MethodDefinition method, Instantiation inst, TypeNameFormatter formatter)
    {
        if (assembly.IsReferenceImage) return "引用程序集没有真实实现，请通过 --framework 或 --ref 提供实现程序集";
        if (!assembly.HasManagedBody(method))
            return "无可读取的托管 IL 方法体，需要运行时适配";
        var reader = assembly.Metadata;
        var owner = method.GetDeclaringType();
        if ((method.ImplAttributes & MethodImplAttributes.Synchronized) != 0)
            return "同步方法依赖 CLR 监视器";
        if (reader.GetTypeDefinition(owner).GetGenericParameters().Count != inst.TypeArgs.Length ||
            method.GetGenericParameters().Count != inst.MethodArgs.Length ||
            TypeFacts.IsOpenGeneric(inst.TypeArgs) || TypeFacts.IsOpenGeneric(inst.MethodArgs))
            return "缺少闭合的框架类型或方法实参";
        var typeInst = new Instantiation(inst.TypeArgs, []);
        // 非 sealed 类型可以 newobj 和读写普通字段，开放虚槽仍须通过派发闭包确认实现。
        if ((method.Attributes & (MethodAttributes.Virtual | MethodAttributes.Final)) == MethodAttributes.Virtual &&
            (reader.GetTypeDefinition(owner).Attributes & TypeAttributes.Sealed) == 0)
            return "框架虚槽需要已确认的接收者实现";
        if ((method.Attributes & MethodAttributes.Static) == 0 &&
            !RegisterLayout(set, bindings, assembly, owner, typeInst, formatter))
            return "接收者需要运行时或宿主布局，不能读取 CLR 私有字段";
        bool CanRepresent(TypeInfo type) => HasDirectRepresentation(set, type, formatter) ||
            type.IsNamed && type.Owner != null && TypeFacts.TryResolve(set, type.Owner, type, out var asm, out var def) &&
            (BindingTable.IsRuntimeProjection(set, type) || FrameworkAssembly.IsFramework(asm) &&
                RegisterLayout(set, bindings, asm, def, new(type.Args, []), formatter));
        var signature = method.DecodeSignature(formatter, inst);
        if (!CanRepresent(signature.ReturnType) || !signature.ParameterTypes.All(CanRepresent))
            return "框架方法的闭合签名缺少可用的值或引用表示";
        try
        {
            var body = assembly.ReadBody(handle);
            if (body.LocalSignatureToken != 0 && !reader.GetStandaloneSignature(
                    (StandaloneSignatureHandle)MetadataTokens.EntityHandle(body.LocalSignatureToken))
                .DecodeLocalSignature(formatter, inst).All(CanRepresent))
                return "框架方法的局部量缺少可用的值或引用表示";
            // 只检查普通验证无法区分的 VM 占位体。其余指令、异常区域和传递依赖交给同一条验证管线。
            if (method.GetCustomAttributes().Any(a => assembly.AttributeTypeName(reader.GetCustomAttribute(a).Constructor) ==
                "System.Runtime.CompilerServices.IntrinsicAttribute"))
                foreach (var instruction in body.Instructions)
                {
                    if (instruction.OpCode.Mnemonic != "call") continue;
                    var token = MetadataTokens.EntityHandle(instruction.Operand.Token);
                    if (token.Kind == HandleKind.MethodSpecification)
                        token = reader.GetMethodSpecification((MethodSpecificationHandle)token).Method;
                    if (token == handle || token.Kind == HandleKind.MemberReference &&
                        ReferencesSelf(reader.GetMemberReference((MemberReferenceHandle)token)))
                        return $"IL_{instruction.Offset:X4} 是需要 VM 替换的递归内建占位体";
                }
            bool ReferencesSelf(MemberReference member)
            {
                var parent = TokenResolver.TypeOf(assembly, member.Parent, formatter, inst);
                if (!TypeFacts.TryResolve(set, assembly, parent, out var asm, out var type) || asm != assembly || type != owner)
                    return false;
                var name = reader.GetString(member.Name);
                var text = Naming.MethodSignatureText(member.DecodeMethodSignature(formatter, inst), name);
                return assembly.FindMethod(owner, name, text, inst, formatter) == handle;
            }
        }
        catch (Exception exception) when (exception is BadImageFormatException or IlFormatException)
        {
            // 标准 IL 读取路径负责报告 SJS0004 与方法位置。
            return null;
        }
        return null;
    }
}
