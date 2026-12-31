using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using SharpJs.Compiler.Bindings;
using State = SharpJs.Compiler.Bindings.TaskFlow.Block;

namespace SharpJs.Analyzer;

/// <summary>仅为读取 Task.Result 或向私有方法传递任务的源码收集控制流。
/// Roslyn 回调并发且顺序不定，等模块闭包确定后再对全部入口求交。</summary>
internal sealed class TaskCompletionAnalysis
{
    private readonly ConcurrentDictionary<ControlFlowGraph, (ISymbol Owner, SemanticModel Model)> bodies = new();
    private readonly ConcurrentBag<(ISymbol Owner, IMethodSymbol Target, Location? Site)> references = new();

    internal void RecordBody(OperationAnalysisContext context)
    {
        if (context.Operation.SemanticModel is { } model)
            bodies.TryAdd(context.GetControlFlowGraph(), (context.ContainingSymbol, model));
    }

    internal void RecordCall(OperationAnalysisContext context, IMethodSymbol method)
    {
        method = method.ReducedFrom ?? method;
        if (method.MethodKind != MethodKind.LocalFunction &&
            (method.MethodKind != MethodKind.Ordinary || method.DeclaredAccessibility != Accessibility.Private ||
             method.IsVirtual || method.IsOverride || method.ExplicitInterfaceImplementations.Length != 0)) return;
        if (!SymbolEqualityComparer.Default.Equals(method.ContainingAssembly, context.Compilation.Assembly)) return;
        foreach (var parameter in method.Parameters)
        {
            if (parameter.RefKind != RefKind.None || parameter.Type is not INamedTypeSymbol type ||
                !FrameworkWhiteList.IsFramework(context.Compilation, type)) continue;
            var definition = CilSignature.Definition(type);
            if (definition != typeof(Task).FullName && definition != typeof(Task<>).FullName) continue;
            var direct = context.Operation is IInvocationOperation;
            references.Add((context.ContainingSymbol, method, direct ? context.Operation.Syntax.GetLocation() : null));
            if (direct) RecordBody(context);
            break;
        }
    }

    internal HashSet<Location> Prove(Func<ISymbol, bool> reached, CancellationToken cancellation)
    {
        var program = new Program();
        foreach (var (owner, target, site) in references)
        {
            if (!reached(owner)) continue;
            var flow = program.Flow(target);
            if (site == null) flow.Escapes = true;
            else program.Calls[site] = flow.RegisterCall();
        }
        foreach (var pair in bodies)
        {
            var (owner, model) = pair.Value;
            if (reached(owner)) new Projection(program, model, pair.Key, owner, cancellation).Analyze(null);
        }
        TaskFlow.Solve(program.Methods.Values);
        var proven = new HashSet<Location>();
        foreach (var (location, flow, site) in program.Reads)
            if (flow.IsProven(site)) proven.Add(location);
        return proven;
    }

    /// <summary>方法使用声明符号，站点使用源码树和区间。不同文件相同偏移、同名重载及
    /// 嵌套回调都必须保留独立身份。未出现在 CFG 中的直接调用保持未绑定。</summary>
    private sealed class Program
    {
        internal readonly Dictionary<ISymbol, TaskFlow> Methods = new(SymbolEqualityComparer.Default);
        internal readonly Dictionary<Location, TaskFlow.Call> Calls = [];
        internal readonly List<(Location Location, TaskFlow Flow, int Site)> Reads = [];

        internal TaskFlow Flow(ISymbol symbol)
        {
            if (symbol is IMethodSymbol { PartialDefinitionPart: { } definition }) symbol = definition;
            var key = symbol.OriginalDefinition;
            if (!Methods.TryGetValue(key, out var flow)) Methods.Add(key, flow = new());
            return flow;
        }
    }

    private sealed class Projection(Program program, SemanticModel model, ControlFlowGraph graph, ISymbol owner,
        CancellationToken cancellation)
    {
        private readonly TaskFlow flow = program.Flow(owner);
        private readonly Dictionary<ISymbol, TaskValue> symbols = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<CaptureId, TaskValue> captures = [];
        private readonly Dictionary<CaptureId, TaskValue> locations = [];
        private readonly Dictionary<TextSpan, int> reads = [];
        private readonly State[] blocks = graph.Blocks.Select(_ => new State()).ToArray();
        private State current = null!;

        private TaskEffect Effect(IMethodSymbol? method) => FrameworkWhiteList.CompletionEffect(model.Compilation, method);

        internal void Analyze(IParameterSymbol? antecedent)
        {
            cancellation.ThrowIfCancellationRequested();
            ExcludeEscapingStorage(graph.OriginalOperation, null);
            if (owner is IMethodSymbol method)
                foreach (var parameter in method.Parameters) flow.Parameter(parameter.Ordinal, Slot(parameter));
            if (antecedent != null) flow.Entry.Complete(Slot(antecedent));
            flow.Entry.Connect(blocks[0]);
            foreach (var block in graph.Blocks)
            {
                cancellation.ThrowIfCancellationRequested();
                // 异常边从入口分出，不能继承该块中稍后发生的 await。
                current = blocks[block.Ordinal].Fork();
                foreach (var operation in block.Operations) Visit(operation);
                if (block.ConditionKind != ControlFlowConditionKind.None && block.BranchValue is { } test)
                {
                    bool positive = block.ConditionKind == ControlFlowConditionKind.WhenTrue;
                    while (test is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, OperatorMethod: null } unary)
                    {
                        positive = !positive;
                        test = unary.Operand;
                    }
                    var task = test is IPropertyReferenceOperation property &&
                        Effect(property.Property.GetMethod) == TaskEffect.CompletedIfTrue
                        ? Visit(property.Instance) : VisitOnly(test);
                    Edge(block.ConditionalSuccessor, positive ? task : default);
                    Edge(block.FallThroughSuccessor, positive ? default : task);
                }
                else
                {
                    Visit(block.BranchValue);
                    Edge(block.FallThroughSuccessor, default);
                }
            }
            Handlers(graph.Root);
            foreach (var local in graph.LocalFunctions)
                Nested(graph.GetLocalFunctionControlFlowGraph(local, cancellation), local, null);
        }

        private void Nested(ControlFlowGraph body, IMethodSymbol nested, IParameterSymbol? antecedent) =>
            new Projection(program, model, body, nested, cancellation).Analyze(antecedent);

        private void Edge(ControlFlowBranch? branch, TaskValue completed)
        {
            if (branch?.Destination is not { } destination) return;
            var edge = current.Fork();
            edge.Complete(completed);
            foreach (var cleanup in branch.FinallyRegions) ForgetWrites(edge, cleanup);
            edge.Connect(blocks[destination.Ordinal]);
        }

        // Roslyn 的普通后继不含异常边。异常可以从 try 的任意位置到达，不能使用它的正常出口。
        private void Handlers(ControlFlowRegion region)
        {
            if (region.Kind is ControlFlowRegionKind.TryAndCatch or ControlFlowRegionKind.TryAndFinally)
            {
                foreach (var handler in region.NestedRegions.Skip(1))
                {
                    var exceptional = blocks[region.FirstBlockOrdinal].Fork();
                    ForgetWrites(exceptional, region);
                    exceptional.Connect(blocks[handler.FirstBlockOrdinal]);
                }
            }
            foreach (var child in region.NestedRegions) Handlers(child);
        }

        private void ForgetWrites(State edge, ControlFlowRegion region)
        {
            for (int i = region.FirstBlockOrdinal; i <= region.LastBlockOrdinal; i++)
            {
                var block = graph.Blocks[i];
                foreach (var operation in block.Operations) Forget(operation);
                if (block.BranchValue is { } value) Forget(value);
            }

            void Forget(IOperation operation)
            {
                foreach (var node in operation.DescendantsAndSelf())
                    if (node is IAssignmentOperation assignment) edge.Assign(Storage(assignment.Target), default);
            }
        }

        private TaskValue Slot(ISymbol symbol) =>
            symbols.TryGetValue(symbol, out var slot) ? slot : symbols[symbol] = flow.Temporary();

        private TaskValue Capture(CaptureId id) =>
            captures.TryGetValue(id, out var slot) ? slot : captures[id] = flow.Temporary();

        private static ISymbol? Symbol(IOperation operation) => operation switch
        {
            ILocalReferenceOperation local => local.Local,
            IParameterReferenceOperation parameter => parameter.Parameter,
            _ => null
        };

        private TaskValue Storage(IOperation operation) => Symbol(operation) is { } symbol ? Slot(symbol) :
            operation is IFlowCaptureReferenceOperation capture && locations.TryGetValue(capture.Id, out var target)
                ? target : default;

        // 被闭包共享、按地址传出或通过解构写回的槽可以绕过普通赋值。未知存储既不提供也不接收完成事实。
        private void ExcludeEscapingStorage(IOperation node, IMethodSymbol? nested)
        {
            if (node is IAnonymousFunctionOperation lambda) nested = lambda.Symbol;
            if (node is ILocalFunctionOperation local) nested = local.Symbol;
            if (Symbol(node) is { } symbol &&
                (nested != null && !SymbolEqualityComparer.Default.Equals(symbol.ContainingSymbol, nested) ||
                 symbol is ILocalSymbol { RefKind: not RefKind.None } or IParameterSymbol { RefKind: not RefKind.None } ||
                 node.Parent is IAddressOfOperation or IArgumentOperation { Parameter.RefKind: not RefKind.None }
                     or ISimpleAssignmentOperation { IsRef: true } or IVariableInitializerOperation
                         { Parent: IVariableDeclaratorOperation { Symbol.RefKind: not RefKind.None } }))
                symbols[symbol] = default;
            if (node is IDeconstructionAssignmentOperation assignment)
                foreach (var target in assignment.Target.DescendantsAndSelf())
                    if (Symbol(target) is { } item) symbols[item] = default;
            foreach (var child in node.ChildOperations) ExcludeEscapingStorage(child, nested);
        }

        private TaskValue VisitOnly(IOperation value)
        {
            Visit(value);
            return default;
        }

        private TaskValue Visit(IOperation? value)
        {
            switch (value)
            {
                case null:
                    return default;
                case ILocalReferenceOperation or IParameterReferenceOperation:
                    return Storage(value);
                case IFlowCaptureReferenceOperation reference:
                    return Capture(reference.Id);
                case IFlowCaptureOperation capture:
                    var temporary = Capture(capture.Id);
                    // 赋值的左边先于含分支的右边求值。Roslyn 捕获的是目标地址，
                    // 读取表达式仍然使用当时的值，写入必须落到原始槽。
                    var location = Storage(capture.Value);
                    if (locations.TryGetValue(capture.Id, out var previous) && previous != location) location = default;
                    locations[capture.Id] = location;
                    current.Assign(temporary, Visit(capture.Value));
                    return temporary;
                case ISimpleAssignmentOperation assignment:
                    Visit(assignment.Target);
                    var target = Storage(assignment.Target);
                    var source = Visit(assignment.Value);
                    current.Assign(target, source);
                    return source;
                case IConversionOperation { OperatorMethod: null } conversion
                    when conversion.Conversion.IsIdentity || conversion.Conversion.IsReference:
                    return Visit(conversion.Operand);
                case IAwaitOperation step:
                    var awaited = Visit(step.Operation);
                    if (step.Syntax is AwaitExpressionSyntax syntax)
                    {
                        var info = model.GetAwaitExpressionInfo(syntax);
                        if (Effect(info.GetAwaiterMethod) == TaskEffect.GetAwaiter && Effect(info.GetResultMethod) == TaskEffect.GetResult)
                            current.Complete(awaited);
                    }
                    return default;
                case IPropertyReferenceOperation property:
                    var instance = Visit(property.Instance);
                    foreach (var argument in property.Arguments) Visit(argument.Value);
                    switch (Effect(property.Property.GetMethod))
                    {
                        case TaskEffect.ReadResult:
                            var span = property.Syntax.Span;
                            if (!reads.TryGetValue(span, out var site))
                            {
                                reads.Add(span, site = program.Reads.Count);
                                program.Reads.Add((property.Syntax.GetLocation(), flow, site));
                            }
                            flow.Read(current, instance, site);
                            break;
                        case TaskEffect.Completed:
                            return TaskValue.Ready;
                    }
                    return default;
                case IInvocationOperation call:
                    var effect = Effect(call.TargetMethod);
                    var receiver = Visit(call.Instance);
                    if (effect == TaskEffect.Configure) receiver = flow.Snapshot(current, receiver);
                    program.Calls.TryGetValue(call.Syntax.GetLocation(), out var edge);
                    Dictionary<int, TaskValue>? arguments = edge == null ? null : [];
                    // 具名实参按源码顺序求值，按形参序号传递。后续实参可能覆盖前面读取的局部。
                    foreach (var argument in call.Arguments)
                    {
                        var input = Visit(argument.Value);
                        if (arguments != null && argument.Parameter is { RefKind: RefKind.None } parameter)
                            arguments[parameter.Ordinal] = flow.Snapshot(current, input);
                    }
                    if (edge != null) current = current.Invoke(edge, arguments!);
                    return effect switch
                    {
                        TaskEffect.Completed => TaskValue.Ready,
                        TaskEffect.Configure => receiver,
                        _ => default
                    };
                case IFlowAnonymousFunctionOperation lambda:
                    var direct = lambda.Parent is IDelegateCreationOperation
                        { Parent: IArgumentOperation { Parameter.Ordinal: 0, Parent: IInvocationOperation parent } } &&
                        Effect(parent.TargetMethod) == TaskEffect.Continuation;
                    Nested(graph.GetAnonymousFunctionControlFlowGraph(lambda, cancellation), lambda.Symbol,
                        direct ? lambda.Symbol.Parameters.FirstOrDefault() : null);
                    return default;
                default:
                    foreach (var child in value.ChildOperations) Visit(child);
                    return default;
            }
        }
    }
}
