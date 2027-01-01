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
namespace SharpJs.Compiler.Ir.ILAst;

internal enum VariableKind { Parameter, Local, StackSlot, Merge }

/// <summary>表示一次独立的变量生存期。拆分后的局部变量可以共享元数据索引。</summary>
/// <remarks>变量分析按对象身份统计读写。取址可能引入别名，即使仅有一个显式定义也不能自由传播。</remarks>
internal sealed class ILVariable(VariableKind kind, StackType type, int index = -1)
{
    public VariableKind Kind { get; } = kind;
    public StackType StackType { get; } = type;
    public int Index { get; } = index;
    public int LoadCount, StoreCount, AddressCount;
    /// <summary>闭包帧投影后，词法写入不再有对应的 starg。每个迭代器仍须独占该形参。</summary>
    internal bool WrittenByCapture;
    /// <summary>模块内私有函数的每个直接调用点都交付有符号 i4。取址或函数内写入仍须单独核实。</summary>
    public bool SignedInput;
    /// <summary>封闭调用集合的每个实参都非空，且形参没有写入、取址或可变捕获。</summary>
    internal bool NonNullInput;
    /// <summary>即使只有一个取址点，循环回边或委托再次执行也可观察同一帧内的地址身份。</summary>
    public bool MayRepeatAddress;
    /// <summary>重复取址的实例字段。字段跟随本次对象绑定的生存期，循环中创建的新对象不能沿用上次的地址。</summary>
    internal Dictionary<string, BoundMakeFieldRef>? RepeatedFields;
    /// <summary>未被重写或取址的对象绑定。只保证接收者身份稳定，字段内容仍可被调用修改。</summary>
    internal bool StableObject => StackType == StackType.Object && AddressCount == 0 &&
        (Kind == VariableKind.Parameter ? StoreCount == 0 : StoreCount == 1);
    /// <summary>只读元素或长度的使用数。与 LoadCount 相等时，初始化后的数组未被写入、取址或传出。</summary>
    internal int ArrayReadCount;
    // 多段生存期可能共用同一取址槽。只有 ILSpy 对所有段都证明先写后读时才省略隐式初值。
    public bool? UsesInitialValue;
    public int? SourceOffset;
    /// <summary>由迭代协议保证的 i4 存储范围。普通 IEnumerable 的 Current 不能提供该证明。</summary>
    internal Int32Range? IterationRange;
    /// <summary>原生 for-of 直接绑定视图元素。读入 CIL 栈时仍要执行被替代的 ldelem 转换。</summary>
    internal string? IterationCoercion;
    // Recovered writes, including for initializers, steps and conditional stores.
    public List<StLoc>? Definitions;
    public bool IsSingleDefinition => StoreCount == 1 && AddressCount == 0;
    /// <summary>Release CIL 可以为多段 foreach 复用同一值类型槽。每次打开的都必须是内置独立游标。</summary>
    internal bool StoresOnlyCursors => StackType == StackType.ValueType && Definitions is { Count: > 0 } stores &&
        stores.TrueForAll(static store => store.Value is Instruction { Operation: BoundCall { CreatesValueCursor: true } });
    // 唯一赋值支配全部读取。byref 局部即使不能就地声明，仍可能满足此条件。
    public bool InitializedBeforeUse;
    public bool DeclareAtStore, IsCounter, LoopScoped, LambdaScoped, IsIterationVariable;
    public string? Name;
    public string? SnapshotReason;
}
