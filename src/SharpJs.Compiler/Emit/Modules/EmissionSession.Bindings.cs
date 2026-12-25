using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>编译自托管绑定的传递闭包。先收齐所有方法的依赖，再分配别名和渲染方法体。</summary>
        private ModuleDocument? EmitSelfHostedBindings()
        {
            var usedSelfHosted = requirements.SelfHosted;
            var compiled = new SortedDictionary<string, (BindingEntry Entry, IrMethod Ir)>(StringComparer.Ordinal);
            var queue = new Queue<BindingEntry>(usedSelfHosted.Values);
            var queued = new HashSet<string>(usedSelfHosted.Keys, StringComparer.Ordinal);
            var moduleImports = CreateModuleScope(catalog.Outputs.Bindings);
            var scope = new IrBuilder.LoweringScope(symbols: symbols);
            var failed = false;

            while (queue.TryDequeue(out var entry))
            {
                if (entry.SelfHosted is not { } sh) continue;
                var ir = Lower(scope, null, sh.Assembly, sh.Handle);
                if (ir is null)
                {
                    failed = true;
                    continue;
                }
                var before = usedSelfHosted.Count;
                moduleImports.Reserve(entry.RuntimeExport);
                moduleImports.CollectImports(ir);
                // 同一方法可能引入多个绑定。按导出名将新增项入队，避免遍历顺序影响诊断。
                if (usedSelfHosted.Count > before)
                {
                    foreach (var (exp, added) in usedSelfHosted)
                        if (queued.Add(exp))
                            queue.Enqueue(added);
                }
                frontend.Bindings.Observe(entry, ir);
                compiled[entry.RuntimeExport] = (entry, ir);
            }

            if (failed) return null;

            var output = new ModuleDocument.Builder();
            moduleImports.CollectRequiredExports(internalExportsByModule);
            var separate = moduleImports.WriteImports(output);
            foreach (var (exportName, (entry, ir)) in compiled)
            {
                if (separate) output.BlankLine();
                separate = true;
                var function = FunctionOf(exportName, ir.Parameters.Select(static p => p.Name), RenderIrBody(ir, moduleImports, isExport: false));
                output.Add(ExportDeclaration(function), RenderBindingJsDoc(entry, ir));
            }
            return output.Build(catalog.Outputs.Bindings);
        }
    }
}
