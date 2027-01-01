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
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle, string), bool> virtualSlots = [];

    /// <summary>已登记的托管虚槽要求所有可达接收者都有实现。不能因此直接调用抽象声明。</summary>
    internal bool HasDispatch(LoadedAssembly assembly, MethodDefinitionHandle method, Instantiation inst) =>
        virtualSlots.GetValueOrDefault((assembly, method, inst.Key));

    /// <summary>抽象基类及接口的槽由具体类型提供，不需要声明自身的方法体。</summary>
    /// <remarks>仅在确认托管布局或纯托管接口后登记。某一闭合类型可以没有实际分配，
    /// 例如仅由数组构造的 Memory 仍会检查抽象管理器。保留 callvirt 和判空，
    /// 之后发现的每个具体接收者都必须通过 <see cref="RegisterDispatch"/>。</remarks>
    internal void RegisterAbstractSlot(MethodDispatch.Method slot) =>
        virtualSlots.TryAdd((slot.Owner.Assembly, slot.Handle, slot.Owner.Inst.Key), true);

    /// <summary>分配类型和虚槽配对后记录验证结果。缺失任意实现都不能把整个槽当作可用。</summary>
    internal void RegisterDispatch(MethodDispatch.Method slot, MethodDispatch.Method target)
    {
        var key = (slot.Owner.Assembly, slot.Handle, slot.Owner.Inst.Key);
        var implemented = target.Definition.RelativeVirtualAddress != 0 &&
            (!FrameworkAssembly.IsFramework(target.Owner.Assembly) ||
             Contains(target.Owner.Assembly, target.Handle, target.Owner.Inst));
        virtualSlots[key] = implemented && virtualSlots.GetValueOrDefault(key, true);
    }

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
        // 框架字段由每个 Worker 的 ESM 实例持有，和应用的 ThreadStatic 一样不登记共享槽。
        // RVA 数据由专用指令读取，不能退化成普通 JS 类字段。
        if (assembly.IsReferenceImage || field.GetRelativeVirtualAddress() != 0 ||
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

    // 引用字段只保存对象身份。访问其目标成员时才验证目标布局，不能递归展开环形引用。
    // 普通结构体按字段嵌套复制，宿主载体和显式重叠布局不能借用这一证明。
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
            bindings.IsRuntimeInterceptedType(assembly, handle) ||
            TypeFacts.IsInlineArray(set, owner, formatter) || NullableTypeInfo.IsNullable(owner) ||
            FrameworkTypeInfo.IsValueTuple(owner)) return false;
        var parent = TokenResolver.TypeOf(assembly, type.BaseType, formatter, inst);
        if (!FrameworkTypeInfo.IsObject(set, assembly, parent) &&
            !FrameworkTypeInfo.IsCoreIdentity(set, assembly, parent, typeof(ValueType).FullName!))
        {
            // 基类字段留在其声明原型上。整条继承链都须可表示，不能在托管派生类中猜测宿主基类布局。
            if (!TypeFacts.TryResolve(set, assembly, parent, out var baseImage, out var baseType) ||
                !FrameworkAssembly.IsFramework(baseImage) || bindings.IsExceptionBase(parent) ||
                !DescribeLayout(set, bindings, baseImage, baseType, new(parent.Args, []), formatter, verified, depth + 1, out _))
                return false;
        }
        instance = type.GetFields().Where(f => (reader.GetFieldDefinition(f).Attributes & FieldAttributes.Static) == 0).ToArray();
        foreach (var field in instance)
        {
            var member = reader.GetFieldDefinition(field).DecodeSignature(formatter, inst);
            if (HasDirectRepresentation(set, member, formatter)) continue;
            if (!member.IsNamed || !TypeFacts.TryResolve(set, assembly, member, out var nested, out var definition))
                return false;
            if (!FrameworkAssembly.IsFramework(nested) && WebProjection.IsHost(nested, definition)) return false;
            if (!TypeFacts.IsValueTypeDefinition(set, nested, definition, formatter)) continue;
            // 闭合泛型的实例字段也可以是调用方的结构体。其默认值和复制已由普通字段规划器
            // 负责，不能将其登记成框架布局，否则会重复分配声明或漏掉业务字段的依赖。
            if (!FrameworkAssembly.IsFramework(nested))
            {
                if (!TypeFacts.IsStructType(set, member, formatter) ||
                    (nested.Metadata.GetTypeDefinition(definition).Attributes & TypeAttributes.LayoutMask) == TypeAttributes.ExplicitLayout)
                    return false;
                continue;
            }
            if (!DescribeLayout(set, bindings, nested, definition, new(member.Args, []), formatter, verified, depth + 1, out _))
                return false;
        }
        verified.Add(key, (inst, instance));
        return true;
    }

    private static bool HasDirectRepresentation(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
    {
        if (TypeShapeInfo.IsSZArray(type, out var element) || TypeShapeInfo.IsByReference(type, out element))
            return HasDirectRepresentation(set, element, formatter);
        // 这里只判断字段、参数能否保存值。已有投影使用自身的默认值和复制规则，
        // 不授予访问 DateTime 等类型的 CLR 私有布局的权限。
        if (BindingTable.Carrier(set, type) != null) return true;
        if (type.Owner != null && FrameworkTypeInfo.IsValueTuple(set, type.Owner, type, out _))
            return type.Args.All(t => HasDirectRepresentation(set, t, formatter) ||
                (t.IsNamed && t.Owner != null && TypeFacts.TryResolve(set, t.Owner, t, out var image, out var definition) &&
                 !TypeFacts.IsValueTypeDefinition(set, image, definition, formatter)));
        return TypeShapeInfo.PrimitiveCode(type) is not (0 or PrimitiveTypeCode.TypedReference) ||
            formatter.EnumStorage(type) != null;
    }

    /// <summary>静态字段可以保存布局可验证的闭合框架类型。值字段还需要提前登记默认值和复制规则。</summary>
    /// <remarks>
    /// 标量和枚举沿用直接表示。值类型字段需要先登记字段所属类型的布局，确保实例字段、复制和构造器都走同一套 IR。
    /// 引用槽默认是 null，不会因此分配实例或保活任何虚实现。构造器、字段访问和虚分派各自验证。
    /// </remarks>
    private bool HasFieldRepresentation(AssemblySet set, BindingTable bindings, LoadedAssembly assembly,
        TypeInfo type, TypeNameFormatter formatter)
    {
        if (HasDirectRepresentation(set, type, formatter)) return true;
        // 静态数组只持有引用。结构体元素仍需和方法签名中的数组一样登记可复制的布局。
        if (TypeShapeInfo.IsSZArray(type, out var element)) return CanRepresent(set, bindings, element, formatter);
        if (!type.IsNamed || type.Owner is null || !TypeFacts.TryResolve(set, assembly, type, out var fieldAssembly, out var definition) ||
            !FrameworkAssembly.IsFramework(fieldAssembly))
            return false;
        if (!TypeFacts.IsValueTypeDefinition(set, fieldAssembly, definition, formatter))
            return !TypeFacts.IsOpenGeneric(type.Args);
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
        // 此处只验证方法体。call 可以直接执行非 sealed 基类实现，callvirt 的实际实现由分派闭包确认。
        if ((method.Attributes & MethodAttributes.Static) == 0 &&
            !RegisterLayout(set, bindings, assembly, owner, typeInst, formatter))
            return "接收者需要运行时或宿主布局，不能读取 CLR 私有字段";
        var signature = method.DecodeSignature(formatter, inst);
        if (!CanRepresent(set, bindings, signature.ReturnType, formatter) ||
            !signature.ParameterTypes.All(t => CanRepresent(set, bindings, t, formatter)))
            return "框架方法的闭合签名缺少可用的值或引用表示";
        try
        {
            var input = session.BorrowInput(assembly, handle, inst);
            var members = session.Members(assembly, owner, inst, formatter);
            if (!members.Locals(input.Body.LocalSignature).All(t => CanRepresent(set, bindings, t, formatter)))
                return "框架方法的局部量缺少可用的值或引用表示";
            return IntrinsicLimitation(assembly, method, input.Tree);
        }
        catch (BadImageFormatException)
        {
            // 标准 IL 读取路径负责报告 SJS0004 与方法位置。
            return null;
        }
    }

    /// <summary>验证无方法体的框架接口声明。接口只声明槽，接收者的布局和实现由分配闭包逐一验证。</summary>
    internal bool CanDispatchInterface(AssemblySet set, BindingTable bindings, MethodDispatch.Method slot,
        TypeNameFormatter formatter)
    {
        var (assembly, type, inst) = slot.Owner;
        const MethodAttributes required = MethodAttributes.Abstract | MethodAttributes.Virtual;
        if (assembly.IsReferenceImage || (slot.Definition.Attributes & (required | MethodAttributes.Static)) != required ||
            (slot.Owner.Definition.Attributes & (TypeAttributes.Interface | TypeAttributes.Import)) != TypeAttributes.Interface ||
            slot.Owner.Definition.GetGenericParameters().Count != inst.TypeArgs.Length ||
            slot.Definition.GetGenericParameters().Count != inst.MethodArgs.Length ||
            TypeFacts.IsOpenGeneric(inst.TypeArgs) || TypeFacts.IsOpenGeneric(inst.MethodArgs) ||
            bindings.IsRuntimeInterceptedType(assembly, type)) return false;
        var signature = slot.Definition.DecodeSignature(formatter, inst);
        return signature.Header is { IsInstance: true, CallingConvention: SignatureCallingConvention.Default } &&
            CanRepresent(set, bindings, signature.ReturnType, formatter) &&
            signature.ParameterTypes.All(t => CanRepresent(set, bindings, t, formatter));
    }

    // 已声明构造器的核心库异常有独立的 JS Error 表示，可以通过辅助方法的参数和返回值传播。
    private bool CanRepresent(AssemblySet set, BindingTable bindings, TypeInfo type, TypeNameFormatter formatter)
    {
        // 框架方法可像应用一样传递数值内存的指针。不能据此读取 CLR 对象头、方法表或含引用字段。
        if (TypeShapeInfo.IsPointer(type) && type.Args is [var pointee])
            return PrimitiveStorage.FromType(formatter.EnumStorage(pointee) ?? pointee).IsPrimitive;
        // Nullable<T> 在签名和局部量中只传递 null 或 T。访问其 CLR 字段仍须通过独立的布局检查。
        if (TypeShapeInfo.IsByReference(type, out var element) || TypeShapeInfo.IsSZArray(type, out element) ||
            NullableTypeInfo.TryGetUnderlying(set, type, out element))
            return CanRepresent(set, bindings, element, formatter);
        if (HasDirectRepresentation(set, type, formatter) || bindings.IsExceptionBase(type)) return true;
        if (type.Owner != null && FrameworkTypeInfo.IsValueTuple(set, type.Owner, type, out _))
            return type.Args.All(t => CanRepresent(set, bindings, t, formatter));
        if (!type.IsNamed || type.Owner == null || !TypeFacts.TryResolve(set, type.Owner, type, out var asm, out var def))
            return false;
        // 传递已闭合的对象引用只需要引用身份。构造、读写实例字段和进入实例方法
        // 仍分别验证真正访问的布局，避免误把接口声明当成需要分配的对象。
        if (!FrameworkAssembly.IsFramework(asm)) return !TypeFacts.IsHostValue(set, type);
        if (!TypeFacts.IsValueTypeDefinition(set, asm, def, formatter)) return true;
        return BindingTable.IsRuntimeProjection(set, type) || RegisterLayout(set, bindings, asm, def, new(type.Args, []), formatter);
    }

    /// <summary>只在已有的执行树上识别没有托管算法的 VM 占位体。普通递归和有软件后备的内建方法保留原树。</summary>
    private static string? IntrinsicLimitation(LoadedAssembly assembly, MethodDefinition method, ILAstMethodResult tree)
    {
        if (tree.Function is not { Body: IL.BlockContainer { Blocks: [var block] } } function) return null;

        // 部分 VM 原语只有 throw 占位。例如 IsBitwiseEquatable<T> 以 InvalidOperationException
        // 标记必须由 VM 替换的调用。普通业务或框架方法仍可有意抛出这两种异常。
        if (block.Instructions is [IL.Throw { Argument: IL.NewObj { Arguments.Count: 0 } error }] &&
            (error.Method.DeclaringType.FullName == typeof(PlatformNotSupportedException).FullName ||
                error.Method.DeclaringType.FullName == typeof(InvalidOperationException).FullName) &&
            ILSpyImageResolver.Matches(error.Method.ParentModule?.MetadataFile, assembly) &&
            FrameworkAssembly.IsCoreDefinition(assembly) && FrameworkAssembly.IsIntrinsic(assembly, method.GetCustomAttributes()))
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
        if (!FrameworkAssembly.IsIntrinsic(assembly, method.GetCustomAttributes()) &&
            !FrameworkAssembly.IsIntrinsic(assembly, assembly.Metadata.GetTypeDefinition(method.GetDeclaringType()).GetCustomAttributes())) return null;
        return $"IL_{call.StartILOffset:X4} 是需要 VM 替换的递归内建占位体";
    }
}
