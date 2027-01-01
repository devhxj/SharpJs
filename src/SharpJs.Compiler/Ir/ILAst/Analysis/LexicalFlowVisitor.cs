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
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>跟踪各分支直接写入的引用。初始化期间只能复用当前分支的分配，合流后才可共享稳定引用。</summary>
internal abstract class ReferenceFlowVisitor : LexicalFlowVisitor
{
    private HashSet<ILVariable>? joined, initializing;

    protected bool AfterJoin(ILVariable variable) => joined?.Contains(variable) == true;
    protected bool Initializing(ILVariable variable) => initializing?.Contains(variable) == true;

    /// <remarks>调用者已验证所有入边均赋值，且分支用尽了该槽的写点。嵌套分支退出时必须恢复外层状态。</remarks>
    protected void VisitJoin(ILVariable slot, Flow before, Flow after, Scope scope)
    {
        (initializing ??= []).Add(slot);
        Visit(before, scope);
        initializing.Remove(slot);
        (joined ??= []).Add(slot);
        Visit(after, scope);
        joined.Remove(slot);
    }
}

/// <summary>按词法顺序枚举仍会执行的指令根，供变量计数和声明放置共用。</summary>
/// <remarks>
/// 分支和循环已接管原块的出口，重复读取出口会把同一次求值计为多次。
/// 子类负责指令内部的递归，尤其是单独持有词法树的 <see cref="ContainerValue"/>。
/// </remarks>
internal abstract class LexicalFlowVisitor
{
    protected sealed class Scope(Scope? parent)
    {
        public Scope? Parent { get; } = parent;
        public int Depth { get; } = (parent?.Depth ?? -1) + 1;

        public Scope CommonParent(Scope other)
        {
            var scope = this;
            while (scope.Depth > other.Depth) scope = scope.Parent!;
            while (other.Depth > scope.Depth) other = other.Parent!;
            while (scope != other)
            {
                scope = scope.Parent!;
                other = other.Parent!;
            }
            return scope;
        }
    }

    protected readonly Scope Root = new(null);

    protected virtual Scope Child(Scope parent) => parent;
    protected virtual void DefineIterationVariable(ILVariable item) { }
    protected virtual void ReadIterationSource(ILInstruction array, Scope scope) => Read(array, scope);
    protected virtual void VisitForBody(For loop, Scope scope) => Visit(loop.Body, scope);
    /// <summary>回边或 continue 可绕过词法上的前一条语句。顺序传播的事实在汇合点必须重新建立。</summary>
    protected virtual void LoopJoin() { }
    protected virtual void Store(StLoc store, Scope scope) => Read(store, scope);
    protected virtual void VisitStores(List<StLoc> stores, Scope scope)
    {
        foreach (var store in stores) Store(store, scope);
    }
    protected abstract void Read(ILInstruction instruction, Scope scope);
    protected virtual void VisitBranch(Transfer test, bool positive, Flow? arm, Scope scope) =>
        Guarded(test, positive, () => Visit(arm, Child(scope)));

    /// <summary>只在必经分支内传播条件。短路与为真、或为假时才同时满足两侧的条件。</summary>
    protected void Guarded(Transfer test, bool positive, Action visit)
    {
        (test, positive) = test.UnderlyingCondition(positive);
        if (test.Children is [LogicalTest logical] && logical.And == positive)
        {
            void Right() => Guarded(logical.Right, logical.RightPositive == positive, visit);
            if (PreservesLeft(logical.Right))
                WithFact(test, positive, () => Guarded(logical.Left, positive, Right));
            else WithFact(test, positive, Right);
        }
        else WithFact(test, positive, visit);
    }

    protected virtual bool PreservesLeft(Transfer right) => true;

    protected virtual void WithFact(Transfer test, bool positive, Action visit) => visit();

    /// <summary>保护分支返回后，后续序列只有一条入边。不能沿重新汇合、跳转或异常处理器的路径传播条件。</summary>
    protected bool VisitGuardedTail(Flow? flow, Scope scope)
    {
        if (flow is not Sequence(var first, var tail) || FlowSequence.Last(first) is not Choice guard ||
            FlowSequence.ContinuingBranch(guard) is not { } positive) return false;
        Visit(first, scope);
        Guarded(guard.Test, positive, () => Visit(tail, scope));
        return true;
    }

    /// <summary>条件表达式和短路右值与语句分支共享相同的事实生存期。</summary>
    protected bool ReadConditional(ILInstruction instruction, Scope scope)
    {
        switch (instruction)
        {
            case ConditionalValue c:
                Read(c.Test, scope);
                Guarded(c.Test, true, () => Read(c.WhenTrue, scope));
                Guarded(c.Test, false, () => Read(c.WhenFalse, scope));
                return true;
            case LogicalTest logical:
                Read(logical.Left, scope);
                Guarded(logical.Left, logical.And, () => Read(logical.Right, scope));
                return true;
            case ShortCircuitValue shortCircuit:
                Read(shortCircuit.Test, scope);
                Guarded(shortCircuit.Test, shortCircuit.And == shortCircuit.Positive, () => Read(shortCircuit.Right, scope));
                return true;
            default: return false;
        }
    }

    protected virtual void Visit(Flow? flow, Scope scope)
    {
        switch (flow)
        {
            case null or LoopTransfer or Exit or Resume: break;
            case Label label: Visit(label.Body, Child(scope)); break;
            case Dispatch dispatch:
                foreach (var arm in dispatch.Arms) Visit(arm, Child(scope));
                break;
            case FilterResult filter: Read(filter.Value, scope); break;
            case Sequence(var first, var next):
                Visit(first, scope);
                Visit(next, scope);
                break;
            case Operations(var block):
                VisitStores(block.Statements, scope);
                // Other terminators are consumed by a structured node below.
                if (block.Exit.End is MethodReturn) Read(block.Exit, scope);
                break;
            case ReturnValue result: Read(result.Value, scope); break;
            case AssignValue assignment: Store(assignment.Store, scope); break;
            case Choice choice:
                Read(choice.Test, scope);
                VisitBranch(choice.Test, true, choice.Yes, scope);
                VisitBranch(choice.Test, false, choice.No, scope);
                break;
            case Selection selection:
                Read(selection.Selector, scope);
                foreach (var arm in selection.Arms) Visit(arm.Body, Child(scope));
                break;
            case Protected region:
                Visit(region.Body, Child(scope));
                foreach (var handler in region.Handlers)
                {
                    Visit(handler.Filter, Child(scope));
                    Visit(handler.Body, Child(scope));
                }
                Visit(region.Cleanup, Child(scope));
                break;
            case ForEach iteration:
                foreach (var binding in iteration.Bindings) DefineIterationVariable(binding);
                ReadIterationSource(iteration.Source, scope);
                Visit(iteration.Body, Child(scope));
                break;
            case For counted:
                var counter = Child(scope);
                Store(counted.Start, counter);
                LoopJoin();
                Read(counted.Condition.Test, counter);
                VisitForBody(counted, Child(counter));
                LoopJoin();
                Store(counted.Step, counter);
                break;
            case While loop:
                Read(loop.Condition.Test, scope);
                Visit(loop.Body, Child(scope));
                break;
            case Forever loop:
                Visit(loop.Body, Child(scope));
                break;
            case DoWhile loop:
                Visit(loop.Body, Child(scope));
                // The test runs outside the body block.
                LoopJoin();
                Read(loop.Test, scope);
                break;
            default: throw new InvalidOperationException($"Missing declaration scope for {flow.GetType().Name}.");
        }
    }
}
