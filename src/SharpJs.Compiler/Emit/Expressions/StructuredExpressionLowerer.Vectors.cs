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
        /// <summary>所有原生下标使用同一数值表示。ILSpy 可将 flag ? 1 : 0 还原为布尔槽，
        /// JS 的 array[true] 却访问字符串键。只有未经规范化的 i4 才需要在此转换。</summary>
        private MemberExpression VectorPosition(ILInstruction array, ILInstruction index) =>
            new(Lower(array), index.ResultType == StackType.Int32 ? Signed(index) : Lower(index),
                computed: true, optional: false);

        private Expression ReadVectorElement(Instruction instruction, BoundLoadElem read, bool? increment = null)
        {
            Expression value = VectorPosition(instruction.Children[0], instruction.Children[1]);
            if (increment is { } add)
                value = new UpdateExpression(add ? Operator.Increment : Operator.Decrement, value, prefix: false);
            if (read.Access == ArrayAccess.Checked)
                value = Logical(Operator.NullishCoalescing, value, imports.RuntimeCall(RuntimeOp.ArrayBoundsFailure));
            return ReadElement(value, read.CoerceKind);
        }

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
        /// 符号扩展、检查算术和超出精确范围的整数乘法都必须保留。若合并的写入还交付右值，
        /// JS 赋值表达式的值需要独立恢复栈宽度，不能再次读数组来取得已截断的结果。</remarks>
        private Expression StoreVectorElement(Instruction store, PrimitiveStorage layout)
        {
            var array = store.Children[0];
            var index = store.Children[1];
            var target = VectorPosition(array, index);
            if (layout.ViewElement == null)
                return Assign(target, layout.IsPrimitive ? LowerBoolean(store.Children[2]) : Lower(store.Children[2]));
            bool observed = store.ResultType != null;
            // 窄整数的值取决于运算后的显式转换，与目标的符号解释可以不同。
            // 仅在运算和视图都保留完整 i4 或 i8 低字时，才在更新表达式外统一恢复宽度。
            if (observed && (store.Children[2] is not Instruction { DirectFlags: InstructionFlags.None,
                    Operation: BoundBinary { ComparisonKind: null } } ||
                !(store.ResultType == StackType.Int32 && layout.TruncatesInt32 && !layout.IsNarrowInteger ||
                  store.ResultType == StackType.Int64 && layout.IsInt64)))
                return Assign(target, Lower(store.Children[2]));
            var value = VectorUpdates.StoredOperand(layout, store.Children[2]);
            var result = VectorElement(layout, value);
            if (value is Instruction
                { Operation: BoundBinary { Type: StackType.Int32 or StackType.Float64 or StackType.Int64 } operation, Children:
                    [Instruction { Operation: BoundLoadElem { Access: ArrayAccess.Direct, CoerceKind: "" or "i4" or "i64" } read,
                        Children: [var receiver, var subscript] }, _] } &&
                array is LdLoc { IsAddress: false, Variable.AddressCount: 0 } a && receiver is LdLoc b &&
                a.Variable == b.Variable && Int32Range.SameIndex(index, subscript) &&
                // 复合赋值只能吞掉左侧那个元素读取。除余和右移的外层可能还有 | 0，
                // 也可能在运算前先改变符号解释，不能把整段运算错认成 array[i] |= 0。
                result is NonLogicalBinaryExpression binary &&
                (binary.Left is MemberExpression || CanReadUnsignedElement(read, operation, binary.Left)) &&
                EstreeOptimizer.CompoundOperator(binary.Operator) is { } compound)
            {
                if (binary.Operator is Operator.Addition or Operator.Subtraction &&
                    (binary.Right is NumericLiteral { Value: 1 } || binary.Right is BigIntLiteral one && one.Value.IsOne))
                    return Deliver(new UpdateExpression(binary.Operator == Operator.Addition ? Operator.Increment : Operator.Decrement,
                        target, prefix: observed));
                return Deliver(new AssignmentExpression(compound, target, binary.Right));
            }
            return Assign(target, Deliver(result));

            Expression Deliver(Expression expression) => !observed ? expression :
                layout.IsInt64 ? SignedWide(expression) : Int32Value(expression);

            // BigUint64Array 读出的无符号值正是逻辑右移和无符号除余所需的值。
            // 与只消费低位的按位操作不同，这里必须由分配点确认实际视图的符号。
            static bool CanReadUnsignedElement(BoundLoadElem read, BoundBinary operation, Expression left) =>
                read.Storage is { IsUInt64: true } && operation.Type == StackType.Int64 &&
                operation.Op is IrBinaryOp.ShrUn or IrBinaryOp.DivUn or IrBinaryOp.RemUn &&
                LowBits(left, 64) is MemberExpression;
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
            value = VectorUpdates.StoredOperand(layout, value);
            if (value is Instruction { Operation: BoundBinary { Type: StackType.Int32,
                    Op: IrBinaryOp.Div or IrBinaryOp.Rem or IrBinaryOp.DivUn or IrBinaryOp.RemUn } divide } &&
                TryDivide(divide.Op, value.Children[0], value.Children[1], integerStore: true) is { } result)
                return result;
            return LowInt32Bits(value);
        }

    }
}
