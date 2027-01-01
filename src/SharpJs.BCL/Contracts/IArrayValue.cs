namespace SharpJs.BCL.Contracts;

/// <summary>内建值载体以真正的 JS Array 为基类，公开实例方法可由宿主直接调用。</summary>
/// <remarks>限内建映像直接实现。构造器在空数组上填入有符号 32 位字并冻结，由工厂登记 BCL 身份。
/// 派生的切片和映射返回普通数组，防止 Array 方法用任意长度构造固定布局的值。
/// 同时实现 IWorkerShared 时，线程宿主复制这些字并恢复当前环境的原型和冻结状态。</remarks>
internal interface IArrayValue;
