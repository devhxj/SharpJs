using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private static readonly System.Diagnostics.DiagnosticListener MethodEvents = new("SharpJs.Compiler.ESTree");

    /// <summary>在结构化方法体外处理导出边界、局部函数、内存生命周期和状态机协议。</summary>
    private static FunctionBody RenderIrBody(IrMethod ir, ModuleScope imports, bool isExport) =>
        RenderIrBody(ir, imports, isExport, out _);

    private static FunctionBody RenderIrBody(IrMethod ir, ModuleScope imports, bool isExport, out bool nativeAsync)
    {
        nativeAsync = false;
        var w = new StatementBuilder();
        if (isExport)
        {
            foreach (var p in ir.Parameters)
            {
                var parameter = new Identifier(p.Name);
                if (WrapInboundExpr(parameter, p.Marshal) is { } converted)
                    w.Add(new NonSpecialExpressionStatement(Assign(new Identifier(p.Name), converted)));
            }
        }

        if (imports.NestedFunctions is { } nested && nested.Children.TryGetValue(ir, out var children))
            foreach (var child in children)
            {
                var count = child.Parameters.Length;
                if (nested.Projections.TryGetValue(child, out var projection) && projection.OmitFrameParameter) count--;
                w.Add(FunctionOf(nested.Names[child.JsName], child.Parameters.Take(count).Select(p => p.Name),
                    RenderIrBody(child, imports, isExport: false)));
            }

        var plan = ir.ExceptionRegions.IsDefaultOrEmpty ? null : imports.ExceptionPlans[ir];
        var function = imports.Frontend.Run(ir, plan, imports.NestedFunctions?.Projections.GetValueOrDefault(ir), isExport);
        nativeAsync = function.Suspension == StateMachineKind.Async;
        var iterator = function.Suspension is StateMachineKind.Iterator or StateMachineKind.AsyncIterator;
        var body = iterator ? new StatementBuilder() : w;
        int start = body.Items.Count;
        var writer = new MethodWriter(function, imports, isExport && !iterator)
        {
            NonNullThis = ir.IsInstance && ir.Assembly != null &&
                imports.UncheckedReceivers?.Contains((ir.Assembly, ir.MethodHandle)) == false
        };
        writer.DeclareVariables(body);
        writer.RenderFlow(body, function.Body!);
        if (!iterator && writer.NeedsMemoryScope)
        {
            // ILSpy 可以把 RVA 指针折成 UTF-8 常量。只为仍分配地址的函数包裹 finally，
            // 保留参数转换与局部函数的位置。生成器的地址可能跨 yield 存活。
            var guarded = Block([.. w.Items.Skip(start)]);
            w.Items.RemoveRange(start, w.Items.Count - start);
            w.Origin = null;
            var mark = new Identifier("$memoryMark");
            w.Add(new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                new VariableDeclarator(mark, imports.RuntimeCall(RuntimeOp.MemoryMark)))));
            w.Add(new TryStatement(guarded, null, Block(
                new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.MemoryRelease, mark)))));
        }
        if (iterator)
            w.Add(new ReturnStatement(RenderIterator(ir, imports, body, function)));

        var result = BodyOf(w.Items);
        // A lifted local function can change both JS name and arity. Report
        // the actual body with its metadata identity before printing.
        if (MethodEvents.IsEnabled("MethodBody"))
            MethodEvents.Write("MethodBody", (imports.Frontend.Translations[^1], result));
        return result;
    }

    private static Expression RenderIterator(IrMethod ir, ModuleScope imports, StatementBuilder body, StructuredMethodIr function)
    {
        var asynchronous = function.Suspension == StateMachineKind.AsyncIterator;
        var reusable = SuspensionShape.Classify(ir.ReturnType).Reusable;
        // 只读参数由生成器直接捕获。写入和取址都可能改变调用方眼中的值，
        // 这些参数在每个游标中独占存储，不允许调用 Symbol.iterator 时传入的额外参数覆盖它们。
        var mutable = reusable ? ir.Parameters.Where(p =>
            function.Parameters[p.Index] is { StoreCount: > 0 } or { AddressCount: > 0 }).ToArray() : [];
        var parameters = NodeList.From(mutable.Select(static p => (Node)new Identifier(p.Name)).ToArray());
        var generator = new FunctionExpression(null, parameters, BodyOf(body.Items), generator: true, async: asynchronous);
        if (!reusable) return Invoke(generator);

        var key = Member(new Identifier("Symbol"), asynchronous ? "asyncIterator" : "iterator");
        Expression factory = generator;
        if (mutable.Length > 0)
        {
            var cursor = Invoke(generator, mutable.Select(p => p.IsValueType
                ? (Expression)imports.RuntimeCall(RuntimeOp.CopyValue, new Identifier(p.Name))
                : new Identifier(p.Name)).ToArray());
            factory = new ArrowFunctionExpression(NodeList.Empty<Node>(), cursor, expression: true, async: false);
        }
        var iterable = new ObjectExpression(NodeList.From<Node>(new ObjectProperty(PropertyKind.Init, key,
            factory, computed: true, shorthand: false, method: factory == generator)));
        if (!asynchronous || !imports.Frontend.HasManagedCaller(ir)) return iterable;
        Expression Slot(string name) => Literal(MethodDispatch.AsyncSlot(ir.Context!, ir.ReturnType.Args[0], name));
        return imports.RuntimeCall(RuntimeOp.AsyncIterable, iterable, Slot("GetAsyncEnumerator"),
            Slot("MoveNextAsync"), Slot("get_Current"), Slot("DisposeAsync"));
    }
}
