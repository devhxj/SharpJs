namespace SharpJs.BCL.Contracts;

/// <summary>声明自举实例可通过线程宿主发布。编译器只为内建程序集里直接实现此接口的类登记原型。</summary>
/// <remarks>实例字段必须是共享堆支持的值。不得持有宿主句柄、函数、Promise 或只在创建环境可用的状态。
/// 静态字段仍属于各环境，跨线程的可变状态必须放在发布的实例中。</remarks>
internal interface IWorkerShared;
