using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Dispatching;

internal static partial class MethodDispatch
{
    /// <summary>从 CLR 声明找到实际根槽。分派与命名共享这个结果，比较时无需构造 JS 名称。</summary>
    /// <remarks>协变返回由 MethodImpl 指向父槽，其方法体可能标记 NewSlot。继续向上追溯，
    /// 才能区分覆盖协变实现的普通 override 和真正隐藏基方法的 new virtual。</remarks>
    internal static Method ClassSlot(AssemblySet set, TypeNameFormatter formatter, Method method)
    {
        if (!method.IsVirtual) return method;
        var previous = method.Owner;
        var context = Instantiation.Empty;
        foreach (var parent in method.Owner.Hierarchy(set, formatter, includeSelf: false, includeFramework: true))
        {
            // 当前方法保持开放。仅将基类声明中的形参换算到当前方法所在类型，
            // 否则 Pick(!0) 与 Pick(int) 在实例化为 int 后会命中同一父槽。
            context = previous.BaseDeclaration(formatter, context);
            previous = parent;
            var metadata = method.Owner.Assembly.Metadata;
            Method? mapped = null;
            foreach (var entry in method.Owner.Definition.GetMethodImplementations())
            {
                var row = metadata.GetMethodImplementation(entry);
                if (row.MethodBody != method.Handle) continue;
                var call = new MemberContext(method.Owner.Assembly, method.Owner.Type, method.Owner.Inst, formatter)
                    .Method(row.MethodDeclaration);
                if (TypeFacts.TryResolve(set, method.Owner.Assembly, call.Parent, out var assembly, out var type) &&
                    assembly == parent.Assembly && type == parent.Type &&
                    call.Resolve(assembly, type, formatter) is { } target)
                {
                    mapped = new Method(parent, target);
                    break;
                }
            }
            if (mapped != null) method = mapped.Value;
            else if (method.Overrides)
            {
                var signature = method.Definition.DecodeSignature(formatter, Instantiation.Empty);
                foreach (var candidate in NamedMethods(parent, method.Name))
                {
                    if (!candidate.IsVirtual || !FrameworkTypeInfo.SameMethod(set, parent.Assembly, signature,
                            candidate.Definition.DecodeSignature(formatter, context))) continue;
                    method = candidate;
                    break;
                }
            }
            if (method.Owner == parent) context = Instantiation.Empty;
        }
        return method;
    }

    private static IEnumerable<Method> NamedMethods(Owner owner, string name)
    {
        var metadata = owner.Assembly.Metadata;
        foreach (var handle in owner.Definition.GetMethods())
            if (metadata.StringComparer.Equals(metadata.GetMethodDefinition(handle).Name, name))
                yield return new Method(owner, handle);
    }

    private static Method FindVirtual(AssemblySet set, TypeNameFormatter formatter, Owner receiver, Method declaration,
        IEnumerable<Owner>? descendants = null)
    {
        if (!declaration.IsVirtual || (declaration.Definition.Attributes & MethodAttributes.Final) != 0) return declaration;
        var root = ClassSlot(set, formatter, declaration);
        foreach (var owner in descendants ?? receiver.Hierarchy(set, formatter))
        {
            if (SameOwner(set, owner, declaration.Owner)) break;
            foreach (var candidate in NamedMethods(owner, declaration.Name))
                if (candidate.IsVirtual && MatchesRoot(candidate)) return candidate;
            // 显式 MethodImpl 的方法体名称可以与声明不同。
            var metadata = owner.Assembly.Metadata;
            foreach (var row in owner.Definition.GetMethodImplementations())
            {
                var impl = metadata.GetMethodImplementation(row);
                if (impl.MethodBody.Kind != HandleKind.MethodDefinition) continue;
                var candidate = new Method(owner, (MethodDefinitionHandle)impl.MethodBody);
                if (candidate.Name != declaration.Name && MatchesRoot(candidate)) return candidate;
            }
        }
        return declaration;

        bool MatchesRoot(Method candidate)
        {
            var slot = ClassSlot(set, formatter, candidate);
            return slot.Handle == root.Handle && SameOwner(set, slot.Owner, root.Owner);
        }
    }
}
