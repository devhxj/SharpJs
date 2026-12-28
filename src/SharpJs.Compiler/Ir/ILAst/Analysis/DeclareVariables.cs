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

/// <summary>将声明放在覆盖所有使用点的首个赋值处，并标注分支内成立的类型和非空事实。</summary>
/// <remarks>
/// 依赖最后一次变量计数。先读右值再登记写入，避免把读取旧值的初始化移入 JS 的暂时性死区。
/// 取址变量和捕获单元必须在所有迭代中保持同一存储位置。
/// </remarks>
internal sealed class DeclareVariables(StructuredMethodIr function) : LexicalFlowVisitor
{
    private readonly Dictionary<ILVariable, string?> facts = [];
    private readonly HashSet<ILVariable> defined = [];
    private readonly Dictionary<ILVariable, (Scope First, Scope Common, StLoc? Initializer)> points = [];

    internal void Run(Flow body)
    {
        Visit(body, Root);
        foreach (var (variable, (first, common, initializer)) in points)
        {
            if (variable.Index == function.CapturedLocal) continue;
            var addressed = variable.AddressCount != 0;
            if (initializer is null || addressed && first != Root ||
                variable.Kind == VariableKind.Local && function.Method.Locals[variable.Index].IsByRef)
                continue;
            variable.LoopScoped = variable.IsCounter && first == common && !addressed;
            // At method entry the initializer dominates every later address.
            // Keep the binding mutable when a byref can replace its contents.
            variable.DeclareAtStore = first == common || variable.IsCounter && first.Parent == common;
        }
    }

    protected override Scope Child(Scope parent) => new(parent);

    protected override void VisitBranch(Transfer test, bool positive, Flow? arm, Scope scope) =>
        Guarded(test, positive, () => Visit(arm, Child(scope)));

    private void Use(ILVariable variable, Scope scope, StLoc? initializer = null)
    {
        if (variable.Kind == VariableKind.Parameter) return;
        if (points.TryGetValue(variable, out var point))
            points[variable] = (point.First, point.Common.CommonParent(scope), point.Initializer);
        else
            points.Add(variable, (scope, scope, initializer));
    }

    private void Guarded(Transfer test, bool positive, Action visit)
    {
        // && 成立或 || 不成立时两侧都已执行，才可把两边的事实带入同一分支。
        // 只传播下面验证过的稳定变量，右侧的调用不能经别名替换它们。
        if (test.Children is [LogicalTest logical] && logical.And == positive)
        {
            Guarded(logical.Left, positive, () => Guarded(logical.Right, logical.RightPositive == positive, visit));
            return;
        }
        if (test.End is Predicate { ConditionType: StackType.Object } branch &&
            branch.BranchWhenTrue == positive && test.Children is [var expression])
        {
            var (read, tag) = expression switch
            {
                LdLoc value => (value, (string?)null),
                Instruction { Operation: BoundIsInst type, Children: [LdLoc source] } => (source, type.TypeTag),
                _ => (null, null)
            };
            if (read?.Variable is { AddressCount: 0 } variable &&
                (variable.Kind == VariableKind.Parameter ? variable.StoreCount == 0 : variable.IsSingleDefinition && defined.Contains(variable)))
            {
                // 内层非空检查保留外层 isinst 的类型，离开该分支后不能把新事实带入兄弟分支。
                var restore = facts.TryGetValue(variable, out var old);
                facts[variable] = tag ?? old;
                visit();
                if (restore) facts[variable] = old;
                else facts.Remove(variable);
                return;
            }
        }
        visit();
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is ContainerValue container)
        {
            Visit(container.Body, Child(scope));
            return;
        }
        if (instruction is LdLoc load)
        {
            Use(load.Variable, scope);
            load.NonNull = facts.TryGetValue(load.Variable, out var tag);
            load.TestedType = tag;
            return;
        }
        if (instruction is AssignmentResult assignment)
        {
            Use(assignment.Store.Variable!, scope);
            Read(assignment.Store.Value, scope);
            return;
        }
        if (instruction is ConditionalValue c)
        {
            Read(c.Test, scope);
            Guarded(c.Test, true, () => Read(c.WhenTrue, scope));
            Guarded(c.Test, false, () => Read(c.WhenFalse, scope));
            return;
        }
        if (instruction is LogicalTest logical)
        {
            Read(logical.Left, scope);
            Guarded(logical.Left, logical.And, () => Read(logical.Right, scope));
            return;
        }
        if (instruction is ShortCircuitValue shortCircuit)
        {
            Read(shortCircuit.Test, scope);
            Guarded(shortCircuit.Test, shortCircuit.And == shortCircuit.Positive, () => Read(shortCircuit.Right, scope));
            return;
        }
        if (instruction is Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget target } })
            Use(function.Locals[target.Index], scope);
        foreach (var child in instruction.Children) Read(child, scope);
    }

    protected override void Store(StLoc store, Scope scope)
    {
        Read(store.Value, scope);
        if (store.Variable is { } variable)
        {
            if (scope == Root) defined.Add(variable);
            Use(variable, scope, store);
        }
    }
}
