using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using FieldFlags = System.Reflection.FieldAttributes;
using MethodFlags = System.Reflection.MethodAttributes;

namespace SharpJs.Compiler.Emit;

/// <summary>普通结构体按闭合字段布局跨越 JS 边界。只展开值字段，引用字段继续持有原引用。</summary>
/// <remarks>与显式 Shape 不同，结构体在 CIL 内始终具有托管存储和实例方法。对外只公开公共字段与
/// 可读取的自动属性，私有存储由相应闭合类型保留，不根据调用方或 record 语法改变布局。</remarks>
internal sealed class StructProjection(AssemblySet set, TypeMemberNames memberNames)
{
    internal sealed record Member(FieldDefinitionHandle Field, string Storage, string Key, bool Writable,
        TypeInfo Type, MarshalSpec Marshal);

    // 布局可经成员数组引用自身。用缓存实例表示身份，避免递归比较或打印成员图。
    internal sealed class Layout(TypeInfo type, LoadedAssembly assembly, TypeDefinitionHandle definition,
        string classKey, bool hasPrivateState)
    {
        internal TypeInfo Type { get; } = type;
        internal LoadedAssembly Assembly { get; } = assembly;
        internal TypeDefinitionHandle Definition { get; } = definition;
        internal string ClassKey { get; } = classKey;
        internal bool HasPrivateState { get; } = hasPrivateState;
        internal ImmutableArray<Member> Members { get; set; }
        internal bool Recursive { get; set; }
        internal bool TracksArrays { get; set; }
    }

    private readonly Stack<Layout> path = new();

    private readonly Dictionary<TypeInfo, Layout?> cache = [];

    internal Layout? Resolve(TypeInfo type, TypeNameFormatter formatter)
    {
        if (!type.IsNamed) return null;
        if (cache.TryGetValue(type, out var cached))
        {
            // 数组打断值类型的物理递归，但 JS 布局仍可自引用。标记整个环，使声明与发现入口无关。
            if (cached is { Members.IsDefault: true })
                foreach (var item in path)
                {
                    item.Recursive = true;
                    if (ReferenceEquals(item, cached)) break;
                }
            return cached;
        }
        if (TypeFacts.IsOpenGeneric(type.Args) ||
            formatter.ResolveDefinition(type) is not { Owner: { } image, Handle: { Kind: HandleKind.TypeDefinition } token } ||
            FrameworkAssembly.IsFramework(image) || WebProjection.IsPlatform(image) ||
            !TypeFacts.NeedsValueCopy(set, type, formatter) || TypeFacts.IsInlineArray(set, type, formatter))
            return cache[type] = null;
        if (path.Count >= MemoryLayout.MaxLayoutDepth)
            throw new StructuredMethodPipeline.TranslationFailure($"结构体边界布局无法收敛：{type.Display}。");

        var reader = image.Metadata;
        var handle = (TypeDefinitionHandle)token;
        var definition = reader.GetTypeDefinition(handle);
        var arguments = new Instantiation(type.Args, []);
        var declarations = new List<JsDeclaration<FieldDefinitionHandle>>();
        var slots = new List<(FieldDefinitionHandle Field, string Storage, TypeInfo Type, bool Writable)>();
        bool hidden = false;
        foreach (var fieldHandle in definition.GetFields())
        {
            var field = reader.GetFieldDefinition(fieldHandle);
            if ((field.Attributes & FieldFlags.Static) != 0) continue;
            var raw = reader.GetString(field.Name);
            EntityHandle exposed = fieldHandle;
            var writable = (field.Attributes & FieldFlags.InitOnly) == 0;
            if ((field.Attributes & FieldFlags.FieldAccessMask) != FieldFlags.Public)
            {
                if (!CompilerGeneratedName.TryDecodeField(raw, out var generated) ||
                    generated.Kind != CompilerGeneratedFieldKind.BackingField ||
                    !TryProperty(generated.Name, out var property, out var hasSetter))
                {
                    hidden = true;
                    continue;
                }
                writable &= hasSetter;
                raw = generated.Name;
                exposed = property;
            }
            var key = AttributeDecoder.WireName(image, exposed, formatter) ?? raw;
            var fieldType = field.DecodeSignature(formatter, arguments);
            declarations.Add(new(fieldHandle, key, raw, raw + "|" + fieldType.SignatureIdentity));
            slots.Add((fieldHandle, memberNames.Field(image, fieldHandle, type.Args), fieldType, writable));
        }
        var keys = new JsNameScope().Declare(declarations).ToDictionary();
        var layout = new Layout(type, image, handle, TypePlan.InternalTypeKey(image, handle, type.Args), hidden);
        cache.Add(type, layout);
        path.Push(layout);
        try
        {
            layout.Members = slots.Select(slot => new Member(slot.Field, slot.Storage, keys[slot.Field], slot.Writable,
                slot.Type, MarshallingTable.Boundary(slot.Type, formatter, this))).ToImmutableArray();
            layout.TracksArrays = layout.Recursive || layout.Members.Any(m => m.Marshal.TracksArrays);
            return layout;
        }
        finally
        {
            path.Pop();
            if (layout.Members.IsDefault) cache.Remove(type);
        }

        bool TryProperty(string name, out PropertyDefinitionHandle property, out bool writable)
        {
            property = definition.GetProperties().FirstOrDefault(p => reader.StringComparer.Equals(reader.GetPropertyDefinition(p).Name, name));
            writable = false;
            if (property.IsNil) return false;
            var accessors = reader.GetPropertyDefinition(property).GetAccessors();
            writable = Public(accessors.Setter);
            return Public(accessors.Getter);
        }

        bool Public(MethodDefinitionHandle method) => !method.IsNil &&
            (reader.GetMethodDefinition(method).Attributes & MethodFlags.MemberAccessMask) == MethodFlags.Public;
    }
}
