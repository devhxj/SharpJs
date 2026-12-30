using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private const string FromObject = "$fromObject";
    private const string ToObject = "$toObject";

    private sealed partial class ModuleScope
    {
        private Expression ProjectStruct(Expression value, StructProjection.Layout layout, bool inbound, Expression? arrays)
        {
            var method = Member(new Identifier(TypeName(layout.ClassKey)), inbound ? FromObject : ToObject);
            return layout.TracksArrays ? Invoke(method, value, arrays ?? NewExpressionOf(Global("WeakMap"))) : Invoke(method, value);
        }
    }

    /// <summary>每个越过边界的闭合结构体共享一对转换。入站创建未执行用户 .ctor 的值存储，出站仅构造自有数据属性。</summary>
    /// <remarks>JS 提供的字段可能是带副作用的 getter，按声明顺序分别读取一次。私有字段不能暴露为
    /// JS 键，按闭合类型使用弱映射保存快照，避免同名键、冻结对象或另一类型的快照污染当前值。</remarks>
    private static void AddBoundaryMethods(List<Node> members, StructProjection.Layout layout,
        IEnumerable<StructProjection.Member> fields, ModuleScope imports)
    {
        var owner = imports.TypeName(layout.ClassKey);
        var type = new Identifier(owner);
        var source = new Identifier("$source");
        var result = new Identifier("$result");
        var arrays = layout.TracksArrays ? new Identifier("$arrays") : null;
        var read = new List<Statement>();
        var write = new List<Statement>();
        var values = new List<Node>();
        var state = Member(type, "$state");
        Expression initial = NewExpressionOf(owner);
        if (layout.HasPrivateState)
        {
            members.Add(FieldOf("$state", NewExpressionOf(Global("WeakMap")), isStatic: true));
            initial = new ConditionalExpression(Invoke(Member(state, "has"), source),
                Invoke(Member(type, "$copy"), Invoke(Member(state, "get"), source)), initial);
        }
        read.Add(Declare(initial));
        foreach (var member in fields)
        {
            bool simple = JsIdentifier.IsIdentifierName(member.Key) && member.Key != "__proto__";
            Expression key = simple ? new Identifier(member.Key) : Literal(member.Key);
            var value = new MemberExpression(source, key, computed: !simple, optional: false);
            read.Add(new NonSpecialExpressionStatement(Assign(Member(result, member.Storage),
                imports.WrapInboundExpr(value, member.Marshal, arrays) ?? value)));
            var exported = imports.WrapOutbound(Member(source, member.Storage), member.Marshal, arrays);
            values.Add(new ObjectProperty(PropertyKind.Init, key, exported, computed: !simple, shorthand: false, method: false));
        }
        read.Add(new ReturnStatement(result));
        var plain = new ObjectExpression(NodeList.From(values));
        if (layout.HasPrivateState)
        {
            write.Add(Declare(plain));
            write.Add(new NonSpecialExpressionStatement(Invoke(Member(state, "set"), result, Invoke(Member(type, "$copy"), source))));
            write.Add(new ReturnStatement(result));
        }
        else write.Add(new ReturnStatement(plain));

        string[] parameters = arrays == null ? [source.Name] : [source.Name, arrays.Name];
        members.Add(MethodOf(FromObject, parameters, BodyOf(read), isStatic: true));
        members.Add(MethodOf(ToObject, parameters, BodyOf(write), isStatic: true));

        VariableDeclaration Declare(Expression value) => new(VariableDeclarationKind.Const,
            NodeList.From(new VariableDeclarator(result, value)));
    }
}
