using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;
using FieldAttributes = System.Reflection.FieldAttributes;
using MethodAttributes = System.Reflection.MethodAttributes;
using ParameterAttributes = System.Reflection.ParameterAttributes;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Ir;

/// <summary>按显式 Shape 契约解析 JS 对象的键、构造器、访问器和平台分组工厂。</summary>
/// <remarks>布局只依赖声明。无标记时返回 null，声明不合法时保留错误供可达性分析报告。
/// 构造、类型测试和虚调用的发现顺序不能改变同一类型的表示。</remarks>
internal sealed class ShapeProjection(ILAstSession session, AssemblySet set)
{
    internal sealed record Property(ShapeEntry Entry, TypeInfo Type, bool Writable, LoadedAssembly Image,
        PropertyDefinitionHandle Definition, TypeNullability? DeclaringType = null);

    internal sealed class Layout(Layout? parent)
    {
        internal Dictionary<string, Property> Properties { get; } = parent == null
            ? new(StringComparer.Ordinal) : new(parent.Properties, StringComparer.Ordinal);
        internal Dictionary<MethodDefinitionHandle, HostMember> Members { get; } = [];
        /// <summary>构造参数与属性按实参位置一一对应。默认条目无实参，需在显式条目之后补齐。</summary>
        internal Dictionary<MethodDefinitionHandle, string[]> Constructors { get; } = [];
        internal string? Error { get; init; }
    }

    private readonly Dictionary<(LoadedAssembly, TypeDefinitionHandle), Layout?> cache = [];

    internal Layout? Resolve(LoadedAssembly image, TypeDefinitionHandle type, TypeNameFormatter formatter)
    {
        if (FrameworkAssembly.IsFramework(image)) return null;
        if (cache.TryGetValue((image, type), out var layout)) return layout;
        var definition = image.Metadata.GetTypeDefinition(type);
        if (TypeFacts.IsInterfaceDefinition(image, type)) return cache[(image, type)] = null;
        // 防止畸形元数据中的基类环让递归无界。有效定义在返回前会替换这个占位。
        cache[(image, type)] = Invalid("基类构成循环");
        if (!DeclaresShape(image, type, formatter))
        {
            if (TypeFacts.HasDirectBaseInSameSet(set, image, type, formatter, out var owner, out var parent, out _) &&
                Resolve(owner, parent, formatter) != null)
                return cache[(image, type)] = Invalid("值对象的派生类也需要显式声明布局");
            if (definition.GetProperties().Any(p => AttributeDecoder.Decode(image,
                    image.Metadata.GetPropertyDefinition(p).GetCustomAttributes(), formatter, ContractNames.SpreadAttribute).Any()))
                return cache[(image, type)] = Invalid("[Spread] 只能用于值对象属性");
            return cache[(image, type)] = null;
        }
        return cache[(image, type)] = Read(image, type, formatter);
    }

    /// <summary>按已解析的接口定义判定标记。普通同名接口和约束本身都不能声明对象布局。</summary>
    internal static bool IsShapeInterface(TypeInfo type) =>
        type.DefinitionName == ContractNames.IShapeObject && type.Owner is { } image && WebProjection.IsPlatform(image);

    /// <summary>导出参数分组和对象布局共同读取这两个显式标记，布局有效性由 Resolve 验证。</summary>
    internal static bool DeclaresShape(LoadedAssembly image, TypeDefinitionHandle type, TypeNameFormatter formatter) =>
        AttributeDecoder.Decode(image, image.Metadata.GetTypeDefinition(type).GetCustomAttributes(),
            formatter, ContractNames.ShapeAttribute).Any() ||
        TypeFacts.AssignableTypes(formatter.Assemblies, image, type, formatter, []).Any(IsShapeInterface);

    private static Layout Invalid(string message) => new(null) { Error = message };

    private Layout Read(LoadedAssembly image, TypeDefinitionHandle typeHandle, TypeNameFormatter formatter)
    {
        var metadata = image.Metadata;
        var definition = metadata.GetTypeDefinition(typeHandle);
        if (definition.BaseType.IsNil || definition.Attributes.HasFlag(System.Reflection.TypeAttributes.Abstract) ||
            TypeFacts.IsValueTypeDefinition(set, image, typeHandle, formatter))
            return Invalid("需要可实例化的普通类");
        if (TypeFacts.HasStaticInitializer(metadata, definition))
            return Invalid("不能省略静态初始化器 .cctor");
        var parent = TokenResolver.TypeOf(image, definition.BaseType, formatter, Instantiation.Empty);
        Layout? super = null;
        if (!FrameworkTypeInfo.IsObject(set, image, parent))
        {
            if (!TypeFacts.TryResolve(set, image, parent, out var owner, out var baseType) ||
                Resolve(owner, baseType, formatter) is not { Error: null } inherited)
                return Invalid("基类也必须声明有效的 [Shape]");
            super = inherited;
        }

        var shape = new Layout(super);
        if (super != null && !parent.Args.IsEmpty) CloseInheritedProperties(shape, image, typeHandle, formatter);
        var platform = WebProjection.IsPlatform(image);
        var optional = platform ? OptionalProperties(definition, metadata, formatter) : null;
        var contract = new ShapeContract();
        foreach (var (name, inherited) in shape.Properties)
            contract.Add(name, inherited.Entry.Key, inherited.Entry.Spread);
        foreach (var handle in definition.GetProperties())
        {
            var property = metadata.GetPropertyDefinition(handle);
            var accessors = property.GetAccessors();
            var (getter, setter) = (accessors.Getter, accessors.Setter);
            var name = metadata.GetString(property.Name);
            if (getter.IsNil || (metadata.GetMethodDefinition(getter).Attributes &
                (MethodAttributes.Static | MethodAttributes.MemberAccessMask)) != MethodAttributes.Public ||
                !Generated(getter) || !setter.IsNil && !Generated(setter))
                return Invalid($"属性 {name} 必须是公开的实例自动属性");
            var key = AttributeDecoder.WireName(image, handle, formatter) ?? name;
            var spread = AttributeDecoder.Decode(image, property.GetCustomAttributes(), formatter, ContractNames.SpreadAttribute).Any();
            if (contract.Add(name, key, spread) is { } problem) return Invalid(problem);
            var propertyType = property.DecodeSignature(formatter, Instantiation.Empty).ReturnType;
            var omitNull = optional?.Contains(name) == true;
            var writable = !setter.IsNil && (metadata.GetMethodDefinition(setter).Attributes &
                MethodAttributes.MemberAccessMask) == MethodAttributes.Public;
            shape.Properties.Add(name, new(new(key, spread, omitNull), propertyType, writable, image, handle));
            // 展开后没有可恢复的原对象。读取该属性时由调用站点报告冲突。
            if (!spread)
                shape.Members[getter] = new(omitNull ? HostOperation.ReadOptional : HostOperation.Read, null, key);
            if (!setter.IsNil)
                shape.Members[setter] = new(spread ? HostOperation.Spread :
                    omitNull ? HostOperation.WriteOptional : HostOperation.Write, null, key);
        }

        // 不允许托管字段或捕获的主构造器形参在投影时悄悄消失。
        foreach (var fieldHandle in definition.GetFields())
        {
            var field = metadata.GetFieldDefinition(fieldHandle);
            if (field.Attributes.HasFlag(FieldAttributes.Literal)) continue;
            var name = metadata.GetString(field.Name);
            if (field.Attributes.HasFlag(FieldAttributes.Static) ||
                !CompilerGeneratedName.TryDecodeField(name, out var generated) ||
                generated.Kind != CompilerGeneratedFieldKind.BackingField || !shape.Properties.ContainsKey(generated.Name))
                return Invalid($"字段 {name} 没有对应的自动属性");
        }

        foreach (var handle in definition.GetMethods())
        {
            var method = metadata.GetMethodDefinition(handle);
            if (platform && HostDeclaration.IsPublicNative(method) && method.Attributes.HasFlag(MethodAttributes.Static) &&
                method.DecodeSignature(formatter, Instantiation.Empty).ReturnType.Handle == method.GetDeclaringType())
            {
                // WebIDL 分组工厂只写入当前组的键，未选择的属性保持缺省。
                if (FactoryEntries(image, method, shape, formatter) is not { } group)
                    return Invalid($"分组工厂 {metadata.GetString(method.Name)} 含未知键");
                shape.Members[handle] = new(HostOperation.Literal, null, "", Entries: group);
                continue;
            }
            if (!metadata.StringComparer.Equals(method.Name, ".ctor")) continue;
            var remaining = new Dictionary<string, Property>(shape.Properties, StringComparer.Ordinal);
            var entries = new List<ShapeEntry>();
            string[] names;
            if (platform)
            {
                // 平台生成器保证主构造器按同名参数初始化属性，继承参数直接转发。
                names = [.. method.GetParameters().Select(metadata.GetParameter).Where(p => p.SequenceNumber != 0)
                    .Select(p => metadata.GetString(p.Name))];
            }
            else if (ConstructorProperties(image, handle, super, shape, formatter) is { } mapped)
                names = mapped;
            else return Invalid("构造器 .ctor 必须只将参数直接存入自动属性或转交基类");
            foreach (var name in names)
            {
                if (!remaining.Remove(name, out var property))
                    return Invalid(platform ? "构造参数缺少对应的平台属性" : $"构造器重复写入属性 {name}");
                entries.Add(property.Entry);
            }
            shape.Constructors.Add(handle, names);
            foreach (var (name, property) in remaining)
            {
                var entry = property.Entry;
                var type = property.Type;
                // 无参平台选项（例如属性描述符）只应包含初始化器实际写入的键。
                // 业务类未赋值的属性保留 C# 默认值；展开 null 没有自有键。
                if (platform || entry.Spread) continue;
                if (type.IsGenericParameter || TypeFacts.IsValueType(set, type, formatter) &&
                    !TypeFacts.IsPrimitiveValueType(type) && !NullableTypeInfo.IsNullable(type) && formatter.EnumStorage(type) == null)
                    return Invalid($"属性 {name} 需要显式传入默认值");
                var spec = MarshallingTable.Boundary(type, formatter);
                if (spec.TextEnum is { } text && !NullableTypeInfo.IsNullable(type) &&
                    !text.Values.Any(v => Convert.ToDecimal(v.Number) == 0))
                    return Invalid($"属性 {name} 的文本枚举没有零值");
                entries.Add(entry with { Default = spec with { StoresBoundaryValue = true } });
            }
            shape.Members[handle] = new(HostOperation.Literal, null, "", Entries: entries);
        }
        return shape;

        bool Generated(MethodDefinitionHandle method) => AttributeDecoder.Decode(image,
            metadata.GetMethodDefinition(method).GetCustomAttributes(), formatter, typeof(CompilerGeneratedAttribute).FullName).Any();
    }

    /// <summary>沿基类的 TypeSpec 逐层替换声明形参。开放基类的缓存仍需服务其他闭合派生类，
    /// 因而只更新本布局复制的属性。可空标记从开放签名读取，再按同一组实参替换。</summary>
    private void CloseInheritedProperties(Layout layout, LoadedAssembly image, TypeDefinitionHandle handle,
        TypeNameFormatter formatter)
    {
        var context = Instantiation.Empty;
        TypeNullability? annotations = null;
        while (TypeFacts.HasDirectBaseInSameSet(set, image, handle, formatter,
                   out var owner, out var parent, out var arguments, context.TypeArgs))
        {
            var baseToken = image.Metadata.GetTypeDefinition(handle).BaseType;
            var open = TokenResolver.TypeOf(image, baseToken, formatter, Instantiation.Empty);
            annotations = TypeNullability.Read(set, formatter, open, image, handle, handle, declaringType: annotations);
            context = new Instantiation(arguments, []);
            foreach (var property in owner.Metadata.GetTypeDefinition(parent).GetProperties())
            {
                var definition = owner.Metadata.GetPropertyDefinition(property);
                var name = owner.Metadata.GetString(definition.Name);
                layout.Properties[name] = layout.Properties[name] with
                {
                    Type = definition.DecodeSignature(formatter, context).ReturnType,
                    DeclaringType = annotations
                };
            }
            image = owner;
            handle = parent;
        }
    }

    /// <summary>平台构造器的可选参数定义缺省约定。必填的可空属性仍应写入显式 null。</summary>
    private HashSet<string> OptionalProperties(TypeDefinition type, MetadataReader metadata, TypeNameFormatter formatter)
    {
        var optional = new HashSet<string>(StringComparer.Ordinal);
        foreach (var handle in type.GetMethods())
        {
            var method = metadata.GetMethodDefinition(handle);
            if (!metadata.StringComparer.Equals(method.Name, ".ctor")) continue;
            var signature = method.DecodeSignature(formatter, Instantiation.Empty);
            if (signature.ParameterTypes.IsEmpty)
                foreach (var property in type.GetProperties())
                    optional.Add(metadata.GetString(metadata.GetPropertyDefinition(property).Name));
            foreach (var param in method.GetParameters())
            {
                var parameter = metadata.GetParameter(param);
                if (parameter.SequenceNumber == 0 || !parameter.Attributes.HasFlag(ParameterAttributes.Optional)) continue;
                var value = signature.ParameterTypes[parameter.SequenceNumber - 1];
                if (NullableTypeInfo.IsNullable(value) || !TypeFacts.IsValueType(set, value, formatter))
                    optional.Add(metadata.GetString(parameter.Name));
            }
        }
        return optional;
    }

    private static List<ShapeEntry>? FactoryEntries(LoadedAssembly image, MethodDefinition method, Layout shape,
        TypeNameFormatter formatter)
    {
        var entries = new List<ShapeEntry>();
        foreach (var handle in method.GetParameters())
        {
            if (image.Metadata.GetParameter(handle).SequenceNumber == 0) continue;
            var key = AttributeDecoder.WireName(image, handle, formatter);
            if (shape.Properties.Values.FirstOrDefault(p => p.Entry.Key == key) is not { } property) return null;
            entries.Add(property.Entry);
        }
        return entries;
    }

    /// <summary>按 ILSpy 形参索引找到真实写入的属性。调用点按原实参顺序求值，不依赖形参拼写。</summary>
    private string[]? ConstructorProperties(LoadedAssembly image, MethodDefinitionHandle handle, Layout? parent,
        Layout shape, TypeNameFormatter formatter)
    {
        var method = image.Metadata.GetMethodDefinition(handle);
        if (method.RelativeVirtualAddress == 0 ||
            session.BorrowInput(image, handle).Tree.Function?.Body is not IL.BlockContainer { Blocks.Count: 1 } body)
            return null;
        var parameters = method.DecodeSignature(formatter, Instantiation.Empty).ParameterTypes;
        var names = new string[parameters.Length];
        var initialized = false;
        foreach (var instruction in body.EntryPoint.Instructions)
        {
            switch (instruction)
            {
                case IL.Nop or IL.Leave { Value: IL.Nop }: break;
                case IL.Call { Method.IsConstructor: true, Arguments: [var receiver, ..] } call when
                    IsThis(receiver) && !initialized:
                    initialized = true;
                    if (parent == null)
                    {
                        if (call.Arguments.Count != 1 || !call.Method.DeclaringType.IsKnownType(KnownTypeCode.Object)) return null;
                        break;
                    }
                    if (call.Method.MetadataToken is not { Kind: HandleKind.MethodDefinition } constructor ||
                        !parent.Constructors.TryGetValue((MethodDefinitionHandle)constructor, out var inherited) ||
                        inherited.Length != call.Arguments.Count - 1) return null;
                    for (int i = 0; i < call.Arguments.Count - 1; i++)
                        if (!Bind(call.Arguments[i + 1], inherited[i])) return null;
                    break;
                case IL.StObj { Target: IL.LdFlda { Target: var receiver, Field: var field }, Value: var value }
                    when IsThis(receiver) && CompilerGeneratedName.TryDecodeField(field.Name, out var generated) &&
                        generated.Kind == CompilerGeneratedFieldKind.BackingField:
                    // Debug 构建会保留基类构造前对自动属性的显式零初始化（例如 = null!）。
                    // 仅可省略首个写入的 CLR 默认值，不能吞掉后续对传入值的覆盖或浮点负零。
                    if (!initialized && !names.Contains(generated.Name) && IsZeroInitializer(value)) break;
                    if (!Bind(value, generated.Name)) return null;
                    break;
                case IL.Call { Arguments: [var receiver, var value], Method.MetadataToken: { Kind: HandleKind.MethodDefinition } setter }
                    when IsThis(receiver) && shape.Properties.FirstOrDefault(p => p.Value.Image == image &&
                        image.Metadata.GetPropertyDefinition(p.Value.Definition).GetAccessors().Setter == setter).Key is { } name &&
                        Bind(value, name):
                    break;
                default: return null;
            }
        }
        return initialized && names.All(n => n != null) ? names : null;

        static bool IsZeroInitializer(IL.ILInstruction operand) => operand is
            IL.LdNull or IL.LdcI4 { Value: 0 } or IL.LdcI8 { Value: 0 } or IL.DefaultValue or
            IL.Conv { Argument: IL.LdcI4 { Value: 0 }, IsLifted: false } ||
            operand is IL.LdcF4 f && BitConverter.SingleToInt32Bits(f.Value) == 0 ||
            operand is IL.LdcF8 d && BitConverter.DoubleToInt64Bits(d.Value) == 0;

        static bool IsThis(IL.ILInstruction operand) =>
            operand is IL.LdLoc { Variable: { Kind: IL.VariableKind.Parameter, Index: -1 } };

        bool Bind(IL.ILInstruction operand, string property)
        {
            if (operand is not IL.LdLoc { Variable: { Kind: IL.VariableKind.Parameter, Index: int index } } ||
                (uint)index >= parameters.Length || names[index] != null ||
                !shape.Properties.TryGetValue(property, out var target) ||
                !TypeShapeInfo.SameSignature(parameters[index], target.Type)) return false;
            names[index] = property;
            return true;
        }
    }
}
