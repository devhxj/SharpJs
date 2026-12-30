using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>外部脚本、TS 声明和具体实现共用同一组选择值。CIL 直接调用已绑定的实现。</summary>
    private sealed record OverloadGroup(string Name, IReadOnlyList<(string Selector, IrMethod Method)> Cases);

    private static IReadOnlyList<OverloadGroup> PlanOverloads(ModuleRecord module, List<(IrMethod Ir, bool IsExport)> methods)
    {
        var groups = module.Symbols.Overloads.GroupBy(pair => pair.Value.Name, StringComparer.Ordinal).ToArray();
        if (groups.Length == 0) return [];
        var exported = methods.Where(m => m.IsExport).ToDictionary(m => m.Ir.MethodHandle, m => m.Ir);
        return [.. groups
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => new OverloadGroup(g.Key, [.. g.Select(m =>
                (m.Value.SignatureHash!, exported[(MethodDefinitionHandle)m.Key]))]))];
    }

    /// <summary>签名哈希在首位，后续参数原样交给具体导出负责边界编组。JS number 无法区分 int 与 double。</summary>
    /// <remarks>参数个数只用于拒绝错误调用，不能兜底选择另一个实现。普通函数直接返回调用结果，
    /// 使同步异常、Promise 和迭代器身份均不经过额外包装。</remarks>
    private static FunctionDeclaration OverloadDispatcher(OverloadGroup group)
    {
        var hash = new Identifier("hash");
        var args = new Identifier("args");
        var cases = new List<SwitchCase>();
        foreach (var (selector, method) in group.Cases)
        {
            var valid = Binary(Operator.StrictEquality, Member(args, "length"), Integer(method.Parameters.Length));
            var call = Invoke(new Identifier(method.JsName), new SpreadElement(args));
            cases.Add(new SwitchCase(Literal(selector), NodeList.From<Statement>(
                new IfStatement(valid, new ReturnStatement(call), null), new BreakStatement(null))));
        }
        var error = new NewExpression(Member(Global("globalThis"), "TypeError"),
            NodeList.From<Expression>(Literal($"No matching overload for {group.Name}")));
        return new(new Identifier(group.Name), NodeList.From<Node>(hash, new RestElement(args)),
            BodyOf([new SwitchStatement(hash, NodeList.From(cases)), new ThrowStatement(error)]),
            generator: false, async: false);
    }
}
