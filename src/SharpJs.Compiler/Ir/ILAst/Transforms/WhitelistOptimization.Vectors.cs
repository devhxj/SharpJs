using System.Numerics;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using Op = SharpJs.Compiler.Ir.ILAst.VectorComponents.Operation;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class WhitelistOptimization
{
    /// <summary>在参数已求值、且完整的被调用方法已经验证之后，消去不逃逸的中间 Vector128。</summary>
    private void RewriteVectorBody(StructuredMethodIr function, IrMethod input, ILAstSession session)
    {
        if (!input.Instantiation.IsEmpty || input.Assembly is not { } image || !FrameworkAssembly.IsCoreDefinition(image) ||
            input.Context is not { } set || !input.IsSingleBlock || function.Bindings is not { } facts) return;
        var metadata = image.Metadata;
        var method = metadata.GetMethodDefinition(input.MethodHandle);
        var owner = method.GetDeclaringType();
        var type = metadata.GetTypeDefinition(owner);
        var name = image.TypeName(owner);
        bool matrix = name == typeof(Matrix3x2).FullName;
        int width = matrix || name == typeof(Vector2).FullName ? 2 : name == typeof(Vector3).FullName ? 3 :
            name == typeof(Vector4).FullName ? 4 : 0;
        if (width == 0 || !FrameworkAssembly.IsIntrinsic(image, type.GetCustomAttributes()) ||
            TypeFacts.HasPreciseInitializer(metadata, type)) return;
        var signature = Naming.MethodSignatureText(method.DecodeSignature(new TypeNameFormatter(set), Instantiation.Empty),
            name + "::" + metadata.GetString(method.Name));
        var vector = owner;
        if (!Permits(new(image.Name, true), signature, ScalarRewrite.VectorComponents) ||
            matrix && !image.TryFindType(typeof(Vector2).FullName!, out vector) ||
            session.Storage(image.DefinitionType(vector)) is not { } layout || !VectorComponents.PackedSingles(layout, width)) return;
        var proof = new VectorComponents(image, vector, layout, facts);
        var body = VerifiedMethodSemantics.Read(input).Blocks[0].Operations;
        var operation = matrix ? proof.IdentifyMatrix(body) :
            input.IsConstructor ? proof.Constructor(body) : proof.Identify(body);
        if (operation == Op.None || !matrix && operation != Op.Transform &&
            !FrameworkAssembly.IsIntrinsic(image, method.GetCustomAttributes())) return;

        new ComponentBody(function, layout, TypePlan.InternalTypeKey(image, owner, []), proof).Apply(operation);
        function.Decisions.Add($"ILAst whitelist: {signature}");
        function.Rewrites++;
    }

    /// <summary>复用普通结构体的分配和字段存储。按 CIL 的每次 Single 运算舍入，不能合并为 double 表达式。</summary>
    private sealed class ComponentBody(StructuredMethodIr function, BinaryStorage vector, string key, VectorComponents proof)
    {
        private static readonly InlineTemplate Sqrt = InlineTemplate.Required("Math.fround(Math.sqrt(__arg1))", 1);
        private static readonly InlineTemplate Min = InlineTemplate.Required("Math.min(__arg1, __arg2)", 2);
        private static readonly InlineTemplate Max = InlineTemplate.Required("Math.max(__arg1, __arg2)", 2);
        private readonly SourcePosition? origin = function.Blocks.FirstOrDefault()?.Exit.Origin;
        private readonly List<StLoc> stores = [];
        private const StackType Float = StackType.Float64;
        private const StackType Int = StackType.Int32;

        internal void Apply(Op operation)
        {
            function.Locals.Clear();
            function.Merges.Clear();
            function.Temporaries.Clear();
            ILInstruction? result = operation switch
            {
                Op.Equal or Op.NotEqual => Compare(operation),
                Op.Sum or Op.Length or Op.LengthSquared or Op.Dot or Op.DistanceSquared => Reduce(operation),
                _ => Construct(operation)
            };
            var block = new ILBlock(stores, new Transfer(new MethodReturn(result != null), result == null ? [] : [result], origin));
            function.Blocks.Clear();
            function.Blocks.Add(block);
            function.Body = new MethodStructurer.Operations(block);
            new VariableAnalysis(function).Recount();
            new DeclareVariables(function).Run(function.Body);
            AssignVariableNames.Run(function);
        }

        private ILVariable Store(ILInstruction value)
        {
            var temp = new ILVariable(VariableKind.StackSlot, value.ResultType!.Value)
            {
                SnapshotReason = value.ResultType == StackType.ValueType ? "vector result storage" : "shared vector component"
            };
            function.Temporaries.Add(temp);
            stores.Add(new StLoc(temp, value, origin));
            return temp;
        }

        private ILInstruction? Construct(Op operation)
        {
            var norm = operation == Op.Normalize ? Store(Reduce(Op.Length)) : null;
            bool initialize = function.Method.IsConstructor;
            var result = initialize ? null : Store(new Instruction(new BoundInitObj(key, false), StackType.ValueType, [], origin));
            var layout = operation is Op.MatrixCreate or Op.MatrixMultiply ? proof.Matrix! : vector;
            for (int i = 0; i < layout.Fields.Length; i++)
            {
                var field = layout.Fields[i];
                var value = operation switch
                {
                    Op.Create => Arg(initialize ? i + 1 : i),
                    Op.Broadcast => Arg(initialize ? 1 : 0),
                    Op.Scalar => i == 0 ? Arg(0) : Constant(0),
                    Op.One => Constant(1),
                    Op.UnitX => Constant(i == 0 ? 1 : 0),
                    Op.UnitY => Constant(i == 1 ? 1 : 0),
                    Op.Negate => new Instruction(new BoundUnary(Float, IrUnaryOp.Neg, true), Float, [Lane(0, i)], origin),
                    Op.Add => Binary(IrBinaryOp.Add, Lane(0, i), Lane(1, i)),
                    Op.Subtract => Binary(IrBinaryOp.Sub, Lane(0, i), Lane(1, i)),
                    Op.Multiply => Binary(IrBinaryOp.Mul, Lane(0, i), Lane(1, i)),
                    Op.Divide => Binary(IrBinaryOp.Div, Lane(0, i), Lane(1, i)),
                    Op.Min => Intrinsic(Min, Lane(0, i), Lane(1, i)),
                    Op.Max => Intrinsic(Max, Lane(0, i), Lane(1, i)),
                    Op.Normalize => Binary(IrBinaryOp.Div, Lane(0, i), new LdLoc(norm!, origin)),
                    Op.Transform => Transform(i, null),
                    Op.MatrixMultiply => Transform(i % 2, i / 2),
                    Op.MatrixCreate => Element(proof.Elements![i]),
                    _ => throw new InvalidOperationException()
                };
                var store = new BoundStoreField(field.Name, false, true, false, MarshallingTable.For(field.Storage.Type));
                var receiver = result == null ? Arg(0) : new LdLoc(result, origin);
                stores.Add(new StLoc(null, new Instruction(store, null, [receiver, value], origin), origin));
            }
            return result == null ? null : new LdLoc(result, origin);
        }

        private ILInstruction Element(VectorComponents.Component part) => part.Argument < 0 ? Constant(part.Constant) :
            part.Field == null ? Arg(part.Argument) : Field(part.Argument, part.Field);

        // JS 没有融合的单精度乘加。和现有 MultiplyAddEstimate 软件实现相同，先乘、再加、最后平移。
        private ILInstruction Transform(int lane, int? matrixRow)
        {
            ILInstruction Right(int r) => Field(1, proof.Matrix!.Fields[2 * r + lane]);
            ILInstruction Left(int i) => matrixRow is int row
                ? Field(0, proof.Matrix!.Fields[2 * row + i]) : Lane(0, i);
            var x = Binary(IrBinaryOp.Mul, Right(0), Left(0));
            var y = Binary(IrBinaryOp.Mul, Right(1), Left(1));
            var sum = Binary(IrBinaryOp.Add, y, x);
            // 位置向量和仿射矩阵最后一行包含平移。前两行是方向向量。
            return matrixRow is null or 2 ? Binary(IrBinaryOp.Add, sum, Right(2)) : sum;
        }

        private ILInstruction Compare(Op operation)
        {
            ILInstruction Same(int i) => new Instruction(new BoundBinary(Float, IrBinaryOp.Ceq, true), Int,
                [Lane(0, i), Lane(1, i)], origin);
            ILInstruction result = Same(0);
            for (int i = 1; i < vector.Fields.Length; i++)
                result = new Instruction(new BoundBinary(Int, IrBinaryOp.And, false), Int, [result, Same(i)], origin);
            return operation == Op.Equal ? result : new Instruction(new BoundBinary(Int, IrBinaryOp.Ceq, false), Int,
                [result, new Instruction(new BoundLoadConst(Int, 0), Int, [], origin)], origin);
        }

        private ILInstruction Reduce(Op operation)
        {
            ILInstruction Term(int i)
            {
                if (operation == Op.Sum) return Lane(0, i);
                if (operation == Op.DistanceSquared)
                {
                    var delta = Store(Binary(IrBinaryOp.Sub, Lane(0, i), Lane(1, i)));
                    return Binary(IrBinaryOp.Mul, new LdLoc(delta, origin), new LdLoc(delta, origin));
                }
                return Binary(IrBinaryOp.Mul, Lane(0, i), Lane(operation == Op.Dot ? 1 : 0, i));
            }
            var sum = Binary(IrBinaryOp.Add, Term(0), Term(1));
            return operation == Op.Length ? Intrinsic(Sqrt, sum) : sum;
        }

        private ILInstruction Constant(float value) => new Instruction(new BoundLoadConst(Float, value), Float, [], origin);
        private ILInstruction Arg(int index) => new LdLoc(function.Parameters[index], origin);
        private ILInstruction Field(int index, BinaryField field) =>
            new Instruction(new BoundLoadField(Float, field.Name, false, true, false), Float, [Arg(index)], origin);
        private ILInstruction Lane(int index, int i) =>
            function.Parameters[index].StackType == Float ? Arg(index) : Field(index, vector.Fields[i]);
        private ILInstruction Binary(IrBinaryOp op, ILInstruction x, ILInstruction y) =>
            new Instruction(new BoundBinary(Float, op, true), Float, [x, y], origin);
        private ILInstruction Intrinsic(InlineTemplate template, params ILInstruction[] args) =>
            new Instruction(new BoundCall(Float, new IrInlineCallTarget(template), args.Length, false), Float, args, origin);
    }
}
