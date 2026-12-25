using ICSharpCode.Decompiler.IL;
using ICSharpCode.Decompiler.IL.Transforms;

namespace SharpJs.Compiler.Ir;

// Preserve the identity of operations that disappear when ILSpy contracts
// several CIL instructions into one expression. No transform owns these
// references across reads, even when the same pipeline runs repeatedly.
internal sealed class RecoverySites
{
    internal sealed record Update(ILInstruction Load, ILInstruction Operator, Conv? Conversion, ILInstruction Store);
    internal readonly Dictionary<ILInstruction, Update> Updates = new(ReferenceEqualityComparer.Instance);
    internal readonly List<CallInstruction> Deconstructors = [];
    internal bool Initializers;
}

internal sealed class HighLevelStatements : IBlockTransform
{
    internal StatementTransform? Upstream { get; set; }
    internal RecoverySites? Current { get; set; }
    private readonly StatementTransform initializers = ILAstPipeline.Initializers();
    private readonly StatementTransform expressions = new(new ExpressionTransforms(),
        new PreserveStructCopies(), new UserDefinedLogicTransform());

    private sealed class PreserveStructCopies : IStatementTransform
    {
        private readonly IStatementTransform assignments = new TransformAssignment();
        public void Run(Block block, int pos, StatementTransformContext context)
        {
            // An inline assignment to a struct local would discard the
            // verified stloc copy boundary and turn two values into aliases.
            if (block.Instructions[pos] is StLoc { Variable: { StackType: ICSharpCode.Decompiler.IL.StackType.VT } source } &&
                source.Type.IsReferenceType != true && pos + 1 < block.Instructions.Count &&
                block.Instructions[pos + 1] is StLoc { Value: LdLoc read } && read.Variable == source) return;
            assignments.Run(block, pos, context);
        }
    }

    public void Run(Block block, BlockTransformContext context)
    {
        if (Current is not { } sites || context.IndexOfFirstAlreadyTransformedInstruction == 0) return;
        context.IndexOfFirstAlreadyTransformedInstruction = Math.Min(
            context.IndexOfFirstAlreadyTransformedInstruction, block.Instructions.Count);
        if (sites.Initializers)
        {
            // The upstream groups replace stloc + writes by a block expression.
            // Keep its own prefix in this block, including named arguments.
            initializers.Run(block, context);
            context.IndexOfFirstAlreadyTransformedInstruction = block.Instructions.Count;
        }
        bool deconstruction = false, candidate = false;
        for (int i = 0; i < context.IndexOfFirstAlreadyTransformedInstruction; i++)
        {
            var statement = block.Instructions[i];
            // A direct call to a struct constructor writes to an existing
            // address. The expression pass can turn it into a synthetic
            // newobj with no corresponding allocation in the verified IL.
            if (statement is StObj { Value: NewObj { ILRangeIsEmpty: true } ctor } &&
                ctor.Method.DeclaringType.FullName is not ("System.Span" or "System.ReadOnlySpan")) return;
            if (statement is CallInstruction { Method.Name: "Deconstruct" } call)
            {
                sites.Deconstructors.Add(call);
                deconstruction = true;
            }
            if (statement is StObj or CallInstruction { Method.IsAccessor: true })
            {
                var value = statement is StObj write ? write.Value : ((CallInstruction)statement).Arguments.LastOrDefault();
                if (value is StLoc local) value = local.Value;
                // Prefix increment can save the new value in a temporary
                // immediately before the write. Keep the original operator
                // before TransformAssignment contracts the pair.
                if (value is LdLoc saved && i > 0 && block.Instructions[i - 1] is StLoc capture &&
                    capture.Variable == saved.Variable) value = capture.Value;
                var conversion = value as Conv;
                var operation = conversion?.Argument ?? value;
                var left = operation switch
                {
                    BinaryNumericInstruction binary => binary.Left,
                    Call { Method.IsOperator: true, Arguments.Count: > 0 } user => user.Arguments[0],
                    _ => null
                };
                if (left is LdLoc read && i > 0 && block.Instructions[i - 1] is StLoc previous &&
                    previous.Variable == read.Variable) left = previous.Value;
                if (left is LdObj or CallInstruction { Method.IsAccessor: true })
                {
                    var key = left is LdObj load ? load.Target : left;
                    sites.Updates.TryAdd(key, new(left, operation!, conversion, statement));
                    candidate = true;
                }
            }
            if (!candidate && statement.Descendants.Any(n => n is LdVirtFtn or LocAlloc or DynamicInstruction or
                NewObj { Method.DeclaringType.FullName: "System.Span" or "System.ReadOnlySpan" } or
                Call { Method.Name: "op_False" or "op_True" or "CreateSpan" }))
                candidate = true;
        }
        // The upstream deconstruction matcher is internal. Invoke the
        // library's complete statement group only for its candidate blocks.
        if (deconstruction) Upstream!.Run(block, context);
        else if (candidate) expressions.Run(block, context);
    }

    public override string ToString() => nameof(HighLevelStatements);
}
