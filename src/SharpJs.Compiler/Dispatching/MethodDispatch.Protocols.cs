using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Threading.Tasks.Sources;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Dispatching;

internal static partial class MethodDispatch
{
    /// <summary>ValueTask 构造时保存的接口调用。可达性和实参生成必须使用同一批闭合槽。</summary>
    internal readonly record struct SourceSlots(Method Status, Method Continuation, Method Result);

    internal static SourceSlots? ResolveSourceSlots(AssemblySet set, TypeNameFormatter formatter,
        LoadedAssembly from, TypeInfo source)
    {
        var contract = source.Args.IsEmpty ? typeof(IValueTaskSource) : typeof(IValueTaskSource<>);
        if (!FrameworkTypeInfo.IsCoreIdentity(set, from, source, contract.FullName!) ||
            !TypeFacts.TryResolve(set, from, source, out var assembly, out var type)) return null;
        var owner = new Owner(assembly, type, new(source.Args, []));
        Method? status = null, continuation = null, result = null;
        foreach (var handle in owner.Definition.GetMethods())
        {
            var method = new Method(owner, handle);
            if (!method.IsVirtual) continue;
            var sig = method.Definition.DecodeSignature(formatter, owner.Inst);
            if (!sig.Header.IsInstance || sig.GenericParameterCount != 0) continue;
            if (sig.ParameterTypes is [var token] && TypeShapeInfo.IsPrimitive(token, PrimitiveTypeCode.Int16))
            {
                if (method.Name == nameof(IValueTaskSource.GetStatus) &&
                    sig.ReturnType.DefinitionName == typeof(ValueTaskSourceStatus).FullName) status = method;
                if (method.Name == nameof(IValueTaskSource.GetResult) &&
                    (source.Args.IsEmpty ? sig.ReturnType == TypeInfo.Void :
                     source.Args is [var value] && FrameworkTypeInfo.SameType(set, from, sig.ReturnType, value))) result = method;
            }
            else if (method.Name == nameof(IValueTaskSource.OnCompleted) && sig.ReturnType == TypeInfo.Void &&
                sig.ParameterTypes is [var action, var state, var version, var flags] &&
                action.DefinitionName == typeof(Action<>).FullName && action.Args is [var arg] &&
                TypeShapeInfo.IsPrimitive(arg, PrimitiveTypeCode.Object) && TypeShapeInfo.IsPrimitive(state, PrimitiveTypeCode.Object) &&
                TypeShapeInfo.IsPrimitive(version, PrimitiveTypeCode.Int16) &&
                flags.DefinitionName == typeof(ValueTaskSourceOnCompletedFlags).FullName) continuation = method;
        }
        return status.HasValue && continuation.HasValue && result.HasValue
            ? new(status.Value, continuation.Value, result.Value) : null;
    }

    /// <summary>异步协议隐式调用的接收者和目标。目标缺失时由验证器在原调用点报告诊断。</summary>
    internal readonly record struct BuilderCallback(TypeInfo? Receiver, Method? Target);

    // 仅已声明等待器协议的核心类型可以交给 TaskModule。用户返回同名或相似结构的等待器
    // 仍须按实际接口槽调用，不能靠 IsCompleted/GetResult 的名字推测注册方式。
    private static readonly HashSet<string> BuiltInAwaiters = WhiteList.Bcl.Members
        .Where(row => row.Operation == RuntimeOp.AwaiterGetResult)
        .Select(row => SignatureTemplate.TryParse(row.Signature, true, out var signature)
            ? signature.DeclaringType.DefinitionName : throw new InvalidDataException(row.Signature))
        .ToHashSet(StringComparer.Ordinal);

    /// <summary>直接异步 CIL 传入等待器值，构建器传入其地址。两者依据同一接口契约确定续体注册槽。</summary>
    internal static BuilderCallback? ResolveAwaiterCallback(AssemblySet set, TypeNameFormatter formatter,
        RuntimeOp? operation, MethodSignature<TypeInfo> signature)
    {
        if (operation is not (RuntimeOp.SuspendAwaiter or RuntimeOp.SuspendSafeAwaiter or
            RuntimeOp.AsyncBuilderAwait or RuntimeOp.AsyncBuilderAwaitSafe)) return null;
        if (signature.ParameterTypes is not [var type, ..]) return new(null, null);
        if (operation is RuntimeOp.AsyncBuilderAwait or RuntimeOp.AsyncBuilderAwaitSafe &&
            !TypeShapeInfo.IsByReference(type, out type)) return new(null, null);
        var from = type.Owner ?? set.Main;
        if (BuiltInAwaiters.Contains(type.DefinitionName) &&
            FrameworkTypeInfo.IsCoreIdentity(set, from, type, type.DefinitionName)) return null;
        if (!TypeFacts.TryResolve(set, from, type, out var assembly, out var definition))
            return new(type, null);
        var receiver = new Owner(assembly, definition, new(type.Args, []));
        var useSlot = (receiver.Definition.Attributes & System.Reflection.TypeAttributes.Sealed) == 0;
        var target = operation is RuntimeOp.SuspendSafeAwaiter or RuntimeOp.AsyncBuilderAwaitSafe
            ? ImplicitCallback(set, formatter, receiver, typeof(INotifyCompletion),
                nameof(INotifyCompletion.OnCompleted), virtualDispatch: useSlot)
            : ImplicitCallback(set, formatter, receiver, typeof(ICriticalNotifyCompletion),
                nameof(ICriticalNotifyCompletion.UnsafeOnCompleted), virtualDispatch: useSlot);
        return new(type, target);
    }

    /// <summary>从已绑定的 Start 或 Await 调用中解析状态机回调，供可达性和验证共同使用。</summary>
    /// <remarks>这两种操作末尾都是 ref TStateMachine。未密封的接收者可能在派生类重新实现接口，
    /// 需像 callvirt 一样登记接口槽。密封类型和结构体可以直接调用已解析的实现。</remarks>
    internal static BuilderCallback? ResolveBuilderCallback(AssemblySet set, TypeNameFormatter formatter,
        RuntimeOp? operation, MethodSignature<TypeInfo> signature)
    {
        if (operation is not (RuntimeOp.AsyncBuilderStart or RuntimeOp.AsyncBuilderAwait or RuntimeOp.AsyncBuilderAwaitSafe))
            return null;
        if (signature.ParameterTypes is not [.., var reference] || !TypeShapeInfo.IsByReference(reference, out var type))
            return new(null, null);
        if (type.Owner == null || !TypeFacts.TryResolve(set, type.Owner, type, out var assembly, out var definition))
            return new(type, null);
        var receiver = new Owner(assembly, definition, new(type.Args, []));
        bool sealedType = (receiver.Definition.Attributes & System.Reflection.TypeAttributes.Sealed) != 0;
        var target = ImplicitCallback(set, formatter, receiver, typeof(IAsyncStateMachine),
            nameof(IAsyncStateMachine.MoveNext), virtualDispatch: !sealedType);
        return new(type, target);
    }

    /// <summary>解析只有一个实例成员匹配的核心接口回调。由实际 InterfaceImpl 提供封闭实参。</summary>
    /// <remarks>相等比较和状态机恢复没有显式调用点。按接口定义找到槽，再通过常规分派解析实际实现。</remarks>
    internal static Method? ImplicitCallback(AssemblySet set, TypeNameFormatter formatter, Owner receiver,
        Type contract, string name, TypeInfo? argument = null, bool virtualDispatch = false)
    {
        // TStateMachine 本身可以是接口；此时它没有指向自己的 InterfaceImpl。
        if (virtualDispatch && FrameworkAssembly.IsCoreDefinition(receiver.Assembly) &&
            receiver.Assembly.TypeName(receiver.Type) == contract.FullName)
            return FindSlot(receiver);
        foreach (var owner in receiver.Hierarchy(set, formatter))
        {
            var reader = owner.Assembly.Metadata;
            foreach (var row in owner.Definition.GetInterfaceImplementations())
            {
                var handle = reader.GetInterfaceImplementation(row).Interface;
                var iface = TokenResolver.TypeOf(owner.Assembly, handle, formatter, owner.Inst);
                if (!FrameworkTypeInfo.IsCoreIdentity(set, owner.Assembly, iface, contract.FullName!)) continue;
                if (argument != null && (iface.Args is not [var element] ||
                    !FrameworkTypeInfo.SameType(set, owner.Assembly, element, argument))) continue;
                if (!TypeFacts.TryResolve(set, owner.Assembly, iface, out var assembly, out var type)) return null;
                var slot = FindSlot(new Owner(assembly, type, new(iface.Args, [])));
                return virtualDispatch || slot == null ? slot : Resolve(set, formatter, receiver, slot.Value);
            }
        }
        return null;

        Method? FindSlot(Owner declaration)
        {
            foreach (var method in declaration.Definition.GetMethods())
            {
                var slot = new Method(declaration, method);
                if (slot.Name == name && MatchesSignature(slot)) return slot;
            }
            return null;
        }

        bool MatchesSignature(Method method)
        {
            var sig = method.Definition.DecodeSignature(formatter, method.Owner.Inst);
            if (!sig.Header.IsInstance || sig.GenericParameterCount != 0) return false;
            if (contract == typeof(INotifyCompletion) || contract == typeof(ICriticalNotifyCompletion))
                return sig.ReturnType == TypeInfo.Void && sig.ParameterTypes is [var action] &&
                    FrameworkTypeInfo.IsCoreIdentity(set, method.Owner.Assembly, action, typeof(Action).FullName!);
            if (argument != null && contract == typeof(IComparer<>))
                return TypeShapeInfo.IsPrimitive(sig.ReturnType, PrimitiveTypeCode.Int32) &&
                    sig.ParameterTypes is [var left, var right] &&
                    FrameworkTypeInfo.SameType(set, receiver.Assembly, left, argument) &&
                    FrameworkTypeInfo.SameType(set, receiver.Assembly, right, argument);
            if (argument != null && contract == typeof(IComparable<>))
                return TypeShapeInfo.IsPrimitive(sig.ReturnType, PrimitiveTypeCode.Int32) &&
                    sig.ParameterTypes is [var value] && FrameworkTypeInfo.SameType(set, receiver.Assembly, value, argument);
            return argument == null ? sig.ParameterTypes.IsEmpty && sig.ReturnType == TypeInfo.Void
                : sig.ParameterTypes is [var other] && TypeShapeInfo.IsPrimitive(sig.ReturnType, PrimitiveTypeCode.Boolean)
                    && FrameworkTypeInfo.SameType(set, receiver.Assembly, other, argument);
        }
    }

    // 包装器已经保存了取消令牌。它的无参入口与接口的单参数入口对应同一个槽。
    private static readonly string ConfiguredEnumerable = typeof(ConfiguredCancelableAsyncEnumerable<>).FullName!;
    private static readonly string ConfiguredEnumerator = typeof(ConfiguredCancelableAsyncEnumerable<>.Enumerator).FullName!.Replace('+', '/');

    private static Type? AsyncInterface(string name) => name switch
    {
        nameof(IAsyncEnumerable<int>.GetAsyncEnumerator) => typeof(IAsyncEnumerable<>),
        nameof(IAsyncEnumerator<int>.MoveNextAsync) or "get_Current" => typeof(IAsyncEnumerator<>),
        nameof(IAsyncDisposable.DisposeAsync) => typeof(IAsyncDisposable),
        _ => null
    };

    /// <summary>只保留具有合法接口签名的实例槽，排除同名用户声明与重载。</summary>
    internal static bool IsResourceSlot(LoadedAssembly assembly, TypeDefinitionHandle type, string name,
        MethodSignature<TypeInfo> signature)
    {
        if (!FrameworkAssembly.IsCoreDefinition(assembly) || !TypeFacts.IsInterfaceDefinition(assembly, type) ||
            !signature.Header.IsInstance || signature.GenericParameterCount != 0) return false;
        var owner = assembly.TypeName(type);
        var result = signature.ReturnType;
        if (name == nameof(IDisposable.Dispose))
            return owner == typeof(IDisposable).FullName && signature.ParameterTypes.IsEmpty && result == TypeInfo.Void;
        if (owner != AsyncInterface(name)?.FullName) return false;
        if (name == nameof(IAsyncEnumerable<int>.GetAsyncEnumerator))
            return signature.ParameterTypes is [var token] && token.DefinitionName == typeof(CancellationToken).FullName &&
                result.DefinitionName == typeof(IAsyncEnumerator<>).FullName;
        return signature.ParameterTypes.IsEmpty && name switch
        {
            nameof(IAsyncDisposable.DisposeAsync) => result.DefinitionName == typeof(ValueTask).FullName,
            nameof(IAsyncEnumerator<int>.MoveNextAsync) => result.DefinitionName == typeof(ValueTask<>).FullName &&
                result.Args is [var value] && PrimitiveStorage.IsBoolean(value),
            "get_Current" => result != TypeInfo.Void,
            _ => false
        };
    }

    /// <summary>配置包装器返回配置后的等待对象。接口槽的返回类型由 IsResourceSlot 独立验证。</summary>
    internal static RuntimeOp? ConfiguredOperation(TypeInfo owner, string name, MethodSignature<TypeInfo> signature)
    {
        if (AsyncInterface(name) == null || owner.Args is not [var element] ||
            !FrameworkAssembly.IsCoreScope(owner) || !signature.Header.IsInstance ||
            signature.GenericParameterCount != 0 || !signature.ParameterTypes.IsEmpty) return null;
        var result = signature.ReturnType;
        if (name == nameof(IAsyncEnumerable<int>.GetAsyncEnumerator))
            return owner.DefinitionName == ConfiguredEnumerable && result.DefinitionName == ConfiguredEnumerator &&
                result.Args is [var current] && TypeShapeInfo.SameSignature(current, element) ? RuntimeOp.ConfiguredEnumerator : null;
        if (owner.DefinitionName != ConfiguredEnumerator) return null;
        bool valid = name switch
        {
            nameof(IAsyncEnumerator<int>.MoveNextAsync) => result.DefinitionName == typeof(ConfiguredValueTaskAwaitable<>).FullName &&
                result.Args is [var value] && PrimitiveStorage.IsBoolean(value),
            nameof(IAsyncDisposable.DisposeAsync) => result.DefinitionName == typeof(ConfiguredValueTaskAwaitable).FullName,
            "get_Current" => TypeShapeInfo.SameSignature(result, element),
            _ => false
        };
        return valid ? RuntimeOp.ConfiguredEnumeratorCall : null;
    }

    internal static Method AsyncDeclaration(AssemblySet set, TypeInfo element, string name)
    {
        var contract = AsyncInterface(name);
        if (contract == null || !set.TryFindType(contract.FullName!, out var assembly, out var type))
            throw new InvalidOperationException($"Cannot resolve {contract}::{name}.");
        var owner = new Owner(assembly, type, new(contract.IsGenericType ? [element] : [], []));
        var formatter = new TypeNameFormatter(set);
        var handle = owner.Definition.GetMethods().Single(h =>
        {
            var method = assembly.Metadata.GetMethodDefinition(h);
            return assembly.Metadata.StringComparer.Equals(method.Name, name) &&
                IsResourceSlot(assembly, type, name, method.DecodeSignature(formatter, owner.Inst));
        });
        return new Method(owner, handle);
    }
}
