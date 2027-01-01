using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    // 调用的站点、参数展开和源码位置属于 ILSpy 移入的原方法，不能借用入口的同偏移绑定。
    private StateMachineBindings? recovery;
    private bool suspended;

    /// <summary>将 ILSpy 恢复的 MoveNext 正文翻译为可挂起的结构化方法。</summary>
    /// <remarks>返回类型只选择候选协议。所有恢复正文都使用原方法验证过的闭合站点。
    /// 未能原生恢复的普通异步方法保留显式状态机，不复用本次尝试生成的局部变量。</remarks>
    internal static StructuredMethodIr? Recover(IrMethod input, StructuredMethodPipeline pipeline, StateMachineBindings? bindings,
        MethodStructurer.ExceptionPlan? plan, out ILAstMethodResult? recovered)
    {
        recovered = null;
        var kind = SuspensionShape.Classify(input.ReturnType).Kind;
        if (kind == null || bindings == null ||
            pipeline.RecoverBody(input, kind.Value, bindings) is not { Function: { } function } result ||
            function.Body is not IL.BlockContainer { Kind: IL.ContainerKind.Normal }) return null;
        var locals = bindings.Variables;
        var visitor = new ILAstTranslation(result, bindings.Method, pipeline.Bindings, plan, pipeline.Session,
            kind == StateMachineKind.Async ? bindings.ManagedAsync : null)
            { recovery = bindings };
        visitor.target.Suspension = kind;
        for (int i = 0; i < locals.Length; i++)
        {
            var variable = visitor.target.Locals[i];
            variable.StoreCount = locals[i].StoreCount;
            variable.AddressCount = locals[i].AddressCount;
            variable.UsesInitialValue = locals[i].UsesInitialValue;
            visitor.variables.Add(locals[i], variable);
        }
        try
        {
            var tree = visitor.Translate();
            // 已确认的同步迭代器可以只有 yield break，甚至只抛异常。正文仍在第一次推进时执行。
            if (!visitor.suspended && kind == StateMachineKind.Async || tree.Fallback != null) return null;
            for (var i = 0; i < locals.Length; i++)
                if (!locals[i].HasGeneratedName && locals[i].Name is { Length: > 0 } name && !CompilerGeneratedName.IsTemporary(name) &&
                    JsIdentifier.CanBind(name))
                    tree.Locals[i].Name = name;
            tree.Complete((tree.ManagedAsync ? "Managed" : "Native") + kind);
            tree.Decisions.Add((tree.ManagedAsync ? "managed: " : "native: ") + kind);
            recovered = result;
            return tree;
        }
        catch (Rejected rejected) when (kind != StateMachineKind.Async)
        {
            var offset = rejected.Offset is { } il ? $" @IL_{il:X4}" : "";
            throw new StructuredMethodPipeline.TranslationFailure($"{input.DisplayName}{offset} — {rejected.Message}");
        }
        catch (Rejected) { return null; }
    }

    private BoundOperation[] RecoveredSite(IL.ILInstruction node) =>
        recovery!.Sites.TryGetValue(node, out var site) ? site.Operations : recovery.Storage.GetValueOrDefault(node) ?? [];

    /// <summary>识别直接异步 CIL 中完整的 Yield 协议。两个局部都不能有其他消费者或重写。</summary>
    /// <remarks>只有绑定、取址和控制流全部匹配才能去掉 IsCompleted 与 GetResult。
    /// 托管入口仍交给调度器处理 Yield，避免丢失 SynchronizationContext.Post。</remarks>
    private bool TryConsumeYield(IL.Block block, int index, List<StLoc> stores)
    {
        var items = block.Instructions;
        if (index + 3 >= items.Count ||
            items[index] is not IL.StLoc { Variable: { StoreCount: 1, LoadCount: 0, AddressCount: 1 } source,
                Value: IL.Call { Arguments.Count: 0 } factory } ||
            items[index + 1] is not IL.StLoc { Variable: { StoreCount: 1, LoadCount: 1, AddressCount: 2 } awaiter,
                Value: IL.Call { Arguments: [IL.LdLoca input] } acquire } || input.Variable != source ||
            items[index + 2] is not IL.IfInstruction { FalseInst: IL.Nop } test ||
            !test.Condition.MatchLogicNot(out var condition) ||
            condition is not IL.Call { Arguments: [IL.LdLoca check] } completed || check.Variable != awaiter ||
            test.TrueInst is not IL.Block { Instructions: [IL.Call { Arguments: [IL.LdLoc pending] } suspend],
                FinalInstruction: IL.Nop } || pending.Variable != awaiter ||
            items[index + 3] is not IL.Call { Arguments: [IL.LdLoca result] } read || result.Variable != awaiter ||
            Site(factory) is not [{ RuntimeOperation: RuntimeOp.TaskYield }] ||
            Site(acquire) is not [{ RuntimeOperation: RuntimeOp.TaskGetAwaiter }] ||
            Site(completed) is not [{ RuntimeOperation: RuntimeOp.AwaiterIsCompleted }] ||
            Site(suspend) is not [BoundRuntimeCall { Operation: RuntimeOp.SuspendAwaiter, NotificationSlot: null }] ||
            Site(read) is not [{ RuntimeOperation: RuntimeOp.AwaiterGetResult }]) return false;
        var origin = Origin(factory) ?? Origin(suspend);
        var pause = target.ManagedAsync
            ? Operation(new BoundSuspend(SuspensionPoint.Yield), origin, expressions.Read(factory, stores))
            : Operation(new BoundSuspend(SuspensionPoint.Tick), origin);
        stores.Add(new StLoc(null, pause, origin));
        target.Rewrites++;
        suspended = true;
        return true;
    }

    // A suspension is an observable effect and an ordering barrier. All other
    // statements, including loops and finally, use the ordinary Flow visitor.
    private bool SuspensionEffect(IL.ILInstruction node, List<StLoc> stores)
    {
        switch (node)
        {
            case IL.Call { Arguments: [var argument] } pause when target.Suspension == StateMachineKind.Async &&
                Site(pause) is [BoundRuntimeCall { Operation: RuntimeOp.SuspendAwaiter } registration]:
                // 手工等待序列已经测试过 IsCompleted，恢复后的 GetResult 仍在原处。
                var point = Origin(pause);
                var pending = expressions.Read(argument, stores);
                if (registration.NotificationSlot is { } slot)
                    pending = Operation(new BoundRuntimeCall(StackType.Object, RuntimeOp.SuspendAwaiter, 2, false),
                        point, pending, Constant(slot, StackType.Object, point));
                // 自定义 awaitable 也可返回内建 TaskAwaiter，此时必须等待同一 Promise 完成。
                var suspend = target.ManagedAsync
                    ? Operation(new BoundSuspend(SuspensionPoint.Yield), point, pending)
                    : Operation(new BoundSuspend(SuspensionPoint.Task), point, Constant(0, StackType.Int32, point),
                        Operation(new BoundRuntimeCall(StackType.Object, RuntimeOp.AwaiterPromise, 1, false), point, pending));
                stores.Add(new StLoc(null, suspend, point));
                suspended = true;
                return true;
            case IL.StLoc store when target.Suspension != StateMachineKind.Iterator &&
                StateMachineNativeShape.IsYieldTemporary(store):
                return true;
            case IL.Await step when target.Suspension != StateMachineKind.Iterator &&
                StateMachineNativeShape.TaskYieldCall(step.Value) is { } call:
                var origin = Origin(call) ?? Origin(step.Value) ?? Origin(step);
                // 已验证的 Task.Yield 在托管入口必须交给调度器，不能在生成器中写 await 0。
                var tick = target.ManagedAsync
                    ? Operation(new BoundSuspend(SuspensionPoint.Yield), origin,
                        Operation(new BoundRuntimeCall(StackType.Object, RuntimeOp.TaskYield, 0, false), origin))
                    : Operation(new BoundSuspend(SuspensionPoint.Tick), origin);
                stores.Add(new StLoc(null, tick, origin));
                suspended = true;
                return true;
            case IL.YieldReturn item when target.Suspension != StateMachineKind.Async:
                var value = expressions.Read(item.Value, stores);
                if (value.ResultType is not (StackType.Int32 or StackType.Int64 or StackType.Float64 or StackType.NativeInt or StackType.Object)
                    && value.ResultType != StackType.ValueType)
                    throw new Rejected(item, "unsupported yield value type");
                var position = value.Origin ?? Origin(item);
                stores.Add(new StLoc(null, Operation(new BoundSuspend(SuspensionPoint.Yield), position, value), position));
                suspended = true;
                return true;
            default: return false;
        }
    }

    private sealed partial class Expressions
    {
        /// <summary>等待器只求值一次。把挂起留在原求值前缀内，GetResult 仍是原表达式的值。</summary>
        protected override ILInstruction VisitAwait(IL.Await step, List<StLoc> prefix)
        {
            if (owner.recovery == null || !owner.recovery.Awaits.TryGetValue(step, out var protocol))
                throw new Rejected(step, "unverified task protocol");
            var origin = owner.Origin(step) ?? owner.Origin(step.Value);
            var input = step.Value is IL.LdLoca address
                ? new LdLoc(owner.Variable(address.Variable), origin)
                : Read(step.Value, prefix);
            return AwaitTask(protocol, input, origin, prefix);
        }

        private ILInstruction AwaitTask(TaskAwaitProtocol protocol, ILInstruction input, SourcePosition? origin, List<StLoc> prefix)
        {
            owner.suspended = true;
            var awaiter = owner.Snapshot(Operation(protocol.Acquire, origin, input), prefix, "await completion");
            var completed = Operation(protocol.Completed, origin, awaiter);
            var carrier = new LdLoc(awaiter.Variable, origin);
            ILInstruction pending = owner.target.ManagedAsync ? carrier :
                Operation(new BoundRuntimeCall(StackType.Object, RuntimeOp.AwaiterPromise, 1, false), origin, carrier);
            var wait = Operation(new BoundSuspend(SuspensionPoint.Task), origin, completed, pending);
            prefix.Add(new StLoc(null, wait, origin));
            return Operation(protocol.Result, origin, new LdLoc(awaiter.Variable, origin));
        }
    }
}
