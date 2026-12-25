using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Emit;

/// <summary>
/// Shared naming and classification helpers for internal (non-module) types, structs, value-type detection,
/// and signature-mangled method/constructor names (GOAL §4.2, §5.3, §6.2, §6.4).
/// </summary>
public static class TypePlan
{
    public static bool IsValueType(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
    {
        if (type.Display is "bool" or "char" or "int8" or "uint8" or "int16" or "uint16" or "int32" or "uint32" or "int64" or "uint64" or "float32" or "float64" or "native int" or "native uint" or "System.IntPtr" or "System.UIntPtr" or "System.Decimal")
            return true;
        if (type.Source == TypeSource.Definition && type.Owner is not null && type.Handle is { Kind: HandleKind.TypeDefinition } dh)
            return IsValueTypeDefinition(set, type.Owner, (TypeDefinitionHandle)dh, formatter);
        if (type.Source == TypeSource.Reference && type.Owner is not null && type.Handle is { Kind: HandleKind.TypeReference } rh &&
            set.TryResolveType(type.Owner.Metadata, (TypeReferenceHandle)rh, out var resolvedAsm, out var resolvedDef))
            return IsValueTypeDefinition(set, resolvedAsm, resolvedDef, formatter);
        return false;
    }

    public static bool IsPrimitiveValueType(TypeInfo type)
        => type.Display is
            "bool" or "char" or "int8" or "uint8" or "int16" or "uint16" or "int32" or "uint32" or
            "int64" or "uint64" or "float32" or "float64" or "native int" or "native uint" or
            "System.Boolean" or "System.Char" or "System.SByte" or "System.Byte" or
            "System.Int16" or "System.UInt16" or "System.Int32" or "System.UInt32" or
            "System.Int64" or "System.UInt64" or "System.Single" or "System.Double" or
            "System.IntPtr" or "System.UIntPtr";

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

    public static bool IsStructType(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
        => !IsPrimitiveValueType(type) && !NullableTypeInfo.IsNullable(type) &&
           !BindingTable.IsRuntimeProjection(type.Display) &&
           MarshallingTable.For(type).Kind != ValueKind.Decimal &&
           !type.Display.EndsWith('&') &&
           !type.Display.EndsWith("[]", StringComparison.Ordinal) &&
           !IsInlineArray(set, type, formatter) &&
           IsValueType(set, type, formatter) &&
           EnumStorage(set, type, formatter) == null &&
           !IsHostValue(set, type, formatter);

    private static bool IsHostValue(AssemblySet set, TypeInfo type, TypeNameFormatter formatter) =>
        type.Owner is { } owner && TryResolve(set, owner, type, out var assembly, out var handle) &&
        AttributeDecoder.Decode(assembly,
            assembly.Metadata.GetTypeDefinition(handle).GetCustomAttributes(), formatter, BindingDeclarations.HostAttribute).Any();

    public static bool IsDelegateType(AssemblySet set, LoadedAssembly owner, TypeInfo type, TypeNameFormatter formatter)
    {
        if (TryResolve(set, owner, type, out var asm, out var def))
            return IsDelegateDefinition(set, asm, def, formatter);
        return type.ReferenceAssemblyName is { } scope && IsFrameworkAssembly(scope) &&
               WhiteList.FrameworkDelegates.Contains(type.DefinitionName);
    }

    public static bool IsDelegateDefinition(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
        => TypeShape.IsDelegate(assembly, handle, formatter);

    internal static bool IsInlineArray(AssemblySet set, TypeInfo type, TypeNameFormatter formatter)
    {
        if (type.Owner is not { } owner) return false;
        if (TryResolve(set, owner, type, out var asm, out var def))
            return TypeShape.IsInlineArray(asm, def, formatter);
        return type.ReferenceAssemblyName is { } scope && IsFrameworkAssembly(scope) &&
               WhiteList.FrameworkInlineArrays.ContainsKey(type.DefinitionName);
    }

    public static bool IsOpenGeneric(ImmutableArray<TypeInfo> typeArgs)
    {
        if (typeArgs.IsDefaultOrEmpty) return false;
        foreach (var arg in typeArgs)
        {
            if (arg.Source is TypeSource.GenericParameter or TypeSource.GenericMethodParameter) return true;
            if (IsOpenGeneric(arg.Args)) return true;
        }
        return false;
    }

    public static bool IsValueTypeDefinition(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
    {
        var baseHandle = assembly.Metadata.GetTypeDefinition(handle).BaseType;
        if (baseHandle.IsNil) return false;
        var baseInfo = TokenResolver.TypeOf(assembly, baseHandle, formatter, Instantiation.Empty);
        if (baseInfo.Display is "System.ValueType" or "System.Enum") return true;
        if (baseInfo.Source == TypeSource.Definition && baseInfo.Owner is not null && baseInfo.Handle is { Kind: HandleKind.TypeDefinition } bh)
            return IsValueTypeDefinition(set, baseInfo.Owner, (TypeDefinitionHandle)bh, formatter);
        return false;
    }

    public static bool IsInterfaceDefinition(LoadedAssembly assembly, TypeDefinitionHandle handle)
        => assembly.Metadata.GetTypeDefinition(handle).Attributes.HasFlag(TypeAttributes.Interface);

    /// <summary>Deterministic JS class name for an internal type emitted in <c>types.mjs</c>.</summary>
    public static string InternalTypeJsName(LoadedAssembly assembly, TypeDefinitionHandle handle, ImmutableArray<TypeInfo> typeArgs = default)
    {
        var baseName = JsNaming.EscapeIdentifier("$" + assembly.Name + "_" + GeneratedNames.Type(assembly.TypeName(handle)));
        if (typeArgs.IsDefaultOrEmpty) return baseName;
        return baseName + "__" + string.Join("_", typeArgs.Select(static a => JsNaming.EscapeIdentifier(a.Display)));
    }

    internal static bool HasPreciseInitializer(MetadataReader metadata, TypeDefinition definition) =>
        !definition.Attributes.HasFlag(System.Reflection.TypeAttributes.BeforeFieldInit) &&
        definition.GetMethods().Any(handle => metadata.StringComparer.Equals(metadata.GetMethodDefinition(handle).Name, ".cctor"));

    /// <summary>Canonical runtime type tag stored in <c>$type</c> / <c>$types</c> for boxing, <c>isinst</c>, and <c>castclass</c>.</summary>
    public static string RuntimeTypeTag(TypeInfo type)
    {
        // The CLR spelling of a vector must agree with CreateArray even
        // when the element is another array. Signature aliases are for IL.
        if (type.Source == TypeSource.Other && type.Args is [var element] &&
            type.Display.EndsWith(']') && type.Display.LastIndexOf('[') is var bracket && bracket > 0)
            return RuntimeTypeTag(element) + type.Display[bracket..];
        if (type.IsNamed && !type.Args.IsEmpty)
            return Naming.TypeWithArgs(type.DefinitionName, type.Args);
        return PrimitiveTag(type.Display);
    }

    private static string PrimitiveTag(string name) => name switch
    {
        "bool" => "System.Boolean",
        "char" => "System.Char",
        "int8" => "System.SByte",
        "uint8" => "System.Byte",
        "int16" => "System.Int16",
        "uint16" => "System.UInt16",
        "int32" => "System.Int32",
        "uint32" => "System.UInt32",
        "int64" => "System.Int64",
        "uint64" => "System.UInt64",
        "native int" => "System.IntPtr",
        "native uint" => "System.UIntPtr",
        "float32" => "System.Single",
        "float64" => "System.Double",
        "string" => "System.String",
        "object" => "System.Object",
        _ => name,
    };

    /// <summary>
    /// Signature-mangled JS method name for internal/instance/private methods so overloads never collide while
    /// virtual overrides share the exact same name across base and derived classes.
    /// </summary>
    public static string MangledMethodName(string rawName, MethodSignature<TypeInfo> signature, ImmutableArray<TypeInfo> methodArgs = default)
    {
        var basePart = rawName switch
        {
            ".ctor" => "$ctor",
            ".cctor" => "$cctor",
            _ => JsNaming.EscapeIdentifier(GeneratedNames.Method(rawName)),
        };
        var name = signature.ParameterTypes.Length == 0
            ? basePart + "__"
            : basePart + "__" + string.Join("_", signature.ParameterTypes.Select(static p => JsNaming.EscapeIdentifier(p.Display)));
        if (!methodArgs.IsDefaultOrEmpty)
            name += "__G_" + string.Join("_", methodArgs.Select(static a => JsNaming.EscapeIdentifier(a.Display)));
        return name;
    }

    internal static string ModuleMethodName(ModuleRecord module, MethodDefinitionHandle handle,
        string rawName, ImmutableArray<TypeInfo> methodArgs, TypeNameFormatter formatter)
    {
        var assembly = module.Assembly;
        var metadata = assembly.Metadata;
        var method = metadata.GetMethodDefinition(handle);
        // PlanModule emits one erased declaration per public export, including for closed calls and ldftn.
        var isExport = ModuleRecord.IsExport(method);
        if (module.Names?.TryGetValue(handle, out var alias) == true)
            return isExport || methodArgs.IsDefaultOrEmpty ? alias : MangledModuleGenericMethodName(alias, methodArgs);
        if (isExport) return JsNaming.EscapeModuleMember(rawName);
        foreach (var sibling in metadata.GetTypeDefinition(method.GetDeclaringType()).GetMethods())
            if (sibling != handle && metadata.StringComparer.Equals(metadata.GetMethodDefinition(sibling).Name, rawName))
                return JsNaming.HashName(assembly.MethodDisplayName(handle, formatter, Instantiation.Empty)
                    + new Instantiation([], methodArgs).Key);
        return MangledModuleGenericMethodName(GeneratedNames.Method(rawName), methodArgs);
    }

    public static string MangledModuleGenericMethodName(string rawName, ImmutableArray<TypeInfo> methodArgs)
    {
        var basePart = JsNaming.EscapeModuleMember(rawName);
        if (methodArgs.IsDefaultOrEmpty) return basePart;
        return basePart + "__G_" + string.Join("_", methodArgs.Select(static a => JsNaming.EscapeIdentifier(a.Display)));
    }

    public static string MangledFactoryName(MethodSignature<TypeInfo> signature)
    {
        if (signature.ParameterTypes.Length == 0) return "$new__";
        var suffix = string.Join("_", signature.ParameterTypes.Select(static p => JsNaming.EscapeIdentifier(p.Display)));
        return "$new__" + suffix;
    }

    public static string MangledStaticFieldName(string rawName) => "$s_" + JsNaming.EscapeIdentifier(GeneratedNames.Field(rawName));

    public static string MangledInstanceFieldName(string rawName) => JsNaming.EscapeIdentifier(GeneratedNames.Field(rawName));

    public static bool IsFrameworkAssembly(string name)
        => name is "System.Private.CoreLib" or "System.Runtime" or "mscorlib" or "netstandard"
            or "System.Linq" or "System.Linq.Expressions" or "System.Text.Json" or "Microsoft.CSharp"
            or "System.Collections" or "System.Runtime.Extensions" or "System.Threading" or "System.Core";

    /// <summary>Computes the full list of assignable type tags (self, bases, interfaces, System.Object) for an internal type.</summary>
    public static List<string> CollectAssignableTypeTags(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle typeHandle, TypeNameFormatter formatter, ImmutableArray<TypeInfo> typeArgs = default)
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

    public static bool TryResolve(AssemblySet set, LoadedAssembly owner, TypeInfo info, out LoadedAssembly assembly, out TypeDefinitionHandle handle)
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

    public static bool HasDirectBaseInSameSet(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle typeHandle, TypeNameFormatter formatter, out LoadedAssembly baseAsm, out TypeDefinitionHandle baseDef, out ImmutableArray<TypeInfo> baseTypeArgs, ImmutableArray<TypeInfo> typeArgs = default)
    {
        baseAsm = null!;
        baseDef = default;
        baseTypeArgs = ImmutableArray<TypeInfo>.Empty;
        var baseHandle = assembly.Metadata.GetTypeDefinition(typeHandle).BaseType;
        if (baseHandle.IsNil) return false;
        var inst = typeArgs.IsDefaultOrEmpty ? Instantiation.Empty : new Instantiation(typeArgs, ImmutableArray<TypeInfo>.Empty);
        var baseInfo = TokenResolver.TypeOf(assembly, baseHandle, formatter, inst);
        if (baseInfo.Display is "System.Object" or "System.ValueType" or "System.Enum") return false;
        if (!TryResolve(set, assembly, baseInfo, out var resolvedAsm, out var resolvedDef)) return false;
        if (IsFrameworkAssembly(resolvedAsm.Name)) return false;
        baseAsm = resolvedAsm;
        baseDef = resolvedDef;
        baseTypeArgs = baseInfo.Args;
        return true;
    }
}
