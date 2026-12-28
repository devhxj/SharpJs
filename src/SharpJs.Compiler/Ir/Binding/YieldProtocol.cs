using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Ir;

/// <summary>验证原生 await 会省略的托管调用仍全部使用运行时声明的实现。</summary>
/// <remarks>
/// 从 TaskYield 的返回类型沿 GetAwaiter 找到实际的 awaiter 类型。其他任务类型也会复用
/// 同一 RuntimeOp，不能用操作编号推断具体重载。用户替换其中任一成员时必须保留托管调用。
/// </remarks>
internal static class YieldProtocol
{
    private static readonly MemberDeclaration[] Contract = ResolveContract();

    internal static bool IsIntact(BindingTable? bindings) =>
        bindings != null && Contract.Length != 0 &&
        Contract.All(row => bindings.TryGet(row.Signature, out var entry) && entry.RuntimeOperation == row.Operation);

    private static MemberDeclaration[] ResolveContract()
    {
        var members = WhiteList.Runtime.Members;
        var result = new List<MemberDeclaration>();
        if (Find(RuntimeOp.TaskYield, null) is not { } awaitable ||
            Find(RuntimeOp.TaskGetAwaiter, awaitable) is not { } awaiter ||
            Find(RuntimeOp.AwaiterIsCompleted, awaiter) == null ||
            Find(RuntimeOp.AwaiterGetResult, awaiter) == null)
            return [];
        return [.. result];

        SignatureTemplate.TypeNode? Find(RuntimeOp operation, SignatureTemplate.TypeNode? receiver)
        {
            foreach (var row in members)
            {
                if (row.Operation != operation || !SignatureTemplate.TryParse(row.Signature, false, out var signature) ||
                    signature.IsInstance != (receiver != null) || !signature.Parameters.IsEmpty ||
                    receiver != null && !receiver.Equals(signature.DeclaringType)) continue;
                result.Add(row);
                return signature.ReturnType;
            }
            return null;
        }
    }
}
