using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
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
        var scoped = !iterator && imports.MemoryScopes.Contains(ir);
        var body = iterator || scoped ? new StatementBuilder() : w;
        var writer = new MethodWriter(function, imports, isExport && !iterator)
        {
            NonNullThis = ir.IsInstance && ir.Assembly != null &&
                imports.UncheckedReceivers?.Contains((ir.Assembly, ir.MethodHandle)) == false
        };
        writer.DeclareVariables(body);
        writer.RenderFlow(body, function.Body!);
        if (scoped)
        {
            // 方法可能提前返回或抛出，释放动作必须覆盖每条退出路径。生成器跨 yield 存活，
            // 不能在返回游标时释放其内存。
            var mark = new Identifier("$memoryMark");
            w.Add(new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                new VariableDeclarator(mark, imports.RuntimeCall(RuntimeOp.MemoryMark)))));
            w.Add(new TryStatement(Block([.. body.Items]), null, Block(
                new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.MemoryRelease, mark)))));
        }
        if (iterator)
            w.Add(new ReturnStatement(RenderIterator(ir, imports, body, function.Suspension == StateMachineKind.AsyncIterator)));
        else if (nativeAsync)
            RecordRecoveredMachine(ir, imports);

        var result = BodyOf(w.Items);
        // A lifted local function can change both JS name and arity. Report
        // the actual body with its metadata identity before printing.
        if (MethodEvents.IsEnabled("MethodBody"))
            MethodEvents.Write("MethodBody", (imports.Frontend.Translations[^1], result));
        return result;
    }

    private static Expression RenderIterator(IrMethod ir, ModuleScope imports, StatementBuilder body, bool asynchronous)
    {
        var reusable = SuspensionShape.Classify(ir.ReturnType).Reusable;
        // A new parameter environment on each call prevents interleaved
        // cursors sharing a parameter mutated by the generator.
        var parameters = reusable
            ? NodeList.From(ir.Parameters.Select(static p => (Node)new Identifier(p.Name)).ToArray())
            : NodeList.Empty<Node>();
        var generator = new FunctionExpression(null, parameters, BodyOf(body.Items), generator: true, async: asynchronous);
        Expression cursor = Invoke(generator, reusable
            ? ir.Parameters.Select(static p => (Expression)new Identifier(p.Name)).ToArray() : []);
        if (reusable)
        {
            var key = Member(new Identifier("Symbol"), asynchronous ? "asyncIterator" : "iterator");
            var factory = new ArrowFunctionExpression(NodeList.Empty<Node>(), cursor, expression: true, async: false);
            cursor = new ObjectExpression(NodeList.From<Node>(new ObjectProperty(PropertyKind.Init, key,
                factory, computed: true, shorthand: false, method: false)));
            if (asynchronous && imports.Frontend.HasManagedCaller(ir))
            {
                Expression Slot(string name) => Literal(MethodDispatch.AsyncSlot(ir.Context!, ir.ReturnType.Args[0], name));
                cursor = imports.RuntimeCall(RuntimeOp.AsyncIterable, cursor, Slot("GetAsyncEnumerator"),
                    Slot("MoveNextAsync"), Slot("get_Current"), Slot("DisposeAsync"));
            }
        }
        return cursor;
    }

    // 只记录已成功恢复的状态机。模块级清理还须检查其他代码是否仍然引用该类型。
    private static void RecordRecoveredMachine(IrMethod ir, ModuleScope imports)
    {
        if (ir.Assembly is null) return;
        var metadata = ir.Assembly.Metadata;
        var definition = metadata.GetMethodDefinition(ir.MethodHandle);
        foreach (var handle in definition.GetCustomAttributes())
        {
            var attribute = metadata.GetCustomAttribute(handle);
            if (StateMachineAdoption.AttributeTypeName(metadata, attribute.Constructor) != StateMachineAdoption.AsyncAttribute)
                continue;
            var blob = metadata.GetBlobReader(attribute.Value);
            if (blob.RemainingBytes >= 3 && blob.ReadUInt16() == 1 && blob.ReadSerializedString() is { } nestedName &&
                ir.Assembly.FindNestedType(definition.GetDeclaringType(), nestedName[(nestedName.LastIndexOf('+') + 1)..]) is { } state)
                imports.RecoveredMachines.Add(TypePlan.InternalTypeJsName(ir.Assembly, state));
        }
    }
}
