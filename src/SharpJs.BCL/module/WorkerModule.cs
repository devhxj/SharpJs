using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>每个 ESM 在自己的执行环境登记本地函数和原型。跨 Worker 传递的仅有声明身份和共享存储地址。</summary>
/// <remarks>Types 行为 [类型键, 原型, 复制函数, 固定 64 位字段名, 冻结字数组标志]。
/// 布局、装箱、锁深度和执行上下文分别由原有的自举模块持有，宿主不通过对象属性猜测身份。</remarks>
internal sealed class WorkerDeclarations : IShapeObject
{
    public object Types { get; init; } = null!;
    public object Entries { get; init; } = null!;
    public object Statics { get; init; } = null!;
    public object Peers { get; init; } = null!;
    public object? Startup { get; init; }
    public object Read { get; init; } = null!;
    public object Define { get; init; } = null!;
    public object Boxed { get; init; } = null!;
    public object MarkBox { get; init; } = null!;
    public object Depth { get; init; } = null!;
    public object Invoke { get; init; } = null!;
}

/// <summary>Thread 和 ThreadPool 的共同边界。只有可达的线程调度才请求编译器生成登记表。</summary>
[Chunk("bcl/WorkerModule.js")]
internal static class WorkerModule
{
    internal const string Probe = "threading:SharedProbe.cs";

    [Jazor(Op.Import, RuntimeOp.RegisterWorkerModule)]
    public static unsafe void Register(string url, object types, object entries, object statics, object peers, object? startup)
    {
        CaptureDefaults(statics);
        var declarations = new WorkerDeclarations
        {
            Types = types,
            Entries = entries,
            Statics = statics,
            Peers = peers,
            Startup = startup,
            Read = JsRuntime.Function(&Read),
            Define = JsRuntime.Function(&Define),
            Boxed = JsRuntime.Function(&Boxed),
            MarkBox = JsRuntime.Function(&RuntimeModule.MarkBox),
            Depth = JsRuntime.Function(&MonitorModule.PublishingDepth),
            Invoke = JsRuntime.Function<Map<object, object?>?>(&ContextModule.RunWorker)
        };
        JsRuntime.RegisterWorkers(url, declarations);
        if (ThreadingRuntime.Current is { } host) JsRuntime.RegisterStatics(host, url, declarations);
        else if (startup != null) JsRuntime.Invoke1(startup, null);
    }

    /// <summary>在首次 .cctor 前保存零值。每个宿主从模板复制值类型，避免共享字段指向旧堆。</summary>
    /// <remarks>编译器为每个类型发出 [类型键, 存储对象, 字段表]。字段表以 [名称, 存储名, 固定 64 位标志] 开头，
    /// 导出值表示不同的字段另附入站和出站转换。登记时追加默认值工厂，只在首次创建共享存储时调用。
    /// 读取底层槽，不触发延迟初始化。共享槽保留供原子操作使用的 CIL 值。</remarks>
    private static unsafe void CaptureDefaults(object statics)
    {
        for (int i = 0; i < JsRuntime.Length(statics); i++)
        {
            var row = JsRuntime.GetIndex(statics, i);
            var owner = JsRuntime.GetIndex(row, 1);
            var fields = JsRuntime.GetIndex(row, 2)!;
            // 此处在 ESM 顶层同步执行。直接调用使初始化依赖分析能看见值复制所读的私有零值，
            // 若把读取藏进 Array.from 的宿主回调，循环导入可在这些绑定初始化前进入 ValueArgument。
            var defaults = JsRuntime.NewArray();
            for (int field = 0; field < JsRuntime.Length(fields); field++)
            {
                var key = JsRuntime.GetStringAt(JsRuntime.GetIndex(fields, field), 1)!;
                JsRuntime.Push(defaults, RuntimeModule.ValueArgument(JsRuntime.Get(owner, key)));
            }
            JsRuntime.Push(row, JsRuntime.BindReceiver(JsRuntime.Function(&CopyDefaults), defaults));
        }
    }

    private static unsafe object CopyDefaults(object? values) =>
        JsRuntime.ProjectArray(values!, JsRuntime.Function(&RuntimeModule.ValueArgument));

    /// <summary>各 Worker 共用类型初始化状态。没有安装线程宿主时，模块自身负责单次求值。</summary>
    [Jazor(Op.Import, RuntimeOp.WorkerInitialize)]
    public static void Initialize(string url, string type, object body)
    {
        if (ThreadingRuntime.Current is { } host) JsRuntime.InitializeShared(host, url, type, body);
        else JsRuntime.Invoke1(body, null);
    }

    private static object Read(object? value) => MetadataModule.Read(value);
    private static object Define(object? value) => MetadataModule.Define(value);
    private static object Boxed(object? value) => JsRuntime.LiftBool(RuntimeModule.IsBox(value));

    /// <summary>编译器提供字段引用工厂。宿主按已发布的存储和工厂身份复用引用，避免循环内反复分配读写闭包。</summary>
    /// <remarks>尚未发布及间接寻址的引用在原子操作时才解析最终存储。无宿主时保留同一工厂的读写语义。</remarks>
    [Jazor(Op.Import, RuntimeOp.WorkerFieldAddress)]
    public static object? FieldAddress(object receiver, string name, object create, bool indirect = false) =>
        ThreadingRuntime.Current is { } host
            ? JsRuntime.FieldReference(host, receiver, name, create, indirect)
            : JsRuntime.Invoke2(create, receiver, name);

    /// <summary>TypedArray 分配后不能替换底层缓冲区。可能跨线程发布的向量必须在首次分配时选择存储。</summary>
    [Jazor(Op.Import, RuntimeOp.WorkerVectorConstructor)]
    public static object VectorConstructor(object ctor) =>
        ThreadingRuntime.Current is { } host ? JsRuntime.WorkerVector(host, ctor) : ctor;

    /// <summary>只有提交成功才消耗 Thread 的启动资格。回调注册处捕获执行上下文，UnsafeQueue 跳过捕获。</summary>
    [Jazor(Op.Import, RuntimeOp.DispatchWorker)]
    public static object Dispatch(object? prepared, object? callback, object? state, bool flow, bool preferLocal,
        ThreadProperties? properties = null)
    {
        if (callback == null) throw new ArgumentNullException("callBack");
        var host = ThreadingRuntime.Current ?? throw new NotSupportedException("Install SharpJs.Threading.Wasm before dispatching work.");
        var entry = DelegateModule.WorkerEntry(callback) ??
            throw new NotSupportedException("A Worker requires one registered managed method.");
        var context = flow ? ContextModule.Capture()?.Entries : null;
        if (properties != null)
        {
            context = JsRuntime.CopyIndex(context);
            JsRuntime.SetIdentity(context, ThreadModule.PropertiesKey, properties);
        }
        var result = JsRuntime.DispatchWorker(host, prepared, entry, MetadataModule.Read(callback).TypeName, state, context, preferLocal);
        var error = JsRuntime.GetText(result, "error");
        if (error != null) throw new NotSupportedException(error);
        return JsRuntime.Get(result, "handle")!;
    }
}
