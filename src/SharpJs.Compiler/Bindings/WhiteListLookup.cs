using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>为可达性和栈验证解析同一调用点的白名单成员、原始栈操作及框架工厂。</summary>
/// <remarks>表负责精确签名和开放模板的排序。每一层的拒绝也是最终命中，不能再尝试基类或接收者。</remarks>
internal static class WhiteListLookup
{
    /// <summary>验证时固定转发后的身份。后续 ILAst 变换不能重新加载引用或改变已选目标。</summary>
    internal static SignatureScope Scope(AssemblySet set, TypeInfo owner) =>
        new(AssemblyName(set, owner), FrameworkAssembly.IsFramework(set, owner));

    /// <summary>签名命中后仍须核实声明范围，特别是每个调用程序集各自合成的语言辅助类型。</summary>
    internal static string? AssemblyName(AssemblySet set, TypeInfo owner) =>
        owner.Owner is { } source && TypeFacts.TryResolve(set, source, owner, out var assembly, out _)
            ? assembly.Name : owner.DeclaredAssemblyName;

    internal static bool Applies(AssemblySet set, TypeInfo owner, BindingEntry entry) =>
        (entry.TargetAssembly == null || StringComparer.OrdinalIgnoreCase.Equals(entry.TargetAssembly, AssemblyName(set, owner))) &&
        entry.Scope switch
    {
        BindingScope.Framework => FrameworkAssembly.IsFramework(set, owner),
        BindingScope.CompilerGenerated => owner.Owner is { } source &&
            TypeFacts.TryResolve(set, source, owner, out var assembly, out var definition) &&
            assembly.Metadata.GetTypeDefinition(definition).GetCustomAttributes().Any(attribute =>
                assembly.AttributeTypeName(assembly.Metadata.GetCustomAttribute(attribute).Constructor) ==
                    typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute).FullName),
        _ => true
    };

    internal enum Factory { None, Expression, Dynamic }

    /// <summary>Signature 保留命中时的闭合签名。继承引用的分派起点是最近的声明，可能与提供绑定的祖先不同。</summary>
    /// <remarks>BindingOwner 是提供适配的类型。受约束调用可能命中值类型自身的适配，也可能沿用基类的对象契约。</remarks>
    internal readonly record struct Result(string Signature, BindingEntry? Declaration = null,
        Factory Protocol = Factory.None, MethodDispatch.Method? InheritedDeclaration = null, TypeInfo? BindingOwner = null)
    {
        internal RuntimeOp? RawOperation => Declaration is { RawStack: true } ? Declaration.RuntimeOperation : null;
        internal BindingEntry? Entry => RawOperation == null ? Declaration : null;
    }

    /// <summary>虚调用和虚方法指针可提供已知接收者。</summary>
    internal static Result Resolve(AssemblySet set, TypeNameFormatter formatter, BindingTable table,
        RawCall call, TypeInfo? receiver, bool constrained = false)
    {
        var owner = call.Parent;
        var selected = Lookup(owner, call.FullSignature);
        if (selected is { RawOperation: null } direct)
            return BoundOverride(direct);
        bool framework = FrameworkAssembly.IsFramework(set, owner);
        if (call.Signature.Header.IsInstance && call.Name != ".ctor")
        {
            if (framework && selected == null)
            {
                selected = Inherited(set, formatter, table, call);
                if (selected is { RawOperation: null } inherited) return BoundOverride(inherited);
            }
            // 原始栈操作需延后，例如 constrained. int32 的 ToString 可以有独立的绑定。
            if (receiver != null && receiver.Display != owner.Display)
            {
                // 泛型实参来自签名，可能使用 int32 等 IL 别名。成员的声明者始终使用核心库类型名。
                var name = TypeFacts.IsPrimitiveValueType(receiver) ? TypeFacts.RuntimeTypeTag(receiver) : receiver.Display;
                var key = Naming.MethodSignatureText(call.Signature, name + "::" + call.Name);
                // 重试可以选中普通适配或禁项。原始操作数的表示由调用声明决定，不能借用接收者的
                // RawStack 约定，例如 Object.ToString 收到的是装箱对象，Char.ToString 收到的是字符地址。
                if (Lookup(receiver, key) is { Entry: { } entry } implementation &&
                    (entry.Status == BindingStatus.Refused || selected == null || constrained ||
                     !TypeFacts.IsValueType(set, receiver, formatter))) return implementation;
            }
        }
        if (selected is { } raw) return raw;
        if (!framework || call.Member == null) return new(call.FullSignature);
        // 闭合后签名相同的工厂可能有不同的泛型约束，必须用 MemberRef 的原始形参区分。
        var declaration = call.Context.IsEmpty ? call.FullSignature :
            Naming.MethodSignatureText(call.Declaration(formatter), owner.DefinitionName + "::" + call.Name);
        return new(call.FullSignature, Protocol: Classify(owner, declaration));

        Result? Lookup(TypeInfo target, string key) =>
            table.TryGet(set, target, key, out var entry) ? new(key, entry, BindingOwner: target) : null;

        // 值类型的 constrained. 接收者仍指向原存储。若真实重写有自己的导入，
        // 把地址交给基类的 object 适配既选错方法，也会把引用单元当成待比较对象。
        Result BoundOverride(Result declared)
        {
            if (!constrained || declared.Entry?.Status != BindingStatus.Bound ||
                !call.Signature.Header.IsInstance || receiver == null) return declared;
            var from = receiver.Owner ?? call.Parent.Owner ?? set.Main;
            if (!TypeFacts.TryResolve(set, from, receiver, out var image, out var type) &&
                !(TypeFacts.IsPrimitiveValueType(receiver) &&
                  FrameworkTypeInfo.TryFindCoreType(set, TypeFacts.RuntimeTypeTag(receiver), out image, out type))) return declared;
            if (!FrameworkAssembly.IsFramework(image) ||
                !TypeFacts.IsValueTypeDefinition(set, image, type, formatter)) return declared;
            var candidate = new MethodDispatch.Owner(image, type, new(receiver.Args, call.MethodArgs));
            if (MethodDispatch.ResolveOverride(set, from, call, candidate, formatter) is not { } target ||
                target.Owner != candidate) return declared;
            var signature = target.Definition.DecodeSignature(formatter, candidate.Inst);
            var key = Naming.MethodSignatureText(signature, Naming.TypeWithArgs(image.TypeName(type), receiver.Args) + "::" + target.Name);
            return Lookup(receiver, key) is { RawOperation: null } implementation ? implementation : declared;
        }
    }

    // 只有原声明层可以解释调用点的令牌与开放形参。换到基类或接收者时要按该层的实参匹配。
    private static MethodDefinitionHandle? ResolveAt(RawCall call, MethodDispatch.Owner owner, bool original,
        TypeNameFormatter formatter) => original ? call.Resolve(owner.Assembly, owner.Type, formatter) :
        owner.Assembly.FindMethod(owner.Type, call.Name, Naming.MethodSignatureText(call.Signature, call.Name), owner.Inst, formatter);

    // MemberRef 可用派生类引用继承成员。遇到第一个真实声明后，只有复用虚槽的方法才能
    // 继续向上查找。new 隐藏、非虚方法、接口和用户实现都不能借同名基类成员绕过白名单。
    private static Result? Inherited(AssemblySet set, TypeNameFormatter formatter, BindingTable table, RawCall call)
    {
        var owner = call.Parent;
        if (owner.Owner is not { } source ||
            !TypeFacts.TryResolve(set, source, owner, out var assembly, out var definition) ||
            !FrameworkAssembly.IsFramework(assembly) || TypeFacts.IsInterfaceDefinition(assembly, definition))
            return null;
        var start = new MethodDispatch.Owner(assembly, definition, call.Context);
        MethodDispatch.Method? declaration = null;
        foreach (var current in start.Hierarchy(set, formatter, includeFramework: true))
        {
            if (!FrameworkAssembly.IsFramework(current.Assembly)) break;
            if (ResolveAt(call, current, current == start, formatter) is not { } handle)
                continue;
            var method = new MethodDispatch.Method(current, handle);
            if (declaration != null && !method.IsVirtual) break;
            declaration ??= method;
            if (current != start)
            {
                var key = call.SignatureOn(current.Assembly, current.Type, current.Inst);
                if (table.TryGet(set, current.Assembly.DefinitionType(current.Type), key, out var binding))
                    return new(key, binding, InheritedDeclaration: declaration, BindingOwner: current.Assembly.DefinitionType(current.Type));
            }
            if (!method.Overrides) break;
        }
        return null;
    }

    private static Factory Classify(TypeInfo owner, string key)
    {
        var scope = owner.ReferenceAssemblyName;
        if (scope is "System.Linq.Expressions" or "System.Core")
        {
            if (WhiteList.ExpressionFactories.Contains(key)) return Factory.Expression;
            if (WhiteList.DynamicSites.Contains(key)) return Factory.Dynamic;
        }
        if (scope == "Microsoft.CSharp" && WhiteList.DynamicBinders.Contains(key)) return Factory.Dynamic;
        return FrameworkAssembly.IsCore(scope) && WhiteList.FieldFactories.Contains(key) ? Factory.Expression : Factory.None;
    }
}
