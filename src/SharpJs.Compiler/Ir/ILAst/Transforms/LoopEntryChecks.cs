using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>将索引循环对同一接收者的判空移到首次测试前。长度和元素仍在原位置读取。</summary>
/// <remarks>调用方已用 <see cref="LoopRecovery.IndexLimit"/> 证明从零开始。计数器必须在循环内声明，
/// 否则提前抛出异常会改变外层观察到的初值。带标签的 continue 仍需直接指向循环。</remarks>
internal sealed class LoopEntryChecks
{
    private readonly Dictionary<For, (LdLoc Receiver, Instruction? Length)> checks = new(ReferenceEqualityComparer.Instance);

    internal void Add(For loop, LdLoc receiver, Instruction? length = null) =>
        checks.Add(loop, (receiver, length));

    internal static Instruction Check(ILInstruction value) =>
        new(new BoundRuntimeCall(StackType.Object, RuntimeOp.NullCheck, 1, false), StackType.Object,
            [value], value.Origin) { NonNullResult = true };

    internal void Apply(StructuredMethodIr function)
    {
        function.Body = Rewrite(function.Body!);
        new VariableAnalysis(function).Recount();

        Flow Rewrite(Flow flow)
        {
            if (flow is Label { Iteration: true, Body: For body } label)
                return Before(body, label with { Body = RewriteChildren(body, Rewrite) });
            var rewritten = RewriteChildren(flow, Rewrite);
            return flow is For loop ? Before(loop, rewritten) : rewritten;
        }

        Flow Before(For loop, Flow target)
        {
            if (!checks.TryGetValue(loop, out var plan)) return target;
            var receiver = plan.Receiver;
            // 直到实际插入时才移除原判空。独立的表达式区域可能不属于正在重写的方法体。
            if (plan.Length != null) plan.Length.Children[0] = receiver;
            if (ReferenceFacts.NonNull(receiver)) return target;
            receiver.NonNull = true;
            var check = Check(new LdLoc(receiver.Variable, receiver.Origin));
            function.Rewrites++;
            return new Sequence(new AssignValue(new StLoc(null, check, receiver.Origin)), target);
        }
    }
}
