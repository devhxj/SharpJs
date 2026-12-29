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
            name => plan.Imports.Reserved(name) || plan.Imports.ReferencedTypes.Contains(name), plan.Imports.Frontend.Session.Inspect);
        plan.Imports.NestedFunctions = nested;
        foreach (var name in nested.Names.Values) plan.Imports.Reserve(name);
        var hasImports = plan.Imports.WriteImports(output);
        if (hasImports) output.BlankLine();

        // 类体不能提前读取尚未声明的类。先建立所有布局，再构造默认值，最后执行提前初始化的 .cctor。
        // 同模块内的静态读取已经有对应的存储，只把跨模块读边交给依赖图。
        plan.CctorFieldReads.Remove(plan.ModulePath);
        foreach (var statement in plan.Classes)
        {
            output.Add(statement);
            output.BlankLine();
        }

        foreach (var statement in plan.StaticDefaults) output.Add(statement);
        foreach (var field in plan.Fields) AddField(field);
        foreach (var statement in plan.TypeInitializers) output.Add(statement);

        void AddField(FieldPlan field)
        {
            Expression init = field.Literal ?? plan.Imports.Initializer(field.Type, field.Marshal);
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
                    ? plan.Imports.RuntimeCall(RuntimeOp.CopyValue, new Identifier("$v"), new Identifier(field.JsName))
                    : CoerceForField(new Identifier("$v"), field.Marshal);
                var body = BodyOf([new NonSpecialExpressionStatement(Assign(new Identifier(field.JsName), assigned))]);
                var setter = FunctionOf(setterName, ["$v"], body);
                AddMember(setter, setterName, publicSetter);
            }
        }

        var hasBody = plan.Fields.Count > 0 || plan.Cctor is not null || plan.HasTopLevelAwait ||
            plan.StaticDefaults.Count != 0 || plan.TypeInitializers.Count != 0;
        if (plan.Cctor is { } cctor)
            output.Add(InvokeInitializer(RenderIrBody(cctor, plan.Imports, isExport: false), plan.HasTopLevelAwait));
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
            AddMember(function, ir.JsName, isExport || !plan.IsEntry && requiredExports?.Contains(ir.JsName) == true);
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

        plan.Imports.WriteArrayFactories(output);
        plan.Imports.WriteEnumTables(output);
        return output.Build(plan.ModulePath, plan.CctorFieldReads, plan.HasTopLevelAwait);
    }
}
