using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>绑定同一个闭合异步枚举接口的四个槽，供循环恢复和托管适配器共享。</summary>
internal sealed class AsyncIterationProtocol(AssemblySet context, TypeInfo element)
{
    internal MethodDispatch.Method Open { get; } = MethodDispatch.AsyncDeclaration(context, element, nameof(IAsyncEnumerable<>.GetAsyncEnumerator));
    internal MethodDispatch.Method Move { get; } = MethodDispatch.AsyncDeclaration(context, element, nameof(IAsyncEnumerator<>.MoveNextAsync));
    internal MethodDispatch.Method Current { get; } = MethodDispatch.AsyncDeclaration(context, element, "get_" + nameof(IAsyncEnumerator<>.Current));
    internal MethodDispatch.Method Close { get; } = MethodDispatch.AsyncDeclaration(context, element, nameof(IAsyncDisposable.DisposeAsync));
}
