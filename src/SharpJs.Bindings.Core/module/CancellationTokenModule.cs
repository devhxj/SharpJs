using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Threading.CancellationToken / CancellationTokenSource / CancellationTokenRegistration 绑定。</summary>
[Jazor(Op.Allowed, "System.Threading.CancellationToken")]
[Jazor(Op.Allowed, "System.Threading.CancellationTokenSource")]
[Jazor(Op.Allowed, "System.Threading.CancellationTokenRegistration")]
[SharpJs.Web.ESModule("clr/CancellationTokenModule.js")]
internal static class CancellationTokenModule
{
    private const string IdentityCase = "language:async-iterators/TokenIdentity.cs";
    private const string CallbackCase = "language:async-iterators/TokenCallbacks.cs";

    [Jazor(Op.Import, "instance void System.Threading.CancellationToken::.ctor(bool)", DifferentialCase = IdentityCase)]
    public static object CreateToken(bool canceled) => RuntimeModule.NewCancellationToken(canceled);

    [Jazor(Op.Import, "System.Threading.CancellationToken System.Threading.CancellationToken::get_None()",
        DefaultValueFor = "System.Threading.CancellationToken",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? GetNone() => RuntimeModule.GetCancellationTokenNone();

    // 同一来源的所有令牌复用不可变载体。object 重载还需核实装箱类型。
    [Jazor(Op.Import, "bool System.Threading.CancellationToken::op_Equality(System.Threading.CancellationToken, System.Threading.CancellationToken)", DifferentialCase = IdentityCase)]
    [Jazor(Op.Import, "instance bool System.Threading.CancellationToken::Equals(System.Threading.CancellationToken)", DifferentialCase = IdentityCase)]
    public static bool TokenEquals(object? token, object? other) => RuntimeModule.ScalarEquals(token, other);

    [Jazor(Op.Import, "bool System.Threading.CancellationToken::op_Inequality(System.Threading.CancellationToken, System.Threading.CancellationToken)", DifferentialCase = IdentityCase)]
    public static bool TokenNotEquals(object? token, object? other) => !TokenEquals(token, other);

    [Jazor(Op.Import, "instance bool System.Threading.CancellationToken::Equals(object)", DifferentialCase = IdentityCase)]
    public static bool TokenEqualsObject(object? token, object? other) =>
        RuntimeModule.ScalarEqualsObject(token, other, "System.Threading.CancellationToken");

    [Jazor(Op.Import, "instance int32 System.Threading.CancellationToken::GetHashCode()", DifferentialCase = IdentityCase)]
    public static int TokenHash(object? token) => RuntimeModule.TokenHash(token);

    [Jazor(Op.Import, "instance System.Threading.CancellationToken System.OperationCanceledException::get_CancellationToken()", DifferentialCase = IdentityCase)]
    public static object? ExceptionToken(object? error) => RuntimeModule.CancellationErrorToken(error);

    [Jazor(Op.Import, "instance bool System.Threading.CancellationToken::get_IsCancellationRequested()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static bool IsCancellationRequested(object? token) => RuntimeModule.IsCancellationRequested(token);

    [Jazor(Op.Import, "instance bool System.Threading.CancellationToken::get_CanBeCanceled()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static bool CanBeCanceled(object? token) => RuntimeModule.CanBeCanceled(token);

    [Jazor(Op.Import, "instance void System.Threading.CancellationToken::ThrowIfCancellationRequested()",
        DifferentialCase = "language:audit/async/CancellationThrow.cs")]
    public static void ThrowIfCancellationRequested(object? token) => RuntimeModule.ThrowIfCancellationRequested(token);

    [Jazor(Op.Import, "instance System.Threading.CancellationTokenRegistration System.Threading.CancellationToken::Register(System.Action)",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? Register(object? token, object? callback) => RuntimeModule.RegisterTokenCallback(token, callback, null);

    [Jazor(Op.Import, "instance System.Threading.CancellationTokenRegistration System.Threading.CancellationToken::Register(System.Action<object>, object)",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? RegisterState(object? token, object? callback, object? state)
        => RuntimeModule.RegisterTokenCallback(token, callback, state);

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenRegistration::Dispose()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static void DisposeRegistration(object? registration) => RuntimeModule.UnregisterTokenCallback(registration);

    [Jazor(Op.Import, "instance bool System.Threading.CancellationTokenRegistration::Unregister()", DifferentialCase = CallbackCase)]
    public static bool Unregister(object? registration) => RuntimeModule.UnregisterTokenCallback(registration);

    [Jazor(Op.Import, "instance System.Threading.CancellationToken System.Threading.CancellationTokenRegistration::get_Token()", DifferentialCase = CallbackCase)]
    public static object? RegisteredToken(object? registration) => RuntimeModule.RegistrationToken(registration);

    // default(CancellationTokenRegistration) 与 new CancellationTokenRegistration() 都编译为 initobj：值类型的隐式
    // 无参构造没有 MethodDef。用它的规范签名声明一条普通成员映射并登记为默认值工厂。空注册是一个合法的
    // “无可撤销回调”值：Register 在已取消或已释放的源上同样返回它，Dispose 对它是无操作。
    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenRegistration::.ctor()",
        DefaultValueFor = "System.Threading.CancellationTokenRegistration",
        DifferentialCase = "AsyncExt.RegistrationDefault")]
    public static object? DefaultRegistration() => RuntimeModule.DefaultCancellationTokenRegistration();

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::.ctor()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? CreateSource() => RuntimeModule.CreateCancellationTokenSource();

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::.ctor(int32)",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? CreateSourceDelay(int milliseconds) => RuntimeModule.CreateCancellationTokenSourceWithDelay(milliseconds);

    [Jazor(Op.Import, "instance System.Threading.CancellationToken System.Threading.CancellationTokenSource::get_Token()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static object? GetSourceToken(object? source) => RuntimeModule.GetCancellationTokenSourceToken(source);

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::Cancel()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static void Cancel(object? source) => RuntimeModule.CancelCancellationTokenSource(source);

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::Cancel(bool)",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static void CancelWithException(object? source, bool throwOnFirstException)
        => RuntimeModule.CancelCancellationTokenSourceWithException(source, throwOnFirstException);

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::CancelAfter(int32)",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static void CancelAfter(object? source, int milliseconds)
        => RuntimeModule.CancelAfterCancellationTokenSource(source, milliseconds);

    [Jazor(Op.Import, "instance void System.Threading.CancellationTokenSource::Dispose()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static void DisposeSource(object? source) => RuntimeModule.DisposeCancellationTokenSource(source);

    [Jazor(Op.Import, "instance bool System.Threading.CancellationTokenSource::get_IsCancellationRequested()",
        DifferentialCase = "language:async-iterators/Cancellation.cs")]
    public static bool IsSourceCancellationRequested(object? source)
        => RuntimeModule.IsCancellationTokenSourceCancellationRequested(source);

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task System.Threading.CancellationTokenSource::CancelAsync()",
        DifferentialCase = CallbackCase)]
    public static object? CancelAsync(object? source) => RuntimeModule.CancelCancellationTokenSourceAsync(source);
}
