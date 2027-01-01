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
            FrameworkTypeInfo.SameArguments(set, Assembly, Arguments.AsSpan(), arguments.AsSpan()));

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

        /// <summary>沿继承边传递声明中的类型形参。方法形参必须保留 !!n，不能代入调用点的实参。</summary>
        internal Instantiation BaseDeclaration(TypeNameFormatter formatter, Instantiation declaration) =>
            Definition.BaseType.Kind == HandleKind.TypeSpecification
                ? new(TokenResolver.TypeOf(Assembly, Definition.BaseType, formatter, declaration).Args, [])
                : Instantiation.Empty;

        internal string ClassKey => TypePlan.InternalTypeKey(Assembly, Type, Inst.TypeArgs);
    }

    /// <summary>由声明上下文和 MethodDef 唯一确定的方法实例。槽名必须使用该上下文解码签名。</summary>
    internal readonly record struct Method(Owner Owner, MethodDefinitionHandle Handle)
    {
        internal MethodDefinition Definition => Owner.Assembly.Metadata.GetMethodDefinition(Handle);
        internal string Name => Owner.Assembly.Metadata.GetString(Definition.Name);
        internal bool IsVirtual => (Definition.Attributes & MethodAttributes.Virtual) != 0;
        internal bool Overrides => IsVirtual && (Definition.Attributes & MethodAttributes.NewSlot) == 0;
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
    internal static Method? Resolve(AssemblySet set, TypeNameFormatter formatter, Owner receiver, Method declaration,
        IEnumerable<Owner>? implementationChain = null)
    {
        if (!TypeFacts.IsInterfaceDefinition(declaration.Owner.Assembly, declaration.Owner.Type))
        {
            // 开放定义相同仍可能是不同的类槽。FindVirtual 在未找到重写时返回声明本身，
            // 只有接收者的基类链确实含有该闭合声明才能采用这个继承实现。
            if (!declaration.Owner.Inst.TypeArgs.IsDefaultOrEmpty &&
                !Implements(set, formatter, receiver, declaration.Owner)) return null;
            return FindVirtual(set, formatter, receiver, declaration, implementationChain);
        }

        // 精确的接口映射优先于变体。匹配变体后必须换回实现方的闭合签名，
        // 例如 IEqualityComparer<object> 的显式实现接收 object，而调用点可以传 string。
        if (!declaration.Owner.Inst.TypeArgs.IsEmpty &&
            !Implements(set, formatter, receiver, declaration.Owner) &&
            VariantInterface(set, formatter, receiver, declaration.Owner) is { } variant)
            declaration = new Method(variant, declaration.Handle);
        var name = declaration.Name;
        // 以声明接口的类为起点匹配两个开放签名。派生类单独声明的 new 方法
        // 不能改写继承来的接口映射，闭合时偶然相等的两个重载也不能共享槽。
        MethodSignature<TypeInfo>? signature = null;
        var context = Instantiation.Empty;
        // 接口契约可以由框架基类声明，再由业务派生类重写抽象槽。
        // 查找声明需要完整基类链，是否有可发射的托管布局由调用方另行判断。
        foreach (var owner in receiver.Hierarchy(set, formatter, includeFramework: true))
        {
            if (!signature.HasValue)
            {
                if (InterfaceDeclaration(set, formatter, owner, declaration.Owner) is not { } contract) continue;
                signature = declaration.Definition.DecodeSignature(formatter, contract);
            }
            if (ExplicitBody(set, formatter, owner, declaration) is { } explicitBody)
                return explicitBody;
            if (owner.Assembly.FindMethod(owner.Type, name, signature.Value, context, formatter) is { } method)
            {
                var candidate = new Method(owner, method);
                if ((candidate.Definition.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public)
                    return FindVirtual(set, formatter, receiver, candidate, implementationChain);
            }
            context = owner.BaseDeclaration(formatter, context);
        }
        return signature.HasValue ? ResolveDefaultBody(set, formatter, receiver, declaration) : null;
    }

    private static Instantiation? InterfaceDeclaration(AssemblySet set, TypeNameFormatter formatter, Owner owner, Owner contract)
    {
        foreach (var (type, declaration) in TypeFacts.AssignableDeclarations(set, owner.Assembly, owner.Type, formatter,
                     owner.Inst.TypeArgs, interfacesOnly: true, preserveParameters: true).Skip(1))
            if (type.Owner == contract.Assembly && type.Handle == contract.Type &&
                FrameworkTypeInfo.SameArguments(set, owner.Assembly, type.Args.AsSpan(), contract.Inst.TypeArgs.AsSpan()))
                return declaration;
        return null;
    }

    private static Owner? VariantInterface(AssemblySet set, TypeNameFormatter formatter, Owner receiver, Owner contract)
    {
        foreach (var owner in receiver.Hierarchy(set, formatter, includeFramework: true))
            foreach (var iface in Interfaces(set, formatter, owner))
                if (iface.Assembly == contract.Assembly && iface.Type == contract.Type &&
                    TypeVariance.Accepts(set, formatter, iface.Assembly, iface.Type, iface.Inst.TypeArgs, contract.Inst.TypeArgs))
                    return iface;
        return null;
    }

    private static Method? ResolveDefaultBody(AssemblySet set, TypeNameFormatter formatter, Owner receiver,
        Method declaration)
    {
        List<Method> defaults = [];
        foreach (var owner in receiver.Hierarchy(set, formatter))
            CollectDefaults(set, formatter, owner, declaration, defaults);
        return SelectDefault(declaration, defaults);
    }

    // 静态与实例分派都要求唯一的最具体实现。先保留互不继承的候选，后续接口
    // 仍可能同时覆盖二者。以封闭元数据身份判重，避免依赖 JS 名称和声明顺序。
    private static void CollectDefaults(AssemblySet set, TypeNameFormatter formatter, Owner receiver,
        Method declaration, List<Method> defaults)
    {
        foreach (var method in InterfaceBodies(set, formatter, receiver, declaration))
        {
            var owner = method.Owner;
            if (defaults.Any(m => SameOwner(set, m.Owner, owner) || Declares(set, formatter, m.Owner, owner))) continue;
            defaults.RemoveAll(m => Declares(set, formatter, owner, m.Owner));
            defaults.Add(method);
        }
    }

    private static bool SameOwner(AssemblySet set, Owner left, Owner right) =>
        left.Assembly == right.Assembly && left.Type == right.Type &&
        FrameworkTypeInfo.SameArguments(set, left.Assembly, left.Inst.TypeArgs.AsSpan(), right.Inst.TypeArgs.AsSpan());

    private static Method? SelectDefault(Method declaration, List<Method> defaults)
    {
        if (defaults.Count > 1) return null;
        var selected = defaults.Count == 1 ? defaults[0] : declaration;
        return selected.Definition.RelativeVirtualAddress == 0 ? null : selected;
    }

    /// <summary>类的接口声明沿 InterfaceImpl 传递闭包展开。基类由调用方逐层处理，以保留首次声明映射的位置。</summary>
    private static IEnumerable<Owner> Interfaces(AssemblySet set, TypeNameFormatter formatter, Owner owner)
    {
        foreach (var info in TypeFacts.AssignableTypes(set, owner.Assembly, owner.Type, formatter,
                     owner.Inst.TypeArgs, interfacesOnly: true).Skip(1))
            if (info is { Owner: { } image, Handle: { Kind: HandleKind.TypeDefinition } handle })
                yield return new(image, (TypeDefinitionHandle)handle, new(info.Args, owner.Inst.MethodArgs));
    }

    private static IEnumerable<Method> InterfaceBodies(AssemblySet set, TypeNameFormatter formatter, Owner owner,
        Method declaration)
    {
        foreach (var iface in Interfaces(set, formatter, owner))
            if (ExplicitBody(set, formatter, iface, declaration) is { } method)
                yield return method;
    }

    /// <summary>先匹配闭合接口，再按开放声明解析 MethodImpl，防止实参替换把两个接口槽合并。</summary>
    private static Method? ExplicitBody(AssemblySet set, TypeNameFormatter formatter, Owner owner,
        Method declaration)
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
                matches = metadata.StringComparer.Equals(reference.Name, declaration.Name) &&
                    Matches(set, formatter, owner, reference.Parent, declaration.Owner) &&
                    declaration.Owner.Assembly.FindMethod(declaration.Owner.Type, declaration.Name,
                        reference.DecodeMethodSignature(formatter, Instantiation.Empty), Instantiation.Empty, formatter) == declaration.Handle;
            }
            if (matches) return new Method(owner, (MethodDefinitionHandle)impl.MethodBody);
        }
        return null;
    }

    /// <summary>清单与真实派发使用相同的根槽。传入的派生链已包含所需的框架类型。</summary>
    internal static bool IsOverridden(AssemblySet set, TypeNameFormatter formatter, Method declaration,
        IReadOnlyList<Owner> descendants) =>
        descendants.Count != 0 && FindVirtual(set, formatter, descendants[0], declaration, descendants) != declaration;

    /// <summary>基类和 InterfaceImpl 的实参均由当前层替换。用于匹配已知不变的闭合接收上界。</summary>
    internal static bool Implements(AssemblySet set, TypeNameFormatter formatter, Owner receiver, Owner contract)
    {
        bool isInterface = TypeFacts.IsInterfaceDefinition(contract.Assembly, contract.Type);
        foreach (var owner in receiver.Hierarchy(set, formatter, includeFramework: true))
            if (SameOwner(set, owner, contract) || isInterface && Declares(set, formatter, owner, contract)) return true;
        return false;
    }

    private static bool Declares(AssemblySet set, TypeNameFormatter formatter, Owner owner, Owner contract) =>
        Interfaces(set, formatter, owner).Any(iface => SameOwner(set, iface, contract));

    private static bool Matches(AssemblySet set, TypeNameFormatter formatter, Owner owner, EntityHandle handle, Owner contract)
    {
        var info = TokenResolver.TypeOf(owner.Assembly, handle, formatter, owner.Inst);
        return TypeFacts.TryResolve(set, owner.Assembly, info, out var assembly, out var type) &&
            assembly == contract.Assembly && type == contract.Type &&
            FrameworkTypeInfo.SameArguments(set, owner.Assembly, info.Args.AsSpan(), contract.Inst.TypeArgs.AsSpan());
    }
}
