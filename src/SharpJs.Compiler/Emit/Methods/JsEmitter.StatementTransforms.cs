// Copyright (c) 2011 Artur Zgodziński
// Copyright (c) 2011 AlphaSierraPapa for the SharpDevelop Team
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this
// software and associated documentation files (the "Software"), to deal in the Software
// without restriction, including without limitation the rights to use, copy, modify, merge,
// publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons
// to whom the Software is furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or
// substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED,
// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A
// PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT
// HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF
// CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE
// OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

// Adapted from ILSpy FlattenSwitchBlocks, PrettifyAssignments and
// StatementBuilder.ConvertAsBlock. The target keeps case-scope isolation,
// compound-assignment proofs and do-while tests explicit.
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class MethodWriter
    {
        /// <summary>相邻标签可以共用一次常量赋值或返回。只在发射时按目标 number 表示比较，避免改变 CIL 分析结果。</summary>
        private static bool SameConstantArm(SwitchArm left, SwitchArm right)
        {
            if (left.Break != right.Break ||
                Action(left.Body) is not { } a || Action(right.Body) is not { } b ||
                a.Target != b.Target || a.Constant.Type != b.Constant.Type) return false;
            return (a.Constant.Value, b.Constant.Value) switch
            {
                (long x, long y) => (double)x == (double)y,
                // JS 可通过 1 / x 观察到零的符号。不能用浮点 == 合并正负零。
                (double x, double y) => BitConverter.DoubleToInt64Bits(x) == BitConverter.DoubleToInt64Bits(y),
                (float x, float y) => BitConverter.SingleToInt32Bits(x) == BitConverter.SingleToInt32Bits(y),
                (int or string or bool or null, _) => Equals(a.Constant.Value, b.Constant.Value),
                _ => false
            };

            static (ILVariable? Target, BoundLoadConst Constant)? Action(Flow flow) => flow switch
            {
                ReturnValue { Value: Instruction { Operation: BoundLoadConst c } } => (null, c),
                Operations { Block: { Statements: [], Exit: { End: MethodReturn,
                    Children: [Instruction { Operation: BoundLoadConst c }] } } } => (null, c),
                Operations { Block.Statements.Count: 1 } or AssignValue when FlowSequence.TrailingStore(flow) is
                    { Variable: { } target, Value: Instruction { Operation: BoundLoadConst c } } => (target, c),
                _ => null
            };
        }

        // JavaScript switch cases share one lexical scope. Keep declarations
        // in a block when more than one arm can declare, or when a declaration
        // would otherwise become visible to a later case.
        private static NodeList<Statement> SwitchStatements(List<Statement> statements)
        {
            if (statements.Count == 0) return NodeList.Empty<Statement>();
            var declarations = statements.Count(static statement => statement is Declaration);
            if (declarations == 0) return NodeList.From(statements);
            if (declarations == statements.Count && statements.All(static statement =>
                statement is VariableDeclaration { Kind: VariableDeclarationKind.Const }))
                return NodeList.From(statements);
            return NodeList.From<Statement>(Block([.. statements]));
        }

        private static Expression Update(ILVariable variable, ILInstruction instruction, Expression value)
        {
            // These operators yield an i4 directly. Arithmetic requires a
            // separate overflow conversion, as does unsigned right shift.
            if (variable is { Kind: VariableKind.Local or VariableKind.Parameter, AddressCount: 0, StackType: StackType.Int32 } &&
                instruction is Instruction { Operation: BoundBinary { Type: StackType.Int32 } op, Children: [LdLoc left, _] } &&
                left.Variable == variable && value is BinaryExpression binary)
            {
                Operator? compound = op.Op switch
                {
                    IrBinaryOp.And => Operator.BitwiseAndAssignment,
                    IrBinaryOp.Or => Operator.BitwiseOrAssignment,
                    IrBinaryOp.Xor => Operator.BitwiseXorAssignment,
                    IrBinaryOp.Shl => Operator.LeftShiftAssignment,
                    IrBinaryOp.Shr => Operator.RightShiftAssignment,
                    _ => null
                };
                if (compound.HasValue) return new AssignmentExpression(compound.Value, Name(variable), binary.Right);
            }
            return Assign(Name(variable), value);
        }

        private Expression CounterStep(StLoc start, Guard guard, StLoc step)
        {
            // JS ++ and -- do not wrap at i4 bounds. A strict signed guard
            // proves the update stays in range only when the counter cannot
            // change between test and step. HighLevelLoops checks both stores.
            var variable = start.Variable!;
            if (Expressions.IsSignedStorage(variable) &&
                guard.Test.End is Comparison { OperandType: StackType.Int32 } comparison &&
                guard.Test.Children[0] is LdLoc load && load.Variable == variable &&
                step.Value is Instruction { Operation: BoundBinary { Type: StackType.Int32 } binary,
                    Children: [_, Instruction { Operation: BoundLoadConst { Value: 1 } }] })
            {
                var positive = guard.Positive;
                if (binary.Op == IrBinaryOp.Add && comparison.Kind == (positive ? IrCmpKind.Lt : IrCmpKind.Ge))
                    return new UpdateExpression(Operator.Increment, Name(variable), prefix: false);
                if (binary.Op == IrBinaryOp.Sub && comparison.Kind == (positive ? IrCmpKind.Gt : IrCmpKind.Le))
                    return new UpdateExpression(Operator.Decrement, Name(variable), prefix: false);
            }
            return Assign(Name(variable), Value(step.Value));
        }
    }
}
