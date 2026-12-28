using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private sealed partial class Statements
    {
        protected override Flow VisitLockInstruction(IL.LockInstruction inst)
        {
            // 只有匹配到原始 Monitor.Exit 才可接管 finally。接收者只求值一次，
            // 获取锁失败时不能进入释放路径，正文改写原变量也不能更换释放目标。
            var clause = FindFinally(inst.Body);
            if (clause == null || !owner.Sites.Any(pair => pair.Key >= clause.HandlerOffset &&
                pair.Key < clause.HandlerOffset + clause.HandlerLength &&
                pair.Value.Any(op => op.RuntimeOperation == RuntimeOp.MonitorExit)) ||
                !Clauses.Add(clause.Index))
                throw new Rejected(inst, "lock requires a verified Monitor.Exit finally");
            List<StLoc> stores = [];
            var key = owner.Snapshot(expressions.Read(inst.OnExpression, stores), stores, "lock receiver");
            var origin = owner.Origin(inst) ?? key.Origin;
            StLoc Monitor(RuntimeOp op) => new(null, Operation(new BoundRuntimeCall(null, op, 1, false), origin,
                new LdLoc(key.Variable, key.Origin)), origin);
            stores.Add(Monitor(RuntimeOp.MonitorAcquire));
            var acquire = Group(stores);
            var body = Visit(inst.Body);
            var cleanup = Group([Monitor(RuntimeOp.MonitorExit)]);
            function.Rewrites++;
            function.Decisions.Add("lock: ILSpy monitor protocol");
            return new Sequence(acquire, new Protected(body, [], cleanup) { Search = owner.plan?.SearchBeforeCleanup == true });
        }

        // UsingTransform has already proved that this instruction owns one
        // resource local and one finally region. Recover the exact verified
        // Dispose call from the original method sites instead of guessing a
        // method name or receiver. If that proof is unavailable, reject so the
        // pipeline can retry with the conservative explicit try/finally path.
        protected override Flow VisitUsingInstruction(IL.UsingInstruction inst)
        {
            if (inst.IsAsync)
                throw new Rejected(inst, "async using requires the explicit resource protocol");
            if (inst.IsRefStruct)
                throw new Rejected(inst, "ref-struct using requires the explicit resource protocol");
            if (inst.Body.ILRangeIsEmpty || inst.Body.EndILOffset <= inst.Body.StartILOffset)
                throw new Rejected(inst, "using body has no verified IL range");
            // Preserve the original receiver as a fixed acquisition snapshot:
            // the body may assign the same source local, but Dispose must still
            // receive the object obtained before entering the protected region.
            if (inst.Variable.StoreCount != 1)
                throw new Rejected(inst, "using resource has multiple stores");

            var variable = owner.Variable(inst.Variable);
            if (variable.Kind is not (VariableKind.Local or VariableKind.StackSlot))
                throw new Rejected(inst, "using resource is not a local");

            var clause = FindFinally(inst.Body);
            if (clause is null)
                throw new Rejected(inst, "using finally region is missing");
            if (!Clauses.Add(clause.Index))
                throw new Rejected(inst, "using finally clause identity");
            var dispose = FindDisposeCall(clause, out var guard);
            if (dispose is null)
                throw new Rejected(inst, "using dispose binding is not recoverable");
            // A framework enumerator is a mutable runtime cursor. Its dispose
            // intrinsic accepts the cursor directly or through a managed ref.
            bool byValue = inst.Variable.Type.IsReferenceType != true;
            if (byValue && (guard != null || dispose is not BoundRuntimeCall { Operation: RuntimeOp.CollectionDispose } &&
                dispose is not BoundCall { Target: IrBoundCallTarget }))
                throw new Rejected(inst, "using requires a verified value-type dispose");

            // The resource acquisition is outside the protected region. Its
            // value is bound once, before the body and before cleanup can run.
            List<StLoc> stores = [];
            var resource = expressions.Read(inst.ResourceExpression, stores);
            var origin = owner.Origin(inst) ?? resource.Origin;
            stores.Add(new StLoc(variable, resource, origin));
            var acquisition = Group(stores);

            var body = Visit(inst.Body);
            var receiver = new LdLoc(variable, origin);
            var call = new Instruction(dispose, null, [receiver], origin);
            var disposeFlow = Group([new StLoc(null, call, origin)]);
            Flow cleanup = disposeFlow;
            if (!byValue)
            {
                // 非泛型 foreach 只释放通过 isinst 的对象。成功时引用身份不变，调用可以复用获取时的快照。
                ILInstruction checkedReceiver = new LdLoc(variable, origin);
                if (guard != null) checkedReceiver = Operation(guard, origin, checkedReceiver);
                var test = new Transfer(new Predicate(true, StackType.Object), [checkedReceiver], origin);
                cleanup = new Sequence(Group([]), new Choice(test, disposeFlow, null));
            }
            var protectedRegion = new Protected(body, [], cleanup)
            {
                Search = owner.plan?.SearchBeforeCleanup == true
            };

            function.Rewrites++;
            function.Decisions.Add("using: ILSpy resource protocol");
            return new Sequence(acquisition, protectedRegion);
        }

        private IrExceptionRegion? FindFinally(IL.ILInstruction body)
        {
            int start = body.StartILOffset;
            int end = body.EndILOffset;
            IrExceptionRegion? best = null;
            foreach (var region in function.Method.ExceptionRegions)
            {
                if (region.Kind != System.Reflection.Metadata.ExceptionRegionKind.Finally || Clauses.Contains(region.Index)) continue;
                if (region.TryOffset <= start && region.TryOffset + region.TryLength >= end &&
                    (best == null || region.TryLength < best.TryLength)) best = region;
            }
            return best;
        }

        private BoundOperation? FindDisposeCall(IrExceptionRegion clause, out BoundIsInst? guard)
        {
            guard = null;
            BoundOperation? found = null;
            int end = clause.HandlerOffset + clause.HandlerLength;
            foreach (var (offset, site) in owner.Sites)
            {
                if (offset < clause.HandlerOffset || offset >= end) continue;
                foreach (var operation in site)
                {
                    // 仅接受一次可选的 IDisposable 测试。castclass 会抛异常，不能改写为条件清理。
                    if (operation is BoundIsInst check)
                    {
                        if (guard != null || found != null || check.TypeTag != typeof(IDisposable).FullName) return null;
                        guard = check;
                    }
                    if (operation is BoundCastClass) return null;
                    if (operation is BoundRuntimeCall runtime)
                    {
                        if (found != null || runtime is not { ResultType: null, Arity: 1,
                            Operation: RuntimeOp.CollectionDispose }) return null;
                        found = runtime;
                        continue;
                    }
                    if (operation is not BoundCall) continue;
                    if (!CallTargetFacts.IsDisposeCall(operation, out var call)) return null;
                    if (found is not null) return null;
                    found = call;
                }
            }
            // isinst 保护的是非泛型枚举器的条件释放。闭包没有用户实现时仍要保留
            // 这次测试，不能因为直接调用了载体而拒绝恢复整个 using。
            if (guard != null && found is not BoundRuntimeCall { Operation: RuntimeOp.CollectionDispose }) return null;
            return found;
        }
    }
}
