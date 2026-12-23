using System.Globalization;
using System.Numerics;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    // CIL constants stay CLR values until their expression is built here.
    private static Expression Constant(object? value) => value switch
    {
        null => Null(),
        string s => Literal(s),
        bool b => ExprBoolean(b),
        char c => Literal(c.ToString()),
        sbyte or byte or short or ushort => Integer(Convert.ToInt32(value, CultureInfo.InvariantCulture)),
        int i => Integer(i),
        uint u => FloatingPoint(u),
        long l => BigIntegerValue(l),
        ulong u => BigIntegerValue(u),
        BigInteger n => BigIntegerValue(n),
        float f => MathMethod("fround", FloatingPoint(f)),
        double d => FloatingPoint(d),
        _ => throw new InvalidOperationException($"Unsupported constant type {value.GetType()}"),
    };

    private static Expression FloatingPoint(double value)
    {
        if (double.IsNaN(value)) return new Identifier("NaN");
        var magnitude = Math.Abs(value);
        Expression result = double.IsInfinity(magnitude)
            ? new Identifier("Infinity")
            : new NumericLiteral(magnitude, magnitude.ToString("R", CultureInfo.InvariantCulture));
        return double.IsNegative(value) ? Unary(Operator.UnaryNegation, result) : result;
    }

    private static Expression BigIntegerValue(BigInteger value)
    {
        var magnitude = BigInteger.Abs(value);
        var literal = new BigIntLiteral(magnitude, magnitude.ToString(CultureInfo.InvariantCulture) + "n");
        return value.Sign < 0 ? Unary(Operator.UnaryNegation, literal) : literal;
    }

    private static Identifier Slot(int index) => new("s" + index.ToString(CultureInfo.InvariantCulture));

    internal static StringLiteral Literal(string text) => new(text, JsQuote(text));

    private static Expression Integer(int value) => FloatingPoint(value);

    private static BooleanLiteral ExprBoolean(bool value) => new(value, value ? "true" : "false");

    private static NullLiteral Null() => new("null");

    private static MemberExpression Member(Expression receiver, string name) =>
        new(receiver, new Identifier(name), computed: false, optional: false);

    private static Expression ReferenceTargetExpression(IrReferenceTarget target) => target switch
    {
        IrNamedReferenceTarget named => new Identifier(named.Name),
        IrMemberReferenceTarget member => Member(new Identifier(member.ReceiverName), member.MemberName),
        _ => throw new InvalidOperationException($"Unknown reference target {target.GetType().Name}"),
    };

    private static CallExpression Invoke(Expression callee, params Expression[] arguments) =>
        new(callee, NodeList.From(arguments), optional: false);

    private static CallExpression Helper(string name, params Expression[] arguments) =>
        Invoke(new Identifier(name), arguments);

    private static CallExpression BigIntMethod(string name, params Expression[] arguments) =>
        Invoke(Member(new Identifier("BigInt"), name), arguments);

    private static CallExpression NumberCall(Expression argument) =>
        Invoke(new Identifier("Number"), argument);

    private static CallExpression MathMethod(string name, params Expression[] arguments) =>
        Invoke(Member(new Identifier("Math"), name), arguments);


    /// <summary>Accumulates AST statements in emission order; no JavaScript text is concatenated here.</summary>
    private sealed class StatementBuilder
    {
        public List<Statement> Items { get; } = [];
        public Metadata.SourcePosition? Origin { get; set; }

        public void Add(Statement statement)
        {
            if (Origin is not null) statement.UserData = Origin;
            Items.Add(statement);
        }

        public void Result(int? slot, Expression value)
        {
            if (slot is int index) value = new AssignmentExpression(Operator.Assignment, Slot(index), value);
            Add(new NonSpecialExpressionStatement(value));
        }

        // Only fold an immediately returned, unobservable stack temporary. Keep calls,
        // property reads, conversions and exception dispatch in their original statements.
        public Expression ReturnValue(int slot)
        {
            var target = Slot(slot);
            if (Items.LastOrDefault() is NonSpecialExpressionStatement
                {
                    Expression: AssignmentExpression
                    {
                        Operator: Operator.Assignment, Left: Identifier left,
                        Right: Identifier or Acornima.Ast.Literal or ThisExpression
                    } assignment
                } statement && left.Name == target.Name)
            {
                Items.RemoveAt(Items.Count - 1);
                Origin = statement.UserData as Metadata.SourcePosition ?? Origin;
                return assignment.Right;
            }
            return target;
        }
    }

    private static Expression NewExpressionOf(string callee) => new NewExpression(new Identifier(callee), NodeList.Empty<Expression>());

    private static Statement ExportDeclaration(Declaration declaration) =>
        new ExportNamedDeclaration(declaration, NodeList.Empty<ExportSpecifier>(), null, NodeList.Empty<ImportAttribute>());

    /// <summary>Builds the default initializer for a typed slot/local/field directly as an AST node.</summary>
    private static Expression DefaultValue(MarshalSpec spec) => spec.Kind switch
    {
        ValueKind.Void => new Identifier("undefined"),
        ValueKind.Boolean => ExprBoolean(false),
        ValueKind.Int32 or ValueKind.UInt32 or ValueKind.Char or ValueKind.Float32 or ValueKind.Float64 => Integer(0),
        ValueKind.Int64 or ValueKind.UInt64 or ValueKind.NativeInt or ValueKind.NativeUInt => BigIntegerValue(0),
        _ => Null(),
    };

    /// <summary>
    /// Boundary wrappers run once at the exported entry point. Later internal calls receive the
    /// already-unwrapped representation, so the entry wrapper is recorded on the method.
    /// </summary>
    private static Expression WrapInboundExpr(Expression value, MarshalSpec spec) => spec.Kind switch
    {
        // Internal callers already hold the UTF-16 code unit, while boundary callers pass a 1-char string.
        // Making the unwrap idempotent lets exported methods be called from inside the same module.
        ValueKind.Char => new ConditionalExpression(
            Binary(Operator.StrictEquality, Unary(Operator.TypeOf, value), Literal("string")),
            Invoke(Member(value, "charCodeAt"), Integer(0)),
            value),
        ValueKind.Int32 or ValueKind.UInt32 => Binary(Operator.BitwiseOr, value, Integer(0)),
        ValueKind.Int64 or ValueKind.NativeInt or ValueKind.UInt64 or ValueKind.NativeUInt => BigIntAsIntN(64, value),
        ValueKind.Float32 => MathMethod("fround", value),
        _ => value,
    };

    /// <summary>Only external binding assets enter through the module parser.</summary>
    private static List<Statement>? ParseJsAsset(BindingEntry binding, List<Diagnostics.Diagnostic> diagnostics)
    {
        var name = binding.OriginalRuntimeExport ?? binding.RuntimeExport;
        try
        {
            var program = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 })
                .ParseModule(binding.RuntimeCode, name);
            var statements = new List<Statement>();
            var found = false;
            foreach (var node in program.Body)
            {
                if (node is ExportNamedDeclaration { Declaration: FunctionDeclaration { Id: { } id } fn } && id.Name == name)
                {
                    found = true;
                    if (binding.RuntimeExport != name)
                    {
                        // Preserve local references, including recursion and shadowed parameters.
                        statements.Add(fn);
                        var alias = new ExportSpecifier(id, new Identifier(binding.RuntimeExport));
                        statements.Add(new ExportNamedDeclaration(null, NodeList.From(alias), null, NodeList.Empty<ImportAttribute>()));
                        continue;
                    }
                }
                statements.Add(node);
            }
            if (found) return statements;
            diagnostics.Add(new(Diagnostics.DiagnosticIds.UnmappedApi, Diagnostics.DiagnosticSeverity.Error,
                $"外部绑定缺少导出函数 '{name}'。"));
        }
        catch (ParseErrorException exception)
        {
            diagnostics.Add(new(Diagnostics.DiagnosticIds.UnmappedApi, Diagnostics.DiagnosticSeverity.Error,
                $"外部绑定 '{name}' 的 ES2022 模块无效：{exception.Message}"));
        }
        return null;
    }

    private static FunctionDeclaration FunctionOf(string name, IEnumerable<string> parameters, FunctionBody body, bool isStatic = false)
        => new(new Identifier(name), NodeList.From(parameters.Select(static p => (Node)new Identifier(p)).ToArray()), body, generator: false, async: false);

    private static FunctionBody BodyOf(IEnumerable<Statement> statements) =>
        new(NodeList.From(statements.ToArray()), strict: false);

    private static MethodDefinition MethodOf(string name, IEnumerable<string> parameters, FunctionBody body, bool isStatic) =>
        new(PropertyKind.Method,
            new Identifier(name),
            new FunctionExpression(null,
                NodeList.From(parameters.Select(static p => (Node)new Identifier(p)).ToArray()),
                body, generator: false, async: false),
            computed: false,
            isStatic,
            NodeList.Empty<Decorator>());

    private static PropertyDefinition FieldOf(string name, Expression value, bool isStatic) =>
        new(new Identifier(name), value, computed: false, isStatic, NodeList.Empty<Decorator>());

    private static ClassDeclaration ClassOf(string name, string? baseName, IEnumerable<Node> members) =>
        new(new Identifier(name),
            baseName is null ? null : new Identifier(baseName),
            new ClassBody(NodeList.From(members.ToArray())),
            NodeList.Empty<Decorator>());

    private static AssignmentExpression Assign(Expression target, Expression value) =>
        new(Operator.Assignment, target, value);

    private static NonLogicalBinaryExpression Binary(Operator op, Expression left, Expression right) =>
        new(op, left, right);

    private static LogicalExpression Logical(Operator op, Expression left, Expression right) =>
        new(op, left, right);

    private static NonUpdateUnaryExpression Unary(Operator op, Expression argument) =>
        new(op, argument);

    // Comparison instructions produce an i4 on the CIL stack. At a Boolean boundary
    // the comparison itself is sufficient, including for NaN and unordered tests.
    private static Expression BooleanValue(Expression value) => value switch
    {
        BooleanLiteral => value,
        NumericLiteral { Value: 0 } => ExprBoolean(false),
        NumericLiteral { Value: 1 } => ExprBoolean(true),
        ConditionalExpression { Consequent: NumericLiteral { Value: 1 }, Alternate: NumericLiteral { Value: 0 },
            Test: BinaryExpression { Operator: Operator.StrictEquality or Operator.StrictInequality or
                Operator.GreaterThan or Operator.LessThan or Operator.GreaterThanOrEqual or Operator.LessThanOrEqual }
                or UnaryExpression { Operator: Operator.LogicalNot } } comparison => comparison.Test,
        _ => Unary(Operator.LogicalNot, Unary(Operator.LogicalNot, value))
    };

    private static Expression WrapOutbound(Expression value, MarshalSpec spec) => spec.Kind switch
    {
        ValueKind.Boolean => BooleanValue(value),
        ValueKind.Char => Invoke(Member(new Identifier("String"), "fromCharCode"), value),
        ValueKind.UInt32 => Binary(Operator.UnsignedRightShift, value, Integer(0)),
        ValueKind.UInt64 or ValueKind.NativeUInt => BigIntMethod("asUintN", Integer(64), value),
        ValueKind.Float32 => MathMethod("fround", value),
        _ => value,
    };

    private static Expression CoerceForField(Expression value, MarshalSpec spec) => spec.Kind switch
    {
        ValueKind.Boolean => BooleanValue(value),
        ValueKind.Int32 or ValueKind.UInt32 => Binary(Operator.BitwiseOr, value, Integer(0)),
        ValueKind.Int64 or ValueKind.NativeInt or ValueKind.UInt64 or ValueKind.NativeUInt =>
            BigIntMethod("asIntN", Integer(64), value),
        ValueKind.Float32 => MathMethod("fround", value),
        _ => value,
    };

    private static void WriteImport(ModuleDocument.Builder output, string specifier, IEnumerable<ImportDeclarationSpecifier> bindings)
    {
        var declaration = new ImportDeclaration(NodeList.From(bindings), Literal(specifier), NodeList.Empty<ImportAttribute>());
        output.Add(declaration);
    }


    private static void WriteImport(ModuleDocument.Builder output, string specifier, IEnumerable<string> names) =>
        WriteImport(output, specifier, names.Select(static name => new ImportSpecifier(new Identifier(name))));

    private static Expression RenderCall(IrCall call, ModuleScope imports, Expression[]? arguments = null)
    {
        var args = arguments ?? call.ArgSlots.Select(static slot => (Expression)Slot(slot)).ToArray();
        Expression value = call.Target switch
        {
            IrBoundCallTarget b => Helper(imports.ModuleMember(b.Binding.SelfHosted is null
                ? imports.Outputs.Runtime : imports.Outputs.Bindings, b.Binding.RuntimeExport), args),
            IrInlineCallTarget i => i.Template.Expand(args),
            IrHostCallTarget host => HostCall(host.Member, args),
            IrModuleCallTarget m => Helper(imports.ModuleMember(m.FromModulePath, m.JsName), args),
            IrInternalStaticCallTarget s => Invoke(Member(new Identifier(s.TypeJsName), s.MethodJsName), args),
            IrInstanceCallTarget i => InstanceCall(i, args, imports),
            _ => throw new InvalidOperationException($"Unknown call target {call.Target.GetType().Name}"),
        };
        return value;
    }

    private static Expression HostCall(HostMember target, Expression[] args)
    {
        for (var i = args.Length - target.OptionalCount; i < args.Length; i++)
            args[i] = Logical(Operator.NullishCoalescing, args[i], Unary(Operator.Void, Integer(0)));
        if (target.SpreadLast) args[^1] = new SpreadElement(args[^1]);
        var owner = target.Global is { } name ? new Identifier(name) : args[0];
        if (target.Operation == HostOperation.Construct)
            return new NewExpression(owner, NodeList.From(args));
        var member = target.IsComputed
            ? new MemberExpression(owner, args[1], computed: true, optional: false)
            : target.Name.StartsWith("@@", StringComparison.Ordinal)
                ? new MemberExpression(owner, Member(new Identifier("Symbol"), target.Name[2..]), computed: true, optional: false)
                : Member(owner, target.Name);
        return target.Operation switch
        {
            HostOperation.Read => member,
            HostOperation.Write => Assign(member, args[^1]),
            HostOperation.Invoke => Invoke(member, target.Global is null ? args[1..] : args),
            _ => throw new InvalidOperationException(),
        };
    }

    private static Expression InstanceCall(IrInstanceCallTarget target, Expression[] args, ModuleScope imports)
    {
        var receiver = target.ReceiverIsByRef ? Invoke(Member(args[0], "get")) : args[0];
        if (target.ConstrainedNeedsBox)
            receiver = imports.RuntimeCall(RuntimeOp.Box, Literal(target.ConstrainedTypeTag!), receiver, new BooleanLiteral(true, "true"));
        else if (!target.IsVirtual)
        {
            args[0] = receiver;
            return Invoke(PrototypeCall(target.DeclaringTypeJsName, target.MethodJsName), args);
        }
        else if (!target.ReceiverIsValueType)
            receiver = imports.RuntimeCall(RuntimeOp.NullCheck, receiver);
        return Invoke(Member(receiver, target.MethodJsName), args[1..]);
    }

    private static MemberExpression PrototypeCall(string type, string method) =>
        Member(Member(Member(new Identifier(type), "prototype"), method), "call");

    private static Expression FunctionPointer(IrLoadFunction method, ModuleScope imports)
    {
        var receiver = new Identifier("$t");
        var args = new Identifier("$a");
        var spread = new SpreadElement(args);
        var name = method.MethodJsName;
        var body = method.InternalTypeJsName switch
        {
            null => Helper(imports.ModuleMember(method.FromModulePath, name), spread),
            var type when !method.IsInstance => Invoke(Member(new Identifier(type), name), spread),
            _ when method.IsVirtual => Invoke(Member(imports.RuntimeCall(RuntimeOp.NullCheck, receiver), name), spread),
            var type => Invoke(PrototypeCall(type, name), receiver, spread),
        };
        var fn = new ArrowFunctionExpression(NodeList.From<Node>(receiver, new RestElement(args)), body, expression: true, async: false);
        return new ObjectExpression(NodeList.From<Node>(
            new ObjectProperty(PropertyKind.Init, new Identifier("fn"), fn, computed: false, shorthand: false, method: false),
            new ObjectProperty(PropertyKind.Init, new Identifier("key"), Literal(method.MethodKey), computed: false, shorthand: false, method: false)));
    }
}
