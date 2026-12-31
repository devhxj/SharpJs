using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>仅在可达的线程调度请求时登记应用布局。BCL 布局带有执行环境私有状态，由各自的模块管理。</summary>
        private void PrepareWorkerModules(List<ModuleEmitPlan> plans, List<InternalTypePlan> types,
            Dictionary<string, ModuleEmitPlan> byPath)
        {
            requirements.WorkerModules.Clear();
            foreach (var plan in plans.Where(p => p.IsEntry))
            {
                var worker = plan.Imports.PrepareWorker();
                var fields = plan.Fields.Where(f => Shared(f.Assembly, f.Handle)).Select(f => f.JsName).ToArray();
                if (fields.Length != 0) worker.ModuleFields(plan.Imports, fields);
                if (plan.Initializers.Count != 0) plan.Imports.UseHelper(RuntimeOp.WorkerInitialize);
            }
            foreach (var item in types)
            {
                if (bindings.IsProducer(item.Type.Assembly) || FrameworkAssembly.IsFramework(item.Type.Assembly) ||
                    !catalog.TypeOwners.TryGetValue(item.Key, out var owner)) continue;
                var imports = byPath[owner.Module].Imports;
                var worker = imports.PrepareWorker();
                var type = new Identifier(owner.Name);
                if (item.RegistersInstances)
                    worker.Types.Add(WorkerPlan.Row(Literal(item.Tags[0]), Member(type, "prototype"),
                        item.IsStruct ? Member(type, "$copy") : Null()));
                // Roslyn 的闭包和委托缓存保存本地函数。它们的实例可以发布，缓存槽始终属于当前 JS 环境。
                var image = item.Type.Assembly;
                if (HasAttribute(image, image.Metadata.GetTypeDefinition(item.Type.Handle).GetCustomAttributes(),
                    typeof(CompilerGeneratedAttribute))) continue;
                var slots = item.StaticFields.Where(f => Shared(image, f.Handle)).Select(f =>
                    WorkerPlan.Row(Literal(f.JsName), Literal(item.Initializer == Initialization.OnAccess
                        ? InitializedStorage(f.JsName) : f.JsName))).ToArray();
                if (slots.Length != 0) worker.Storage(item.Key, type, slots);
                if (item.Initializer == Initialization.None) continue;
                item.SharedInitializer = true;
                imports.UseHelper(RuntimeOp.WorkerInitialize);
                imports.UseHelper(RuntimeOp.TypeInitializationError);
            }
            foreach (var plan in plans) plan.Imports.ResolveWorkerImports();

            static bool Shared(LoadedAssembly image, FieldDefinitionHandle handle)
            {
                var field = image.Metadata.GetFieldDefinition(handle);
                return (field.Attributes & System.Reflection.FieldAttributes.Literal) == 0 &&
                    !HasAttribute(image, field.GetCustomAttributes(), typeof(ThreadStaticAttribute));
            }

            static bool HasAttribute(LoadedAssembly image, CustomAttributeHandleCollection attributes, Type type) =>
                attributes.Any(handle => image.AttributeTypeName(image.Metadata.GetCustomAttribute(handle).Constructor) == type.FullName);
        }
    }

    private sealed partial class ModuleScope
    {
        public WorkerPlan? WorkerModule { get; private set; }

        internal WorkerPlan PrepareWorker()
        {
            if (WorkerModule != null) return WorkerModule;
            UseHelper(RuntimeOp.RegisterWorkerModule);
            return WorkerModule = requirements.WorkerModules[fromModulePath] = new();
        }

        private string? StorageName(string? path, string name) =>
            requirements.WorkerModules.TryGetValue(path ?? fromModulePath, out var worker) ? worker.StorageName(name) : null;

        internal Expression ModuleField(string? path, string name) => StorageName(path, name) is { } storage
            ? Member(new Identifier(ModuleMember(path, storage)), name) : new Identifier(ModuleMember(path, name));

        internal void CollectModuleField(string path, string name) => _imports.AddPeer(path, StorageName(path, name) ?? name);

        internal void ResolveWorkerImports() => _imports.ResolveStorage(StorageName);

        // 只记录同一应用中已实际导入的 Worker 模块。缓存命中时沿同一条边重新绑定静态存储。
        internal IEnumerable<Expression> WorkerPeers() => ModuleDependencies
            .Concat(ReferencedTypes.Select(key => catalog.TypeOwners.TryGetValue(key, out var owner) ? owner.Module : null))
            .OfType<string>().Where(path => path != fromModulePath && requirements.WorkerModules.ContainsKey(path))
            .Distinct(StringComparer.Ordinal).Select(path => JsNaming.RelativeSpecifier(fromModulePath, path))
            .Order(StringComparer.Ordinal).Select(Literal);

        internal FunctionBody SharedInitializer(string key, FunctionBody body)
        {
            var initialize = new ArrowFunctionExpression(NodeList.Empty<Node>(), body, false, false);
            return BodyOf([new NonSpecialExpressionStatement(RuntimeCall(RuntimeOp.WorkerInitialize,
                WorkerPlan.Url(), Literal(key), initialize))]);
        }
    }

    /// <summary>每个装载环境将同一闭合方法签名指向自己的函数。函数值和原型不跨 Worker 复制，也不成为公开导出。</summary>
    private sealed class WorkerPlan
    {
        public List<Expression> Types { get; } = [];
        public List<Statement> Startup { get; } = [];
        private readonly List<Expression> statics = [];
        private readonly HashSet<string> fields = new(StringComparer.Ordinal);
        private readonly List<Node> members = [];
        private Identifier? container;
        private readonly Dictionary<(string Key, string Type), Expression> entries = [];
        private readonly List<Statement> adapters = [];

        public static ArrayExpression Row(params Expression[] values) =>
            new(NodeList.From<Expression?>(values));

        public static Expression Url() => Member(new MetaProperty(new Identifier("import"), new Identifier("meta")), "url");

        public string? StorageName(string name) => fields.Contains(name) ? container!.Name : null;

        public void Storage(string key, Identifier owner, Expression[] slots) =>
            statics.Add(Row(Literal(key), owner, Row(slots)));

        public void ModuleFields(ModuleScope imports, string[] names)
        {
            container = new Identifier(imports.ReserveDeclaration("$fields"));
            fields.UnionWith(names);
            Storage("", container, [.. names.Select(name => Row(Literal(name), Literal(name)))]);
        }

        // 私有存储只需要一个数据属性。ESM 的公开 let 还要在本地写入和宿主同步点更新。
        public bool AddField(ModuleScope imports, FieldPlan plan, Expression initial)
        {
            if (!fields.Contains(plan.JsName)) return false;
            var field = new Identifier(plan.JsName);
            if (!plan.IsPublic)
            {
                // __proto__ 的非计算属性会改写对象原型，必须按普通数据键建立。
                var computed = plan.JsName == "__proto__";
                members.Add(new ObjectProperty(PropertyKind.Init, computed ? Literal(plan.JsName) : field, initial,
                    computed, false, false));
                return true;
            }
            var value = new Identifier(new JsNameScope(imports.Reserved).AllocateNumbered("$v"));
            members.Add(new ObjectProperty(PropertyKind.Get, field, new FunctionExpression(null,
                NodeList.Empty<Node>(), BodyOf([new ReturnStatement(field)]), false, false), false, false, false));
            members.Add(new ObjectProperty(PropertyKind.Set, field, new FunctionExpression(null,
                NodeList.From<Node>(value), BodyOf([new NonSpecialExpressionStatement(Assign(field, value))]),
                false, false), false, false, false));
            return false;
        }

        public Expression RegisterEntry(ModuleScope imports, string key, string type, Expression callback)
        {
            if (entries.TryGetValue((key, type), out var known)) return known;
            // 已绑定调用的适配器只依赖模块符号。接收者仍由每次 newobj 单独捕获。
            if (callback is not Identifier)
            {
                var name = new Identifier(imports.ReserveDeclaration("$entry"));
                adapters.Add(new VariableDeclaration(VariableDeclarationKind.Const,
                    NodeList.From(new VariableDeclarator(name, callback))));
                callback = name;
            }
            entries.Add((key, type), callback);
            return callback;
        }

        public void Write(ModuleScope imports, ModuleDocument.Builder output, int index)
        {
            var peers = imports.WorkerPeers().ToArray();
            if (Types.Count + entries.Count + statics.Count + Startup.Count + peers.Length == 0) return;
            if (container != null)
                adapters.Add(new VariableDeclaration(VariableDeclarationKind.Const,
                    NodeList.From(new VariableDeclarator(container, new ObjectExpression(NodeList.From(members.ToArray()))))));
            var methods = entries.Select(e => Row(Literal(e.Key.Key), Literal(e.Key.Type), e.Value));
            Expression startup = Startup.Count == 0 ? Null() :
                new ArrowFunctionExpression(NodeList.Empty<Node>(), BodyOf([.. Startup]), false, false);
            var registration = imports.RuntimeCall(RuntimeOp.RegisterWorkerModule,
                Url(), Row([.. Types]), Row([.. methods]), Row([.. statics]), Row(peers), startup);
            output.Insert(index, [.. adapters, new NonSpecialExpressionStatement(registration)]);
        }
    }
}
