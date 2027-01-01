namespace SharpJs.BCL.Contracts;

/// <summary>前两字节逐项标记复制和 Nullable。其后记录长元组参与散列的首个本层下标。</summary>
/// <remarks>编译器从闭合元数据生成布局。运行时只解读位标志，不从 JS 对象的形状推断值语义。</remarks>
internal static class TupleLayout
{
    internal const int Width = 8;
    internal const int NullableOffset = Width;
    internal const int HashStartOffset = 2 * Width;
}

/// <summary>Stable metadata IDs for operations required by CIL lowering. Never reuse an ID.</summary>
internal enum RuntimeOp
{
    TaskCompleted = 100,
    TaskFromResult = 101,
    TaskDelay = 102,
    TaskYield = 103,
    AsyncBuilderStart = 105,
    AsyncBuilderSetResult = 107,
    AsyncBuilderSetException = 108,
    AsyncBuilderAwait = 109,
    TaskGetAwaiter = 110,
    AwaiterIsCompleted = 111,
    AwaiterGetResult = 112,
    TaskWhenAll = 113,
    ValueTaskWrap = 115,
    AsyncBuilderComplete = 117,
    AwaiterPromise = 118,
    /// <summary>在 JS 消费点把一次性 ValueTask 源转换为 Promise。已有任务保持身份。</summary>
    ValueTaskPromise = 119,
    /// <summary>以下任务操作也向完成性分析提供已绑定的成员身份。</summary>
    TaskResult = 120,
    TaskFromException = 121,
    TaskFromCanceled = 122,
    TaskConfigureAwait = 123,
    TaskIsCompleted = 124,
    TaskIsCompletedSuccessfully = 125,
    TaskIsCanceled = 126,
    TaskIsFaulted = 127,
    /// <summary>可达代码能改变环境时，异步挂起与恢复必须隔离调用方环境。</summary>
    SetAsyncLocal = 128,
    SetSynchronizationContext = 129,
    /// <summary>捕获环境并返回内部回调。整个调用闭包没有环境写入时，回调可直接使用。</summary>
    CaptureCallback = 130,
    /// <summary>runtime-async 的直接等待、显式等待器挂起和带完成记录的入口。</summary>
    AwaitTask = 131,
    SuspendAwaiter = 132,
    StartAsync = 133,
    /// <summary>普通通知和关键通知具有不同的接口槽。验证器选定回调后两者共用同一挂起协议。</summary>
    AsyncBuilderAwaitSafe = 134,
    SuspendSafeAwaiter = 135,
    /// <summary>ValueTask 配置还要保留一次性源的令牌和注册选项，载体实现与普通任务分开。</summary>
    ValueTaskConfigureAwait = 136,
    /// <summary>抑制执行上下文流动也是环境写入，须在异步状态机的同步调用边界恢复。</summary>
    SuppressExecutionFlow = 137,

    NewException = 200,
    ExceptionMessage = 201,
    NullCheck = 203,
    InitializeException = 205,
    TypeInitializationError = 206,


    DelegateCreate = 400,
    /// <summary>已解析的托管实例方法可直接通过 JS this 捕获接收者，省去逐次转发实参的包装函数。</summary>
    DelegateBindInstance = 401,

    HandlerEnter = 500,
    HandlerLeave = 501,
    UnwindSearch = 502,
    UnwindResume = 503,
    HandlerMatch = 504,
    HandlerResume = 505,

    DivI4 = 600,
    RemI4 = 601,
    DivU4 = 602,
    RemU4 = 603,
    DivI8 = 604,
    RemI8 = 605,
    DivU8 = 606,
    RemU8 = 607,
    AddOvfI4 = 608,
    AddOvfU4 = 609,
    SubOvfI4 = 610,
    SubOvfU4 = 611,
    MulOvfI4 = 612,
    MulOvfU4 = 613,
    AddOvfI8 = 614,
    AddOvfU8 = 615,
    SubOvfI8 = 616,
    SubOvfU8 = 617,
    MulOvfI8 = 618,
    MulOvfU8 = 619,
    ConvFloatI8 = 620,
    ConvFloatU8 = 621,
    ConvFloatI4 = 622,
    ConvOvf = 623,
    ConvOvfWide = 624,
    ConvOvfFloatWide = 625,
    ConvI8Float32 = 626,

    Box = 700,
    UnboxAny = 701,
    IsInst = 702,
    CastClass = 703,
    CopyValue = 704,
    ManagedReference = 705,
    NewArr = 706,
    CheckArrayLength = 707,
    LdElem = 708,
    StElem = 709,
    LdElemA = 710,
    UnboxReference = 711,
    HostValue = 712,
    HostArguments = 713,
    StoreStructField = 714,
    UnboxValue = 715,
    Dereference = 716,
    AdoptArray = 717,
    ExportArray = 718,
    ArraySource = 719,
    ArrayBoundsFailure = 720,
    EmptyArray = 721,
    // 立即枚举一次并按闭合元素布局返回独立向量。可观察到结果身份时仍须调用自举实现。
    SequenceToArray = 722,
    ManagedStorageReference = 723,
    SameStorage = 724,
    // 取址未逃逸时只需验证一次位置。必须先求值数组和下标，再判空和检查范围。
    CheckArrayIndex = 725,

    InlineArrayCreate = 800,
    InlineArrayElementRef = 801,
    InlineArrayReadOnlySpan = 802,
    SpanEmpty = 803,
    // 指定视图的建立方式和实际消费者。ILAst 必须证明存储、窗口范围与所有用途后才能消去视图。
    SpanFromArray = 804,
    SpanWritable = 805,
    SpanWritableFrom = 806,
    SpanLength = 807,
    SpanSliceFrom = 808,
    SpanSlice = 809,
    SpanItemRef = 810,
    SpanToArray = 811,
    SpanFill = 812,
    SpanCopyTo = 813,
    SpanWritableSlice = 814,
    SpanFromSlice = 815,
    InlineArrayFirstRef = 816,
    InlineArrayReadOnlyElementRef = 817,
    InlineArrayReadOnlyFirstRef = 818,
    InlineArrayMutableSpan = 819,

    // 局部切片的端点按闭合成员身份读取。只在偏移和接收者可证明时消除索引构造。
    IndexCreate = 906,
    IndexFromStart = 907,
    IndexOffset = 908,
    RangeCreate = 909,
    RangeStart = 910,
    RangeEnd = 911,
    ArraySlice = 912,
    RangeAll = 913,

    NullableHasValue = 920,
    NullableValue = 921,
    NullableDefault = 922,
    NullableBox = 923,
    NullableUnbox = 924,
    NullableEquals = 930,
    NullableCompare = 931,
    TagTask = 1000,
    CreateObject = 1001,
    CheckFinite = 1006,
    MonitorEnter = 1007,
    MonitorExit = 1008,
    MonitorAcquire = 1009,
    RectangularArray = 1010,
    RectangularGet = 1012,
    DecimalConstant = 1013,
    DecimalInput = 1022,
    LiftedAnd = 1014,
    LiftedOr = 1015,
    RectangularSet = 1016,
    RectangularAddress = 1017,
    ObjectString = 1018,
    NullableRead = 1019,
    TagArray = 1020,
    TypeToken = 1021,
    // 自举导入需要按闭合 T 的公开属性扩展可达闭包。
    JsonSerialize = 1530,
    CollectionGetEnumerator = 1100,
    CollectionMoveNext = 1101,
    CollectionCurrent = 1102,
    CollectionDispose = 1103,
    // 非泛型 IEnumerator.Current 返回 object：值类型元素必须按元素标签装箱后才能被 unbox.any 还原。
    CollectionCurrentObject = 1104,
    IteratorCursor = 1105,
    // 结果实现原生 Symbol.iterator，推进和正常结束时的清理由游标自己完成。
    CreateQuery = 1106,
    // 延迟投影只调用第二个实参，不观察委托身份。后两项分别表示筛选和索引。
    QueryProjection = 1107,
    // Stack<T> 和 Queue<T> 的具体枚举器总是捕获版本，空集合的接口枚举器则独立于集合。
    BufferGetEnumerator = 1108,
    // default(集合的值类型枚举器) 没有关联集合，Current 携带元素默认值。
    CollectionDefault = 1109,
    /// <summary>自举实现擦除 IEnumerable&lt;T&gt; 形参时，按闭合接口槽向它提供惰性迭代器。</summary>
    ManagedSequence = 1110,
    // 局部列表必须同时核实分配、全部读取与写入，才能省去载体登记和版本检查。
    ListCreate = 1111,
    ListWithCapacity = 1112,
    ListAdd = 1113,
    ListCount = 1114,
    ListItem = 1115,
    ListSetCount = 1116,
    ListAsSpan = 1117,

    TupleCreate = 1300,
    TupleGet = 1301,
    TupleSet = 1302,
    ValueEquals = 1303,
    ValueHash = 1305,
    ValueToString = 1306,
    // 1307–1309 已移至普通成员声明，保留编号。
    NullableCompareTyped = 1310,
    NullableEqualsTyped = 1311,
    // 1312 已移至普通成员声明，保留编号。
    EnumToString = 1313,
    TupleAddress = 1314,
    GenericMathUnary = 1315,
    GenericMathIdentity = 1316,
    GenericMathCompare = 1317,
    BoxEnum = 1318,
    ObjectEquals = 1319,
    ObjectHash = 1320,
    ValueEqualsObject = 1321,
    FieldEquals = 1322,

    MemoryLocAlloc = 1600,
    MemoryLocAllocSpan = 1601,
    MemorySpanFromPointer = 1602,
    MemorySpanFromReference = 1603,
    MemoryRvaPointer = 1604,
    MemoryBlockCopy = 1605,
    MemoryBlockInit = 1606,
    MemoryPinnedReference = 1607,
    MemoryGetPinnableReference = 1608,
    MemoryUtf8 = 1610,
    MemoryMakeRefAny = 1611,
    MemoryRefAnyType = 1612,
    MemoryRefAnyValue = 1613,
    MemoryCallIndirect = 1614,
    MemoryArglist = 1615,
    MemoryArgIteratorCreate = 1616,
    MemoryArgIteratorNext = 1617,
    MemoryArgIteratorCount = 1618,
    MemoryLoad = 1619,
    MemoryStore = 1620,
    MemoryMark = 1621,
    MemoryRelease = 1622,
    MemoryReference = 1623,
    MemoryStructSpan = 1624,
    MemoryStructLoad = 1625,
    MemoryStructStore = 1626,
    MemoryStructReference = 1627,

    DynamicRegisterType = 1700,
    DynamicBinary = 1701,
    DynamicUnary = 1702,
    DynamicConvert = 1703,
    DynamicGetMember = 1704,
    DynamicSetMember = 1705,
    DynamicGetIndex = 1706,
    DynamicSetIndex = 1707,
    DynamicInvokeMember = 1708,
    DynamicInvokeConstructor = 1709,
    DynamicInvoke = 1710,
    DynamicIsEvent = 1711,
    DynamicIsTrue = 1714,
    DynamicIsFalse = 1715,
    DynamicRegisterMember = 1716,
    PrimitiveString = 1819,
    TaskReferenceSpan = 1824,
    AsyncIterable = 1825,
    ConfiguredEnumerator = 1827,
    ConfiguredEnumeratorCall = 1828,
    InitializeArray = 1829,
    RegisterType = 1830,
    InitializeSpan = 1831,
    MemberwiseClone = 1832,
    /// <summary>由闭合实例字段图决定的 VM 查询。调用点直接产生布尔常量，无自举函数。</summary>
    ContainsManagedReferences = 1833,
    /// <summary>线程调度由绑定声明识别。仅可达的调度入口需要发布模块布局和回调。</summary>
    DispatchWorker = 1900,
    RegisterWorkerModule = 1901,
    WorkerFieldAddress = 1902,
    WorkerVectorConstructor = 1903,
    WorkerInitialize = 1904,
}

/// <summary>区分数据存储、普通调用与经类型推断闭合的调用。等价签名优先选择非泛型成员。</summary>
internal enum DynamicMemberKind { Field, Method, InferredMethod }

/// <summary>动态实参转换所需的存储语义。可空值使用底层标签，但允许传入空引用。</summary>
internal enum DynamicStorage
{
    Reference,
    Value,
    Nullable,
    // 与底层存储组合。当前参数为调用点提供了泛型推断依据，不能借用其他站点的闭合实例。
    Inferred = 4
}

/// <summary>GenericMathUnary 的整数实参协议。与自举运行时共用源文件，避免两端独立编号。</summary>
internal enum NumericUnary { Negate = 1, Plus = 2, Increment = 3, Decrement = 4, Abs = 5, IsZero = 6, IsOne = 7, IsNegative = 8, IsNaN = 9 }

/// <summary>GenericMathCompare 的整数实参协议，保留已发布的调用约定。</summary>
internal enum NumericComparison { Equal = 6, NotEqual = 7, Less = 8, LessOrEqual = 9, Greater = 10, GreaterOrEqual = 11 }
