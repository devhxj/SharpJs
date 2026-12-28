using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using ICSharpCode.Decompiler.CSharp.Syntax;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Bindings;

internal static partial class BindingManifestGenerator
{
    // 枚举顺序也是两份文件的章节顺序。属性和索引器用 Property 行配对，不能从方法名前缀推断。
    private enum MemberKind { Constructor, StaticField, InstanceField, Property, Indexer, Operator, Method, ExplicitInterface }

    private readonly record struct MemberOrder(MemberKind Kind, string Name, bool Setter = false);

    /// <summary>两种输出共享的清单。声明文本只是 C# 编辑起点，查表、去重与哈希只使用原始 CIL 键。</summary>
    private sealed record Manifest(string[] Interfaces, ManifestRow[] Rows);

    private sealed record ManifestRow(MemberOrder Order, string? InheritedFrom, string FullSignature, string HashName,
        BindingEntry? Binding, OptimizationCandidate? Candidate, OptimizationExclusion? Exclusion,
        string? MappedAs, string? Declaration, string TargetAssembly)
    {
        // Reject 是明确禁用，Discard 是保留原实现的可选替换排除。后者仍可作为骨架起点。
        internal bool IsExplicitReject => Binding is { Status: BindingStatus.Refused };
        internal bool IsActiveBound => MappedAs != null;
        internal string Status => MappedAs ?? (Candidate != null ? "Optimize" : "Discard");
    }

    private static Manifest ReadManifest(AssemblySet set, MethodDispatch.Owner root, TypeNameFormatter formatter,
        BindingTable bindings, OptimizationIndex optimizations, bool includeInherited)
    {
        var interfaces = new SortedSet<string>(StringComparer.Ordinal);
        var rows = new List<ManifestRow>();
        var descendants = new List<MethodDispatch.Owner>();
        var scaffold = new ScaffoldTypes(set, formatter);
        foreach (var owner in root.Hierarchy(set, formatter, includeFramework: true))
        {
            var metadata = owner.Assembly.Metadata;
            var typeInfo = owner.Assembly.DefinitionType(owner.Type);
            if (!owner.Inst.TypeArgs.IsEmpty) typeInfo = formatter.GetGenericInstantiation(typeInfo, owner.Inst.TypeArgs);
            var declaring = typeInfo.Display;
            var scope = WhiteListLookup.Scope(set, typeInfo);
            var inheritedFrom = owner == root ? null : declaring;
            var contracts = owner.Definition.GetInterfaceImplementations()
                .Select(h => TokenResolver.TypeOf(owner.Assembly, metadata.GetInterfaceImplementation(h).Interface, formatter, owner.Inst))
                .ToArray();
            foreach (var contract in contracts) interfaces.Add(contract.Display);
            // 基类的私有实现不是可继承的公开成员。接口本身仍列在文档中。
            var explicitBodies = owner == root ? ExplicitImplementations(set, owner, formatter, contracts) : [];
            var properties = PropertyAccessors(owner, formatter);
            foreach (var handle in owner.Definition.GetMethods())
            {
                var method = new MethodDispatch.Method(owner, handle);
                var definition = method.Definition;
                bool isExplicit = explicitBodies.Contains(handle);
                if (!isExplicit && (definition.Attributes & MethodAttributes.MemberAccessMask) is not
                    (MethodAttributes.Public or MethodAttributes.Family or MethodAttributes.FamORAssem)) continue;
                var name = method.Name;
                if (name is ".cctor" or "Finalize" || inheritedFrom != null && name == ".ctor" ||
                    MethodDispatch.IsOverridden(set, formatter, method, descendants)) continue;

                var generics = ReadGenericParameters(metadata, definition.GetGenericParameters());
                var inst = new Instantiation(owner.Inst.TypeArgs, GenericArguments(generics, TypeSource.GenericMethodParameter));
                var signature = definition.DecodeSignature(formatter, inst);
                if (Unsupported(signature.ReturnType) || signature.ParameterTypes.Any(Unsupported)) continue;
                var call = new RawCall(typeInfo, name, signature, inst, handle);
                var order = properties.TryGetValue(handle, out var property) ? property :
                    new MemberOrder(MethodKind(definition, name), name);
                if (isExplicit) order = order with { Kind = MemberKind.ExplicitInterface };
                // 清单也要展示延后到调用点处理的原始栈操作。
                var binding = WebProjection.IsHost(owner.Assembly, owner.Type) ? bindings.Restriction(set, call) :
                    WhiteListLookup.Resolve(set, formatter, bindings, call, receiver: null).Declaration;
                var status = binding != null ? binding.Kind.ToString() :
                    BindingScanner.TryReadInlineAttribute(owner.Assembly, handle, formatter, out _) ? nameof(BindingKind.Inline) :
                    WebProjection.Resolve(owner.Assembly, handle, formatter) != null ? "Host" : null;
                Add(order, call.FullSignature, signature, generics, definition.GetParameters(), binding, status);
            }

            foreach (var handle in owner.Definition.GetFields())
            {
                var field = metadata.GetFieldDefinition(handle);
                if ((field.Attributes & FieldAttributes.Literal) != 0 ||
                    (field.Attributes & FieldAttributes.FieldAccessMask) is not
                        (FieldAttributes.Public or FieldAttributes.Family or FieldAttributes.FamORAssem)) continue;
                var type = field.DecodeSignature(formatter, owner.Inst);
                if (Unsupported(type)) continue;
                var name = metadata.GetString(field.Name);
                var isStatic = (field.Attributes & FieldAttributes.Static) != 0;
                // 骨架只声明字段读取，不能同时放行写入或取址。
                var key = FieldBindings.Signature(FieldBindings.Operation(isStatic), type, declaring, name);
                var header = new SignatureHeader(SignatureKind.Method, SignatureCallingConvention.Default,
                    isStatic ? SignatureAttributes.None : SignatureAttributes.Instance);
                var binding = bindings.TryGet(set, typeInfo, key, out var match) ? match : null;
                Add(new(isStatic ? MemberKind.StaticField : MemberKind.InstanceField, name),
                    key, new(header, type, 0, 0, []), [], null, binding, binding?.Kind.ToString());
            }

            if (!includeInherited) break;
            descendants.Add(owner);

            void Add(MemberOrder order, string key, MethodSignature<TypeInfo> signature,
                ImmutableArray<TypeParameter> generics, ParameterHandleCollection? parameters, BindingEntry? binding, string? status)
            {
                var hash = JsNaming.HashName(key);
                // Discard 是骨架的默认和显式排除共用形态；Reject 只能来自既有契约，绝不由骨架自动生成。
                var candidate = optimizations.Find(scope, key);
                var declaration = status == null && candidate == null
                    ? scaffold.Declaration(owner.Assembly, hash, order.Kind == MemberKind.Constructor, signature, generics, parameters)
                    : null;
                rows.Add(new(order, inheritedFrom, key, hash, binding, candidate, optimizations.Exclusion(scope, key),
                    status, declaration, owner.Assembly.Name));
            }
        }

        return new([.. interfaces], [.. rows.DistinctBy(r => r.FullSignature, StringComparer.Ordinal)
            .OrderBy(r => r.Order.Kind)
            .ThenBy(r => r.Order.Name, StringComparer.Ordinal)
            .ThenBy(r => r.InheritedFrom, StringComparer.Ordinal)
            .ThenBy(r => r.Order.Setter)
            .ThenBy(r => r.FullSignature, StringComparer.Ordinal)]);
    }

    private static MemberKind MethodKind(MethodDefinition method, string name)
    {
        if (name == ".ctor") return MemberKind.Constructor;
        return (method.Attributes & MethodAttributes.SpecialName) != 0 && OperatorDeclaration.GetOperatorType(name) != null
            ? MemberKind.Operator : MemberKind.Method;
    }

    private static bool Unsupported(TypeInfo type) =>
        TypeShapeInfo.IsPointer(type) || TypeShapeInfo.IsFunctionPointer(type) ||
        TypeShapeInfo.IsPrimitive(type, PrimitiveTypeCode.TypedReference) || type.Args.Any(Unsupported);

    private static Dictionary<MethodDefinitionHandle, MemberOrder> PropertyAccessors(MethodDispatch.Owner owner,
        TypeNameFormatter formatter)
    {
        var metadata = owner.Assembly.Metadata;
        var accessors = new Dictionary<MethodDefinitionHandle, MemberOrder>();
        foreach (var handle in owner.Definition.GetProperties())
        {
            var property = metadata.GetPropertyDefinition(handle);
            var signature = property.DecodeSignature(formatter, owner.Inst);
            var kind = signature.ParameterTypes.IsEmpty ? MemberKind.Property : MemberKind.Indexer;
            // 重载索引器共用属性名。用属性自身的签名排序，保证每组 get/set 相邻。
            var order = new MemberOrder(kind, Naming.MethodSignatureText(signature, metadata.GetString(property.Name)));
            var pair = property.GetAccessors();
            if (!pair.Getter.IsNil) accessors[pair.Getter] = order;
            if (!pair.Setter.IsNil) accessors[pair.Setter] = order with { Setter = true };
        }
        return accessors;
    }

    /// <summary>MethodImpl 也可以描述协变返回的类重写。仅当声明来自接口时，才允许收录私有方法体。</summary>
    private static HashSet<MethodDefinitionHandle> ExplicitImplementations(AssemblySet set, MethodDispatch.Owner owner,
        TypeNameFormatter formatter, TypeInfo[] contracts)
    {
        var metadata = owner.Assembly.Metadata;
        var bodies = new HashSet<MethodDefinitionHandle>();
        foreach (var handle in owner.Definition.GetMethodImplementations())
        {
            var impl = metadata.GetMethodImplementation(handle);
            if (impl.MethodBody.Kind != HandleKind.MethodDefinition) continue;
            var declaration = impl.MethodDeclaration;
            var parent = declaration.Kind == HandleKind.MethodDefinition
                ? (EntityHandle)metadata.GetMethodDefinition((MethodDefinitionHandle)declaration).GetDeclaringType()
                : metadata.GetMemberReference((MemberReferenceHandle)declaration).Parent;
            var declaring = TokenResolver.TypeOf(owner.Assembly, parent, formatter, owner.Inst);
            // 未加载外部接口程序集时，仍可用同一映像内的 InterfaceImpl 对照完整闭合类型。
            if (contracts.Any(c => TypeShapeInfo.SameSignature(c, declaring)) ||
                TypeFacts.TryResolve(set, owner.Assembly, declaring, out var assembly, out var type) &&
                TypeFacts.IsInterfaceDefinition(assembly, type))
                bodies.Add((MethodDefinitionHandle)impl.MethodBody);
        }
        return bodies;
    }
}
