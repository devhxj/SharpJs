using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>回调可能延迟执行或被缓存。立即捕获函数值，空委托原样交给自举方法处理参数验证。</summary>
    private static Expression ImportedCallback(ModuleScope imports, Expression callback, WebSignature signature)
    {
        if (callback is NullLiteral) return callback;
        var function = new Identifier("$fn");
        var names = signature.Parameters.Select((_, i) => new Identifier("$p" + i)).ToArray();
        Expression[] args = [.. names];
        WrapCallArguments(imports, args, signature);
        var result = UnwrapCallResult(imports, Invoke(function, args), signature);
        var wrapper = new ArrowFunctionExpression(NodeList.From<Node>(names), result, true, false);
        var captured = new ConditionalExpression(NullishTest(function), function, wrapper);
        return Invoke(new ArrowFunctionExpression(NodeList.From<Node>(function), captured, true, false), callback);
    }

    /// <summary>委托函数采用其 Invoke 签名的 JS 边界表示。CIL 调用在调用点恢复托管表示。</summary>
    /// <remarks>适配发生在独立的委托构造点，调用列表继续保存相同的目标和方法身份。
    /// 原始指针先捕获一次，闭合实例和绑定首参都由原始方法参数数目决定，不能根据目标是否为空推断。</remarks>
    private static Expression AdaptDelegate(ModuleScope imports, Expression callback, Expression methodArity, WebSignature signature)
    {
        var function = new Identifier("$fn");
        var arity = new Identifier("$arity");
        var args = new Identifier("$args");
        var statements = new List<Statement>();
        for (int i = 0; i < signature.Parameters.Length; i++)
        {
            var spec = signature.Parameters[i];
            if (!spec.NeedsInbound) continue;
            Expression index = Binary(Operator.Addition,
                Binary(Operator.Subtraction, arity, Integer(signature.Parameters.Length)), Integer(i));
            var item = new MemberExpression(args, index, computed: true, optional: false);
            if (imports.WrapInboundExpr(item, spec) is { } converted)
                statements.Add(new NonSpecialExpressionStatement(Assign(item, converted)));
        }
        var invoke = Invoke(function, new SpreadElement(args));
        statements.Add(signature.Result.Kind == ValueKind.Void
            ? new NonSpecialExpressionStatement(invoke)
            : new ReturnStatement(imports.WrapOutbound(invoke, signature.Result)));
        var adapted = new ArrowFunctionExpression(NodeList.From<Node>(new RestElement(args)),
            BodyOf(statements), false, false);
        var capture = new ArrowFunctionExpression(NodeList.From<Node>(function, arity), adapted, true, false);
        return Invoke(capture, callback, methodArity);
    }
}
