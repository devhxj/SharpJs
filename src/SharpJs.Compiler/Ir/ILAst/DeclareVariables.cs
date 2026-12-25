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
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    private sealed class Scope(Scope? parent)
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

    private static void PlaceDeclarations(StructuredMethodIr function, Flow body, bool confined = false) =>
        Walk(function, body, null, confined);

    // This is the sole lexical view of the recovered tree. Old block exits
    // that have become conditions, loop guards or selections are not roots.
    private static void Walk(StructuredMethodIr function, Flow body, Action<ILInstruction>? observe, bool confined = false, bool recount = false)
    {
        var uses = confined ? new Dictionary<ILVariable, int>() : null;
        var facts = observe == null ? new Dictionary<ILVariable, string?>() : null;
        var defined = observe == null ? new HashSet<ILVariable>() : null;
        var root = new Scope(null);
        Scope Child(Scope parent) => observe == null ? new Scope(parent) : parent;
        var points = observe == null ? new Dictionary<ILVariable, (Scope First, Scope Common, StLoc? Initializer)>() : null;
        Visit(body, root);
        if (observe != null) return;
        foreach (var (variable, (first, common, initializer)) in points!)
        {
            // A read (including a self-read in the RHS) before the store needs
            // the original default. A captured cell must outlive all iterations,
            // and an addressed local keeps one stable storage location.
            if (uses != null && (variable.AddressCount != 0 || variable.Kind != VariableKind.Local ||
                uses[variable] != variable.StoreCount + variable.LoadCount)) continue;
            if (variable.Index == function.CapturedLocal) continue;
            var addressed = variable.AddressCount != 0;
            if (initializer is null || addressed && first != root ||
                variable.Kind == VariableKind.Local && function.Method.Locals[variable.Index].IsByRef)
                continue;
            variable.LoopScoped = variable.IsCounter && first == common && !addressed;
            // At method entry the initializer dominates every later address.
            // Keep the binding mutable when a byref can replace its contents.
            variable.DeclareAtStore = (!addressed || first == root) &&
                (first == common || variable.IsCounter && first.Parent == common);
        }

        void Use(ILVariable variable, Scope scope, StLoc? initializer = null)
        {
            if (variable.Kind == VariableKind.Parameter) return;
            if (uses != null) uses[variable] = uses.GetValueOrDefault(variable) + 1;
            if (points!.TryGetValue(variable, out var point))
                points[variable] = (point.First, point.Common.CommonParent(scope), point.Initializer);
            else
                points.Add(variable, (scope, scope, initializer));
        }

        void Guarded(Transfer test, bool positive, Action visit)
        {
            if (observe == null && test.End is Predicate { ConditionType: StackType.Object } branch &&
                branch.BranchWhenTrue == positive && test.Children is [var expression])
            {
                var (read, tag) = expression switch
                {
                    LdLoc value => (value, (string?)null),
                    Instruction { Operation: BoundIsInst type, Children: [LdLoc source] } => (source, type.TypeTag),
                    _ => (null, null)
                };
                if (read?.Variable is { AddressCount: 0 } variable &&
                    (variable.Kind == VariableKind.Parameter ? variable.StoreCount == 0 : variable.IsSingleDefinition && defined!.Contains(variable)))
                {
                    var restore = facts!.TryGetValue(variable, out var old);
                    facts[variable] = tag ?? old;
                    visit();
                    if (restore) facts[variable] = old;
                    else facts.Remove(variable);
                    return;
                }
            }
            visit();
        }

        void Read(ILInstruction instruction, Scope scope)
        {
            if (observe != null) { observe(instruction); return; }
            if (instruction is ContainerValue container)
            {
                Visit(container.Body, Child(scope));
                return;
            }
            if (instruction is LdLoc load)
            {
                Use(load.Variable, scope);
                load.NonNull = facts!.TryGetValue(load.Variable, out var tag);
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

        void Store(StLoc store, Scope scope)
        {
            if (observe != null) { observe(store); return; }
            Read(store.Value, scope);
            if (store.Variable is { } variable)
            {
                if (scope == root) defined!.Add(variable);
                Use(variable, scope, store);
            }
        }

        void Visit(Flow? flow, Scope scope)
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
                    foreach (var store in block.Statements) Store(store, scope);
                    // Other terminators are consumed by a structured node below.
                    if (block.Exit.End is MethodReturn) Read(block.Exit, scope);
                    break;
                case ReturnValue result: Read(result.Value, scope); break;
                case AssignValue assignment: Store(assignment.Store, scope); break;
                case Choice choice:
                    Read(choice.Test, scope);
                    Guarded(choice.Test, true, () => Visit(choice.Yes, Child(scope)));
                    Guarded(choice.Test, false, () => Visit(choice.No, Child(scope)));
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
                    if (recount) iteration.Item.StoreCount++;
                    Read(iteration.Array, scope);
                    Visit(iteration.Body, Child(scope));
                    break;
                case For counted:
                    var counter = Child(scope);
                    Store(counted.Start, counter);
                    Read(counted.Condition.Test, counter);
                    Visit(counted.Body, Child(counter));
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
                    Read(loop.Test, scope);
                    break;
                default: throw new InvalidOperationException($"Missing declaration scope for {flow.GetType().Name}.");
            }
        }
    }
}
