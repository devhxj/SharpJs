using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>把单个结构化方法的控制流和存储操作写入 ESTree，跟踪已声明的局部变量。</summary>
    /// <remarks>首次赋值处声明的变量不能同时在方法入口初始化，否则会重复创建值类型默认值。</remarks>
    private sealed partial class MethodWriter(StructuredMethodIr function, ModuleScope imports, bool isExport)
    {
        public StructuredMethodIr Function => function;
        public Expression? ReturnedInput { get; init; }
        public MarshalSpec? YieldMarshal { get; init; }
        public bool NonNullThis { get; init; }
        public bool ProjectSource { get; init; }
        public bool NeedsMemoryScope { get; set; }
        private readonly HashSet<ILVariable> _declared = [];
        private readonly List<Identifier> activeHandlers = [];
        private readonly JsNameScope scope = new(imports.Reserved);
        private Dictionary<string, string>? synthetic;
        private Dictionary<ILVariable, List<Expression>>? addresses;
        private Dictionary<(ILVariable Receiver, string Field), string>? fieldAddresses;

        /// <summary>同一调用帧的 ldloca 和 ldarga 共享一个引用。只有实际传出地址时才生成闭包。</summary>
        /// <remarks>被直接解引用的操作在表达式降级时已消除。getter 和 setter 只捕获位置，
        /// 不提前读取可能尚未初始化的局部。递归调用和每个迭代器分别建立自己的单元。</remarks>
        public Expression FrameReference(ILVariable variable, Expression cell)
        {
            if (variable.AddressCount <= 1 && !variable.MayRepeatAddress) return cell;
            addresses ??= [];
            if (!addresses.TryGetValue(variable, out var uses)) addresses.Add(variable, uses = []);
            uses.Add(cell);
            return cell;
        }

        public void DeclareAddresses(StatementBuilder body, int start)
        {
            if (addresses == null) return;
            var cells = new List<VariableDeclarator>();
            var rewrite = new AddressUses();
            foreach (var (variable, uses) in addresses)
            {
                // 一部分取址已在直接成员访问中消除。单次传出仍保留在原来的求值位置。
                if (uses.Count == 1 && !variable.MayRepeatAddress) continue;
                var name = scope.AllocateNumbered(variable.Name + "$ref");
                cells.Add(new VariableDeclarator(new Identifier(name), uses[0]));
                foreach (var use in uses) rewrite.Names.Add(use, name);
            }
            if (cells.Count == 0) return;
            for (int i = start; i < body.Items.Count; i++)
                body.Items[i] = (Statement)rewrite.Visit(body.Items[i]);
            body.Items.Insert(start, new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(cells)));
        }

        // 按当前帧亲自生成的节点身份替换，嵌套函数中同名的变量与导入均不参与匹配。
        private sealed class AddressUses : AstRewriter
        {
            internal readonly Dictionary<Expression, string> Names = new(ReferenceEqualityComparer.Instance);
            public override object Visit(Node node)
            {
                if (node is Expression expression && Names.TryGetValue(expression, out var name))
                    return new Identifier(name) { UserData = node.UserData };
                var changed = (Node)base.Visit(node)!;
                if (changed != node) changed.UserData = node.UserData;
                return changed;
            }
        }

        /// <summary>按协议中的变量角色复用名称。声明与使用可能分别由控制流和表达式发射器产生。</summary>
        public Identifier Temporary(string role)
        {
            synthetic ??= new(StringComparer.Ordinal);
            if (!synthetic.TryGetValue(role, out var name))
                synthetic.Add(role, name = scope.AllocateNumbered(role));
            return new Identifier(name);
        }

        public JsNameScope ChildScope() => new(scope.Contains);
        private StructuredExpressionLowerer? _expressions;
        private StructuredExpressionLowerer Expressions => _expressions ??= new(function, imports, isExport, this);
        public FunctionBody ValueRegion(MethodStructurer.Flow body)
        {
            var statements = new StatementBuilder();
            RenderFlow(statements, body);
            return BodyOf(statements.Items);
        }
        private static Identifier Name(ILVariable variable) => new(variable.Name!);
        internal static VariableDeclaration Declare(ILVariable variable, Expression? value, bool constant = false) =>
            new(constant ? VariableDeclarationKind.Const : VariableDeclarationKind.Let,
                NodeList.From(new VariableDeclarator(Name(variable), value)));

        public void DeclareVariables(StatementBuilder output, IrMethod declaration)
        {
            var method = function.Method;
            foreach (var parameter in method.Parameters) scope.Reserve(parameter.Name);
            imports.NestedFunctions?.ReserveVisible(declaration, scope);
            var locals = function.Locals.Where(variable => variable.Index != function.CapturedLocal &&
                variable.LoadCount + variable.StoreCount + variable.AddressCount != 0);
            var variables = locals.Concat(function.Merges).Concat(function.Temporaries.AsEnumerable().Reverse());
            if (function.LambdaLocals != null) variables = function.LambdaLocals.Concat(variables);
            foreach (var (variable, name) in scope.DeclareNumbered(variables, static variable =>
                variable.Name is { } stem && JsIdentifier.CanBind(stem) ? stem : "value", "", 2))
                variable.Name = name;
            foreach (var variable in locals)
            {
                var local = method.Locals[variable.Index];
                if (variable.DeclareAtStore) continue;
                // 结构体 .ctor 可直接把局部存储当作 this，需先分配实例。其他表示在 ILSpy 证明
                // 首次读取前必有写入时，不执行无用的默认值工厂（例如 ValueTask<T>）。
                var initial = local.StructInitTypeKey is { } type ? NewExpressionOf(imports.TypeName(type))
                    : variable.UsesInitialValue == false ? null
                    : imports.Initializer(local.Type, local.Marshal);
                output.Add(Declare(variable, initial));
            }
            foreach (var variable in function.Merges.Concat(function.Temporaries.AsEnumerable().Reverse()))
            {
                if (!variable.DeclareAtStore && !variable.LambdaScoped) output.Add(Declare(variable, null));
            }
            foreach (var parameter in function.Parameters) DeclareFieldAddresses(output, parameter);
        }

        // 跟随声明放置引用，避免把循环内或分支内声明的接收者提升到方法入口。
        // 创建闭包不访问字段，空值检查仍留在原始 ldflda 位置。
        private void DeclareFieldAddresses(StatementBuilder output, ILVariable variable)
        {
            if (variable.RepeatedFields == null || imports.UsesWorkers) return;
            var cells = new List<VariableDeclarator>();
            foreach (var field in variable.RepeatedFields.Values)
            {
                var name = scope.AllocateNumbered(variable.Kind == VariableKind.Parameter &&
                    function.Method.IsInstance && variable.Index == 0
                    ? field.FieldJsName + "$ref" : variable.Name + "$" + field.FieldJsName);
                (fieldAddresses ??= []).Add((variable, field.FieldJsName), name);
                cells.Add(new VariableDeclarator(new Identifier(name), Expressions.DirectFieldReference(variable, field)));
            }
            output.Add(new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(cells)));
        }

        public string? FieldAddress(ILVariable receiver, string field) => fieldAddresses?.GetValueOrDefault((receiver, field));

        public void Operations(StatementBuilder output, ILBlock block)
        {
            foreach (var store in block.Statements)
            {
                output.Origin = store.Origin ?? store.Value.Origin;
                switch (store.Value)
                {
                    case Instruction { Operation: BoundCapture { Access: CaptureAccess.Declare } binding,
                        Children: [var initializer] }:
                        var kind = binding.ReadOnly ? VariableDeclarationKind.Const : VariableDeclarationKind.Let;
                        var initial = Expressions.StoredValue(Value(initializer), binding.Marshal, initializer);
                        output.Add(new VariableDeclaration(kind, NodeList.From(
                            new VariableDeclarator(new Identifier(binding.BindingName), initial))));
                        break;
                    case Instruction { Operation: BoundSuspend suspend } pause:
                        if (suspend.Kind == SuspensionPoint.Task)
                        {
                            AwaitTask(output, Value(pause.Children[0]), Value(pause.Children[1]));
                            break;
                        }
                        Suspend(output, suspend.Kind == SuspensionPoint.Yield ? YieldMarshal == null ? Value(pause.Children[0]) :
                            Expressions.LowerOutbound(pause.Children[0], YieldMarshal) : null);
                        break;
                    case Instruction { Operation: BoundThrow } t:
                        output.Add(new ThrowStatement(Value(t.Children[0])));
                        break;
                    case Instruction { Operation: BoundRethrow }:
                        output.Add(new ThrowStatement(Temporary(CaughtException)));
                        break;
                    default:
                        WriteStore(output, store);
                        break;
                }
            }
            output.Origin = block.Exit.Origin ?? block.Exit.Children.FirstOrDefault()?.Origin;
        }

        /// <summary>已完成的 Task 在原调用栈上继续执行。Promise 只负责唤醒，之后的 GetResult
        /// 统一处理拒绝、取消、嵌套任务和边界值。等待期间先摘除同步异常搜索链。</summary>
        private void AwaitTask(StatementBuilder output, Expression completed, Expression promise)
        {
            if (function.ManagedAsync)
            {
                var registration = new StatementBuilder();
                Suspend(registration, promise);
                output.Add(new IfStatement(Unary(Operator.LogicalNot, completed), Block([.. registration.Items]), null));
                return;
            }
            var wait = new NonSpecialExpressionStatement(new AwaitExpression(promise));
            // 即使拒绝也须在恢复处理器后由 GetResult 抛出托管异常，不能直接抛 JS 的 null 拒绝原因。
            var observe = new CatchClause(null, Block());
            var pending = activeHandlers.Count == 0
                ? Block(new TryStatement(Block(wait), observe, null))
                : Block(new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.HandlerLeave, activeHandlers[0])),
                    new TryStatement(Block(wait), observe, Block(new NonSpecialExpressionStatement(
                        imports.RuntimeCall(RuntimeOp.HandlerResume, activeHandlers[0], activeHandlers[^1])))));
            output.Add(new IfStatement(Unary(Operator.LogicalNot, completed), pending, null));
        }

        /// <summary>处理器链只描述同步调用栈。等待微任务或下一次 MoveNext 时，其他调用不能搜索到本次过滤器。</summary>
        private void Suspend(StatementBuilder output, Expression? item)
        {
            static Statement Pause(Expression? value) => new NonSpecialExpressionStatement(
                value == null ? new AwaitExpression(Integer(0)) : new YieldExpression(value, false));
            if (activeHandlers.Count == 0)
            {
                output.Add(Pause(item));
                return;
            }
            var first = activeHandlers[0];
            var leave = new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.HandlerLeave, first));
            var resume = new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.HandlerResume, first, activeHandlers[^1]));
            if (item == null)
            {
                // Task.Yield 的 await 0 必定正常恢复。会拒绝的 Promise 由 AwaitTask 接回。
                output.Add(leave);
                output.Add(Pause(null));
                output.Add(resume);
                return;
            }
            // yield 的实参在原作用域内求值。消费方调用 throw/return 时也要先还原处理器再展开清理。
            var value = Temporary("$yielded");
            output.Add(Block(new VariableDeclaration(VariableDeclarationKind.Const,
                NodeList.From(new VariableDeclarator(value, item))), leave,
                new TryStatement(Block(Pause(value)), null, Block(resume))));
        }

        private void WriteStore(StatementBuilder output, StLoc store)
        {
            if (store.Value is Instruction { Operation: BoundDebugBreak })
            {
                output.Add(new DebuggerStatement());
                return;
            }
            var value = Value(store.Value);
            if (store.Variable is not { } variable) output.Add(new NonSpecialExpressionStatement(value));
            else if (variable.DeclareAtStore && _declared.Add(variable))
            {
                output.Add(Declare(variable, value, variable.IsSingleDefinition));
                DeclareFieldAddresses(output, variable);
            }
            else output.Add(new NonSpecialExpressionStatement(Update(variable, store.Value, value)));
        }

        public void Return(StatementBuilder output, Transfer exit)
        {
            output.Add(new ReturnStatement(exit.Children.Length == 0 ? null : ReturnedValue(exit.Children[0])));
        }

        public Expression Value(ILInstruction instruction) => Expressions.Lower(instruction);

        private Expression ReturnedValue(ILInstruction expression)
        {
            if (function.ManagedAsync && function.Method.ReturnMarshal.Kind == ValueKind.Boolean)
                return Expressions.LowerBoolean(expression);
            if (!isExport) return Value(expression);
            if (ReturnedInput != null) return ReturnedInput;
            if (ProjectSource) return imports.RuntimeCall(RuntimeOp.ValueTaskPromise, Value(expression));
            if (function.Method.ReturnMarshal.Kind == ValueKind.Boolean) return Expressions.LowerBoolean(expression);
            if (function.Method.ReturnMarshal.Kind == ValueKind.Float32 && expression is Instruction
                { Operation: BoundBinary { Type: StackType.Float64, IsFloat32: true } or
                    BoundUnary { Type: StackType.Float64, IsFloat32: true, Op: IrUnaryOp.Neg } or BoundConv { RoundToSingle: true } })
                return Value(expression);
            if (function.Suspension != StateMachineKind.Async && function.Method.ReturnMarshal.ArrayElement is { } element)
                return imports.ExportArray(Value(expression), element);
            return Expressions.LowerOutbound(expression, function.Method.ReturnMarshal);
        }

    }
}
