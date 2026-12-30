using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class ModuleScope
    {
        private Dictionary<(Metadata.LoadedAssembly, System.Reflection.Metadata.TypeDefinitionHandle, string),
            (string Name, IrBuilder.EnumDescriptor Table)>? _enumTables;

        /// <summary>按最终使用方分配常量。模块方法与内部类可能来自不同的绑定作用域。</summary>
        public Identifier EnumTable(IrBuilder.EnumDescriptor table)
        {
            _enumTables ??= [];
            var key = (table.Assembly, table.Definition, table.Tag);
            if (_enumTables.TryGetValue(key, out var existing)) return new Identifier(existing.Name);
            var name = ReserveDeclaration("$enum$" + JsNaming.EscapeIdentifier(table.Tag));
            _enumTables.Add(key, (name, table));
            return new Identifier(name);
        }

        // 名字和掩码在同一索引。直接发射 BigInt，避免每次格式化都拆分文本或经过 Number。
        public void WriteEnumTables(ModuleDocument.Builder output)
        {
            if (_enumTables == null) return;
            var format = OperationMember(RuntimeOp.EnumToString);
            output.InsertConstants(_enumTables.Values.Select(pair =>
            {
                var table = pair.Table;
                var data = new ObjectExpression(NodeList.From<Node>(
                    Property("type", Literal(table.Tag)), Property("width", Integer(table.Width)),
                    Property("unsigned", ExprBoolean(table.Unsigned)), Property("flags", ExprBoolean(table.Flags)),
                    Property("names", new ArrayExpression(NodeList.From<Expression?>(table.Entries.Select(e => Literal(e.Name))))),
                    Property("values", new ArrayExpression(NodeList.From<Expression?>(table.Entries.Select(e => BigIntegerValue(e.Bits))))),
                    Property("format", new Identifier(format))));
                return new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                    new VariableDeclarator(new Identifier(pair.Name), data)));
            }));

            static ObjectProperty Property(string name, Expression value) =>
                new(PropertyKind.Init, new Identifier(name), value, computed: false, shorthand: false, method: false);
        }
    }

    /// <summary>常量直接发射字面量。动态值只读取一次，保留 null 和已在托管域中的参数。</summary>
    private static Expression ProjectEnum(Expression value, MarshalSpec spec, bool inbound)
    {
        if (value is NullLiteral) return value;
        var input = new Identifier("$v");
        var entries = spec.TextEnum!.Values;
        if (!inbound && value is NumericLiteral number)
            foreach (var entry in entries)
                if (Convert.ToDouble(entry.Number) == number.Value) return Literal(entry.Text);
        if (inbound && value is StringLiteral text)
            foreach (var entry in entries)
                if (entry.Text == text.Value) return Constant(entry.Number);

        // 计算键避免 "__proto__" 改变原型。重复数值按声明顺序选取首个拼写。
        var properties = new List<Node>
        {
            new ObjectProperty(PropertyKind.Init, new Identifier("__proto__"), Null(), computed: false, shorthand: false, method: false)
        };
        var seen = new HashSet<object>();
        foreach (var (numeric, token) in entries)
        {
            if (!seen.Add(inbound ? token : numeric)) continue;
            var key = inbound ? (Expression)Literal(token) : Constant(numeric);
            var result = inbound ? Constant(numeric) : Literal(token);
            properties.Add(new ObjectProperty(PropertyKind.Init, key, result, computed: true, shorthand: false, method: false));
        }
        var table = new ObjectExpression(NodeList.From(properties));
        // 外部无符号元素须先恢复为与枚举表一致的有符号位型。
        var index = !inbound && spec.EnumStorage is ValueKind.UInt32 or ValueKind.UInt64
            ? CoerceNumericInput(input, spec.EnumStorage)! : input;
        var lookup = new MemberExpression(table, index, computed: true, optional: false);
        var expected = Binary(Operator.StrictEquality, Unary(Operator.TypeOf, input), Literal("string"));
        return Once(inbound ? new ConditionalExpression(expected, lookup, input) :
            new ConditionalExpression(Logical(Operator.LogicalOr, expected, NullishTest(input)), input, lookup));

        Expression Once(Expression body) =>
            Invoke(new ArrowFunctionExpression(NodeList.From<Node>(input), body, true, false), value);
    }
}
