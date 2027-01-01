namespace SharpJs.BCL.Contracts;

/// <summary>自举实现需要从本次调用派生的上下文。每个实现只接收一种，生成器再按真实签名解析载体。</summary>
internal enum ImportContext
{
    None,
    /// <summary>集合身份和元素装箱信息。向量结果接收数组工厂，异步向量另接收边界投影。</summary>
    Sequence,
    /// <summary>工厂直接返回声明类型的实例。使用转发后声明映像的类型图，无需指定另一个实现类型。</summary>
    ResultType,
    /// <summary>由末尾的声明类型选择入口身份、反射类型表或资源清单。只有最终使用的表进入输出。</summary>
    Metadata,
    /// <summary>闭合返回类型的默认值和复制标志。返回托管引用时按其指向的存储类型计算。</summary>
    ResultDefault,
    /// <summary>接收者或静态方法首个输入的闭合元素默认值，例如 Span&lt;T&gt;.Clear() 需要 default(T)。</summary>
    ElementDefault,
    /// <summary>以方法唯一的泛型实参 T 创建中间向量 T[]，供窗口和分块结果共享。</summary>
    GenericVector,
    /// <summary>首个向量参数的可写窗口所需的协变元素类型。</summary>
    ArrayElement,
    /// <summary>只读基元实例方法。按实参求值后的值传入接收者，并附加声明类型的运行时标签。</summary>
    PrimitiveReceiver,
    /// <summary>按首个形参的闭合 IValueTaskSource 接口传入状态、注册和取值三个回调槽。</summary>
    ValueTaskSource,
    /// <summary>首个委托参数接收已完成的前置任务。结果投影由返回的 Task&lt;T&gt; 的 T 决定。</summary>
    TaskContinuation,
    /// <summary>回调产生的 Task&lt;T&gt; 结果按 T 投影到 Promise。委托自身和取消令牌不参与结果投影。</summary>
    TaskResult,
    /// <summary>对一对托管引用提供源和目标的完整字段布局。枚举使用实际底层类型。</summary>
    ReferenceStorage,
    /// <summary>按泛型方法实参顺序提供每个类型的托管二进制布局，供按字节读写和窗口转换使用。</summary>
    BinaryStorage,
    /// <summary>传入单参数泛型声明的元素类型标签、完整值布局和元素布局。按位运算与元素读取共用该描述。</summary>
    DeclaringStorage,
    /// <summary>唯一方法类型实参的枚举声明表。非枚举传 null，由 API 依参数顺序执行其验证。</summary>
    GenericEnum,
    /// <summary>可继承的序列构造器。序列上下文后另传已有的派生实例，newobj 则传 null 由实现分配。</summary>
    SequenceConstructor
}

/// <summary>比较入口实际执行的运算。可进入引用数组集合入口的实现还需保留对象相等重写。</summary>
internal enum ComparisonUse
{
    None, Equality, Hash, Key, ArrayEquality, ArrayKey,
    /// <summary>按 T 的排序协议提供数值表示和 IComparable&lt;T&gt; 槽。Slots 另传 IComparer&lt;T&gt;.Compare。</summary>
    Ordering
}

/// <summary>用户比较器的虚槽需求。保存比较器时保留两个槽，即时比较只请求实际用到的槽。</summary>
internal enum ComparerUse { None, Slots, WithDefault }
