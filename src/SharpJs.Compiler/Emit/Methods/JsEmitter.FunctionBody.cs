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

    // 栈内存释放会合成 finally。源的 GetResult 可同步重入，不能把它移动到清理之前。
    private static bool NeedsMemoryCleanup(IrMethod ir, ModuleScope imports)
    {
        var (sites, helpers, _) = imports.Frontend.Dependencies(ir);
        return helpers.Any(RegistersMemory) ||
            sites.Any(static site => site.Any(static op => op.RuntimeOperation is { } kind && RegistersMemory(kind)));
    }

    private static FunctionBody RenderIrBody(IrMethod ir, ModuleScope imports, bool isExport, out bool nativeAsync,
        bool projectSource = false)
    {
        nativeAsync = false;
        var w = new StatementBuilder();
        var translation = imports.Frontend.Body(ir);
        var function = translation.Tree;
        Expression? returnedInput = null;
        if (isExport)
        {
            foreach (var p in ir.Parameters)
            {
                var use = IntegerWidth.InputSite(function, p);
                if (use == IntegerWidth.InputUse.Operation) continue;
                var parameter = new Identifier(p.Name);
                if (imports.WrapInboundExpr(parameter, p.Marshal) is not { } converted) continue;
                if (use == IntegerWidth.InputUse.Return) returnedInput = converted;
                else
                    w.Add(new NonSpecialExpressionStatement(p.Marshal is { InboundArray: not null, ArrayElement: null }
                        ? converted : Assign(parameter, converted)));
            }
        }

        nativeAsync = function.Suspension == StateMachineKind.Async && !function.ManagedAsync;
        var iterator = function.Suspension is StateMachineKind.Iterator or StateMachineKind.AsyncIterator;
        var body = iterator || function.ManagedAsync ? new StatementBuilder() : w;
        if (imports.NestedFunctions is { } nested && nested.Children.TryGetValue(ir, out var children))
            foreach (var child in children)
            {
                var count = child.Parameters.Length;
                if (nested.Projections.TryGetValue(child, out var projection)) count -= projection.OmittedFrameCount;
                body.Add(FunctionOf(nested.Names[child.JsName], child.Parameters.Take(count).Select(p => p.Name),
                    RenderIrBody(child, imports, isExport: false)));
            }

        int start = body.Items.Count;
        var writer = new MethodWriter(function, imports, isExport && !iterator && !function.ManagedAsync)
        {
            ReturnedInput = returnedInput,
            ProjectSource = projectSource,
            YieldMarshal = isExport && ir.ReturnMarshal.IteratorElement is { ProjectsValue: true } item ? item : null,
            NonNullThis = ir.IsInstance && ir.Assembly != null &&
                imports.UncheckedReceivers?.Contains((ir.Assembly, ir.MethodHandle)) == false
        };
        writer.DeclareVariables(body, ir);
        writer.RenderFlow(body, function.Body!);
        writer.DeclareAddresses(body, start);
        if (!iterator && writer.NeedsMemoryScope)
        {
            // ILSpy 可以把 RVA 指针折成 UTF-8 常量。只为仍分配地址的函数包裹 finally，
            // 保留参数转换与局部函数的位置。生成器的地址可能跨 yield 存活。
            var guarded = Block([.. body.Items.Skip(start)]);
            body.Items.RemoveRange(start, body.Items.Count - start);
            body.Origin = null;
            var mark = writer.Temporary("$memoryMark");
            body.Add(new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                new VariableDeclarator(mark, imports.RuntimeCall(RuntimeOp.MemoryMark)))));
            body.Add(new TryStatement(guarded, null, Block(
                new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.MemoryRelease, mark)))));
        }
        if (function.ManagedAsync)
        {
            // 只有 JS 消费者观察投影值，托管等待器仍从完成记录读取原值。箭头函数捕获原实例，
            // 生成器需要显式绑定，防止 next() 的 this 替代实例。
            Expression continuation;
            if (function.InitialYield != null)
                continuation = body.Items is [ReturnStatement { Argument: { } value }]
                    ? new ArrowFunctionExpression(NodeList.Empty<Node>(), value, expression: true, async: false)
                    : new ArrowFunctionExpression(NodeList.Empty<Node>(), BodyOf(body.Items), expression: false, async: false);
            else
            {
                var generator = new FunctionExpression(null, NodeList.Empty<Node>(), BodyOf(body.Items), generator: true, async: false);
                continuation = ir.IsInstance ? Invoke(Member(generator, "call"), new ThisExpression()) : Invoke(generator);
            }
            var tag = SuspensionShape.TaskTag(ir.ReturnType);
            Expression[] arguments = function.Method.ReturnMarshal is { NeedsBoundaryWrapper: true } resultMarshal
                ? [continuation, Constant(tag), imports.ProjectionCallback(resultMarshal, inbound: false)]
                : tag == null ? [continuation] : [continuation, Literal(tag)];
            w.Add(new ReturnStatement(imports.RuntimeCall(RuntimeOp.StartAsync, arguments)));
        }
        if (iterator)
            w.Add(new ReturnStatement(RenderIterator(ir, imports, w, body, writer)));

        var result = BodyOf(w.Items);
        // A lifted local function can change both JS name and arity. Report
        // the actual body with its metadata identity before printing.
        imports.Frontend.Publish(translation);
        if (MethodEvents.IsEnabled("MethodBody"))
            MethodEvents.Write("MethodBody", (translation.Report, result));
        return result;
    }

    /// <summary>生成同步和异步游标。入口只求值一次，序列的每次枚举都有独立的执行环境。</summary>
    private static Expression RenderIterator(IrMethod ir, ModuleScope imports, StatementBuilder outer,
        StatementBuilder body, MethodWriter writer)
    {
        var function = writer.Function;
        var yieldMarshal = writer.YieldMarshal;
        // 显式接口枚举与 LINQ 仍观察 CIL 元素。只有对外改变表示时才附加逆转换。
        Expression[] restore = yieldMarshal?.NeedsBoundaryWrapper == true
            ? [imports.ProjectionCallback(yieldMarshal, inbound: true)] : [];
        var asynchronous = function.Suspension == StateMachineKind.AsyncIterator;
        var reusable = SuspensionShape.Classify(ir.ReturnType).Reusable;
        // generator 方法中的 this 默认为序列本身。引用接收者应绑定原对象；值接收者必须在调用入口
        // 拍下副本，再从这个副本开始每次枚举，否则创建后的写入或上一次推进会污染下一个游标。
        Expression? receiver = ir.IsInstance ? new ThisExpression() : null;
        bool copyReceiver = ir.IsInstance && ir.Parameters[0].IsValueType;
        if (copyReceiver)
        {
            receiver = imports.RuntimeCall(RuntimeOp.CopyValue, receiver!);
            if (reusable)
            {
                var name = writer.Temporary("$receiver");
                outer.Add(new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                    new VariableDeclarator(name, receiver))));
                receiver = imports.RuntimeCall(RuntimeOp.CopyValue, name);
            }
        }
        // 只读参数由生成器直接捕获。写入和取址都可能改变调用方眼中的值，
        // 这些参数在每个游标中独占存储，不允许调用 Symbol.iterator 时传入的额外参数覆盖它们。
        var mutable = reusable ? ir.Parameters.Skip(ir.IsInstance ? 1 : 0).Where(p =>
            function.Parameters[p.Index] is { StoreCount: > 0 } or { AddressCount: > 0 } or { WrittenByCapture: true }).ToArray() : [];
        var parameters = NodeList.From(mutable.Select(static p => (Node)new Identifier(p.Name)).ToArray());
        var generator = new FunctionExpression(null, parameters, BodyOf(body.Items), generator: true, async: asynchronous);
        Expression OpenCursor()
        {
            var args = mutable.Select(p => p.IsValueType
                ? (Expression)imports.RuntimeCall(RuntimeOp.CopyValue, new Identifier(p.Name))
                : new Identifier(p.Name));
            return receiver == null ? Invoke(generator, [.. args]) : Invoke(Member(generator, "call"), [receiver, .. args]);
        }
        Expression ManagedResult(Expression value)
        {
            if (ir.Iterator is not { } layout || !imports.UsesManagedCursor(ir)) return value;
            var box = layout.ElementBox is IrBuilder.EnumDescriptor table ? imports.EnumTable(table) : Constant(layout.ElementBox);
            var initial = layout.ElementBox == null ? Null() : imports.Initializer(layout.Element!);
            var cursor = imports.RuntimeCall(RuntimeOp.IteratorCursor,
                [value, ExprBoolean(reusable), Constant(layout.Interfaces), box, initial, .. restore]);
            if (reusable && restore.Length == 0) cursor.UserData = RuntimeOp.IteratorCursor;
            return cursor;
        }
        if (!reusable) return ManagedResult(OpenCursor());

        var key = Member(Global("Symbol"), asynchronous ? "asyncIterator" : "iterator");
        Expression factory = generator;
        if (mutable.Length > 0 || copyReceiver)
            factory = new ArrowFunctionExpression(NodeList.Empty<Node>(), OpenCursor(), expression: true, async: false);
        else if (receiver != null)
            factory = Invoke(Member(generator, "bind"), receiver);
        var iterable = new ObjectExpression(NodeList.From<Node>(new ObjectProperty(PropertyKind.Init, key,
            factory, computed: true, shorthand: false, method: factory == generator)));
        if (!asynchronous) return ManagedResult(iterable);
        if (!imports.Frontend.HasManagedCaller(ir)) return iterable;
        var protocol = new AsyncIterationProtocol(ir.Context!, ir.ReturnType.Args[0]);
        Expression Slot(MethodDispatch.Method method) => Literal(imports.Frontend.Session.MemberNames.Slot(method));
        var adapter = imports.RuntimeCall(RuntimeOp.AsyncIterable, [iterable, Slot(protocol.Open),
            Slot(protocol.Move), Slot(protocol.Current), Slot(protocol.Close), .. restore]);
        if (restore.Length == 0) adapter.UserData = RuntimeOp.AsyncIterable;
        return adapter;
    }
}
