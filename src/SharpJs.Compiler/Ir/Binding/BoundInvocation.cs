using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

/// <summary>按原始调用约定投影方法指针的独立词法作用域，只有实例调用显式接收 this。</summary>
/// <remarks>
/// 投影出的 ILAst 仅在间接调用时执行，不能作为取址指令的子表达式参与外层方法的内联。
/// 每个有副作用的中间结果只求值一次，默认值工厂和结构体复制的顺序与直接调用一致。
/// </remarks>
internal sealed record BoundInvocation(string[] Parameters, (string? Name, Instruction Value)[] Prefix, ILInstruction Result,
    ILInstruction? Receiver)
{
    /// <summary>绑定阶段已证明调用按原顺序使用所有实参，没有需要先执行的操作。</summary>
    internal bool ForwardsInputs { get; private init; }
    internal bool HasRestParameter => Result is Instruction { Operation: BoundCall { SpreadLast: true } };

    internal static BoundInvocation Bind(IrInvocation invocation, bool isInstance)
    {
        var inputs = new ILInstruction[invocation.Parameters.Length];
        var parameters = new string[inputs.Length];
        for (int i = 0; i < inputs.Length; i++)
        {
            parameters[i] = isInstance && i == 0 ? "$t" : "$p" + (isInstance ? i : i + 1);
            inputs[i] = new CapturedValue(parameters[i], null, invocation.Parameters[i]);
        }

        // ldftn 也能指向实例方法。保留 HasThis 对应的实际节点，避免用首参名称或 JS 函数的 length 判断。
        var receiver = isInstance ? inputs[0] : null;
        var operations = invocation.Operations;
        var operands = BoundMethod.ExpansionOperands(operations.AsSpan(), inputs.Length);
        var steps = new ILInstruction[operations.Length];
        var prefix = new List<(string?, Instruction)>();
        for (int i = 0; i < operations.Length; i++)
        {
            var op = BoundOperation.Bind(operations[i]);
            var step = Instruction.ExpandStep(op, operands[i], inputs, steps.AsSpan(0, i), null)
                ?? throw new InvalidOperationException("方法指针的操作数与已验证的调用不一致。");
            if (i == operations.Length - 1)
            {
                if (op is BoundCall { Target.Web: { Arguments.IsDefault: false } host })
                    for (int j = 0; j < host.Arguments.Length; j++)
                        if (BoundOperation.HostConversion(host.Arguments[j]) is { } conversion)
                            step.Children[j] = new Instruction(conversion, conversion.Representation, [step.Children[j]], null);
                // 纯转发必须透传全部实参。运行时的多播入口还要收到签名外的参数。
                // 只有验证过的操作数与输入逐项相同才可合并，模板和适配仍逐项消费。
                if (i == 0 && op is BoundCall { DispatchSlot: null,
                        Target: IrModuleCallTarget or IrInternalStaticCallTarget or IrInstanceCallTarget } call
                    && step.Children.SequenceEqual(inputs))
                {
                    // calli 和绑定首参的委托仍要逐项转换。不要把多个形参合并成一个 spread 再转换第一个值。
                    if (call.Target.Web is { Parameters.Length: > 0 })
                        return new(parameters, [], step, receiver) { ForwardsInputs = true };
                    var rest = new CapturedValue("$a", null, StackType.Object);
                    ILInstruction[] args = isInstance ? [inputs[0], rest] : [rest];
                    var forward = call with { Arity = args.Length, SpreadLast = true };
                    return new(isInstance ? [parameters[0], rest.Name] : [rest.Name], [],
                        new Instruction(forward, step.ResultType, args, null), receiver) { ForwardsInputs = true };
                }
                // 最后一步可能只是复制参数或前序结果，ExpandStep 已将它还原成原值。
                return new(parameters, [.. prefix], step, receiver);
            }
            if (step is Instruction { Operation: not BoundLoadConst } value)
            {
                if (value.ResultType is { } type)
                {
                    var name = "$v" + prefix.Count;
                    prefix.Add((name, value));
                    step = new CapturedValue(name, null, type);
                }
                else prefix.Add((null, value));
            }
            steps[i] = step;
        }
        throw new InvalidOperationException("方法指针缺少已验证的调用。");
    }
}
