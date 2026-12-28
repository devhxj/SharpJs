using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>按依赖顺序构造用户入口、生产模块和共享类型的 ESTree。</summary>
    private static ModuleDocument BuildModule(ModuleEmitPlan plan, SortedSet<string>? requiredExports)
    {
        var output = new ModuleDocument.Builder();
        var exportedSymbols = new HashSet<string>(StringComparer.Ordinal);
        void AddMember(Declaration member, string name, bool exported)
        {
            if (exported) exportedSymbols.Add(name);
            output.Add(exported ? ExportDeclaration(member) : member);
        }

        var referenced = plan.Imports.LocalReferences.Count == 0 ? requiredExports :
            new SortedSet<string>((requiredExports ?? []).Concat(plan.Imports.LocalReferences), StringComparer.Ordinal);
        var nested = Ir.ILAst.LocalFunctions.Analyze(plan.Methods, plan.Cctor, referenced,
            name => plan.Imports.Reserved(name) || plan.Imports.ReferencedTypes.Contains(name), plan.Imports.Frontend.Inspect);
        plan.Imports.NestedFunctions = nested;
        foreach (var name in nested.Names.Values) plan.Imports.Reserve(name);
        var hasImports = plan.Imports.WriteImports(output);
        if (hasImports) output.BlankLine();

        // 内部类的 eager static 块可以读取同一模块的字段。先建立无需构造器的存储，
        // 依赖类声明的值类型字段则必须放在 class 之后。
        var earlyFields = plan.Classes.Count != 0 && plan.CctorFieldReads.Remove(plan.ModulePath);
        if (earlyFields)
            foreach (var field in plan.Fields.Where(f => f.StructTypeJs == null)) AddField(field);
        foreach (var statement in plan.Classes)
        {
            output.Add(statement);
            output.BlankLine();
        }

        foreach (var field in plan.Fields)
            if (!earlyFields || field.StructTypeJs != null) AddField(field);

        void AddField(FieldPlan field)
        {
            Expression init = field.Literal ?? (field.StructTypeJs is { } stj
                ? NewExpressionOf(stj)
                : plan.Imports.Initializer(field.Type, field.Marshal));
            if (field.Marshal.TextEnum != null && field.Literal != null)
                init = ProjectEnum(field.Literal, field.Marshal, inbound: false);
            var declaration = new VariableDeclaration(
                field.IsLiteral ? VariableDeclarationKind.Const : VariableDeclarationKind.Let,
                NodeList.From(new[] { new VariableDeclarator(new Identifier(field.JsName), init) }));
            AddMember(declaration, field.JsName, plan.IsEntry && field.IsPublic);

            // 导入方可请求非公开 setter。保留其局部声明，统一在末尾导出，避免改变公开声明。
            var setterName = field.SetterName;
            var publicSetter = plan.IsEntry && field.IsPublic && field.Writable;
            if (publicSetter || referenced?.Contains(setterName) == true)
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
            var body = RenderIrBody(ir, plan.Imports, isExport && plan.IsEntry, out var nativeAsync);
            var function = FunctionOf(ir.JsName, ir.Parameters.Select(static p => p.Name), body, nativeAsync);
            if (i > 0 && !plan.IsEntry) output.BlankLine();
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

        plan.Imports.WriteEnumTables(output);
        return output.Build(plan.ModulePath, plan.CctorFieldReads, plan.HasTopLevelAwait);
    }
}
