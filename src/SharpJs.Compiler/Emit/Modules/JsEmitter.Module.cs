using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>按依赖顺序构造用户入口、生产模块和共享类型的 ESTree。</summary>
    private static ModuleDocument BuildModule(ModuleEmitPlan plan, SortedSet<string>? requiredExports, Func<string> globalModule)
    {
        var output = new ModuleDocument.Builder();
        var exportedSymbols = new HashSet<string>(StringComparer.Ordinal);
        var specifiers = new List<ExportSpecifier>();
        void AddMember(Declaration member, string name, bool exported)
        {
            if (exported) exportedSymbols.Add(name);
            output.Add(exported ? ExportDeclaration(member) : member);
        }

        var nested = plan.Imports.NestedFunctions!;
        var hasImports = plan.Imports.WriteImports(output);
        if (hasImports) output.BlankLine();

        // 类体不能提前读取尚未声明的类。先建立所有布局，再构造默认值，最后执行提前初始化的 .cctor。
        foreach (var statement in plan.Classes)
        {
            output.Add(statement);
            output.BlankLine();
        }
        foreach (var statement in plan.StaticDefaults) output.Add(statement);
        foreach (var field in plan.Fields) AddField(field);
        var worker = plan.Imports.WorkerModule;
        void AddInitializer(Statement statement)
        {
            if (worker == null) output.Add(statement);
            else worker.Startup.Add(statement);
        }
        FunctionBody Initializer(IrMethod cctor)
        {
            var body = RenderIrBody(cctor, plan.Imports, false);
            var owner = cctor.OwnerModule!;
            return plan.IsEntry && plan.Imports.UsesWorkers
                ? plan.Imports.SharedInitializer(TypePlan.InternalTypeKey(owner.Assembly, owner.TypeHandle, []), body)
                : body;
        }
        // 所有构造器入口都必须在第一次调用之前就绪，递归访问另一个入口时允许看到已写入的字段。
        foreach (var cctor in plan.Initializers)
        {
            if (plan.Imports.InitializerEntry(cctor) is not { } entry) continue;
            var body = Once(entry, cctor.OwnerModule!.TypeName, Initializer(cctor), plan.Imports);
            var arrow = new ArrowFunctionExpression(NodeList.Empty<Node>(), body, expression: false, async: false);
            output.Add(new VariableDeclaration(VariableDeclarationKind.Let,
                NodeList.From(new VariableDeclarator(entry, worker == null ? arrow : null))));
            if (worker != null) worker.Startup.Add(new NonSpecialExpressionStatement(Assign(entry, arrow)));
        }
        var registrationPoint = output.Count;
        foreach (var key in plan.ModuleConstructors)
            AddInitializer(InitializeType(plan.Imports.TypeName(key)));
        foreach (var statement in plan.TypeInitializers) AddInitializer(statement);

        void AddField(FieldPlan field)
        {
            Expression init = field.Literal ?? plan.Imports.Initializer(field.Type, field.Marshal);
            if (field.Marshal.StoresBoundaryValue && field.Literal != null)
                init = plan.Imports.WrapOutbound(field.Literal, field.Marshal);
            if (plan.Imports.WorkerModule?.AddField(plan.Imports, field, init) != true)
            {
                var declaration = new VariableDeclaration(
                    field.IsLiteral ? VariableDeclarationKind.Const : VariableDeclarationKind.Let,
                    NodeList.From(new[] { new VariableDeclarator(new Identifier(field.JsName), init) }));
                AddMember(declaration, field.JsName, plan.IsEntry && field.IsPublic);
            }

            // 导入方可请求非公开 setter。保留其局部声明，统一在末尾导出，避免改变公开声明。
            if (field.SetterName is not { } setterName) return;
            var publicSetter = plan.IsEntry && field.IsPublic;
            if (publicSetter || requiredExports?.Contains(setterName) == true || plan.Imports.LocalReferences.Contains(setterName))
            {
                // 参数不得遮住赋值目标。即使字段本身就叫 $v，跨模块写入也必须更新模块绑定。
                var input = new Identifier(new JsNameScope(plan.Imports.Reserved).AllocateNumbered("$v"));
                var target = plan.Imports.ModuleField(null, field.JsName);
                Expression assigned = field.IsStruct
                    ? plan.Imports.RuntimeCall(RuntimeOp.CopyValue, input, target)
                    : plan.Imports.CoerceForField(input, field.Marshal);
                var write = new NonSpecialExpressionStatement(Assign(target, assigned));
                var body = plan.Imports.FieldInitializer(null, field.JsName, null) is { } entry
                    ? BodyOf([new NonSpecialExpressionStatement(Invoke(entry)), write]) : BodyOf([write]);
                var setter = FunctionOf(setterName, [input.Name], body);
                AddMember(setter, setterName, publicSetter);
            }
        }

        var hasBody = plan.Fields.Count > 0 || plan.Initializers.Count != 0 || plan.HasTopLevelAwait ||
            plan.StaticDefaults.Count != 0 || plan.ModuleConstructors.Count != 0 || plan.TypeInitializers.Count != 0;
        foreach (var cctor in plan.Initializers)
        {
            var wait = worker == null && plan.HasTopLevelAwait && cctor == plan.Initializers[^1];
            if (plan.Imports.InitializerEntry(cctor) is { } entry)
                AddInitializer(new NonSpecialExpressionStatement(wait ? new AwaitExpression(Invoke(entry)) : Invoke(entry)));
            else
                AddInitializer(InvokeInitializer(Initializer(cctor), plan.Imports,
                    plan.IsEntry ? cctor.OwnerModule!.TypeName : null, wait));
        }
        // 线程宿主的启动回调须同步完成。模块的等待点仍留在 ESM 顶层，供依赖环检查和加载器观察。
        if (plan.HasTopLevelAwait && (worker != null || plan.Initializers.Count == 0))
        {
            output.Add(new NonSpecialExpressionStatement(
                new AwaitExpression(Invoke(Member(Global("Promise"), "resolve")))));
        }

        if (hasBody && (plan.Methods.Count > 0 || plan.Overloads.Count > 0)) output.BlankLine();
        foreach (var group in plan.Overloads)
            AddMember(OverloadDispatcher(group), group.Name, true);
        for (var i = 0; i < plan.Methods.Count; i++)
        {
            var (ir, isExport) = plan.Methods[i];
            if (nested.Names.ContainsKey(ir.JsName) || nested.Forwarders.Contains(ir)) continue;
            var managed = isExport ? ir.OwnerModule?.Symbols.ManagedEntry(ir.MethodHandle) : null;
            bool projectAtReturn = managed != null && !plan.Imports.Frontend.HasManagedCaller(ir) &&
                ir.ExceptionRegions.IsEmpty && !NeedsMemoryCleanup(ir, plan.Imports);
            var body = RenderIrBody(ir, plan.Imports, isExport && plan.IsEntry, out var nativeAsync, projectAtReturn);
            if (plan.Imports.InitializerEntry(ir) is { } entry)
                body = BodyOf([new NonSpecialExpressionStatement(Invoke(entry)), .. body.Body]);
            if (managed != null && !projectAtReturn)
            {
                // 托管调用和委托必须能复制、配置和查询原始源。只有 JS 消费者会在返回时
                // 把它兑现为可重复等待的 Promise，且这一步发生在方法内的异常处理范围之外。
                AddMember(FunctionOf(managed, ir.Parameters.Select(static p => p.Name), body), managed,
                    requiredExports?.Contains(managed) == true);
                var value = Invoke(new Identifier(managed), [.. ir.Parameters.Select(p => new Identifier(p.Name))]);
                body = BodyOf([new ReturnStatement(plan.Imports.RuntimeCall(RuntimeOp.ValueTaskPromise, value))]);
            }
            var function = FunctionOf(ir.JsName, ir.Parameters.Select(static p => p.Name), body, nativeAsync);
            if (i > 0 && !plan.IsEntry) output.BlankLine();
            AddMember(function, ir.JsName, isExport || !plan.IsEntry && requiredExports?.Contains(ir.JsName) == true);
        }

        if (requiredExports is not null)
            foreach (var symbol in requiredExports)
                if (!exportedSymbols.Contains(symbol)) specifiers.Add(new ExportSpecifier(new Identifier(symbol)));
        if (specifiers.Count > 0)
        {
            output.BlankLine();
            output.Add(new ExportNamedDeclaration(null, NodeList.From(specifiers), null, NodeList.Empty<ImportAttribute>()));
        }

        worker?.Write(plan.Imports, output, registrationPoint);
        plan.Imports.WriteArrayFactories(output);
        plan.Imports.WriteEnumTables(output);
        plan.Imports.WriteStorageDescriptors(output);
        var document = output.Build(plan.ModulePath, plan.HasTopLevelAwait, globalModule);
        // 自举模块也可能在循环中被其他模块的顶层语句提前调用。没有可观察初始化器时，
        // 其未导出的私有零值与应用入口使用同一份提前初始化证明。
        if (plan.HasInitializer || plan.Fields.Count == 0) return document;
        var defaults = plan.Fields.Where(field => !field.IsPublic && !field.IsLiteral && !field.IsStruct &&
            requiredExports?.Contains(field.JsName) != true).Select(field => field.JsName).ToHashSet(StringComparer.Ordinal);
        return defaults.Count == 0 ? document : document with { PrivateDefaults = defaults };
    }

    /// <summary>只有同时遮蔽全局对象及所需宿主引用时才生成。叶模块先求值，循环导入中也能安全读取。</summary>
    private static ModuleDocument GlobalModule(string path)
    {
        var output = new ModuleDocument.Builder();
        var root = new VariableDeclarator(new Identifier(GlobalReferences.RootExport), Global(Metadata.HostDeclaration.GlobalObject));
        output.Add(ExportDeclaration(new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(root))));
        return output.Build(path);
    }
}
