using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;
using Method = SharpJs.Compiler.Dispatching.MethodDispatch.Method;
using Owner = SharpJs.Compiler.Dispatching.MethodDispatch.Owner;

namespace SharpJs.Compiler.Emit;

/// <summary>一次编译内共享的闭合类型布局。字段、方法、构造工厂和分派桥都按声明身份查名。</summary>
/// <remarks>JS 的实例属性会遮住整个原型链中的同名方法，因此必须从基类向下分配。
/// 重写复用 CLR 根槽，隐藏方法和新字段只能取得剩余的名字。静态成员通过声明类访问，使用独立作用域。</remarks>
internal sealed class TypeMemberNames(AssemblySet set)
{
    private readonly TypeNameFormatter formatter = new(set);
    private readonly Dictionary<(LoadedAssembly, TypeDefinitionHandle, string), Layout> layouts = [];

    private readonly record struct Member(EntityHandle Handle, bool Factory = false);

    private sealed class Layout
    {
        internal readonly JsNameScope Instances = new();
        internal readonly Dictionary<Member, string> Names = [];
        internal readonly Dictionary<MethodDefinitionHandle, JsSpecializations> Generics = [];
    }

    internal string Field(LoadedAssembly image, FieldDefinitionHandle handle, ImmutableArray<TypeInfo> arguments) =>
        Get(new(image, image.Metadata.GetFieldDefinition(handle).GetDeclaringType(), new(arguments, []))).Names[new(handle)];

    internal string Factory(LoadedAssembly image, MethodDefinitionHandle handle, Instantiation inst) =>
        Get(new(image, image.Metadata.GetMethodDefinition(handle).GetDeclaringType(), inst)).Names[new(handle, Factory: true)];

    internal string Slot(LoadedAssembly image, MethodDefinitionHandle handle, Instantiation inst) =>
        Slot(new Method(new(image, image.Metadata.GetMethodDefinition(handle).GetDeclaringType(), inst), handle));

    internal string Slot(Method method)
    {
        var owner = method.Owner;
        var layout = Get(owner);
        return !owner.Inst.MethodArgs.IsDefaultOrEmpty && layout.Generics.TryGetValue(method.Handle, out var generic)
            ? generic.Resolve(Instantiation.ArgumentsKey(owner.Inst.MethodArgs)) : layout.Names[new(method.Handle)];
    }

    /// <summary>先收齐本轮可达实例和接口槽，随后才由调用、桥和方法体读取同一批名称。</summary>
    internal void DeclareInstances(IEnumerable<Method> methods)
    {
        JsSpecializations.Declare(Instances());
        IEnumerable<(JsSpecializations, string)> Instances()
        {
            foreach (var method in methods)
            {
                var owner = method.Owner;
                if (owner.Inst.MethodArgs.IsDefaultOrEmpty || TypeFacts.IsOpenGeneric(owner.Inst.MethodArgs)) continue;
                if (Get(owner).Generics.TryGetValue(method.Handle, out var generic))
                    yield return (generic, Instantiation.ArgumentsKey(owner.Inst.MethodArgs));
            }
        }
    }

    /// <summary>框架绑定从声明槽分派，不能被用户同名的 new 方法截获。</summary>
    internal string? BoundClassSlot(Method method) =>
        method.IsVirtual && (method.Definition.Attributes & MethodAttributes.Final) == 0 &&
        FrameworkAssembly.IsFramework(method.Owner.Assembly) && !TypeFacts.IsInterfaceDefinition(method.Owner.Assembly, method.Owner.Type)
            ? "$v" + JsNaming.SlotOwner(method.Owner) + "$" + Slot(method) : null;

    private Layout Get(Owner owner)
    {
        var key = Key(owner);
        if (layouts.TryGetValue(key, out var known)) return known;
        // Hierarchy 对损坏的循环继承也会终止。沿途只引用已经规划好的基类，不递归构造布局。
        Layout? parent = null;
        owner = owner with { Inst = new(owner.Inst.TypeArgs, []) };
        foreach (var current in owner.Hierarchy(set, formatter, includeFramework: true).Reverse())
        {
            var entry = Key(current);
            if (!layouts.TryGetValue(entry, out var layout))
            {
                layout = Create(current, parent);
                layouts.Add(entry, layout);
            }
            parent = layout;
        }
        return layouts[key];
    }

    private static (LoadedAssembly, TypeDefinitionHandle, string) Key(Owner owner) =>
        (owner.Assembly, owner.Type, Instantiation.ArgumentsKey(owner.Inst.TypeArgs));

    private Layout Create(Owner owner, Layout? parent)
    {
        var layout = new Layout();
        if (parent != null)
            foreach (var inherited in parent.Instances.Names) layout.Instances.Reserve(inherited);
        var metadata = owner.Assembly.Metadata;
        var contract = TypeFacts.IsInterfaceDefinition(owner.Assembly, owner.Type);
        var staticScope = new JsNameScope();
        // ES class 的静态 prototype 不可重定义。实例的 constructor 可使用计算属性保留原名。
        staticScope.Reserve("prototype");
        var instances = new List<JsDeclaration<Member>>();
        var statics = new List<JsDeclaration<Member>>();
        // .ctor 通过显式声明类调用，可以沿继承链复用名称。只在本层为重载和同名成员消歧。
        var constructors = new List<JsDeclaration<Member>>();
        foreach (var handle in owner.Definition.GetMethods())
        {
            var method = new Method(owner, handle);
            var definition = method.Definition;
            var instance = (definition.Attributes & MethodAttributes.Static) == 0;
            if (instance && !contract && method.IsVirtual)
            {
                var root = MethodDispatch.ClassSlot(set, formatter, method);
                if (root != method && layouts.TryGetValue(Key(root.Owner), out var ancestor))
                {
                    layout.Names.Add(new(handle), ancestor.Names[new(root.Handle)]);
                    if (ancestor.Generics.TryGetValue(root.Handle, out var inherited))
                        layout.Generics.Add(handle, inherited);
                    continue;
                }
            }
            var preferred = method.Name switch
            {
                ".ctor" => "$ctor",
                ".cctor" => "$cctor",
                _ => JsIdentifier.EncodeCharacters(GeneratedNames.Method(method.Name))
            };
            var identity = Naming.MethodIdentity(owner.Assembly, definition, formatter);
            if (method.Name == ".ctor")
            {
                statics.Add(new(new(handle, Factory: true), "$new", "$new", identity, method.Name));
                constructors.Add(new(new(handle), preferred, preferred, identity, method.Name));
                continue;
            }
            if (instance && contract) preferred = "$i" + JsNaming.SlotOwner(owner) + "$" + preferred;
            (instance ? instances : statics).Add(new(new(handle), preferred, preferred, identity, method.Name));
        }
        foreach (var handle in owner.Definition.GetFields())
        {
            var field = metadata.GetFieldDefinition(handle);
            var instance = (field.Attributes & FieldAttributes.Static) == 0;
            var name = metadata.GetString(field.Name);
            var preferred = JsIdentifier.EncodeCharacters(GeneratedNames.Field(name));
            var identity = owner.ClassKey + "::" + name + "|" + field.DecodeSignature(formatter, Instantiation.Empty).SignatureIdentity;
            (instance ? instances : statics).Add(new(new(handle), preferred, preferred, identity));
        }
        foreach (var entry in new JsNameScope().DeclareMembers(constructors))
        {
            layout.Names.Add(entry.Member, entry.Name);
            layout.Instances.Reserve(entry.Name);
        }
        Declare(layout.Instances, instances);
        Declare(staticScope, statics);
        return layout;

        void Declare(JsNameScope scope, List<JsDeclaration<Member>> declarations)
        {
            foreach (var entry in scope.DeclareMembers(declarations)) layout.Names.Add(entry.Member, entry.Name);
            foreach (var item in declarations)
            {
                if (item.Member.Handle.Kind != HandleKind.MethodDefinition) continue;
                var handle = (MethodDefinitionHandle)item.Member.Handle;
                if (metadata.GetMethodDefinition(handle).GetGenericParameters().Count > 0)
                    layout.Generics.Add(handle, new(scope, layout.Names[item.Member], item.Identity));
            }
        }
    }
}
