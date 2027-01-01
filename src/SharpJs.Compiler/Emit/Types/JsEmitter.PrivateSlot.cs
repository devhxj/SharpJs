using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>为每个自举身份槽创建单独的私有名。只有这个类的构造器和读取方法能引用同一词法私有名。</summary>
    /// <remarks>ES2022 派生类在 super 返回的对象上建立私有字段。基类只交还传入的对象，
    /// 不调用宿主构造器、不改原型、不增加公开属性。调用方保证只对每个新对象初始化一次。</remarks>
    private static PropertyDefinition PrivateSlotKey()
    {
        var owner = new Identifier("owner");
        var field = new PrivateIdentifier("data");
        var passThrough = MethodOf("constructor", ["owner"], BodyOf([new ReturnStatement(owner)]),
            isStatic: false, PropertyKind.Constructor);
        var parent = new ClassExpression(null, null, new ClassBody(NodeList.From<Node>(passThrough)), NodeList.Empty<Decorator>());
        var storage = new PropertyDefinition(field, null, computed: false, isStatic: false, NodeList.Empty<Decorator>());
        MemberExpression Access(Expression value) => new(value, field, computed: false, optional: false);
        var initialize = MethodOf("constructor", ["owner", "data"], BodyOf([
            new NonSpecialExpressionStatement(Invoke(new Super(), owner)),
            new NonSpecialExpressionStatement(Assign(Access(new ThisExpression()), new Identifier("data")))
        ]), isStatic: false, PropertyKind.Constructor);
        var read = MethodOf("get", ["owner"], BodyOf([
            new ReturnStatement(Conditional(Binary(Operator.In, field, owner), Access(owner), Null()))
        ]), isStatic: true);
        var key = new ClassExpression(null, parent, new ClassBody(NodeList.From<Node>(storage, initialize, read)), NodeList.Empty<Decorator>());
        return FieldOf(IPrivateSlot.Key, key, isStatic: false);
    }
}
