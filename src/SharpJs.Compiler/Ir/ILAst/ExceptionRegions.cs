using System.Reflection.Metadata;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    // The ILSpy tree owns lexical nesting. Only CLR search policy needs to be
    // decided before translation, so imports and generated code agree.
    internal sealed record ExceptionPlan(HashSet<int> Frames, bool SearchBeforeCleanup)
    {
        public bool Register => Frames.Count != 0;
    }

    internal static ExceptionPlan PlanExceptionScopes(IrMethod method, bool hasFilters)
    {
        var semantics = VerifiedMethodSemantics.Read(method);
        HashSet<int> frames = [];
        bool search = false;
        if (hasFilters)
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
