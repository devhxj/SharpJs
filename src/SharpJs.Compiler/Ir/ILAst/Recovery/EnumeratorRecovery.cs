using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>从已验证的生成器或惰性查询及完整的游标生命周期还原 for-of 和 for-await-of。</summary>
/// <remarks>只消费已经过状态机绑定验证的挂起点。游标必须局限在这一段保护区，
/// 源序列仍在原创建点求值，可以反复枚举。手写枚举器、外部序列、额外读取和异常过滤器保留托管调用。</remarks>
internal sealed partial class EnumeratorRecovery(StructuredMethodIr function)
{
    private readonly Dictionary<ILVariable, int> uses = [];
    private bool changed;
    private int protectedDepth;

    internal bool Run()
    {
        function.Body = Recover(function.Body!);
        if (!changed) return false;
        foreach (var (sequence, count) in uses)
        {
            if (count == sequence.LoadCount) MarkNative((Instruction)sequence.Definitions![0].Value);
        }
        function.Complete(nameof(EnumeratorRecovery));
        return true;
    }

    private Flow Recover(Flow flow)
    {
        if (flow is Protected { Register: true } or Protected { Search: true }) return flow;
        // 枚举器自身的 finally 不覆盖源求值。只有包住源的外层保护区能观察到分配失败前的写入。
        bool nested = flow is Protected;
        if (nested) protectedDepth++;
        flow = RewriteChildren(flow, Recover);
        if (nested) protectedDepth--;
        if (flow is Sequence(Operations { Block: { Statements: var inputs, Exit.End: FallThrough } } preceding, var restOfBlock) &&
            (restOfBlock is Sequence part ? part.First : restOfBlock) is ForEach { Await: false, Source: LdLoc sourceLoad } recovered &&
            Factory(sourceLoad) is { } query && ProjectVector(recovered, query, inputs) is { } projected)
        {
            Flow next = restOfBlock is Sequence remainder ? new Sequence(projected, remainder.Next) : projected;
            return inputs.Count == 0 ? next : new Sequence(preceding, next);
        }
        if (flow is not Sequence(Operations { Block: { Statements: var stores, Exit.End: FallThrough } } prefix, var tail) ||
            stores is not [.., { Variable: { IsSingleDefinition: true, LoadCount: 3 or 4 } cursor,
                Value: Instruction { Children: [var source, ..] } open }] ||
            Factory(source) is not { } factory || Origin(factory) is not { } origin ||
            (tail is Sequence rest ? rest.First : tail) is not Protected
                { Register: false, Search: false, Fault: false, Handlers: [], Cleanup: Choice cleanup } region ||
            cleanup is not { Test: { End: Predicate(true, StackType.Object), Children: [LdLoc guard] },
                Yes: Operations { Block: { Statements: var release, Exit.End: FallThrough } }, No: null } ||
            guard.Variable != cursor)
            return flow;

        ForEach? loop;
        Flow? after = null;
        if (origin.Async is { } protocol)
        {
            if (function.Suspension != StateMachineKind.Async ||
                stores is not [.., { Variable: { IsSingleDefinition: true, LoadCount: 1 } token,
                    Value: Instruction { Operation: BoundCall { Target: IrBoundCallTarget { Binding.DefaultValueFor: { } tag },
                        DispatchSlot: null, CloneReturn: false },
                        Children: [] } }, _] ||
                tag != typeof(CancellationToken).FullName || open.Children is not [_, LdLoc argument] ||
                argument.Variable != token || !Matches(open, protocol.Open) ||
                release is not [var acquire, var wait, { Variable: null, Value: var result }] ||
                !Await(acquire, wait, result, cursor, protocol.Close)) return flow;
            loop = AsyncLoop(region.Body, cursor, protocol, origin.HasCleanup, source);
        }
        else
        {
            if (open is not { Operation: BoundDispatchCall { CloneReturn: false, DispatchSlot: null,
                    RuntimeOperation: RuntimeOp.CollectionGetEnumerator }, Children: [_] } ||
                release is not [{ Variable: null, Value: var close }] ||
                !CursorCall(close, cursor, RuntimeOp.CollectionDispose)) return flow;
            loop = Loop(region.Body, cursor, origin.HasCleanup, source, out after);
        }
        if (loop == null) return flow;

        changed = true;
        int consumed = loop.Await ? 2 : 1;
        stores.RemoveRange(stores.Count - consumed, consumed);
        // for-of 在进入循环前只求一次源表达式。仅当源与开游标相邻、没有其他观察者时，
        // 才能一起移入循环头。已内联的工厂本来就在该位置，不能倒退为显式游标。
        if (source is LdLoc load)
        {
            var slot = load.Variable;
            uses[slot] = uses.GetValueOrDefault(slot) + 1;
            if (slot.LoadCount == 1 && stores is [.., var last] && last.Variable == slot)
            {
                loop = loop with { Source = factory };
                stores.RemoveAt(stores.Count - 1);
            }
        }
        else MarkNative(factory);
        function.Temporaries.AddRange(loop.Bindings);
        if (!loop.Await) loop = ProjectVector(loop, factory, stores) ?? loop;
        function.Rewrites++;
        Flow replacement = after == null ? loop : new Sequence(loop, after);
        if (tail is Sequence following) replacement = new Sequence(replacement, following.Next);
        return stores.Count == 0 ? replacement : new Sequence(prefix, replacement);
    }

    private static Instruction? Factory(ILInstruction value) => value switch
    {
        Instruction direct => direct,
        LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, DeclareAtStore: true,
            Definitions: [{ Value: Instruction factory }] } } => factory,
        _ => null
    };

    private static void MarkNative(Instruction factory)
    {
        if (factory.Operation is BoundCall { Target: IrModuleCallTarget target } call)
            factory.Rewrite(call with { Target = target with { NativeIteration = true } });
    }

    private BindingFacts.IteratorSource? Origin(Instruction factory)
    {
        if (factory.Operation is BoundCall { Target: IrModuleCallTarget target, DispatchSlot: null, CloneReturn: false })
            return function.Bindings!.Iterator(target);
        // 普通 List 等集合的枚举器还负责突变检查。只有返回原生查询游标的工厂可走 Symbol.iterator。
        return function.Bindings?.Runtime?.ReturnsQuery(factory.Operation) == true ? new(null, true) : null;
    }

    // GetCollectionEnumerator 已核实为直接调用，自举创建的游标不会携带用户实现槽。
    // 同一闭包里其他 IDisposable 的实现会让 RTA 为 Dispose 保留探测，但在这里不可达。
    // 等待器不使用这个证明，任何独立的分派实参或值复制也必须保留。
    private static bool CursorCall(ILInstruction instruction, ILVariable cursor, RuntimeOp operation) =>
        instruction is Instruction { Operation: BoundDispatchCall { CloneReturn: false, SlotArity: 0 } call,
            Children: [LdLoc { IsAddress: false } receiver] } && call.RuntimeOperation == operation && receiver.Variable == cursor;

    private static bool AwaiterCall(ILInstruction instruction, ILVariable awaiter, RuntimeOp operation) =>
        instruction is Instruction { Operation: BoundDispatchCall { DispatchSlot: null } } &&
        CursorCall(instruction, awaiter, operation);

    private static ForEach? Loop(Flow flow, ILVariable cursor, bool hasCleanup, ILInstruction source, out Flow? after)
    {
        after = null;
        if (flow is Sequence(While loop, Operations { Block: { Statements: [], Exit: { End: MethodReturn,
                Children: [LdLoc { Variable.AddressCount: 0 }] or [] } } } exit))
        {
            // ILSpy 可把返回值读取并到保护区末尾。只允许无别名局部，清理不能改变已拍下的结果。
            flow = loop;
            after = exit;
        }
        Flow body;
        switch (flow)
        {
            case While(Guard({ End: Predicate(var onTrue, StackType.Int32), Children: [var move] }, var positive), var content)
                when positive == onTrue && CursorCall(move, cursor, RuntimeOp.CollectionMoveNext):
                body = content;
                break;
            case Choice({ End: Predicate(true, StackType.Int32), Children: [var next] },
                Operations { Block.Exit.End: FallThrough } first, null) when CursorCall(next, cursor, RuntimeOp.CollectionMoveNext):
                body = new Sequence(first, new LoopTransfer(false));
                break;
            default: return null;
        }
        return new ElementRead(cursor, null, hasCleanup).Replace(body, out var item) ? new([item], source, body) : null;
    }

    private static bool Matches(Instruction instruction, MethodDispatch.Method method) =>
        instruction.Operation is BoundCall { Target: IrInstanceCallTarget target, DispatchSlot: null, CloneReturn: false } &&
        target.Assembly == method.Owner.Assembly && target.Handle == method.Handle;

    private static bool Await(StLoc acquire, StLoc wait, ILInstruction result, ILVariable cursor, MethodDispatch.Method method) =>
        acquire is { Variable: { IsSingleDefinition: true, LoadCount: 3 } awaiter, Value: Instruction
            { Operation: BoundDispatchCall { RuntimeOperation: RuntimeOp.TaskGetAwaiter, DispatchSlot: null, CloneReturn: false },
                Children: [Instruction { Children: [LdLoc { IsAddress: false } receiver] } call] } } &&
        receiver.Variable == cursor && Matches(call, method) &&
        wait is { Variable: null, Value: Instruction { Operation: BoundSuspend(SuspensionPoint.Task),
            Children: [var completed, var task] } } &&
        AwaiterCall(completed, awaiter, RuntimeOp.AwaiterIsCompleted) &&
        AwaiterCall(task, awaiter, RuntimeOp.AwaiterPromise) &&
        AwaiterCall(result, awaiter, RuntimeOp.AwaiterGetResult);

    private static ForEach? AsyncLoop(Flow flow, ILVariable cursor, AsyncIterationProtocol protocol, bool hasCleanup, ILInstruction source)
    {
        Sequence head;
        Flow body;
        bool positive;
        switch (flow)
        {
            case Forever(Sequence(Sequence(_, Choice(_, { } branch, null)) test, LoopTransfer(false))):
                head = test;
                body = branch is Sequence(var prefix, LoopTransfer(true)) ? prefix : branch;
                positive = true;
                break;
            case Forever(Sequence(Sequence(_, Choice(_, LoopTransfer(false), null)) test, var content)):
                head = test;
                body = content;
                positive = false;
                break;
            // 只读首项时 ILSpy 已消去回边。限制为单个普通块，防止截获原本指向外层的 break 或 continue。
            case Sequence(_, Choice(_, Operations { Block.Exit.End: FallThrough } first, null)) test:
                head = test;
                body = new Sequence(first, new LoopTransfer(false));
                positive = true;
                break;
            default:
                return null;
        }
        if (head is not { First: Operations { Block.Statements: [var acquire, var wait] },
                Next: Choice { Test: { End: Predicate(var whenTrue, StackType.Int32), Children: [var result] } } } ||
            whenTrue != positive || !Await(acquire, wait, result, cursor, protocol.Move)) return null;

        var current = new ElementRead(cursor, protocol, hasCleanup);
        if (!current.Replace(body, out var item)) return null;
        return new ForEach([item], source, body) { Await = true };
    }

    // 原生生成器的 Current 只是本轮 yield 的标量。保留使用点周围所有实参、转换和写入的原始顺序。
    private sealed class ElementRead(ILVariable cursor, AsyncIterationProtocol? protocol, bool hasCleanup) : LexicalFlowVisitor
    {
        private ILInstruction? parent;
        private int index;
        private bool mayThrow;

        internal bool Replace(Flow body, out ILVariable item)
        {
            Visit(body, Root);
            item = new(VariableKind.StackSlot, parent?.Children[index].ResultType ?? StackType.Object)
                { DeclareAtStore = true, IsIterationVariable = true };
            // JS 在循环体抛出异常时优先保留原异常，CLR 允许 DisposeAsync 的异常覆盖它。
            // 两边都有抛出路径时必须保留显式的 try/finally。
            if (mayThrow && hasCleanup) return false;
            if (parent == null) return cursor.LoadCount == 3;
            parent.Children[index] = new LdLoc(item, parent.Children[index].Origin);
            return true;
        }

        protected override void Visit(Flow? flow, Scope scope)
        {
            if (flow is ForEach or Protected) mayThrow = true;
            base.Visit(flow, scope);
        }

        protected override void Read(ILInstruction instruction, Scope scope)
        {
            if ((instruction.DirectFlags & InstructionFlags.MayThrow) != 0) mayThrow = true;
            var children = instruction.Children;
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i] is Instruction { Children: [LdLoc receiver] } read &&
                    receiver.Variable == cursor && (protocol == null
                        ? CursorCall(read, cursor, RuntimeOp.CollectionCurrent) : Matches(read, protocol.Current)))
                {
                    parent = instruction;
                    index = i;
                }
                else Read(children[i], scope);
            }
        }
    }
}
