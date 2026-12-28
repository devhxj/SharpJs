using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>把单个结构化方法的控制流和存储操作写入 ESTree，跟踪已声明的局部变量。</summary>
    /// <remarks>首次赋值处声明的变量不能同时在方法入口初始化，否则会重复创建值类型默认值。</remarks>
    private sealed partial class MethodWriter(StructuredMethodIr function, ModuleScope imports, bool isExport)
    {
        public StructuredMethodIr Function => function;
        public bool NonNullThis { get; init; }
        public bool NeedsMemoryScope { get; set; }
        private readonly HashSet<ILVariable> _declared = [];
        private StructuredExpressionLowerer? _expressions;
        private StructuredExpressionLowerer Expressions => _expressions ??= new(function, imports, isExport, this);
        public FunctionBody ValueRegion(MethodStructurer.Flow body)
        {
            var statements = new StatementBuilder();
            RenderFlow(statements, body);
            return BodyOf(statements.Items);
        }
        private static Identifier Name(ILVariable variable) => new(variable.Name!);
        private static VariableDeclaration Declare(ILVariable variable, Expression? value, bool constant = false) =>
            new(constant ? VariableDeclarationKind.Const : VariableDeclarationKind.Let,
                NodeList.From(new VariableDeclarator(Name(variable), value)));

        public void DeclareVariables(StatementBuilder output)
        {
            var method = function.Method;
            var used = new HashSet<string>(method.Parameters.Select(p => p.Name), StringComparer.Ordinal);
            if (imports.NestedFunctions != null)
                foreach (var capture in imports.NestedFunctions.Projections.Values)
                    used.UnionWith(capture.Captures.Values);
            string Allocate(ILVariable variable)
            {
                var stem = variable.Name!;
                if (!JsIdentifier.CanBindImport(stem) || stem.StartsWith('$') || stem is "s" or "l") stem = "value";
                var name = stem;
                for (var n = 2; imports.Reserved(name) || JsIdentifier.IsEmitterName(name) || !used.Add(name); n++) name = stem + n;
                return name;
            }
            foreach (var variable in function.Locals)
            {
                if (variable.Index == function.CapturedLocal) continue;
                var local = method.Locals[variable.Index];
                if (variable.LoadCount + variable.StoreCount + variable.AddressCount == 0 && !local.IsValueType &&
                    local.Marshal.Kind != ValueKind.Decimal) continue;
                variable.Name = Allocate(variable);
                if (variable.DeclareAtStore) continue;
                // 结构体 .ctor 可直接把局部存储当作 this，需先分配实例。其他表示在 ILSpy 证明
                // 首次读取前必有写入时，不执行无用的默认值工厂（例如 ValueTask<T>）。
                var initial = local.StructInitJsType is { } type ? NewExpressionOf(type)
                    : variable.UsesInitialValue == false ? null : imports.Initializer(local.Type, local.Marshal);
                output.Add(Declare(variable, initial));
            }
            foreach (var variable in function.Merges)
            {
                variable.Name = Allocate(variable);
                if (!variable.DeclareAtStore) output.Add(Declare(variable, null));
            }
            foreach (var variable in function.Temporaries.AsEnumerable().Reverse())
            {
                variable.Name = Allocate(variable);
                if (!variable.DeclareAtStore) output.Add(Declare(variable, null));
            }
        }

        public void Operations(StatementBuilder output, ILBlock block)
        {
            foreach (var store in block.Statements)
            {
                output.Origin = store.Origin ?? store.Value.Origin;
                switch (store.Value)
                {
                    case Instruction { Operation: BoundSuspend suspend } pause:
                        output.Add(new NonSpecialExpressionStatement(suspend.Yield
                            ? new YieldExpression(Value(pause.Children[0]), false)
                            : new AwaitExpression(Integer(0))));
                        break;
                    case Instruction { Operation: BoundThrow } t:
                        output.Add(new ThrowStatement(Value(t.Children[0])));
                        break;
                    case Instruction { Operation: BoundRethrow }:
                        output.Add(new ThrowStatement(new Identifier(CaughtException)));
                        break;
                    default:
                        WriteStore(output, store);
                        break;
                }
            }
            output.Origin = block.Exit.Origin ?? block.Exit.Children.FirstOrDefault()?.Origin;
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
            else if (variable.DeclareAtStore && _declared.Add(variable)) output.Add(Declare(variable, value, variable.IsSingleDefinition));
            else output.Add(new NonSpecialExpressionStatement(Update(variable, store.Value, value)));
        }

        public void Return(StatementBuilder output, Transfer exit)
        {
            output.Add(new ReturnStatement(exit.Children.Length == 0 ? null : ReturnedValue(exit.Children[0])));
        }

        public Expression Value(ILInstruction instruction) => Expressions.Lower(instruction);

        private Expression ReturnedValue(ILInstruction expression)
        {
            if (!isExport) return Value(expression);
            if (function.Method.ReturnMarshal.Kind == ValueKind.Boolean) return Expressions.LowerBoolean(expression);
            if (function.Method.ReturnMarshal.Kind == ValueKind.Float32 && expression is Instruction
                { Operation: BoundBinary { Type: StackType.Float64, IsFloat32: true } or
                    BoundUnary { Type: StackType.Float64, IsFloat32: true, Op: IrUnaryOp.Neg } or BoundConv { Kind: IrConvKind.R4 } })
                return Value(expression);
            return WrapOutbound(Value(expression), function.Method.ReturnMarshal);
        }

    }
}
