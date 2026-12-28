using System.Collections.Immutable;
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
    /// <remarks>清单需要原声明及证据。验证与可达性只消费实际生效的适配，原始栈操作延后处理。</remarks>
    internal readonly record struct Result(string Signature, BindingEntry? Declaration = null,
        Factory Protocol = Factory.None, MethodDispatch.Method? InheritedDeclaration = null)
    {
        internal bool UsesManagedBody => Declaration is { Fallback: true } && InheritedDeclaration is { } method &&
            method.Owner.Assembly.HasManagedBody(method.Definition);
        internal RuntimeOp? RawOperation => Declaration is { RawStack: true } ? Declaration.CompileOperation : null;
        internal BindingEntry? Entry => RawOperation == null && !UsesManagedBody ? Declaration : null;
    }

    /// <summary>虚调用和虚方法指针可提供已知接收者。没有框架元数据时仍能按原始引用查声明。</summary>
    internal static Result Resolve(AssemblySet set, TypeNameFormatter formatter, BindingTable? table,
        TypeInfo owner, string name, MethodSignature<TypeInfo> signature, string fullSignature,
        ImmutableArray<TypeInfo> methodArgs, TypeInfo? receiver, MemberReference? reference = null)
    {
        var selected = Lookup(owner, fullSignature);
        if (selected is { RawOperation: null } direct) return direct;
        bool framework = FrameworkAssembly.IsFramework(set, owner);
        if (table != null && signature.Header.IsInstance && name != ".ctor")
        {
            if (framework && selected == null)
            {
                selected = Inherited(set, formatter, table, owner, name, signature, methodArgs);
                if (selected is { RawOperation: null } inherited) return inherited;
            }
            // 原始栈操作需延后，例如 constrained. int32 的 ToString 可以有独立的绑定。
            if (receiver != null && receiver.Display != owner.Display)
            {
                var key = Naming.MethodSignatureText(signature, receiver.Display + "::" + name);
                // 重试可以选中普通适配或禁项。原始操作数的表示由调用声明决定，不能借用接收者的
                // RawStack 约定，例如 Object.ToString 收到的是装箱对象，Char.ToString 收到的是字符地址。
                if (Lookup(receiver, key) is { Entry: not null } implementation) return implementation;
            }
        }
        if (selected is { } raw) return raw;
        if (!framework || reference is not { } member) return new(fullSignature);
        // 闭合后签名相同的工厂可能有不同的泛型约束，必须用 MemberRef 的原始形参区分。
        var declaration = methodArgs.IsDefaultOrEmpty && owner.Args.IsEmpty ? fullSignature :
            Naming.MethodSignatureText(member.DecodeMethodSignature(formatter, Instantiation.Empty),
                owner.DefinitionName + "::" + name);
        return new(fullSignature, Protocol: Classify(owner, declaration));

        // Fallback 只补缺少实现的入口。最近的声明决定是否有方法体，不能跨过抽象重写去找更远的基类。
        Result? Lookup(TypeInfo target, string key)
        {
            if (table == null || !table.TryGet(set, target, key, out var entry)) return null;
            if (!entry.Fallback || target.Owner is not { } source ||
                !TypeFacts.TryResolve(set, source, target, out var assembly, out var type)) return new(key, entry);
            var start = new MethodDispatch.Owner(assembly, type, new(target.Args, methodArgs));
            var text = Naming.MethodSignatureText(signature, name);
            foreach (var current in start.Hierarchy(set, formatter, includeFramework: true))
            {
                if (current.Assembly.FindMethod(current.Type, name, text, current.Inst, formatter) is not { } match)
                    continue;
                return new(key, entry, InheritedDeclaration: new(current, match));
            }
            return new(key, entry);
        }
    }

    // MemberRef 可用派生类引用继承成员。遇到第一个真实声明后，只有复用虚槽的方法才能
    // 继续向上查找。new 隐藏、非虚方法、接口和用户实现都不能借同名基类成员绕过白名单。
    private static Result? Inherited(AssemblySet set, TypeNameFormatter formatter, BindingTable table,
        TypeInfo owner, string name, MethodSignature<TypeInfo> signature, ImmutableArray<TypeInfo> methodArgs)
    {
        if (owner.Owner is not { } source ||
            !TypeFacts.TryResolve(set, source, owner, out var assembly, out var definition) ||
            !FrameworkAssembly.IsFramework(assembly) || TypeFacts.IsInterfaceDefinition(assembly, definition))
            return null;
        var start = new MethodDispatch.Owner(assembly, definition, new(owner.Args, methodArgs));
        var text = Naming.MethodSignatureText(signature, name);
        MethodDispatch.Method? declaration = null;
        foreach (var current in start.Hierarchy(set, formatter, includeFramework: true))
        {
            if (!FrameworkAssembly.IsFramework(current.Assembly)) break;
            if (current.Assembly.FindMethod(current.Type, name, text, current.Inst, formatter) is not { } handle)
                continue;
            var method = new MethodDispatch.Method(current, handle);
            if (declaration != null && !method.IsVirtual) break;
            declaration ??= method;
            if (current != start)
            {
                var type = Naming.TypeWithArgs(current.Assembly.TypeName(current.Type), current.Inst.TypeArgs);
                var key = Naming.MethodSignatureText(signature, type + "::" + name);
                if (table.TryGet(set, current.Assembly.DefinitionType(current.Type), key, out var binding))
                    return new(key, binding, InheritedDeclaration: declaration);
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
