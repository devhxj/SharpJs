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
            pipeline.RecoverExport(input, kind.Value, bindings) is not { Function: { } function } result ||
            function.Body is not IL.BlockContainer { Kind: IL.ContainerKind.Normal }) return null;
        var locals = bindings.Variables;
        var visitor = new ILAstTranslation(result, bindings.Method, pipeline.Bindings, plan, pipeline.Session.MemberNames)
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
            tree.Complete("Native" + kind);
            tree.Decisions.Add("native: " + kind);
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

    // A suspension is an observable effect and an ordering barrier. All other
    // statements, including loops and finally, use the ordinary Flow visitor.
    private bool SuspensionEffect(IL.ILInstruction node, List<StLoc> stores)
    {
        switch (node)
        {
            case IL.StLoc store when target.Suspension != StateMachineKind.Iterator &&
                StateMachineNativeShape.IsYieldTemporary(store):
                return true;
            case IL.Await step when target.Suspension != StateMachineKind.Iterator &&
                StateMachineNativeShape.TaskYieldCall(step.Value) is { } call:
                var origin = Origin(call) ?? Origin(step.Value) ?? Origin(step);
                stores.Add(new StLoc(null, Operation(new BoundSuspend(SuspensionPoint.Tick), origin), origin));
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
            var awaiter = owner.Snapshot(Operation(protocol.Acquire, origin, input), prefix, "await completion");
            var completed = Operation(protocol.Completed, origin, awaiter);
            var pending = Operation(new BoundRuntimeCall(StackType.Object, RuntimeOp.AwaiterPromise, 1, false),
                origin, new LdLoc(awaiter.Variable, origin));
            var wait = Operation(new BoundSuspend(SuspensionPoint.Task), origin, completed, pending);
            prefix.Add(new StLoc(null, wait, origin));
            owner.suspended = true;
            return Operation(protocol.Result, origin, new LdLoc(awaiter.Variable, origin));
        }
    }
}
