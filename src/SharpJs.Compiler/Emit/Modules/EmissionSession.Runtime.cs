using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>只有其他模块请求的运行时入口需要导出，入口内部调用的函数保留为局部声明。</summary>
        private ModuleDocument? EmitRuntime()
        {
            var runtimeCatalog = catalog.Runtime;
            var roots = new SortedSet<string>(requirements.Helpers, StringComparer.Ordinal);
            var pending = new Queue<string>(roots);
            var compiled = new SortedDictionary<string, IrMethod>(StringComparer.Ordinal);
            var fields = new HashSet<string>(StringComparer.Ordinal);
            // 与用户模块的依赖隔离。运行时方法若需要外部绑定或类型，必须报告原始依赖，
            // 不能让它们变成新的编译入口。模块内的名字和异常计划仍由所有方法共享。
            var local = new RuntimeRequirements();
            var imports = new ModuleScope(catalog.Outputs.Runtime, catalog, bindings, false, frontend, local);
            var scope = new IrBuilder.LoweringScope(symbols: symbols);
            while (pending.TryDequeue(out var name))
            {
                if (compiled.ContainsKey(name)) continue;
                if (runtimeCatalog is null || !runtimeCatalog.TryGetMethod(name, out var handle) ||
                    (roots.Contains(name) && !runtimeCatalog.IsExport(name)))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"找不到运行时方法 '{name}' 的 C# 实现或导出。"));
                    return null;
                }
                var module = runtimeCatalog.Module;
                var ir = Lower(scope, module, module.Assembly, handle);
                if (ir is null) return null;
                compiled.Add(name, ir);

                var dependencies = local.Helpers;
                dependencies.Clear();
                imports.CollectImports(ir);
                var types = imports.TypeImports;
                var externalBindings = local.Bindings;
                var selfHosted = local.SelfHosted;
                if (types.Count > 0 || imports.HasImports || selfHosted.Count > 0 || externalBindings.Count > 0)
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"运行时方法 '{name}' 依赖外部模块、绑定或内部类型。请使用静态模块方法及宿主原语。" +
                        $" types=[{string.Join(", ", types)}] bindings=[{string.Join(", ", externalBindings.Keys)}]" +
                        $" selfHosted=[{string.Join(", ", selfHosted.Keys)}] moduleImports={imports.HasImports}"));
                    return null;
                }
                foreach (var op in frontend.Prepare(ir).Sites.Values.SelectMany(static site => site))
                {
                    if (op is BoundCall { Target: IrModuleCallTarget call }) dependencies.Add(call.JsName);
                    if (op is BoundLoadFunction { InternalTypeJsName: null } pointer) dependencies.Add(pointer.MethodJsName);
                    if (op is BoundLoadStaticField { IsInternalTypeField: false } load) fields.Add(load.JsName);
                    if (op is BoundStoreStaticField { IsInternalTypeField: false } store) fields.Add(store.JsName);
                }
                foreach (var dependency in dependencies)
                    if (!compiled.ContainsKey(dependency)) pending.Enqueue(dependency);
            }

            var output = new ModuleDocument.Builder();
            if (fields.Count > 0)
            {
                var module = runtimeCatalog!.Module;
                var metadata = module.Assembly.Metadata;
                foreach (var handle in metadata.GetTypeDefinition(module.TypeHandle).GetFields())
                {
                    var field = metadata.GetFieldDefinition(handle);
                    var name = JsNaming.EscapeModuleMember(module.NameOf(handle, metadata.GetString(field.Name)));
                    if (!fields.Contains(name)) continue;
                    var spec = MarshallingTable.For(field.DecodeSignature(formatter, Instantiation.Empty));
                    output.Add(new VariableDeclaration(VariableDeclarationKind.Let, NodeList.From(
                        new VariableDeclarator(new Identifier(name), DefaultValue(spec)))));
                }
                output.BlankLine();
            }
            var separate = false;
            foreach (var binding in requirements.Bindings.Values)
            {
                if (separate) output.BlankLine();
                separate = true;
                var asset = ParseJsAsset(binding, diagnostics);
                if (asset is null) return null;
                output.AddAsset(asset, RenderBindingJsDoc(binding));
            }

            foreach (var (name, ir) in compiled)
            {
                if (separate) output.BlankLine();
                separate = true;
                var function = FunctionOf(name, ir.Parameters.Select(static p => p.Name), RenderIrBody(ir, imports, isExport: false));
                output.Add(roots.Contains(name) ? ExportDeclaration(function) : function);
            }
            return output.Build(catalog.Outputs.Runtime);
        }
    }
}
