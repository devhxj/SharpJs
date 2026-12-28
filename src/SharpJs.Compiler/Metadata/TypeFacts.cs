using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Metadata;

/// <summary>解析类型定义，判定值复制、委托、初始化和运行时类型身份。</summary>
/// <remarks>
/// 可达性、栈验证和发射共用这些判定。值类型仍可能采用原语、宿主或内联数组表示，
/// 只有普通结构体需要按字段复制。开放定义决定身份，实例化参数决定闭合类型的标签。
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

    internal static TypeInfo? EnumStorage(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
    {
        if (type.Owner == null || !TryResolve(set, type.Owner, type, out var assembly, out var handle)) return null;
        var metadata = assembly.Metadata;
        var definition = metadata.GetTypeDefinition(handle);
        if (definition.BaseType.IsNil ||
            TokenResolver.TypeOf(assembly, definition.BaseType, formatter, Instantiation.Empty).Display != "System.Enum") return null;
        foreach (var field in definition.GetFields())
        {
            var member = metadata.GetFieldDefinition(field);
            if ((member.Attributes & FieldAttributes.Static) == 0)
                return member.DecodeSignature(formatter, Instantiation.Empty);
        }
        return null;
    }

    internal static bool IsStructType(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
        => !IsPrimitiveValueType(type) && !NullableTypeInfo.IsNullable(type) &&
           !BindingTable.IsRuntimeProjection(set, type) &&
           !IsDecimal(type) &&
           !TypeShapeInfo.HasByReferenceShape(type) &&
           !TypeShapeInfo.HasVectorShape(type) &&
           !IsInlineArray(set, type, formatter) &&
           IsValueType(set, type, formatter) &&
           EnumStorage(set, type, formatter) == null &&
           !IsHostValue(set, type);

    // 宿主值的复制规则由生成器核实过的映像和令牌决定。应用中的同名特性不能改变值类型语义。
    private static bool IsHostValue(AssemblySet set, TypeInfo type) =>
        type.Owner is { } owner && TryResolve(set, owner, type, out var assembly, out var handle) &&
        WhiteList.Find(assembly) is { } source &&
        source.HostTypes.Contains(System.Reflection.Metadata.Ecma335.MetadataTokens.GetToken(handle));

    internal static bool IsDelegateType(AssemblySet set, LoadedAssembly owner, TypeInfo type, TypeNameFormatter formatter)
    {
        if (TryResolve(set, owner, type, out var asm, out var def))
            return IsDelegateDefinition(set, asm, def, formatter);
        return WhiteList.FrameworkDelegates.ContainsKey(type.DefinitionName) && FrameworkAssembly.IsCoreScope(type);
    }

    /// <summary>优先读取实际委托定义。缺少框架映像时使用同一元数据规则生成的 Invoke 参数数。</summary>
    internal static int? DelegateParameterCount(AssemblySet set, LoadedAssembly owner, TypeInfo type, TypeNameFormatter formatter)
    {
        if (TryResolve(set, owner, type, out var assembly, out var handle))
            return IsDelegateDefinition(set, assembly, handle, formatter)
                ? TypeShape.DelegateParameterCount(assembly, handle, formatter) : null;
        return WhiteList.FrameworkDelegates.TryGetValue(type.DefinitionName, out var count) &&
            FrameworkAssembly.IsCoreScope(type) ? count : null;
    }

    internal static bool IsDelegateDefinition(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
        => TypeShape.DelegateBase(assembly, handle, formatter) is { } parent &&
            FrameworkTypeInfo.IsCoreIdentity(set, assembly, parent, parent.DefinitionName);

    internal static bool IsInlineArray(AssemblySet set, TypeInfo type, TypeNameFormatter formatter) =>
        InlineArrayLayout(set, type, formatter) != null;

    /// <summary>内联数组以实际定义为准。只有未解析的框架引用才使用构建时记录的布局。</summary>
    /// <remarks>能识别布局但缺少元素信息时，仍按值复制；构造默认值必须报告诊断。</remarks>
    internal static (int Length, TypeInfo? Element)? InlineArrayLayout(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
    {
        if (type.Owner is not { } owner) return null;
        if (TryResolve(set, owner, type, out var asm, out var def))
            return TypeShape.TryGetInlineArrayLength(asm, def, formatter, out var length)
                ? (length, TypeShape.InlineArrayElement(asm, def, formatter, new(type.Args, []))) : null;
        if (!FrameworkAssembly.IsFrameworkScope(type) ||
            !WhiteList.FrameworkInlineArrays.TryGetValue(type.DefinitionName, out var layout)) return null;
        int index = layout.ElementParameter;
        return (layout.Length, (uint)index < (uint)type.Args.Length ? type.Args[index] : null);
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
        if (baseInfo.Display is "System.ValueType" or "System.Enum") return true;
        if (baseInfo.Source == TypeSource.Definition && baseInfo.Owner is not null && baseInfo.Handle is { Kind: HandleKind.TypeDefinition } bh)
            return IsValueTypeDefinition(set, baseInfo.Owner, (TypeDefinitionHandle)bh, formatter);
        return false;
    }

    internal static bool IsInterfaceDefinition(LoadedAssembly assembly, TypeDefinitionHandle handle)
        => assembly.Metadata.GetTypeDefinition(handle).Attributes.HasFlag(TypeAttributes.Interface);

    internal static bool HasPreciseInitializer(MetadataReader metadata, TypeDefinition definition) =>
        !definition.Attributes.HasFlag(System.Reflection.TypeAttributes.BeforeFieldInit) &&
        definition.GetMethods().Any(handle => metadata.StringComparer.Equals(metadata.GetMethodDefinition(handle).Name, ".cctor"));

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

    /// <summary>Computes the full list of assignable type tags (self, bases, interfaces, System.Object) for an internal type.</summary>
    internal static List<string> CollectAssignableTypeTags(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle typeHandle, TypeNameFormatter formatter, ImmutableArray<TypeInfo> typeArgs = default)
    {
        var tags = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        Walk(assembly, typeHandle, typeArgs);
        if (seen.Add("System.Object")) tags.Add("System.Object");
        return tags;

        void Walk(LoadedAssembly asm, TypeDefinitionHandle handle, ImmutableArray<TypeInfo> args)
        {
            var inst = args.IsDefaultOrEmpty ? Instantiation.Empty : new Instantiation(args, ImmutableArray<TypeInfo>.Empty);
            var tag = Naming.TypeWithArgs(asm.TypeName(handle), args);
            if (!seen.Add(tag)) return;
            tags.Add(tag);
            var def = asm.Metadata.GetTypeDefinition(handle);
            foreach (var ifaceHandle in def.GetInterfaceImplementations())
            {
                var iface = TokenResolver.TypeOf(asm, asm.Metadata.GetInterfaceImplementation(ifaceHandle).Interface, formatter, inst);
                var ifaceTag = RuntimeTypeTag(iface);
                if (TryResolve(set, asm, iface, out var iAsm, out var iDef)) Walk(iAsm, iDef, iface.Args);
                else if (seen.Add(ifaceTag)) tags.Add(ifaceTag);
            }
            if (!def.BaseType.IsNil)
            {
                var baseInfo = TokenResolver.TypeOf(asm, def.BaseType, formatter, inst);
                if (baseInfo.Display == "System.Object") return;
                if (TryResolve(set, asm, baseInfo, out var bAsm, out var bDef)) Walk(bAsm, bDef, baseInfo.Args);
                else if (seen.Add(RuntimeTypeTag(baseInfo))) tags.Add(RuntimeTypeTag(baseInfo));
            }
        }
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
