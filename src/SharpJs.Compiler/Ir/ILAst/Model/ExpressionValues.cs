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
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>每个插值孔按顺序求值一次。首尾文字段始终存在，连续两个孔之间的文字段为空。</summary>
internal sealed class InterpolatedStringValue(string[] literals, ILInstruction[] values, SourcePosition? origin)
    : ILInstruction(StackType.Object, origin)
{
    public string[] Literals { get; } = literals;
    public override ILInstruction[] Children { get; } = values;
    public override InstructionFlags DirectFlags => InstructionFlags.None;
}

/// <summary>从外层词法作用域读取已验证的捕获值，沿用发射器分配的绑定名。</summary>
internal sealed class CapturedValue(string name, SourcePosition? origin, StackType type = StackType.Int32) : ILInstruction(type, origin)
{
    public string Name { get; } = name;
    public override InstructionFlags DirectFlags => InstructionFlags.MayReadLocals;
}

/// <summary>表达式工厂的参数由独立作用域绑定，不能把函数体内的转换提前到构造时执行。</summary>
internal sealed class ExpressionFactoryValue(BoundNewDelegate creation, (string Key, string Name)[] parameters,
    ILInstruction body, SourcePosition? origin)
    : ILInstruction(StackType.Object, origin)
{
    public BoundNewDelegate Creation { get; } = creation;
    public (string Key, string Name)[] Parameters { get; } = parameters;
    /// <summary>嵌套 lambda 和立即 Compile 的字面树直接产生委托。重复使用的树保留工厂。</summary>
    public bool IsDelegate { get; init; }
    public List<ILVariable> Locals { get; } = [];
    public override ILInstruction[] Children { get; } = [body];
    public ILInstruction Body => Children[0];
    public override InstructionFlags DirectFlags => InstructionFlags.SideEffect;
}

/// <summary>取址与构造可合并时省去中间指针对象。仍保留两端的完整调用约定。</summary>
internal sealed class DelegateValue(BoundLoadFunction method, BoundNewDelegate creation, ILInstruction target, SourcePosition? origin)
    : ILInstruction(StackType.Object, origin)
{
    public BoundLoadFunction Method { get; } = method;
    public BoundNewDelegate Creation { get; } = creation;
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
    : ILInstruction(yes.ResultType ?? no.ResultType, test.Origin)
{
    public override ILInstruction[] Children { get; } = [test, yes, no];
    public Transfer Test => (Transfer)Children[0];
    public ILInstruction WhenTrue => Children[1];
    public ILInstruction WhenFalse => Children[2];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}
