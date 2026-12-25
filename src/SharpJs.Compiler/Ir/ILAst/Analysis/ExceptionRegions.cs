using System.Reflection.Metadata;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    /// <summary>记录需要注册的处理器和清理前的搜索策略，供翻译器与运行时导入共用。</summary>
    /// <remarks>ILSpy 决定词法嵌套。CLR 在展开 finally 前先搜索过滤器，JS 的原生异常传播不保证这一顺序。</remarks>
    internal sealed record ExceptionPlan(HashSet<int> Frames, bool SearchBeforeCleanup)
    {
        public bool Register => Frames.Count != 0;
    }

    internal static ExceptionPlan PlanExceptionScopes(IrMethod method, bool hasFilters)
    {
        var semantics = VerifiedMethodSemantics.Read(method);
        HashSet<int> frames = [];
        if (!hasFilters) return new ExceptionPlan(frames, false);
        bool search = false;
        foreach (var clause in semantics.ExceptionRegions)
        {
            if (clause.Kind is ExceptionRegionKind.Finally or ExceptionRegionKind.Fault)
            {
                search = true;
                continue;
            }
            if (clause.Kind == ExceptionRegionKind.Filter || CanEnterCleanup(clause))
                frames.Add(clause.Index);
        }
        return new ExceptionPlan(frames, search);

        bool CanEnterCleanup(IrExceptionRegion clause)
        {
            // 复制器或调用可能进入另一帧的清理区。只有可证明不跨帧的操作才能省略注册。
            var end = clause.TryOffset + clause.TryLength;
            foreach (var block in semantics.Blocks)
            {
                if (block.StartOffset < clause.TryOffset || block.StartOffset >= end) continue;
                foreach (var op in block.Operations)
                    if (op is not (BoundLoadConst or BoundCopy or BoundNewException or BoundThrow or BoundRethrow or
                        BoundRuntimeCall { Operation: RuntimeOp.NullCheck } or
                        BoundLoadArg { NeedsClone: false } or BoundStoreArg { NeedsClone: false } or
                        BoundLoadLocal { NeedsClone: false } or BoundStoreLocal { NeedsClone: false })) return true;
            }
            return semantics.ExceptionRegions.Any(r => r.TryOffset >= clause.TryOffset &&
                r.HandlerOffset >= clause.TryOffset && r.HandlerOffset < end);
        }
    }
}
