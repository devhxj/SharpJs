using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

[Jazor(Op.Allowed, "System.Threading.Lock")]
[Jazor(Op.Allowed, "System.Threading.Lock/Scope")]
internal static partial class MonitorModule
{
    private const string ScopeCase = "language:objects-members/LockScope.cs";

    // lock (gate) 以 Lock 的静态类型选择 EnterScope。即使 gate 为同一个引用，
    // Monitor.Enter(gate) 取得的也是另一把锁，两套深度只共享单线程重入规则。
    private static WeakMap<object, int>? _locks;

    [Jazor(Op.Import, "instance void System.Threading.Lock::.ctor()", DifferentialCase = ScopeCase)]
    public static object CreateLock()
    {
        var gate = JsRuntime.NewObject();
        MetadataModule.Define(gate).TypeName = "System.Threading.Lock";
        return gate;
    }

    [Jazor(Op.Import, "instance bool System.Threading.Lock::get_IsHeldByCurrentThread()", DifferentialCase = ScopeCase)]
    public static bool IsHeld(object? gate)
    {
        RuntimeModule.EnsureNotNull(gate);
        return _locks != null && JsRuntime.MonitorDepth(_locks, gate) != 0;
    }

    [Jazor(Op.Import, "instance void System.Threading.Lock::Enter()", DifferentialCase = ScopeCase)]
    public static void Enter(object? gate) =>
        Acquire(_locks ??= new WeakMap<object, int>(), RuntimeModule.EnsureNotNull(gate));

    [Jazor(Op.Import, "instance void System.Threading.Lock::Exit()", DifferentialCase = ScopeCase)]
    public static void Exit(object? gate) =>
        Release(_locks ??= new WeakMap<object, int>(), RuntimeModule.EnsureNotNull(gate));

    /// <summary>Scope 只有一个锁引用。按值复制该引用即可让各个作用域独立释放。</summary>
    [Jazor(Op.Import, "instance System.Threading.Lock/Scope System.Threading.Lock::EnterScope()", DifferentialCase = ScopeCase)]
    public static object? EnterScope(object? gate)
    {
        Enter(gate);
        return gate;
    }

    [Jazor(Op.Import, "instance void System.Threading.Lock/Scope::Dispose()", DifferentialCase = ScopeCase)]
    public static void DisposeScope(object? scope)
    {
        var gate = RuntimeModule.Deref(scope);
        if (JsRuntime.IsNullish(gate)) return;
        Exit(gate);
        // 重复释放同一个变量为无操作，副本仍持有自己的引用。
        JsRuntime.SetRef<object?>(scope, null);
    }
}
