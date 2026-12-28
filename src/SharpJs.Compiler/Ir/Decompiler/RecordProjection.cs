using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;
using MethodAttributes = System.Reflection.MethodAttributes;

namespace SharpJs.Compiler.Ir;

/// <summary>为纯数据 record 建立构造、浅复制与访问器的同一份对象布局。</summary>
/// <remarks>WebIDL 和手写声明共享此规则。普通类、手写访问器或带额外行为的构造器保留托管实现。</remarks>
internal sealed class RecordProjection(ILAstSession session, AssemblySet set)
{
    internal sealed class Shape(Shape? parent)
    {
        // 基类访问器和派生构造器操作同一对象。只要一方需要托管原型，整条继承链统一表示。
        internal Shape Root => parent?.Root ?? this;
        internal bool Managed { get; set; }
        internal Dictionary<string, RecordEntry> Properties { get; } = parent == null
            ? new(StringComparer.Ordinal) : new(parent.Properties, StringComparer.Ordinal);
        internal Dictionary<MethodDefinitionHandle, HostMember> Members { get; } = [];
    }

    private readonly Dictionary<(LoadedAssembly, TypeDefinitionHandle), Shape?> cache = [];

    /// <summary>业务记录先正常计算闭包。若实际使用相等性、格式化或其他托管行为，整个类型保留托管布局。</summary>
    internal void Observe(LoadedAssembly image, TypeDefinitionHandle type, MethodDefinitionHandle method, TypeNameFormatter formatter)
    {
        if (Resolve(image, type, formatter) is not { } shape || shape.Members.ContainsKey(method)) return;
        // 编译器为 with 生成的浅复制构造器由 spread 实现，不要求托管原型。
        if (image.Metadata.StringComparer.Equals(image.Metadata.GetMethodDefinition(method).Name, ".ctor")) return;
        shape.Root.Managed = true;
    }

    internal Shape? Resolve(LoadedAssembly image, TypeDefinitionHandle type, TypeNameFormatter formatter)
    {
        if (FrameworkAssembly.IsFramework(image)) return null;
        if (cache.TryGetValue((image, type), out var shape)) return shape?.Root.Managed == true ? null : shape;
        cache[(image, type)] = null;
        return cache[(image, type)] = Read(image, type, formatter);
    }

    private Shape? Read(LoadedAssembly image, TypeDefinitionHandle type, TypeNameFormatter formatter)
    {
        var metadata = image.Metadata;
        var definition = metadata.GetTypeDefinition(type);
        // C# record class 的保留克隆协议由编译器生成。用户定义的 Clone 方法不能触发该规则。
        var clone = definition.GetMethods().FirstOrDefault(m =>
            metadata.StringComparer.Equals(metadata.GetMethodDefinition(m).Name, "<Clone>$") && Generated(m));
        if (clone.IsNil) return null;
        var parent = TokenResolver.TypeOf(image, definition.BaseType, formatter, Instantiation.Empty);
        Shape? super = null;
        if (!FrameworkTypeInfo.IsObject(set, image, parent))
        {
            if (!TypeFacts.TryResolve(set, image, parent, out var owner, out var baseType) ||
                Resolve(owner, baseType, formatter) is not { } inherited) return null;
            super = inherited;
        }
        var shape = new Shape(super);
        shape.Members[clone] = new(HostOperation.Copy, null, "");

        foreach (var propertyHandle in definition.GetProperties())
        {
            var property = metadata.GetPropertyDefinition(propertyHandle);
            var accessors = property.GetAccessors();
            if (accessors.Getter.IsNil) continue;
            var getter = metadata.GetMethodDefinition(accessors.Getter);
            if ((getter.Attributes & (MethodAttributes.Static | MethodAttributes.MemberAccessMask)) != MethodAttributes.Public)
                continue;
            if (!Generated(accessors.Getter) || accessors.Setter.IsNil || !Generated(accessors.Setter)) return Managed();
            var name = metadata.GetString(property.Name);
            var key = AttributeDecoder.ESName(image, propertyHandle, formatter) ?? name;
            var spread = AttributeDecoder.Decode(image, property.GetCustomAttributes(), formatter, ContractNames.SpreadAttribute).Any();
            shape.Properties[name] = new(key, spread, false);
            shape.Members[accessors.Getter] = new(HostOperation.Read, null, key);
            shape.Members[accessors.Setter] = new(spread ? HostOperation.Spread : HostOperation.Write, null, key);
        }

        foreach (var handle in definition.GetMethods())
        {
            var method = metadata.GetMethodDefinition(handle);
            if (!metadata.StringComparer.Equals(method.Name, ".ctor") || Generated(handle)) continue;
            var entries = new List<RecordEntry>();
            foreach (var paramHandle in method.GetParameters())
            {
                var parameter = metadata.GetParameter(paramHandle);
                if (parameter.SequenceNumber == 0) continue;
                if (!shape.Properties.TryGetValue(metadata.GetString(parameter.Name), out var entry)) return Managed();
                entries.Add(entry with { Optional = WebProjection.IsPlatform(image) &&
                    parameter.Attributes.HasFlag(System.Reflection.ParameterAttributes.Optional) });
            }
            // 自动生成的构造器只允许参数赋值和基类初始化。拒绝略去初始化器、校验或其他副作用。
            if (!WebProjection.IsPlatform(image) && !IsDataConstructor(image, handle, entries.Count)) return Managed();
            shape.Members[handle] = new(HostOperation.Literal, null, "", Entries: entries);
        }
        return shape;

        Shape? Managed()
        {
            shape.Root.Managed = true;
            return null;
        }

        bool Generated(MethodDefinitionHandle method) => AttributeDecoder.Decode(image,
            metadata.GetMethodDefinition(method).GetCustomAttributes(), formatter, typeof(CompilerGeneratedAttribute).FullName).Any();
    }

    private bool IsDataConstructor(LoadedAssembly image, MethodDefinitionHandle handle, int parameterCount)
    {
        if (session.BorrowInput(image, handle).Tree.Function?.Body is not IL.BlockContainer { Blocks.Count: 1 } body)
            return false;
        var metadata = image.Metadata;
        var parameters = metadata.GetMethodDefinition(handle).GetParameters()
            .Select(metadata.GetParameter).Where(p => p.SequenceNumber > 0).ToArray();
        var stored = new HashSet<int>();
        foreach (var instruction in body.EntryPoint.Instructions)
        {
            if (instruction is IL.Call { Method.IsConstructor: true,
                Arguments: [IL.LdLoc { Variable: { Kind: IL.VariableKind.Parameter, Index: -1 } }] } or IL.Leave or IL.Nop) continue;
            // 即使只有 stobj，用户构造器也能交换两个同类型参数。按 ILSpy 的形参索引核对实际写入字段。
            if (instruction is not IL.StObj
                {
                    Target: IL.LdFlda { Target: IL.LdLoc { Variable: { Kind: IL.VariableKind.Parameter, Index: -1 } }, Field: var field },
                    Value: IL.LdLoc { Variable: { Kind: IL.VariableKind.Parameter, Index: int index } }
                } || (uint)index >= parameters.Length || !stored.Add(index) ||
                !CompilerGeneratedName.TryDecodeField(field.Name, out var generated) ||
                generated.Kind != CompilerGeneratedFieldKind.BackingField ||
                !metadata.StringComparer.Equals(parameters[index].Name, generated.Name)) return false;
        }
        return stored.Count == parameterCount;
    }
}
