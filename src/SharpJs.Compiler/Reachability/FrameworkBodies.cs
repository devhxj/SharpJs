using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;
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
    private readonly Dictionary<(LoadedAssembly, TypeDefinitionHandle, string), MethodDispatch.Owner> layouts = [];
    internal IEnumerable<MethodDispatch.Owner> Layouts => layouts.Values;
    private readonly HashSet<(LoadedAssembly, FieldDefinitionHandle, string)> fields = [];

    internal bool HasOwner(LoadedAssembly assembly, TypeDefinitionHandle type, string key) =>
        owners.Contains((assembly, type, key));

    internal bool HasLayout(LoadedAssembly assembly, TypeDefinitionHandle type, string key) =>
        layouts.ContainsKey((assembly, type, key));

    internal bool HasField(LoadedAssembly assembly, FieldDefinitionHandle field, string key) =>
        fields.Contains((assembly, field, key));

    internal bool Contains(LoadedAssembly assembly, MethodDefinitionHandle method, Instantiation inst) =>
        decisions.TryGetValue((assembly, method, inst.Key), out var reason) && reason == null;

    internal string? Limitation(LoadedAssembly assembly, MethodDefinitionHandle method, Instantiation inst) =>
        decisions.GetValueOrDefault((assembly, method, inst.Key));

    internal bool Register(AssemblySet set, BindingTable bindings, LoadedAssembly assembly,
        MethodDefinitionHandle handle, Instantiation inst, TypeNameFormatter formatter, ILAstSession session)
    {
        var key = (assembly, handle, inst.Key);
        if (decisions.TryGetValue(key, out var previous)) return previous == null;
        var method = assembly.Metadata.GetMethodDefinition(handle);
        var limitation = Check(set, bindings, assembly, handle, method, inst, formatter, session);
        decisions.Add(key, limitation);
        if (limitation != null) return false;
        owners.Add((assembly, method.GetDeclaringType(), new Instantiation(inst.TypeArgs, []).Key));
        return true;
    }

    internal bool RegisterField(AssemblySet set, BindingTable bindings, LoadedAssembly assembly,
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
    internal bool RegisterLayout(AssemblySet set, BindingTable bindings, LoadedAssembly assembly,
        TypeDefinitionHandle handle, Instantiation inst, TypeNameFormatter formatter)
    {
        var key = (assembly, handle, inst.Key);
        if (layouts.ContainsKey(key)) return true;
        var verified = new Dictionary<(LoadedAssembly, TypeDefinitionHandle, string), (Instantiation Inst, FieldDefinitionHandle[] Fields)>();
        if (!DescribeLayout(set, bindings, assembly, handle, inst, formatter, verified, 0, out _)) return false;
        // 整个闭合布局验证通过后再登记。部分登记会使失败路径上的字段意外进入发射集合。
        foreach (var (identity, instance) in verified)
        {
            foreach (var field in instance.Fields) fields.Add((identity.Item1, field, identity.Item3));
            layouts.TryAdd(identity, new(identity.Item1, identity.Item2, instance.Inst));
            owners.Add(identity);
        }
        return true;
    }

    /// <summary>语义检查与默认值规划共用此证明。查询布局不改变可达性，只有 RegisterLayout 登记所需字段。</summary>
    internal static bool TryDescribeLayout(AssemblySet set, BindingTable bindings, LoadedAssembly assembly,
        TypeDefinitionHandle handle, Instantiation inst, TypeNameFormatter formatter, out FieldDefinitionHandle[] instance)
        => DescribeLayout(set, bindings, assembly, handle, inst, formatter, new(), 0, out instance);

    // 普通结构体可按字段嵌套复制。引用字段、宿主载体及显式重叠布局不能借用这一证明。
    // 闭合实参参与缓存键，允许 Wrapper<Wrapper<int>>，同时限制损坏元数据造成的无限递归。
    private static bool DescribeLayout(AssemblySet set, BindingTable bindings, LoadedAssembly assembly,
        TypeDefinitionHandle handle, Instantiation inst, TypeNameFormatter formatter,
        Dictionary<(LoadedAssembly, TypeDefinitionHandle, string), (Instantiation Inst, FieldDefinitionHandle[] Fields)> verified, int depth,
        out FieldDefinitionHandle[] instance)
    {
        var key = (assembly, handle, inst.Key);
        if (verified.TryGetValue(key, out var known))
        {
            instance = known.Fields;
            return true;
        }
        instance = [];
        if (depth >= MemoryLayout.MaxLayoutDepth) return false;
        var reader = assembly.Metadata;
        var type = reader.GetTypeDefinition(handle);
        var owner = assembly.DefinitionType(handle) with { GenericArgs = inst.TypeArgs };
        // 抽象基类也能在派生实例上执行托管构造器。这里仅证明布局可用，
        // newobj 另行检查能否分配，开放的虚槽仍由实际接收者实现。
        if (assembly.IsReferenceImage || (type.Attributes & (TypeAttributes.Interface | TypeAttributes.Import)) != 0 ||
            (type.Attributes & TypeAttributes.LayoutMask) == TypeAttributes.ExplicitLayout ||
            type.GetGenericParameters().Count != inst.TypeArgs.Length || TypeFacts.IsOpenGeneric(inst.TypeArgs) ||
            type.BaseType.IsNil || TypeShapeInfo.PrimitiveCode(owner) != default ||
            bindings.IsRuntimeInterceptedType(owner.Display, framework: true, assembly.Name) ||
            TypeFacts.IsInlineArray(set, owner, formatter) || NullableTypeInfo.IsNullable(owner) ||
            FrameworkTypeInfo.IsValueTuple(owner)) return false;
        var parent = TokenResolver.TypeOf(assembly, type.BaseType, formatter, inst);
        if (!FrameworkTypeInfo.IsObject(set, assembly, parent) &&
            !FrameworkTypeInfo.IsCoreIdentity(set, assembly, parent, typeof(ValueType).FullName!))
            return false;
        instance = type.GetFields().Where(f => (reader.GetFieldDefinition(f).Attributes & FieldAttributes.Static) == 0).ToArray();
        foreach (var field in instance)
        {
            var member = reader.GetFieldDefinition(field).DecodeSignature(formatter, inst);
            if (HasDirectRepresentation(set, member, formatter)) continue;
            if (!member.IsNamed || !TypeFacts.TryResolve(set, assembly, member, out var nested, out var definition) ||
                !FrameworkAssembly.IsFramework(nested) || !TypeFacts.IsValueTypeDefinition(set, nested, definition, formatter) ||
                !DescribeLayout(set, bindings, nested, definition, new(member.Args, []), formatter, verified, depth + 1, out _))
                return false;
        }
        verified.Add(key, (inst, instance));
        return true;
    }

    private static bool HasDirectRepresentation(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
    {
        if (TypeShapeInfo.IsSZArray(type, out var element) || TypeShapeInfo.IsByReference(type, out element))
            return HasDirectRepresentation(set, element, formatter);
        return TypeShapeInfo.PrimitiveCode(type) is not (0 or PrimitiveTypeCode.TypedReference) ||
            formatter.EnumStorage(type) != null;
    }

    /// <summary>静态字段允许保存已验证布局的值类型，发射器会为其生成同一闭合类型的字段对象。</summary>
    /// <remarks>
    /// 标量和枚举沿用直接表示。值类型字段需要先登记字段所属类型的布局，确保实例字段、复制和构造器都走同一套 IR。
    /// 引用类型、数组和开放泛型仍需宿主或绑定适配，避免把 CLR 私有对象布局猜测成 JavaScript 对象。
    /// </remarks>
    private bool HasFieldRepresentation(AssemblySet set, BindingTable bindings, LoadedAssembly assembly,
        TypeInfo type, TypeNameFormatter formatter)
    {
        if (HasDirectRepresentation(set, type, formatter)) return true;
        if (!type.IsNamed || type.Owner is null || !TypeFacts.TryResolve(set, assembly, type, out var fieldAssembly, out var definition) ||
            !FrameworkAssembly.IsFramework(fieldAssembly) || !TypeFacts.IsValueTypeDefinition(set, fieldAssembly, definition, formatter))
            return false;
        return RegisterLayout(set, bindings, fieldAssembly, definition, new(type.Args, []), formatter);
    }

    private string? Check(AssemblySet set, BindingTable bindings, LoadedAssembly assembly, MethodDefinitionHandle handle,
        MethodDefinition method, Instantiation inst, TypeNameFormatter formatter, ILAstSession session)
    {
        if (assembly.IsReferenceImage) return "引用程序集没有真实实现";
        if (!assembly.HasManagedBody(method))
            return "无可读取的托管 IL 方法体";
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
        // 已声明构造器的核心库异常有独立的 JS Error 表示，可以通过辅助方法的参数和返回值传播。
        bool CanRepresent(TypeInfo type)
        {
            // 框架方法可像应用一样传递数值内存的指针。不能据此读取 CLR 对象头、方法表或含引用字段。
            if (TypeShapeInfo.IsPointer(type) && type.Args is [var pointee])
                return PrimitiveStorage.FromType(formatter.EnumStorage(pointee) ?? pointee).IsPrimitive;
            if (TypeShapeInfo.IsByReference(type, out var element) || TypeShapeInfo.IsSZArray(type, out element))
                return CanRepresent(element);
            if (HasDirectRepresentation(set, type, formatter) || bindings.IsExceptionBase(type)) return true;
            if (!type.IsNamed || type.Owner == null || !TypeFacts.TryResolve(set, type.Owner, type, out var asm, out var def))
                return false;
            // 方法的引用及局部仍使用调用方的已闭合表示。只有框架自身的托管布局需要额外登记。
            if (!FrameworkAssembly.IsFramework(asm))
                return TypeFacts.IsValueTypeDefinition(set, asm, def, formatter) && !TypeFacts.IsHostValue(set, type);
            return BindingTable.IsRuntimeProjection(set, type) || RegisterLayout(set, bindings, asm, def, new(type.Args, []), formatter);
        }
        var signature = method.DecodeSignature(formatter, inst);
        if (!CanRepresent(signature.ReturnType) || !signature.ParameterTypes.All(CanRepresent))
            return "框架方法的闭合签名缺少可用的值或引用表示";
        try
        {
            var input = session.BorrowInput(assembly, handle, inst);
            var members = session.Members(assembly, owner, inst, formatter);
            if (!members.Locals(input.Body.LocalSignature).All(CanRepresent))
                return "框架方法的局部量缺少可用的值或引用表示";
            return IntrinsicLimitation(assembly, method, input.Tree);
        }
        catch (BadImageFormatException)
        {
            // 标准 IL 读取路径负责报告 SJS0004 与方法位置。
            return null;
        }
    }

    /// <summary>只在已有的执行树上识别没有托管算法的 VM 占位体。普通递归和有软件后备的内建方法保留原树。</summary>
    private static string? IntrinsicLimitation(LoadedAssembly assembly, MethodDefinition method, ILAstMethodResult tree)
    {
        if (tree.Function is not { Body: IL.BlockContainer { Blocks: [var block] } } function) return null;
        // CoreLib 的 IntrinsicAttribute 是内部契约。方法或声明类型均可携带，不能让同名业务特性生效。
        bool Marked(CustomAttributeHandleCollection attributes)
        {
            // 该特性不公开，必须从实际框架映像中找到定义，并用该类型的构造器核实特性来源。
            if (!assembly.TryFindType("System.Runtime.CompilerServices.IntrinsicAttribute", out var marker)) return false;
            var metadata = assembly.Metadata;
            foreach (var handle in attributes)
            {
                var constructor = metadata.GetCustomAttribute(handle).Constructor;
                if (constructor.Kind == HandleKind.MethodDefinition &&
                    metadata.GetMethodDefinition((MethodDefinitionHandle)constructor).GetDeclaringType() == marker)
                    return true;
            }
            return false;
        }

        // 部分 VM 原语只有 throw 占位。允许构造平台异常后，不能把它们误当成可执行的托管实现。
        if (block.Instructions is [IL.Throw { Argument: IL.NewObj { Arguments.Count: 0 } error }] &&
            error.Method.DeclaringType.FullName == typeof(PlatformNotSupportedException).FullName &&
            ILSpyImageResolver.Matches(error.Method.ParentModule?.MetadataFile, assembly) &&
            FrameworkAssembly.IsCoreDefinition(assembly) && Marked(method.GetCustomAttributes()))
            return $"IL_{error.StartILOffset:X4} 是需要 VM 替换的异常占位体";

        var call = block.Instructions switch
        {
            [IL.Leave { IsLeavingFunction: true, Value: IL.Call value }] => value,
            [IL.Call action, IL.Leave { IsLeavingFunction: true, Value: IL.Nop }] => action,
            _ => null
        };
        if (call == null || !call.Method.Equals(function.Method)) return null;
        // this 的参数索引为 -1。只有完整地按原顺序转交参数才是纯转发。
        int first = call.Method.IsStatic ? 0 : -1;
        for (int i = 0; i < call.Arguments.Count; i++)
            if (call.Arguments[i] is not IL.LdLoc { Variable.Kind: IL.VariableKind.Parameter } arg ||
                arg.Variable.Index != first + i) return null;
        if (!Marked(method.GetCustomAttributes()) &&
            !Marked(assembly.Metadata.GetTypeDefinition(method.GetDeclaringType()).GetCustomAttributes())) return null;
        return $"IL_{call.StartILOffset:X4} 是需要 VM 替换的递归内建占位体";
    }
}
