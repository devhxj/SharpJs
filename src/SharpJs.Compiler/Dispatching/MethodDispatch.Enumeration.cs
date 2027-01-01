using System.Collections;
using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Dispatching;

internal static partial class MethodDispatch
{
    /// <summary>自举代码使用 JS 迭代器时，隐式调用与 foreach 完全相同的闭合接口。</summary>
    internal readonly record struct EnumerationSlots(Method Open, Method Move, Method Current, Method Dispose);

    internal static EnumerationSlots? ResolveEnumeration(AssemblySet set, TypeNameFormatter formatter,
        LoadedAssembly from, TypeInfo source)
    {
        if (source.Args is not [var element] ||
            !FrameworkTypeInfo.IsCoreIdentity(set, from, source, typeof(IEnumerable<>).FullName!) ||
            !TypeFacts.TryResolve(set, from, source, out var image, out var type)) return null;

        // 显式实现允许一个对象通过两个 IEnumerable<T> 返回不同的游标。
        // 从 GetEnumerator 的实际返回类型继续找 Current，不能改走会装箱的 IEnumerator.Current。
        var sequence = new Owner(image, type, new(source.Args, []));
        if (Find(sequence, nameof(IEnumerable.GetEnumerator), out var result) is not { } open ||
            result.Args is not [var item] || !FrameworkTypeInfo.SameType(set, from, item, element) ||
            !FrameworkTypeInfo.IsCoreIdentity(set, image, result, typeof(IEnumerator<>).FullName!) ||
            !TypeFacts.TryResolve(set, image, result, out var cursorImage, out var cursorType) ||
            !image.TryFindType(typeof(IEnumerator).FullName!, out var iterator) ||
            !image.TryFindType(typeof(IDisposable).FullName!, out var disposable)) return null;
        var cursor = new Owner(cursorImage, cursorType, new(result.Args, []));
        if (Find(cursor, "get_" + nameof(IEnumerator.Current), out var value) is not { } current ||
            !FrameworkTypeInfo.SameType(set, from, value, element) ||
            Find(new(image, iterator, Instantiation.Empty), nameof(IEnumerator.MoveNext), out var flag) is not { } move ||
            !TypeShapeInfo.IsPrimitive(flag, PrimitiveTypeCode.Boolean) ||
            Find(new(image, disposable, Instantiation.Empty), nameof(IDisposable.Dispose), out var end) is not { } dispose ||
            end != TypeInfo.Void) return null;
        return new(open, move, current, dispose);

        Method? Find(Owner owner, string name, out TypeInfo returnType)
        {
            foreach (var handle in owner.Definition.GetMethods())
            {
                var method = new Method(owner, handle);
                if (!method.IsVirtual || method.Name != name) continue;
                var signature = method.Definition.DecodeSignature(formatter, owner.Inst);
                if (!signature.Header.IsInstance || signature.GenericParameterCount != 0 || !signature.ParameterTypes.IsEmpty) continue;
                returnType = signature.ReturnType;
                return method;
            }
            returnType = TypeInfo.Void;
            return null;
        }
    }
}
