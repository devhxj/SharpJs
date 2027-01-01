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

// Adapted from ILSpy DeclareVariables.FindInsertionPoints and FindCommonParent.
// Work on lexical scopes in the structured method, before building target syntax.
using System.Collections.Immutable;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>将声明放在覆盖所有使用点的首个赋值处，并标注分支内成立的类型和非空事实。</summary>
/// <remarks>
/// 依赖最后一次变量计数。先读右值再登记写入，避免把读取旧值的初始化移入 JS 的暂时性死区。
/// 取址变量和捕获单元必须在所有迭代中保持同一存储位置。
/// </remarks>
internal sealed class DeclareVariables(StructuredMethodIr function) : ReferenceFlowVisitor
{
    private readonly Dictionary<ILVariable, string?> facts = [];
    private readonly HashSet<ILVariable> rootStores = [];
    private readonly Dictionary<ILVariable, (Scope First, Scope Common, StLoc? Initializer)> points = [];
    private Dictionary<Scope, ExpressionFactoryValue>? lambdas;
    private ImmutableHashSet<ILVariable> checkedReceivers = [];

    internal void Run(Flow body)
    {
        Visit(body, Root);
        foreach (var (variable, (first, common, initializer)) in points)
        {
            if (variable.Index == function.CapturedLocal) continue;
            // 递归或重入时，每次委托执行都必须有独立的初始化器和提升运算临时量。
            // 跨作用域使用的捕获仍归共同的外层所有。
            if (lambdas != null && variable.Kind is VariableKind.StackSlot or VariableKind.Merge &&
                lambdas.TryGetValue(common, out var lambda))
            {
                variable.LambdaScoped = true;
                lambda.Locals.Add(variable);
                continue;
            }
            var addressed = variable.AddressCount != 0;
            variable.InitializedBeforeUse = initializer != null && first == common && variable.IsSingleDefinition;
            if (initializer is null || addressed && first != Root ||
                variable.Kind == VariableKind.Local && function.Method.Locals[variable.Index].IsByRef)
                continue;
            bool inHeader = variable.LoopScoped;
            variable.LoopScoped = inHeader && first == common && !addressed;
            // At method entry the initializer dominates every later address.
            // Keep the binding mutable when a byref can replace its contents.
            variable.DeclareAtStore = first == common || inHeader && first.Parent == common;
        }
    }

    protected override Scope Child(Scope parent) => new(parent);

    // 解引用只有正常返回时才证明接收者非空。证明限于当前直线代码，
    // 不能穿过可能绕过它的控制流边，也不能带到 catch、finally 或下一次迭代中。
    protected override void Visit(Flow? flow, Scope scope)
    {
        checkedReceivers = [];
        // do 的后置测试也可识别出计数器，但只有 for 初始化器拥有独立的循环头作用域。
        if (flow is For { Start.Variable: { } counter }) counter.LoopScoped = true;
        if (flow is Sequence(var first, var tail) && FlowSequence.JoinedReference(first) is { } slot)
            VisitJoin(slot, first, tail, scope);
        else if (!VisitGuardedTail(flow, scope)) base.Visit(flow, scope);
        checkedReceivers = [];
    }

    protected override void LoopJoin() => checkedReceivers = [];

    private void Use(ILVariable variable, Scope scope, StLoc? initializer = null)
    {
        if (variable.Kind == VariableKind.Parameter) return;
        if (points.TryGetValue(variable, out var point))
            points[variable] = (point.First, point.Common.CommonParent(scope), point.Initializer);
        else
            points.Add(variable, (scope, scope, initializer));
    }

    protected override void WithFact(Transfer test, bool positive, Action visit)
    {
        // 进入条件表达式前已成功解引用的稳定变量在两支内仍然非空。
        // 分支中新获得的证明只在该分支有效，不能传到兄弟分支或汇合点。
        var incoming = checkedReceivers;
        VisitGuarded(test, positive, visit);
        checkedReceivers = incoming;
    }

    private void VisitGuarded(Transfer test, bool positive, Action visit)
    {
        if (test is { End: Predicate or Comparison, Children: [var first, ..] } &&
            (LengthFacts.VectorReceiver(first) ??
                (test.Children.Length == 2 ? LengthFacts.VectorReceiver(test.Children[1]) : null)) is { } vector)
        {
            Remember(vector, null, visit);
            return;
        }
        if (test.End is Predicate branch &&
            branch.BranchWhenTrue == positive && test.Children is [var expression])
        {
            if (NullableFacts.Both(expression))
            {
                Remember(NullableFacts.Tested(expression.Children[0]), null,
                    () => Remember(NullableFacts.Tested(expression.Children[1]), null, visit));
                return;
            }
            var (read, tag) = expression switch
            {
                LdLoc value when branch.ConditionType == StackType.Object => (value, (string?)null),
                Instruction { Operation: BoundIsInst type, Children: [LdLoc source] } => (source, type.TypeTag),
                _ => (NullableFacts.Tested(expression), null)
            };
            Remember(read, tag, visit);
        }
        else visit();

        void Remember(LdLoc? read, string? tag, Action body)
        {
            // 测试已经登记为一次读取。首次出现是写点且公共作用域未上移，说明该定义也支配
            // 循环或嵌套分支中的这个测试。兄弟分支写入、先读后写及回边重赋值都不能借用。
            if (read?.Variable is { AddressCount: 0 } variable &&
                (variable.Kind == VariableKind.Parameter ? variable.StoreCount == 0 : read.AfterJoin ||
                    variable.IsSingleDefinition && points.TryGetValue(variable, out var point) &&
                    point.Initializer != null && point.First == point.Common))
            {
                // 内层非空检查保留外层 isinst 的类型，离开该分支后不能把新事实带入兄弟分支。
                var restore = facts.TryGetValue(variable, out var old);
                facts[variable] = tag ?? old;
                body();
                if (restore) facts[variable] = old;
                else facts.Remove(variable);
                return;
            }
            body();
        }
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is ExpressionFactoryValue lambda)
        {
            checkedReceivers = [];
            var body = Child(scope);
            (lambdas ??= []).Add(body, lambda);
            Read(lambda.Body, body);
            checkedReceivers = [];
            return;
        }
        if (instruction is ContainerValue container)
        {
            Visit(container.Body, Child(scope));
            return;
        }
        if (instruction is LdLoc load)
        {
            Use(load.Variable, scope);
            load.AfterJoin = AfterJoin(load.Variable);
            load.NonNull = facts.TryGetValue(load.Variable, out var tag) ||
                checkedReceivers.Contains(load.Variable);
            load.TestedType = tag;
            return;
        }
        if (instruction is AssignmentResult assignment)
        {
            Use(assignment.Store.Variable!, scope);
            Read(assignment.Store.Value, scope);
            return;
        }
        if (ReadConditional(instruction, scope)) return;
        // 空条件链、合并右值和内联模板可能跳过部分子表达式。每个可选操作数独立分析。
        if (instruction is OptionalAccess or NullableRegion or NullCoalescingValue or NullCoalescingStore or
            Instruction { Operation: BoundCall { Target: IrInlineCallTarget } })
        {
            var incoming = checkedReceivers;
            foreach (var child in instruction.Children)
            {
                Read(child, scope);
                checkedReceivers = incoming;
            }
            return;
        }
        if (instruction is Instruction { Operation: BoundMakeRef address } && function.LocalStorage(address) is { } slot)
            Use(slot, scope);
        foreach (var child in instruction.Children) Read(child, scope);
        // 必须在参数全部求值后登记。call 可把 null 传进方法体，只有要求判空的操作提供证据。
        if (instruction is Instruction { Children: [LdLoc { IsAddress: false, Variable: { StableObject: true } receiver }, ..] } node &&
            ChecksReceiver(node.Operation))
            checkedReceivers = checkedReceivers.Add(receiver);
    }

    private bool ChecksReceiver(BoundOperation operation) => operation switch
    {
        BoundArrayLength or BoundLoadElem or BoundStoreElem or BoundArrayElemRef or BoundInvokeDelegate or
        BoundLoadField { ReceiverIsByRef: false, ReceiverIsValueType: false } or
        BoundStoreField { ReceiverIsByRef: false, ReceiverIsValueType: false } or
        BoundMakeFieldRef { ReceiverIsByRef: false, ReceiverIsValueType: false } or
        BoundCall { DispatchSlot: null, Target: IrHostCallTarget { RequiresNullCheck: true } or
            IrInstanceCallTarget { RequiresNullCheck: true, ReceiverIsByRef: false, ReceiverIsValueType: false } } => true,
        // 由实际方法体证明的判空对保留调用和随后内联的读取都有效。
        BoundCall { DispatchSlot: null, Target: IrBoundCallTarget { Binding: { SelfHosted.IsBuiltIn: true } entry } } =>
            function.Bindings?.For(entry).ChecksStringReceiver == true,
        _ => false
    };

    protected override void Store(StLoc store, Scope scope)
    {
        Read(store.Value, scope);
        if (store.Variable is { } variable)
        {
            // 两臂各写一次且已用尽所有写点。另一臂可写 null，只在分配所在的直线代码内复用。
            if (Initializing(variable) && store.Value is Instruction { Operation: BoundNewObj or BoundNewArray })
                checkedReceivers = checkedReceivers.Add(variable);
            if (scope == Root && variable is { Kind: VariableKind.Local, StoreCount: 2, AddressCount: 0 } &&
                !rootStores.Add(variable) &&
                store.Value is NullCoalescingValue { Children: [LdLoc read, _] } && read.Variable == variable &&
                ReferenceFacts.NonNull(store.Value))
                // 两次写入均在根作用域，且已到达最后一次写入。之后读取的 Value 无需再做缺值检查。
                facts[variable] = null;
            Use(variable, scope, store);
        }
    }
}
