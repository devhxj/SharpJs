using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Metadata;

/// <summary>解析类型定义，判定值复制、委托、初始化和运行时类型身份。</summary>
/// <remarks>
/// 可达性、栈验证和发射共用这些判定。值类型仍可能采用原语、宿主或内联数组表示。
/// 开放定义决定身份，实例化参数决定闭合类型的标签。
/// </remarks>
internal static class TypeFacts
{
    internal static bool IsValueType(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
    {
        // 签名中的原语与 box、ldftn 使用的核心库 TypeRef 表示同一个值类型。
        // 缺少实现映像时也要核实声明范围，不能把同名业务类当作原语。
        if (IsPrimitiveValueType(type) || IsDecimal(type)) return true;
        return type.Owner is { } owner && TryResolve(set, owner, type, out var assembly, out var definition) &&
            IsValueTypeDefinition(set, assembly, definition, formatter);
    }

    internal static bool IsPrimitiveValueType(TypeInfo type) =>
        PrimitiveSignature.IsValue(TypeShapeInfo.PrimitiveCode(type));

    private static bool IsDecimal(TypeInfo type) =>
        type.Source == TypeSource.Other ? type.Display is "System.Decimal" or "decimal"
            : type.Display == "System.Decimal" && FrameworkAssembly.IsCoreScope(type);

    /// <summary>有独立字段布局的结构体。内联数组按元素存储，不生成同名 JS 类。</summary>
    internal static bool IsStructType(AssemblySet set, TypeInfo type, TypeNameFormatter formatter) =>
        !NullableTypeInfo.IsNullable(type) && NeedsValueCopy(set, type, formatter) && !IsInlineArray(set, type, formatter);

    /// <summary>按值传递时必须隔离可变存储的表示。内联数组与普通结构体共享复制和写回规则。</summary>
    internal static bool NeedsValueCopy(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
        // Nullable<T>.Equals 和 GetHashCode 可以修改原位置的 T。只在取 Value 时复制会让两个包装共享可变字段。
        => NullableTypeInfo.TryGetUnderlying(type, out var payload) ? NeedsValueCopy(set, payload, formatter) :
           !IsPrimitiveValueType(type) &&
           !BindingTable.IsRuntimeProjection(set, type) &&
           !IsDecimal(type) &&
           !TypeShapeInfo.HasByReferenceShape(type) &&
           !TypeShapeInfo.HasVectorShape(type) &&
           IsValueType(set, type, formatter) &&
           formatter.EnumStorage(type) == null &&
           !IsHostValue(set, type);

    /// <summary>长元组只散列末尾八项。Rest 已经有八项时，本层七个普通字段都不会调用 GetHashCode。</summary>
    internal static int TupleHashStart(TypeInfo tuple) =>
        tuple.Args.Length == Ir.TupleLayout.Width && FrameworkTypeInfo.IsValueTuple(tuple.Args[^1])
            ? Math.Max(0, tuple.Args[^1].Args.Length - 1) : 0;

    /// <summary>每层元组分别描述复制、可空载荷和散列范围。第八项的 Rest 持有自己的布局。</summary>
    internal static int TupleLayoutMask(AssemblySet set, TypeInfo tuple, TypeNameFormatter formatter)
    {
        int mask = TupleHashStart(tuple) << Ir.TupleLayout.HashStartOffset;
        for (int i = 0; i < tuple.Args.Length; i++)
        {
            if (NeedsValueCopy(set, tuple.Args[i], formatter)) mask |= 1 << i;
            if (NullableTypeInfo.IsNullable(tuple.Args[i])) mask |= 1 << (Ir.TupleLayout.NullableOffset + i);
        }
        return mask;
    }

    // 只有已核实的 Web 声明能改变值复制语义。应用中的同名特性不具有宿主身份。
    internal static bool IsHostValue(AssemblySet set, TypeInfo type) =>
        type.Owner is { } owner && TryResolve(set, owner, type, out var assembly, out var handle) &&
        WebProjection.IsHost(assembly, handle);

    internal static bool IsDelegateType(AssemblySet set, LoadedAssembly owner, TypeInfo type, TypeNameFormatter formatter) =>
        TryResolve(set, owner, type, out var assembly, out var handle) &&
        IsDelegateDefinition(set, assembly, handle, formatter);

    /// <summary>从委托定义的 Invoke 签名确定实际参数个数。</summary>
    internal static int? DelegateParameterCount(AssemblySet set, LoadedAssembly owner, TypeInfo type, TypeNameFormatter formatter) =>
        TryResolve(set, owner, type, out var assembly, out var handle) &&
        IsDelegateDefinition(set, assembly, handle, formatter)
            ? TypeShape.DelegateParameterCount(assembly, handle, formatter) : null;

    internal static bool IsDelegateDefinition(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
        => TypeShape.DelegateBase(assembly, handle, formatter) is { } parent &&
            FrameworkTypeInfo.IsCoreIdentity(set, assembly, parent, parent.DefinitionName);

    internal static bool IsInlineArray(AssemblySet set, TypeInfo type, TypeNameFormatter formatter) =>
        InlineArrayLayout(set, type, formatter) != null;

    /// <summary>从实际类型定义读取内联数组长度，并用闭合实参解析元素字段。</summary>
    /// <remarks>能识别布局但缺少元素信息时，仍按值复制；构造默认值必须报告诊断。</remarks>
    internal static (int Length, TypeInfo? Element)? InlineArrayLayout(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
    {
        if (type.Owner is not { } owner || !TryResolve(set, owner, type, out var asm, out var def) ||
            !TypeShape.TryGetInlineArrayLength(asm, def, formatter, out var length)) return null;
        return (length, TypeShape.SingleInstanceField(asm, def, formatter, new(type.Args, [])));
    }

    internal static bool IsOpenGeneric(ImmutableArray<TypeInfo> typeArgs)
    {
        if (typeArgs.IsDefaultOrEmpty) return false;
        foreach (var arg in typeArgs)
        {
            if (arg.Source is TypeSource.GenericParameter or TypeSource.GenericMethodParameter) return true;
            if (IsOpenGeneric(arg.Args)) return true;
        }
        return false;
    }

    internal static bool IsValueTypeDefinition(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
    {
        var baseHandle = assembly.Metadata.GetTypeDefinition(handle).BaseType;
        if (baseHandle.IsNil) return false;
        var baseInfo = TokenResolver.TypeOf(assembly, baseHandle, formatter, Instantiation.Empty);
        // Enum 继承 ValueType，但它本身是所有装箱枚举共用的抽象引用类型。
        if (FrameworkTypeInfo.IsCoreIdentity(set, assembly, baseInfo, typeof(ValueType).FullName!))
            return !FrameworkTypeInfo.IsCoreIdentity(set, assembly, assembly.DefinitionType(handle), typeof(Enum).FullName!);
        if (FrameworkTypeInfo.IsCoreIdentity(set, assembly, baseInfo, typeof(Enum).FullName!)) return true;
        if (baseInfo.Source == TypeSource.Definition && baseInfo.Owner is not null && baseInfo.Handle is { Kind: HandleKind.TypeDefinition } bh)
            return IsValueTypeDefinition(set, baseInfo.Owner, (TypeDefinitionHandle)bh, formatter);
        return false;
    }

    internal static bool IsInterfaceDefinition(LoadedAssembly assembly, TypeDefinitionHandle handle)
        => assembly.Metadata.GetTypeDefinition(handle).Attributes.HasFlag(TypeAttributes.Interface);

    internal static bool HasPreciseInitializer(MetadataReader metadata, TypeDefinition definition) =>
        !definition.Attributes.HasFlag(System.Reflection.TypeAttributes.BeforeFieldInit) &&
        HasStaticInitializer(metadata, definition);

    internal static bool HasStaticInitializer(MetadataReader metadata, TypeDefinition definition) =>
        definition.GetMethods().Any(handle => metadata.StringComparer.Equals(metadata.GetMethodDefinition(handle).Name, ".cctor"));

    /// <summary>空值由比较器先行处理。有值的 Nullable 使用其载荷的比较和散列规则。</summary>
    internal static string ComparisonTag(TypeInfo type) =>
        RuntimeTypeTag(NullableTypeInfo.TryGetUnderlying(type, out var payload) ? payload : type);

    /// <summary>Canonical runtime type tag stored in <c>$type</c> / <c>$types</c> for boxing, <c>isinst</c>, and <c>castclass</c>.</summary>
    internal static string RuntimeTypeTag(TypeInfo type)
    {
        // The CLR spelling of a vector must agree with CreateArray even
        // when the element is another array. Signature aliases are for IL.
        if (TypeShapeInfo.TryGetArray(type, out var element, out int rank))
            return RuntimeTypeTag(element) + type.Display[^(rank + 1)..];
        if (type.IsNamed && !type.Args.IsEmpty)
            return Naming.TypeWithArgs(type.DefinitionName, type.Args);
        return PrimitiveSignature.RuntimeTag(type.Display);
    }

    /// <summary>按声明顺序展开闭合的自身、接口和基类。类型转换、序列元素与运行时标记使用同一组定义。</summary>
    /// <remarks>当前路径按定义防环。分支之间允许同一接口具有不同实参，不能仅按类型名去重。</remarks>
    internal static IEnumerable<TypeInfo> AssignableTypes(AssemblySet set, LoadedAssembly assembly,
        TypeDefinitionHandle definition, TypeNameFormatter formatter, ImmutableArray<TypeInfo> arguments)
    {
        HashSet<(LoadedAssembly, TypeDefinitionHandle)> path = [];
        var seen = new HashSet<(LoadedAssembly, TypeDefinitionHandle, string)>();
        return Walk(assembly, definition, arguments);

        IEnumerable<TypeInfo> Walk(LoadedAssembly image, TypeDefinitionHandle handle, ImmutableArray<TypeInfo> args)
        {
            var inst = args.IsDefaultOrEmpty ? Instantiation.Empty : new Instantiation(args, []);
            if (path.Contains((image, handle)) || !seen.Add((image, handle, inst.Key))) yield break;
            path.Add((image, handle));
            yield return image.DefinitionType(handle) with { GenericArgs = args };
            var row = image.Metadata.GetTypeDefinition(handle);
            foreach (var entry in row.GetInterfaceImplementations())
                foreach (var item in Expand(image, image.Metadata.GetInterfaceImplementation(entry).Interface, inst))
                    yield return item;
            if (!row.BaseType.IsNil)
                foreach (var item in Expand(image, row.BaseType, inst))
                    yield return item;
            path.Remove((image, handle));
        }

        IEnumerable<TypeInfo> Expand(LoadedAssembly image, EntityHandle token, Instantiation inst)
        {
            var info = TokenResolver.TypeOf(image, token, formatter, inst);
            // Object 的转换对所有引用都成立。完整布局统一在末尾追加，工厂和变体判断无须再次展开。
            if (FrameworkTypeInfo.IsObject(set, image, info)) return [];
            return TryResolve(set, image, info, out var parent, out var handle)
                ? Walk(parent, handle, info.Args) : [info];
        }
    }

    /// <summary>用声明返回值的实参闭合工厂类型。工厂可以返回接口，实际对象必须实现该闭合接口。</summary>
    internal static IEnumerable<TypeInfo>? FactoryTypes(AssemblySet set, LoadedAssembly owner, TypeNameFormatter formatter,
        TypeInfo result, string? implementation)
    {
        if (!TryResolve(set, owner, result, out var image, out var handle)) return null;
        if (implementation == null || FrameworkTypeInfo.IsCoreIdentity(set, owner, result, implementation))
            return AssignableTypes(set, image, handle, formatter, result.Args);
        if (!FrameworkTypeInfo.TryFindCoreType(set, implementation, out var factory, out var definition) ||
            factory.Metadata.GetTypeDefinition(definition).GetGenericParameters().Count != result.Args.Length) return null;
        var graph = AssignableTypes(set, factory, definition, formatter, result.Args).ToArray();
        return graph.Any(type => FrameworkTypeInfo.SameType(set, owner, type, result)) ? graph : null;
    }

    /// <summary>为托管布局保留完整的声明图。自举载体只保留身份及可达操作实际观察的类型。</summary>
    internal static List<string> CollectAssignableTypeTags(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle typeHandle,
        TypeNameFormatter formatter, ImmutableArray<TypeInfo> typeArgs = default, IReadOnlyDictionary<string, TypeInfo>? typeTests = null)
    {
        return ProjectTypeTags(set, formatter, AssignableTypes(set, assembly, typeHandle, formatter, typeArgs),
            typeTests, includeDeclarations: true, out _);
    }

    internal static List<string> ProjectTypeTags(AssemblySet set, TypeNameFormatter formatter,
        IEnumerable<TypeInfo> types, IReadOnlyDictionary<string, TypeInfo>? typeTests, bool includeDeclarations,
        out TypeInfo? sequenceElement)
    {
        sequenceElement = null;
        bool ambiguous = false;
        var tags = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        List<string>? variants = null;
        foreach (var type in types)
        {
            var tag = RuntimeTypeTag(type);
            if ((tags.Count == 0 || includeDeclarations || typeTests == null || typeTests.ContainsKey(tag)) &&
                seen.Add(tag)) tags.Add(tag);
            if (type is not { Owner: { } image, Handle: { Kind: HandleKind.TypeDefinition } definition } ||
                type.Args.IsEmpty || !IsInterfaceDefinition(image, (TypeDefinitionHandle)definition)) continue;
            if (type.Args is [var item] && FrameworkTypeInfo.IsCoreIdentity(set, image, type, typeof(IEnumerable<>).FullName!))
            {
                if (sequenceElement != null && !FrameworkTypeInfo.SameType(set, image, sequenceElement, item)) ambiguous = true;
                sequenceElement = item;
            }
            if (typeTests is not { Count: > 0 }) continue;
            foreach (var (target, test) in typeTests)
                if (!seen.Contains(target) && type.DefinitionName == test.DefinitionName &&
                    TypeVariance.Accepts(set, formatter, image, (TypeDefinitionHandle)definition, type.Args, test))
                    (variants ??= []).Add(target);
        }
        if (ambiguous) sequenceElement = null;
        // 变体转换不改变实际实现的接口图。先完整遍历声明，最后只补充可达类型测试需要的别名。
        if (variants != null)
            foreach (var variant in variants)
                if (seen.Add(variant)) tags.Add(variant);
        if (includeDeclarations && seen.Add("System.Object")) tags.Add("System.Object");
        return tags;
    }

    internal static bool TryResolve(AssemblySet set, LoadedAssembly owner, TypeInfo info, out LoadedAssembly assembly, out TypeDefinitionHandle handle)
    {
        if (info.Source == TypeSource.Definition && info.Owner is not null && info.Handle is { Kind: HandleKind.TypeDefinition } dh)
        {
            assembly = info.Owner;
            handle = (TypeDefinitionHandle)dh;
            return true;
        }
        if (info.Source == TypeSource.Reference && info.Handle is { Kind: HandleKind.TypeReference } rh)
            return set.TryResolveType(info.Owner?.Metadata ?? owner.Metadata, (TypeReferenceHandle)rh, out assembly, out handle);
        assembly = null!;
        handle = default;
        return false;
    }

    internal static bool HasDirectBaseInSameSet(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle typeHandle, TypeNameFormatter formatter, out LoadedAssembly baseAsm, out TypeDefinitionHandle baseDef, out ImmutableArray<TypeInfo> baseTypeArgs, ImmutableArray<TypeInfo> typeArgs = default, bool includeFramework = false)
    {
        baseAsm = null!;
        baseDef = default;
        baseTypeArgs = ImmutableArray<TypeInfo>.Empty;
        var baseHandle = assembly.Metadata.GetTypeDefinition(typeHandle).BaseType;
        if (baseHandle.IsNil) return false;
        var inst = typeArgs.IsDefaultOrEmpty ? Instantiation.Empty : new Instantiation(typeArgs, ImmutableArray<TypeInfo>.Empty);
        var baseInfo = TokenResolver.TypeOf(assembly, baseHandle, formatter, inst);
        if (!includeFramework && baseInfo.Display is "System.Object" or "System.ValueType" or "System.Enum") return false;
        if (!TryResolve(set, assembly, baseInfo, out var resolvedAsm, out var resolvedDef)) return false;
        if (!includeFramework && FrameworkAssembly.IsFramework(resolvedAsm)) return false;
        baseAsm = resolvedAsm;
        baseDef = resolvedDef;
        baseTypeArgs = baseInfo.Args;
        return true;
    }
}
