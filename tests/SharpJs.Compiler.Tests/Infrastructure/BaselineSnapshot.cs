using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Tests.Infrastructure;

/// <summary>在白名单改写前记录实际操作、签名、类型、来源与子项顺序。</summary>
/// <remarks>回调返回后节点可能被就地改写，因此仅保存当时的值。</remarks>
internal sealed class BaselineSnapshot(List<string> result) : LexicalFlowVisitor
{
    internal void ReadTree(StructuredMethodIr tree)
    {
        result.Add($"{tree.Method.DisplayName} {tree.Body?.GetType().Name} {tree.Suspension}");
        Visit(tree.Body, Root);
    }

    protected override void Read(ILInstruction node, Scope scope)
    {
        var payload = node switch
        {
            Instruction { Operation: BoundCall { Target: IrInternalStaticCallTarget target } call } =>
                $"{target.Assembly.Name} {target.Handle.GetHashCode()} {target.Signature} {call.Arity} {call.CloneReturn}",
            Instruction { Operation: BoundCall { Target: IrBoundCallTarget target } call } =>
                $"{target.Signature} {target.DefaultComparison?.Display} {target.Binding.SelfHosted?.Token} {call.Arity} {call.CloneReturn}",
            Instruction instruction => instruction.Operation.ToString(),
            Transfer transfer => transfer.End.ToString(),
            LdLoc load => $"{load.Variable.Kind} {load.Variable.Index} {load.IsAddress}",
            StLoc store => $"{store.Variable?.Kind} {store.Variable?.Index}",
            DelegateValue value => value.Method.ToString(),
            _ => ""
        };
        result.Add($"{node.GetType().Name} {node.ResultType} {node.Origin} {node.Children.Length} {payload}");
        var invocation = node switch
        {
            DelegateValue value => value.Method.Invocation,
            Instruction { Operation: BoundLoadFunction pointer } => pointer.Invocation,
            _ => null
        };
        if (invocation != null)
        {
            result.Add(string.Join(",", invocation.Parameters));
            foreach (var step in invocation.Prefix) Read(step.Value, scope);
            Read(invocation.Result, scope);
        }
        if (node is ContainerValue region) Visit(region.Body, scope);
        else foreach (var child in node.Children) Read(child, scope);
    }
}
