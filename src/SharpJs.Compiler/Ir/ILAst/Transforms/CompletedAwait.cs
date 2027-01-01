using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>按已证明的完成时机简化立即等待。可同步完成的未知任务、失败、取消和一次性源保留完整协议。</summary>
internal static class CompletedAwait
{
    internal static bool Run(StructuredMethodIr function)
    {
        bool changed = false;
        foreach (var block in function.Blocks)
        {
            var stores = block.Statements;
            for (int i = 0; i + 1 < stores.Count; i++)
            {
                if (AwaitPattern.Match(stores[i], stores[i + 1], function.ManagedAsync) is not { } pattern ||
                    pattern.Source(out var option) is not Instruction factory) continue;

                ILInstruction next = i + 2 < stores.Count ? stores[i + 2] : block.Exit;
                if (AwaitPattern.Operation(factory) == RuntimeOp.TaskCompleted && factory.Children.Length == 0 &&
                    next is StLoc { Variable: null, Value.ResultType: null } discarded && pattern.IsResult(discarded.Value))
                {
                    stores.RemoveRange(i, 3);
                    // 删除三步后，下一次等待可能紧接在同一位置。
                    i--;
                }
                else if (pattern.FindResult(next) is { } read)
                {
                    var type = read.Type;
                    ILInstruction value;
                    if (AwaitPattern.Operation(factory) == RuntimeOp.TaskFromResult &&
                        factory.Children is [var argument] && argument.ResultType == type)
                        value = argument;
                    else if (!function.ManagedAsync && (option == null || SemanticHelper.IsPure(option.Flags)) &&
                        function.Bindings?.PendingResult(factory) == type)
                        value = new NativeAwait(factory, type, stores[i + 1].Origin);
                    else continue;
                    // 工厂参数先求值，再计算捕获选项。ConfigureAwait(Modify(ref x)) 仍须返回原 x。
                    read.Snapshot(function, stores[i], value);
                    stores.RemoveAt(i + 1);
                }
                else continue;

                if (option != null && !SemanticHelper.IsPure(option.Flags))
                    stores.Insert(++i, new StLoc(null, option, option.Origin));
                function.Rewrites++;
                changed = true;
            }
        }
        return changed;
    }

    /// <summary>沿必经语句追踪局部任务。首次等待前只跨过纯计算和任务状态检查，
    /// 成功恢复后再次等待同一任务必须同步取得同一个标量，不能再排一次微任务。</summary>
    internal static bool Reuse(StructuredMethodIr function)
    {
        if (function is not { Suspension: StateMachineKind.Async, ManagedAsync: false,
                Bindings: { } bindings, Body: { } body }) return false;
        ILVariable? task = null, result = null;
        StackType type = default;
        bool changed = false;
        foreach (var part in FlowSequence.Parts(body))
        {
            if (part is not Operations(var block))
            {
                // 只有一臂直接退出时，后继才必经另一臂。循环、合流和受保护区域不能沿用先前的完成时机。
                if (part is not Choice choice || FlowSequence.ContinuingBranch(choice) == null ||
                    choice.Test.Children is not [var condition] || !Transparent(condition)) task = null;
                continue;
            }

            var stores = block.Statements;
            for (int i = 0; i < stores.Count; i++)
            {
                var store = stores[i];
                if (store is { Variable: { Kind: VariableKind.Local or VariableKind.StackSlot, StackType: StackType.Object,
                        IsSingleDefinition: true, DeclareAtStore: true, WrittenByCapture: false } local,
                        Value: Instruction factory } && bindings.PendingResult(factory) is { } scalar)
                {
                    task = local;
                    type = scalar;
                    result = null;
                    continue;
                }
                if (task == null) continue;
                if (i + 1 >= stores.Count ||
                    AwaitPattern.Match(store, stores[i + 1], managed: false) is not { } pattern ||
                    pattern.Source(out var option) is not LdLoc { IsAddress: false } input || input.Variable != task ||
                    option != null && !SemanticHelper.IsPure(option.Flags))
                {
                    if (!Transparent(store.Value)) task = null;
                    continue;
                }
                ILInstruction? next = i + 2 < stores.Count ? stores[i + 2] : block.Exit.End is MethodReturn ? block.Exit : null;
                if (next == null || pattern.FindResult(next) is not { } read || read.Type != type)
                {
                    task = null;
                    continue;
                }
                if (result == null)
                {
                    result = read.Snapshot(function, store, new NativeAwait(input, type, stores[i + 1].Origin));
                    stores.RemoveAt(i + 1);
                }
                else
                {
                    read.Use(result);
                    stores.RemoveRange(i--, 2);
                }
                changed = true;
                function.Rewrites++;
            }
        }
        return changed;

        bool Transparent(ILInstruction value) => result != null || SemanticHelper.IsPure(value.Flags) ||
            value is Instruction { Children: [LdLoc { IsAddress: false } receiver] } status && receiver.Variable == task &&
            AwaitPattern.Operation(status) is RuntimeOp.TaskIsCompleted or RuntimeOp.TaskIsCompletedSuccessfully or
                RuntimeOp.TaskIsFaulted or RuntimeOp.TaskIsCanceled;
    }
}
