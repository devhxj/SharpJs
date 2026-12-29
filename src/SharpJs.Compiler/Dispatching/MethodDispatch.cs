using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Dispatching;

/// <summary>ILSpy 提供的接收者定义。构造和装箱可以确定具体类型，形参和字段只给出上界。</summary>
/// <remarks>已知实参时保留闭合上界。缺少实参时仍按开放定义保守匹配。</remarks>
internal readonly record struct ReceiverLimit(LoadedAssembly Assembly, TypeDefinitionHandle Type, bool Exact,
    ImmutableArray<TypeInfo> Arguments = default)
{
    internal bool Matches(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle definition,
        ImmutableArray<TypeInfo> arguments) =>
        assembly == Assembly && definition == Type && (Arguments.IsDefaultOrEmpty ||
            MethodDispatch.SameArguments(set, Assembly, Arguments.AsSpan(), arguments.AsSpan()));

    /// <summary>非精确的变体接口可能通过协变或逆变接收其他实例，不能用实参相等性排除这些实现。</summary>
    internal bool HasInvariantArguments
    {
        get
        {
            if (Arguments.IsDefaultOrEmpty) return false;
            if (Exact) return true;
            var metadata = Assembly.Metadata;
            return !metadata.GetTypeDefinition(Type).GetGenericParameters().Any(h =>
                (metadata.GetGenericParameter(h).Attributes & GenericParameterAttributes.VarianceMask) != 0);
        }
    }

    // 同一签名可能被多次解码。集合去重时不能依赖 ImmutableArray 的存储身份。
    public bool Equals(ReceiverLimit other)
    {
        var left = Arguments.AsSpan();
        var right = other.Arguments.AsSpan();
        if (Assembly != other.Assembly || Type != other.Type || Exact != other.Exact || left.Length != right.Length) return false;
        for (int i = 0; i < left.Length; i++)
            if (!TypeShapeInfo.SameSignature(left[i], right[i])) return false;
        return true;
    }

    public override int GetHashCode() => HashCode.Combine(Assembly, Type, Exact, Arguments.AsSpan().Length);
}

/// <summary>调用点的接收者范围。重写选择、闭包和分派桥共享同一组来源。</summary>
internal readonly record struct DispatchReceiver(bool Identity, ReceiverLimit[]? Sources);

/// <summary>
/// The same slot identity is used by RTA, method declarations, ordinary calls and
/// delegates. A callvirt null check alone does not make a method overridable.
/// </summary>
internal static partial class MethodDispatch
{
    /// <summary>一个封闭的声明类型。沿基类链替换类型实参时，调用点的方法实参保持不变。</summary>
    internal readonly record struct Owner(LoadedAssembly Assembly, TypeDefinitionHandle Type, Instantiation Inst)
    {
        internal TypeDefinition Definition => Assembly.Metadata.GetTypeDefinition(Type);

        internal Owner? Parent(AssemblySet set, TypeNameFormatter formatter, bool includeFramework = false) =>
            TypeFacts.HasDirectBaseInSameSet(set, Assembly, Type, formatter, out var parent, out var type,
                out var args, Inst.TypeArgs, includeFramework) ? new Owner(parent, type, new(args, Inst.MethodArgs)) : null;

        /// <summary>每层按上一层的封闭实参解码基类。默认只遍历可发射类型，查找框架声明时才跨越该边界。</summary>
        /// <remarks>
        /// 即使跳过自身，也要将起点纳入防环集合。损坏的元数据可能让同一 TypeDef
        /// 每次以更深的泛型实参出现，因此只用程序集和 TypeDef 判重，在重复定义前停止。
        /// </remarks>
        internal IEnumerable<Owner> Hierarchy(AssemblySet set, TypeNameFormatter formatter, bool includeSelf = true,
            bool includeFramework = false)
        {
            if (includeSelf) yield return this;
            var current = this;
            HashSet<(LoadedAssembly, TypeDefinitionHandle)>? visited = null;
            while (current.Parent(set, formatter, includeFramework) is { } parent)
            {
                // 直接继承框架类型时没有可遍历的基类，槽名查询无需分配集合。
                visited ??= [(Assembly, Type)];
                if (!visited.Add((parent.Assembly, parent.Type))) yield break;
                yield return parent;
                current = parent;
            }
        }

        internal string ClassName => TypePlan.InternalTypeJsName(Assembly, Type, Inst.TypeArgs);
    }

    /// <summary>由声明上下文和 MethodDef 唯一确定的方法实例。槽名必须使用该上下文解码签名。</summary>
    internal readonly record struct Method(Owner Owner, MethodDefinitionHandle Handle)
    {
        internal MethodDefinition Definition => Owner.Assembly.Metadata.GetMethodDefinition(Handle);
        internal string Name => Owner.Assembly.Metadata.GetString(Definition.Name);
        internal bool IsVirtual => (Definition.Attributes & MethodAttributes.Virtual) != 0;
        internal bool Overrides => IsVirtual && (Definition.Attributes & MethodAttributes.NewSlot) == 0;
        internal string Slot(AssemblySet set, TypeNameFormatter formatter) =>
            SlotName(set, Owner.Assembly, Handle, Name, Definition.DecodeSignature(formatter, Owner.Inst), Owner.Inst, formatter);

        /// <summary>已绑定框架虚方法的分派桥。按声明隔离，用户的同名 new 方法不能冒充 override。</summary>
        internal string? BoundClassSlot(AssemblySet set, TypeNameFormatter formatter) =>
            IsVirtual && (Definition.Attributes & MethodAttributes.Final) == 0 &&
            FrameworkAssembly.IsFramework(Owner.Assembly) && !TypeFacts.IsInterfaceDefinition(Owner.Assembly, Owner.Type)
                ? "$v" + Owner.ClassName + "$" + Slot(set, formatter) : null;
    }

    /// <summary>生成声明、调用和委托共享的 JS 属性名。接口按封闭类型隔离，类重写沿用基槽。</summary>
    internal static string SlotName(AssemblySet set, LoadedAssembly assembly, MethodDefinitionHandle handle,
        string name, MethodSignature<TypeInfo> signature, Instantiation inst, TypeNameFormatter formatter)
    {
        var simple = TypePlan.MangledMethodName(name, signature, inst.MethodArgs);
        if (!signature.Header.IsInstance || name == ".ctor") return simple;
        var declaring = new Owner(assembly, assembly.Metadata.GetMethodDefinition(handle).GetDeclaringType(), inst);
        if (TypeFacts.IsInterfaceDefinition(assembly, declaring.Type))
            return "$i" + declaring.ClassName + "$" + simple;

        // A hiding declaration gets its own property, including a new virtual
        // slot. Only overrides inherit that property's identity.
        var root = new Method(declaring, handle);
        string? text = null;
        foreach (var owner in declaring.Hierarchy(set, formatter, includeSelf: false))
        {
            text ??= Naming.MethodSignatureText(signature, name);
            if (owner.Assembly.FindMethod(owner.Type, name, text, owner.Inst, formatter) is not { } found) continue;
            var inherited = new Method(owner, found);
            if (!inherited.Definition.DecodeSignature(formatter, owner.Inst).Header.IsInstance) continue;
            if (!root.Overrides) return simple + "$" + root.Owner.ClassName;
            if (inherited.IsVirtual) root = inherited;
        }
        return simple;
    }

    /// <summary>在选择框架适配之前解析已确定的重写。闭包与调用绑定共享同一目标。</summary>
    /// <remarks>constrained. 调用用户结构体的接口实现或重写时，接收者是原值的地址。
    /// 将接口调用交给载体会丢失用户实现和对原存储的修改。引用接收者仍保留接口分派。</remarks>
    internal static Method? ResolveKnownOverride(AssemblySet set, LoadedAssembly from, RawCall call,
        DispatchReceiver receiver, ILOpCode opcode, TypeInfo? constraint, TypeNameFormatter formatter)
    {
        Owner candidate;
        if (constraint != null)
        {
            if (!TypeFacts.TryResolve(set, from, constraint, out var image, out var type) ||
                !WebProjection.IsHost(image, type) && (FrameworkAssembly.IsFramework(image) ||
                    !TypeFacts.IsValueTypeDefinition(set, image, type, formatter))) return null;
            candidate = new(image, type, new(constraint.Args, call.MethodArgs));
        }
        else if (receiver.Sources is [{ } source])
        {
            var (image, type, exact, arguments) = source;
            if (arguments.IsDefault) arguments = [];
            if (image.Metadata.GetTypeDefinition(type).GetGenericParameters().Count != arguments.Length) return null;
            if (WebProjection.IsHost(image, type))
            {
                // 入口参数可能是整次编译对该平台程序集的唯一引用。
                if (set.Find(image.Name) == null) set.LoadFile(image.Path);
            }
            // 构造和装箱都能确定框架虚槽的业务重写。只替换目标，保留原接收者的表示和判空。
            // ldvirtftn 保留原声明身份，使同一委托经宽、窄两种接收者取得时仍可比较。
            else if (!exact || opcode != ILOpCode.Callvirt || !call.IsFramework || set.Find(image.Name) != image ||
                FrameworkAssembly.IsFramework(image) || WebProjection.IsPlatform(image)) return null;
            candidate = new(image, type, new(arguments, call.MethodArgs));
        }
        else return null;
        return ResolveOverride(set, from, call, candidate, formatter, allowInterface: constraint != null);
    }

    /// <summary>用原声明的虚槽核实具体重写。托管分派与框架适配不能把同名隐藏成员当成重写。</summary>
    internal static Method? ResolveOverride(AssemblySet set, LoadedAssembly from, RawCall call,
        Owner candidate, TypeNameFormatter formatter, bool allowInterface = false)
    {
        if (!TypeFacts.TryResolve(set, from, call.Parent, out var owner, out var declaring) ||
            !allowInterface && TypeFacts.IsInterfaceDefinition(owner, declaring) ||
            call.Resolve(owner, declaring, formatter) is not { } method) return null;
        var slot = new Method(new(owner, declaring, call.Context), method);
        if (!slot.IsVirtual || Resolve(set, formatter, candidate, slot) is not { } target) return null;
        return target.Owner == candidate || WebProjection.IsHost(target.Owner.Assembly, target.Owner.Type) ? target : null;
    }

    /// <summary>在已知接收类型上查找实例实现。缺少接口映射或可执行的默认体时返回 null。</summary>
    /// <remarks>每层先检查 MethodImpl，再匹配公开方法。只有类层次没有实现时才考虑默认接口体。</remarks>
    internal static Method? Resolve(AssemblySet set, TypeNameFormatter formatter, Owner receiver, Method declaration)
    {
        var name = declaration.Name;
        var signature = declaration.Definition.DecodeSignature(formatter, declaration.Owner.Inst);
        var text = Naming.MethodSignatureText(signature, name);
        if (!TypeFacts.IsInterfaceDefinition(declaration.Owner.Assembly, declaration.Owner.Type))
            return FindVirtual(set, formatter, receiver, declaration, name, text);

        // 精确的接口映射优先于变体。匹配变体后必须换回实现方的闭合签名，
        // 例如 IEqualityComparer<object> 的显式实现接收 object，而调用点可以传 string。
        if (!declaration.Owner.Inst.TypeArgs.IsEmpty &&
            !Implements(set, formatter, receiver, declaration.Owner) &&
            VariantInterface(set, formatter, receiver, declaration.Owner) is { } variant)
        {
            declaration = new Method(variant, declaration.Handle);
            text = Naming.MethodSignatureText(declaration.Definition.DecodeSignature(formatter, variant.Inst), name);
        }

        // 从最派生的接口声明层开始匹配。派生类单独声明的 new 方法不能改写继承来的接口映射。
        var declared = false;
        // 接口契约可以由框架基类声明，再由业务派生类重写抽象槽。
        // 查找声明需要完整基类链，是否有可发射的托管布局由调用方另行判断。
        foreach (var owner in receiver.Hierarchy(set, formatter, includeFramework: true))
        {
            if (!declared)
            {
                if (!Declares(set, formatter, owner, declaration.Owner)) continue;
                declared = true;
            }
            if (ExplicitBody(set, formatter, owner, declaration, name, text) is { } explicitBody)
                return explicitBody;
            if (owner.Assembly.FindMethod(owner.Type, name, text, owner.Inst, formatter) is { } method)
            {
                var candidate = new Method(owner, method);
                if ((candidate.Definition.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public)
                    return FindVirtual(set, formatter, receiver, candidate, name, text);
            }
        }
        return declared ? ResolveDefaultBody(set, formatter, receiver, declaration, name, text) : null;
    }

    private static Owner? VariantInterface(AssemblySet set, TypeNameFormatter formatter, Owner receiver, Owner contract)
    {
        foreach (var owner in receiver.Hierarchy(set, formatter, includeFramework: true))
            foreach (var row in owner.Definition.GetInterfaceImplementations())
            {
                var handle = owner.Assembly.Metadata.GetInterfaceImplementation(row).Interface;
                var iface = TokenResolver.TypeOf(owner.Assembly, handle, formatter, owner.Inst);
                if (TypeFacts.TryResolve(set, owner.Assembly, iface, out var image, out var type) &&
                    image == contract.Assembly && type == contract.Type &&
                    TypeVariance.Accepts(set, formatter, image, type, iface.Args, contract.Inst.TypeArgs))
                    return new(image, type, new(iface.Args, contract.Inst.MethodArgs));
            }
        return null;
    }

    private static Method? ResolveDefaultBody(AssemblySet set, TypeNameFormatter formatter, Owner receiver,
        Method declaration, string name, string text)
    {
        List<Method> defaults = [];
        foreach (var owner in receiver.Hierarchy(set, formatter))
            CollectDefaults(set, formatter, owner, declaration, name, text, defaults);
        return SelectDefault(declaration, defaults);
    }

    // 静态与实例分派都要求唯一的最具体实现。先保留互不继承的候选，后续接口
    // 仍可能同时覆盖二者。以封闭元数据身份判重，避免依赖 JS 名称和声明顺序。
    private static void CollectDefaults(AssemblySet set, TypeNameFormatter formatter, Owner receiver,
        Method declaration, string name, string text, List<Method> defaults)
    {
        foreach (var method in InterfaceBodies(set, formatter, receiver, declaration, name, text))
        {
            var owner = method.Owner;
            if (defaults.Any(m => SameOwner(set, m.Owner, owner) || Declares(set, formatter, m.Owner, owner))) continue;
            defaults.RemoveAll(m => Declares(set, formatter, owner, m.Owner));
            defaults.Add(method);
        }
    }

    private static bool SameOwner(AssemblySet set, Owner left, Owner right) =>
        left.Assembly == right.Assembly && left.Type == right.Type &&
        SameArguments(set, left.Assembly, left.Inst.TypeArgs.AsSpan(), right.Inst.TypeArgs.AsSpan());

    private static Method? SelectDefault(Method declaration, List<Method> defaults)
    {
        if (defaults.Count > 1) return null;
        var selected = defaults.Count == 1 ? defaults[0] : declaration;
        return selected.Definition.RelativeVirtualAddress == 0 ? null : selected;
    }

    /// <summary>在当前层逐个解析 InterfaceImpl。接口实参来自接收类型，方法实参来自原调用点。</summary>
    private static IEnumerable<Method> InterfaceBodies(AssemblySet set, TypeNameFormatter formatter, Owner owner,
        Method declaration, string name, string text)
    {
        foreach (var entry in owner.Definition.GetInterfaceImplementations())
        {
            var handle = owner.Assembly.Metadata.GetInterfaceImplementation(entry).Interface;
            var info = TokenResolver.TypeOf(owner.Assembly, handle, formatter, owner.Inst);
            if (!TypeFacts.TryResolve(set, owner.Assembly, info, out var assembly, out var type)) continue;
            var iface = new Owner(assembly, type, new(info.Args, owner.Inst.MethodArgs));
            if (ExplicitBody(set, formatter, iface, declaration, name, text) is { } method)
                yield return method;
        }
    }

    /// <summary>匹配 MethodImpl 指向的声明。跨程序集的 MemberRef 还须匹配封闭类型和替换实参后的完整签名。</summary>
    private static Method? ExplicitBody(AssemblySet set, TypeNameFormatter formatter, Owner owner,
        Method declaration, string name, string text)
    {
        var metadata = owner.Assembly.Metadata;
        foreach (var entry in owner.Definition.GetMethodImplementations())
        {
            var impl = metadata.GetMethodImplementation(entry);
            if (impl.MethodBody.Kind != HandleKind.MethodDefinition) continue;
            bool matches = impl.MethodDeclaration.Kind == HandleKind.MethodDefinition &&
                owner.Assembly == declaration.Owner.Assembly && impl.MethodDeclaration == declaration.Handle;
            if (impl.MethodDeclaration.Kind == HandleKind.MemberReference)
            {
                var reference = metadata.GetMemberReference((MemberReferenceHandle)impl.MethodDeclaration);
                matches = metadata.StringComparer.Equals(reference.Name, name) &&
                    Matches(set, formatter, owner, reference.Parent, declaration.Owner) &&
                    Naming.MethodSignatureText(reference.DecodeMethodSignature(formatter, declaration.Owner.Inst), name) == text;
            }
            if (matches) return new Method(owner, (MethodDefinitionHandle)impl.MethodBody);
        }
        return null;
    }

    /// <summary>清单展开基类时，判断该虚槽是否已由更近的声明实现。派生层按从最派生到直接子类的顺序传入。</summary>
    /// <remarks>从声明往下找首次重声明。新槽会遮蔽原槽，后续 override 只替换新槽。协变返回须按 MethodImpl 判断。</remarks>
    internal static bool IsOverridden(AssemblySet set, TypeNameFormatter formatter, Method declaration,
        IReadOnlyList<Owner> descendants)
    {
        if (!declaration.IsVirtual || descendants.Count == 0) return false;
        var name = declaration.Name;
        var text = Naming.MethodSignatureText(declaration.Definition.DecodeSignature(formatter, declaration.Owner.Inst), name);
        for (int i = descendants.Count - 1; i >= 0; i--)
        {
            var owner = descendants[i];
            if (ExplicitBody(set, formatter, owner, declaration, name, text) != null) return true;
            if (owner.Assembly.FindMethod(owner.Type, name, text, owner.Inst, formatter) is { } handle)
                return new Method(owner, handle).Overrides;
        }
        return false;
    }

    private static Method FindVirtual(AssemblySet set, TypeNameFormatter formatter, Owner receiver,
        Method declaration, string name, string text)
    {
        if (!declaration.IsVirtual || (declaration.Definition.Attributes & MethodAttributes.Final) != 0) return declaration;
        string? slot = null;
        foreach (var owner in receiver.Hierarchy(set, formatter))
        {
            if (owner.Type == declaration.Owner.Type && owner.Assembly == declaration.Owner.Assembly) break;
            // A covariant return is a MethodImpl mapping to the base slot.
            // Its body can be marked NewSlot and has a different return type.
            if (ExplicitBody(set, formatter, owner, declaration, name, text) is { } body)
                return body;
            if (owner.Assembly.FindMethod(owner.Type, name, text, owner.Inst, formatter) is { } handle)
            {
                var candidate = new Method(owner, handle);
                if (candidate.Overrides && candidate.Slot(set, formatter) == (slot ??= declaration.Slot(set, formatter)))
                    return candidate;
            }
        }
        return declaration;
    }

    /// <summary>基类和 InterfaceImpl 的实参均由当前层替换。用于匹配已知不变的闭合接收上界。</summary>
    internal static bool Implements(AssemblySet set, TypeNameFormatter formatter, Owner receiver, Owner contract)
    {
        bool isInterface = TypeFacts.IsInterfaceDefinition(contract.Assembly, contract.Type);
        foreach (var owner in receiver.Hierarchy(set, formatter, includeFramework: true))
            if (SameOwner(set, owner, contract) || isInterface && Declares(set, formatter, owner, contract)) return true;
        return false;
    }

    private static bool Declares(AssemblySet set, TypeNameFormatter formatter, Owner owner, Owner contract)
    {
        foreach (var entry in owner.Definition.GetInterfaceImplementations())
            if (Matches(set, formatter, owner, owner.Assembly.Metadata.GetInterfaceImplementation(entry).Interface, contract))
                return true;
        return false;
    }

    private static bool Matches(AssemblySet set, TypeNameFormatter formatter, Owner owner, EntityHandle handle, Owner contract)
    {
        var info = TokenResolver.TypeOf(owner.Assembly, handle, formatter, owner.Inst);
        return TypeFacts.TryResolve(set, owner.Assembly, info, out var assembly, out var type) &&
            assembly == contract.Assembly && type == contract.Type &&
            SameArguments(set, owner.Assembly, info.Args.AsSpan(), contract.Inst.TypeArgs.AsSpan());
    }

    internal static bool SameArguments(AssemblySet set, LoadedAssembly assembly,
        ReadOnlySpan<TypeInfo> left, ReadOnlySpan<TypeInfo> right)
    {
        if (left.Length != right.Length) return false;
        for (int i = 0; i < left.Length; i++)
            if (!FrameworkTypeInfo.SameType(set, assembly, left[i], right[i])) return false;
        return true;
    }
}
