#nullable enable
// Copyright (c) 2014 Daniel Grunwald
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
// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR
// PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE
// FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
// OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.

// SharpJs adaptation of ILVariable, ILInstruction and Block. See LICENSE and README.md.
using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>已证明无需 CLR 类型登记的局部数组。按从左到右的顺序求值，保留每次创建的独立身份。</summary>
internal sealed class ArrayValues(ILInstruction[] values, SourcePosition? origin) : ILInstruction(StackType.Object, origin)
{
    public override ILInstruction[] Children { get; } = values;
    public override InstructionFlags DirectFlags => InstructionFlags.None;
}

/// <summary>把仅由编译器持有的数值数组展开到外围字面量。重复展开共享同一次初始化的结果。</summary>
internal sealed class ArraySpread(LdLoc source) : ILInstruction(StackType.Object, source.Origin)
{
    public override ILInstruction[] Children { get; } = [source];
    public override InstructionFlags DirectFlags => InstructionFlags.None;
}

/// <summary>已核对的静态格式。插值和直接格式化调用共用声明位宽，最少位数不包含符号和对齐空格。</summary>
internal readonly record struct InterpolationFormat(PrimitiveTypeCode Type, int Alignment, int Radix, int Digits, bool UpperCase)
{
    /// <summary>只在内建整数的标准格式能完整表示时替换。无效格式必须在调用处照常抛出异常。</summary>
    internal static InterpolationFormat? Parse(PrimitiveTypeCode type, int alignment, string? text)
    {
        if (type is PrimitiveTypeCode.Boolean or PrimitiveTypeCode.Char or PrimitiveTypeCode.String)
            return string.IsNullOrEmpty(text) ? new(type, alignment, 0, 0, false) : null;
        if (!PrimitiveSignature.IsValue(type) || type is PrimitiveTypeCode.Single or PrimitiveTypeCode.Double) return null;
        if (string.IsNullOrEmpty(text) || text is "G" or "g") return new(type, alignment, 10, 0, false);
        int radix = text[0] switch { 'x' or 'X' => 16, 'b' or 'B' => 2, 'd' or 'D' => 10, _ => 0 };
        if (radix == 0) return null;
        int digits = 0;
        foreach (char c in text.AsSpan(1))
        {
            if (!char.IsAsciiDigit(c) || digits > 99_999_999) return null;
            digits = digits * 10 + (c - '0');
        }
        return new(type, alignment, radix, digits, text[0] == 'X');
    }
}

/// <summary>白名单已验证格式和原语接收者，后续只需对接收者求值一次。</summary>
internal sealed record IntegerTextTarget(InterpolationFormat Format) : IrCallTarget;

/// <summary>每个插值孔按顺序求值一次。首尾文字段始终存在，连续两个孔之间的文字段为空。</summary>
internal sealed class InterpolatedStringValue(string[] literals, InterpolationFormat[] formats, ILInstruction[] values, SourcePosition? origin)
    : ILInstruction(StackType.Object, origin)
{
    public string[] Literals { get; } = literals;
    public InterpolationFormat[] Formats { get; } = formats;
    public override ILInstruction[] Children { get; } = values;
    public override InstructionFlags DirectFlags => InstructionFlags.None;
}

/// <summary>从外层词法作用域读取已验证的捕获值，沿用发射器分配的绑定名。</summary>
internal sealed class CapturedValue(string name, SourcePosition? origin, StackType type = StackType.Int32) : ILInstruction(type, origin)
{
    public string Name { get; } = name;
    /// <summary>已恢复回调的零基形参位置。代入实参和绑定向量范围都用位置，避免依赖生成的 JS 名。</summary>
    internal int? CallbackIndex { get; init; }
    // 回调形参的范围取决于实际提供值的视图，不能从被擦除的委托签名推断。
    internal Int32Range? InputRange { get; set; }
    public override InstructionFlags DirectFlags => InstructionFlags.MayReadLocals;
}

/// <summary>表达式树需要工厂，托管委托需要身份和调用列表。只会被调用的回调可以直接使用箭头函数。</summary>
internal enum LambdaKind { Factory, Delegate, Callback }

/// <summary>表达式工厂的参数由独立作用域绑定，不能把函数体内的转换提前到构造时执行。</summary>
internal sealed class ExpressionFactoryValue(BoundNewDelegate? creation, (string Key, string Name)[] parameters,
    ILInstruction body, SourcePosition? origin)
    : ILInstruction(StackType.Object, origin)
{
    /// <summary>直接调用的词法函数没有委托构造点，也没有对外参数转换。</summary>
    public BoundNewDelegate? Creation { get; } = creation;
    internal string? LocalName { get; init; }
    internal bool IsAsync { get; init; }
    public (string Key, string Name)[] Parameters { get; } = parameters;
    public LambdaKind Kind { get; init; }
    public List<ILVariable> Locals { get; } = [];
    public override ILInstruction[] Children { get; } = [body];
    public ILInstruction Body => Children[0];
    public override InstructionFlags DirectFlags => InstructionFlags.SideEffect;

    /// <summary>按位置替换本次调用独占的回调实参。调用方须证明实参可重复读，
    /// 并给出原调用点用于接管正文的局部声明，保留旧值和写入的相对顺序。</summary>
    internal ILInstruction SubstituteInputs(Func<int, SourcePosition?, ILInstruction> input,
        List<StLoc>? statements = null, int position = 0)
    {
        var result = Substitute(Body);
        if (result is not OrderedValue ordered) return result;
        ArgumentNullException.ThrowIfNull(statements);
        foreach (var local in Locals) local.LambdaScoped = false;
        foreach (var step in ordered.Children.AsSpan(..^1))
            statements.Insert(position++, step is AssignmentResult assignment ? assignment.Store : new(null, step, step.Origin));
        return ordered.Children[^1];

        ILInstruction Substitute(ILInstruction node)
        {
            if (node is CapturedValue { CallbackIndex: { } index }) return input(index, node.Origin);
            for (int i = 0; i < node.Children.Length; i++)
                node.Children[i] = Substitute(node.Children[i]);
            return node;
        }
    }
}

/// <summary>仅用于已证明必经挂起、无需托管完成记录的原生等待。
/// 恢复后可能观察到捕获写入或抛出异常，不能越过相邻求值或移入可跳过的分支。</summary>
internal sealed class NativeAwait(ILInstruction promise, StackType? type, SourcePosition? origin) : ILInstruction(type, origin)
{
    public override ILInstruction[] Children { get; } = [promise];
    public override InstructionFlags DirectFlags => InstructionFlags.SideEffect | InstructionFlags.ControlFlow |
        InstructionFlags.MayThrow | InstructionFlags.MayReadLocals | InstructionFlags.MayWriteLocals;
}

/// <summary>取址与构造可合并时省去中间指针对象。仍保留两端的完整调用约定。</summary>
internal sealed class DelegateValue(BoundLoadFunction method, BoundNewDelegate creation, ILInstruction target, SourcePosition? origin)
    : ILInstruction(StackType.Object, origin)
{
    public BoundLoadFunction Method { get; } = method;
    public BoundNewDelegate Creation { get; } = creation;
    /// <summary>只有不含参数适配、结果复制和虚分派的封闭引用类型方法可直接绑定 JS this。</summary>
    /// <remarks>接收者的非空性在构造点核实。需要 Worker 入口的模块须保留接收显式首参的适配器。</remarks>
    internal IrInstanceCallTarget? InstanceMethod => Creation.Boundary == null &&
        Method.Arity == Creation.InvokeArity + 1 && Method.Invocation.Receiver != null &&
        Method.ForwardedCall?.Target is IrInstanceCallTarget { IsConstructorCall: false, ReceiverIsByRef: false,
            ReceiverIsValueType: false, ConstrainedNeedsBox: false, NativeReceiver: false } target ? target : null;

    internal IrInstanceCallTarget? FixedMethod =>
        InstanceMethod is { HasManagedOwner: true, FixedImplementation: true } method ? method : null;
    public override ILInstruction[] Children { get; } = [target];
    public override InstructionFlags DirectFlags => InstructionFlags.SideEffect | InstructionFlags.MayThrow;
}

internal sealed class ComparisonValue(Transfer test) : ILInstruction(StackType.Int32, test.Origin)
{
    public override ILInstruction[] Children { get; } = [test];
    public override InstructionFlags DirectFlags => InstructionFlags.None;
}

/// <summary>带内部分支的求值区域，保留外层 this、引用和已经求值的实参。</summary>
/// <remarks>Body 独立于 Children。变量分析必须显式进入该区域，普通操作数内联在此停止。</remarks>
internal sealed class ContainerValue(MethodStructurer.Flow body, StackType type, SourcePosition? origin)
    : ILInstruction(type, origin)
{
    public MethodStructurer.Flow Body { get; } = body;
    public override InstructionFlags DirectFlags => InstructionFlags.SideEffect | InstructionFlags.ControlFlow |
        InstructionFlags.MayThrow | InstructionFlags.MayReadLocals | InstructionFlags.MayWriteLocals;
}

internal sealed class NullableRegion(ILInstruction value, StackType type, SourcePosition? origin) : ILInstruction(type, origin)
{
    public override ILInstruction[] Children { get; } = [value];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

internal sealed class NullableRead(ILInstruction value, StackType type, bool refInput, bool refOutput, SourcePosition? origin)
    : ILInstruction(type, origin)
{
    public bool RefInput { get; } = refInput;
    public bool RefOutput { get; } = refOutput;
    public override ILInstruction[] Children { get; } = [value];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow | InstructionFlags.MayThrow | InstructionFlags.SideEffect;
}

/// <summary>先按原序执行前缀，再返回末项。无目标写入仍保留原表达式的副作用。</summary>
internal sealed class OrderedValue(List<StLoc> prefix, ILInstruction value) : ILInstruction(value.ResultType, value.Origin)
{
    public override ILInstruction[] Children { get; } = [.. prefix.Select(s => s.Variable == null ? s.Value : new AssignmentResult(s)), value];
    public override InstructionFlags DirectFlags => InstructionFlags.MayWriteLocals;
}

internal sealed class AssignmentResult(StLoc store) : ILInstruction(store.Variable!.StackType, store.Origin)
{
    /// <summary>循环恢复已证明这一步不可能溢出。保留完整存储，供后续读写与作用域分析使用。</summary>
    internal (IrBinaryOp Operation, bool Prefix)? UnitStep { get; init; }
    public override ILInstruction[] Children { get; } = [store];
    public StLoc Store => (StLoc)Children[0];
    public override InstructionFlags DirectFlags => InstructionFlags.MayWriteLocals;
}

internal sealed class NullCoalescingStore(ILInstruction target, ILInstruction value, SourcePosition? origin)
    : ILInstruction(StackType.Object, origin)
{
    public override ILInstruction[] Children { get; } = [target, value];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow | InstructionFlags.SideEffect | InstructionFlags.MayThrow;
}

internal sealed class LogicalTest(Transfer left, Transfer right, bool and, bool rightPositive)
    : ILInstruction(StackType.Int32, left.Origin)
{
    public bool And { get; } = and;
    public bool RightPositive { get; } = rightPositive;
    public override ILInstruction[] Children { get; } = [left, right];
    public Transfer Left => (Transfer)Children[0];
    public Transfer Right => (Transfer)Children[1];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

// The skipped arm produces 0 for AND and 1 for OR. The evaluated right arm
// retains its i4 value, which need not be a normalized Boolean in hand-written IL.
internal sealed class ShortCircuitValue(Transfer test, bool positive, bool and, ILInstruction right)
    : ILInstruction(StackType.Int32, test.Origin)
{
    public bool Positive { get; } = positive;
    public bool And { get; } = and;
    public override ILInstruction[] Children { get; } = [test, right];
    public Transfer Test => (Transfer)Children[0];
    public ILInstruction Right => Children[1];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

/// <summary>接收者始终求值，其余访问和调用实参仅在接收者非空时执行。</summary>
internal sealed class OptionalAccess(Instruction access, SourcePosition? origin)
    : ILInstruction(access.ResultType, origin)
{
    public override ILInstruction[] Children { get; } = [access];
    public Instruction Access => (Instruction)Children[0];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

internal sealed class NullCoalescingValue(ILInstruction left, ILInstruction fallback, SourcePosition? origin)
    : ILInstruction(fallback.ResultType ?? left.ResultType, origin)
{
    public override ILInstruction[] Children { get; } = [left, fallback];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

internal sealed class ConditionalValue(Transfer test, ILInstruction yes, ILInstruction no)
    // 有值的分支可以是 i4 等基元，空分支使整个可空载体仍为 Object，与分支先后顺序无关。
    : ILInstruction(no is Instruction { Operation: BoundLoadConst { Value: null } }
        ? StackType.Object : yes.ResultType ?? no.ResultType, test.Origin)
{
    public override ILInstruction[] Children { get; } = [test, yes, no];
    public Transfer Test => (Transfer)Children[0];
    public ILInstruction WhenTrue => Children[1];
    public ILInstruction WhenFalse => Children[2];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}
