using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class StructuredExpressionLowerer
    {
        /// <summary>已知的短向量直接按元素构造。逃逸的向量仍需要可观察的 CLR 类型、枚举和字节布局。</summary>
        private Expression InitializeVector(BoundNewArray vector, ILInstruction[] elements)
        {
            var layout = vector.Layout;
            if (layout.TypedArrayCtor == null)
            {
                var items = elements.Select(value => layout.Storage.IsPrimitive ? LowerBoolean(value) : Lower(value)).ToArray();
                var literal = new ArrayExpression(NodeList.From<Expression?>(items));
                return vector.Access == ArrayAccess.Direct ? literal : RenderArray(imports, layout, [Integer(items.Length)], literal);
            }
            var values = elements.Select(value => VectorElement(layout.Storage, value)).ToArray();
            return vector.Access == ArrayAccess.Direct
                ? Invoke(Member(Global(layout.TypedArrayCtor!), "of"), values)
                : RenderArray(imports, layout, [Integer(values.Length)], new ArrayExpression(NodeList.From<Expression?>(values)));
        }

        /// <summary>已证明下标有效且存储布局已知时，复用 TypedArray 的写入转换。</summary>
        /// <remarks>只把左操作数中同一稳定位置的读取合入写回。其他位置的读取、右移前的
        /// 符号扩展、检查算术和超出精确范围的整数乘法都必须保留。元素写入本身不产生 CIL 返回值。</remarks>
        private Expression StoreVectorElement(Instruction store, PrimitiveStorage layout)
        {
            var array = store.Children[0];
            var index = store.Children[1];
            var target = new MemberExpression(Lower(array), Lower(index), computed: true, optional: false);
            if (layout.ViewElement == null)
                return Assign(target, layout.IsPrimitive ? LowerBoolean(store.Children[2]) : Lower(store.Children[2]));
            var value = UnwrapVectorValue(layout, store.Children[2]);
            var result = VectorElement(layout, value);
            if (value is Instruction
                { Operation: BoundBinary { Type: StackType.Int32 or StackType.Float64 or StackType.Int64 } operation, Children:
                    [Instruction { Operation: BoundLoadElem { Access: ArrayAccess.Direct, CoerceKind: "" or "i4" or "i64" },
                        Children: [var receiver, var subscript] }, _] } &&
                array is LdLoc { IsAddress: false, Variable.AddressCount: 0 } a && receiver is LdLoc b &&
                a.Variable == b.Variable && Int32Range.SameIndex(index, subscript) &&
                // 复合赋值只能吞掉左侧那个元素读取。除余和右移的外层可能还有 | 0，
                // 也可能在运算前先改变符号解释，不能把整段运算错认成 array[i] |= 0。
                result is NonLogicalBinaryExpression binary &&
                (binary.Left is MemberExpression || CanReadUnsignedElement(operation, binary.Left)) &&
                EstreeOptimizer.CompoundOperator(binary.Operator) is { } compound)
            {
                if (binary.Operator is Operator.Addition or Operator.Subtraction &&
                    (binary.Right is NumericLiteral { Value: 1 } || binary.Right is BigIntLiteral one && one.Value.IsOne))
                    return new UpdateExpression(binary.Operator == Operator.Addition ? Operator.Increment : Operator.Decrement,
                        target, prefix: false);
                return new AssignmentExpression(compound, target, binary.Right);
            }
            return Assign(target, result);

            // BigUint64Array 读出无符号值，写入截取低 64 位。按位运算不观察符号，
            // 无符号除余及逻辑右移恰好要求这一读法。算术右移和有符号除余必须先恢复符号。
            bool CanReadUnsignedElement(BoundBinary operation, Expression left) =>
                layout.IsUInt64 && operation.Type == StackType.Int64 &&
                operation.Op is IrBinaryOp.And or IrBinaryOp.Or or IrBinaryOp.Xor or IrBinaryOp.ShrUn
                    or IrBinaryOp.DivUn or IrBinaryOp.RemUn && LowBits(left, 64) is MemberExpression;
        }

        private Expression VectorElement(PrimitiveStorage layout, ILInstruction value)
        {
            if (!layout.TruncatesInt32 || value.ResultType != StackType.Int32)
            {
                var scalar = Lower(value);
                if (layout.IsInt64) return LowBits(scalar, 64);
                // Float32Array 的每次写入已经执行单精度舍入，只消去写入紧邻的最后一次 fround。
                if (layout.IsFloat32 && scalar is CallExpression { Optional: false, Arguments: [Expression operand],
                    Callee: MemberExpression { Computed: false, Optional: false, Object: Identifier { Name: "Math" } math,
                        Property: Identifier { Name: "fround" } } } && JsGlobal.IsReference(math)) return operand;
                return scalar;
            }
            value = UnwrapVectorValue(layout, value);
            if (value is Instruction { Operation: BoundBinary { Type: StackType.Int32,
                    Op: IrBinaryOp.Div or IrBinaryOp.Rem or IrBinaryOp.DivUn or IrBinaryOp.RemUn } divide } &&
                TryDivide(divide.Op, value.Children[0], value.Children[1], integerStore: true) is { } result)
                return result;
            return LowInt32Bits(value);
        }

        // int[] 中的 (byte)x 仍需收窄。只有目标自身保留的位数不多于中间转换时才能省略。
        private static ILInstruction UnwrapVectorValue(PrimitiveStorage layout, ILInstruction value)
        {
            if (!layout.TruncatesInt32) return value;
            while (value is Instruction { Operation: BoundConv { SourceType: StackType.Int32 } conversion }
                && layout.Width <= (conversion.Kind switch
                {
                    IrConvKind.I1 or IrConvKind.U1 => 1,
                    IrConvKind.I2 or IrConvKind.U2 => 2,
                    IrConvKind.I4 or IrConvKind.U4 => 4,
                    _ => 0
                }))
                value = value.Children[0];
            return value;
        }
    }
}
