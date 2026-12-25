using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>按导入、字段、模块初始化、函数、跨模块补充导出的顺序构造用户模块。</summary>
    private static ModuleDocument BuildModule(ModuleEmitPlan plan, SortedSet<string>? requiredExports)
    {
        var output = new ModuleDocument.Builder();
        var exportedSymbols = new HashSet<string>(StringComparer.Ordinal);
        void AddMember(Declaration member, string name, bool exported)
        {
            if (exported) exportedSymbols.Add(name);
            output.Add(exported ? ExportDeclaration(member) : member);
        }

        var nested = Ir.ILAst.LocalFunctions.Analyze(plan.Methods, plan.Cctor, requiredExports,
            name => plan.Imports.Reserved(name) || plan.Imports.TypeImports.Contains(name), plan.Imports.Frontend.Inspect);
        plan.Imports.NestedFunctions = nested;
        foreach (var name in nested.Names.Values) plan.Imports.Reserve(name);
        var hasImports = plan.Imports.WriteImports(output);
        if (hasImports) output.BlankLine();

        foreach (var field in plan.Fields)
        {
            Expression init = field.Literal ?? (field.StructTypeJs is { } stj
                ? NewExpressionOf(stj)
                : plan.Imports.Initializer(field.Type, field.Marshal));
            var declaration = new VariableDeclaration(
                field.IsLiteral ? VariableDeclarationKind.Const : VariableDeclarationKind.Let,
                NodeList.From(new[] { new VariableDeclarator(new Identifier(field.JsName), init) }));
            AddMember(declaration, field.JsName, field.IsPublic);

            // 导入方可请求非公开 setter。保留其局部声明，统一在末尾导出，避免改变公开声明。
            var setterName = field.SetterName;
            var publicSetter = field.IsPublic && field.Writable;
            if (publicSetter || requiredExports?.Contains(setterName) == true)
            {
                Expression assigned = field.IsStruct
                    ? plan.Imports.RuntimeCall(RuntimeOp.CopyValue, new Identifier("$v"))
                    : CoerceForField(new Identifier("$v"), field.Marshal);
                var body = BodyOf([new NonSpecialExpressionStatement(Assign(new Identifier(field.JsName), assigned))]);
                var setter = FunctionOf(setterName, ["$v"], body);
                AddMember(setter, setterName, publicSetter);
            }
        }

        var hasBody = plan.Fields.Count > 0 || plan.Cctor is not null || plan.HasTopLevelAwait;
        if (hasImports && plan.Fields.Count == 0 && hasBody) output.BlankLine();
        if (plan.Cctor is { } cctor)
        {
            var arrow = new ArrowFunctionExpression(
                NodeList.Empty<Node>(),
                RenderIrBody(cctor, plan.Imports, isExport: false),
                expression: false,
                async: plan.HasTopLevelAwait);
            Expression call = Invoke(arrow);
            if (plan.HasTopLevelAwait) call = new AwaitExpression(call);
            output.Add(new NonSpecialExpressionStatement(call));
        }
        else if (plan.HasTopLevelAwait)
        {
            output.Add(new NonSpecialExpressionStatement(
                new AwaitExpression(Invoke(Member(new Identifier("Promise"), "resolve")))));
        }

        for (var i = 0; i < plan.Methods.Count; i++)
        {
            if (i == 0 && hasBody) output.BlankLine();
            var (ir, isExport) = plan.Methods[i];
            if (nested.Names.ContainsKey(ir.JsName) || nested.Forwarders.Contains(ir)) continue;
            var body = RenderIrBody(ir, plan.Imports, isExport, out var nativeAsync);
            var function = FunctionOf(ir.JsName, ir.Parameters.Select(static p => p.Name), body, nativeAsync);
            AddMember(function, ir.JsName, isExport);
        }

        if (requiredExports is not null)
        {
            var extras = requiredExports.Where(symbol => !exportedSymbols.Contains(symbol)).ToList();
            if (extras.Count > 0)
            {
                var specifiers = NodeList.From(extras.Select(static symbol => (ExportSpecifier)new ExportSpecifier(new Identifier(symbol))).ToArray());
                output.BlankLine();
                output.Add(new ExportNamedDeclaration(null, specifiers, null, NodeList.Empty<ImportAttribute>()));
            }
        }

        return output.Build(plan.ModulePath, plan.CctorFieldReads, plan.HasTopLevelAwait);
    }
}
