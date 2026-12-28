using SharpJs.Compiler.Diagnostics;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>从实际引用传播使用者。基类、字段、接口桥和方法体均可使一个类型被多个入口共享。</summary>
        /// <remarks>共享相同使用者的闭合类型归入同一依赖，避免重复静态状态。每条类型边上使用者集合
        /// 只会扩大，互相引用的类因此位于同一文件，extends 在声明时不会跨环读取尚未初始化的类。</remarks>
        private void AssignTypes(List<ModuleEmitPlan> modules, List<InternalTypePlan> types)
        {
            var byName = types.ToDictionary(t => t.Name, StringComparer.Ordinal);
            if (reachability.DynamicTargets is { } targets)
            {
                var registrations = types.ToLookup(t => t.Type.DisplayName, t => t.Name, StringComparer.Ordinal);
                void Include(ModuleScope scope, Ir.IrMethod method)
                {
                    foreach (var name in targets[(method.Assembly!, method.MethodHandle)])
                        scope.ReferencedTypes.UnionWith(registrations[name]);
                }
                foreach (var module in modules)
                {
                    if (module.Cctor != null) Include(module.Imports, module.Cctor);
                    foreach (var (ir, _) in module.Methods) Include(module.Imports, ir);
                }
                foreach (var type in types)
                    foreach (var (ir, _, _) in type.Methods) Include(type.Imports, ir);
            }
            var pending = new Stack<string>();
            foreach (var module in modules)
            {
                foreach (var name in module.Imports.ReferencedTypes) pending.Push(name);
                while (pending.TryPop(out var name))
                {
                    if (!byName.TryGetValue(name, out var type) || !type.Users.Add(module.ModulePath)) continue;
                    foreach (var dependency in type.Imports.ReferencedTypes) pending.Push(dependency);
                }
            }

            var shared = new Dictionary<string, ModuleEmitPlan>(StringComparer.Ordinal);
            foreach (var type in types)
            {
                // 只在签名和类型标签中出现的类型不需要可执行的类声明。
                if (type.Users.Count == 0) continue;
                if (type.Users.Count == 1)
                {
                    catalog.TypeOwners.Add(type.Name, type.Users.Single());
                    continue;
                }

                var key = string.Join('\n', type.Users.Order(StringComparer.Ordinal));
                if (!shared.TryGetValue(key, out var plan))
                {
                    // 文件名由实际使用者和声明身份确定。限制段长，避免闭合泛型显示名超过文件系统上限。
                    var stem = JsIdentifier.EncodeCharacters(type.Type.Assembly.Name);
                    var path = $"{stem[..Math.Min(80, stem.Length)]}{JsNaming.HashName(key)}.js";
                    var imports = CreateModuleScope(path, reachability.UncheckedReceivers);
                    plan = new ModuleEmitPlan(path, [], [], null, imports, new(StringComparer.Ordinal), false);
                    shared.Add(key, plan);
                    modules.Add(plan);
                }
                catalog.TypeOwners.Add(type.Name, plan.ModulePath);
            }

            // 链接前模块身份必须唯一。声明、映射和所需目录要等裁剪完毕才能按实际文件核对。
            var paths = modules.Select(m => m.ModulePath).Append(catalog.Outputs.Runtime);
            foreach (var group in paths.GroupBy(p => p, ModuleOutputPath.Comparer).Where(g => g.Count() > 1))
                diagnostics.Add(new(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error, $"模块输出路径冲突：{group.Key}。"));
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return;

            var plans = modules.ToDictionary(m => m.ModulePath, StringComparer.Ordinal);
            foreach (var type in types)
            {
                if (!catalog.TypeOwners.TryGetValue(type.Name, out var path)) continue;
                var owner = plans[path];
                owner.Imports.Include(type.Imports);
                owner.Imports.Reserve(type.Name);
                owner.CctorFieldReads.UnionWith(type.InitializerReads);
            }
            BuildClasses(types, plans);
        }
    }
}
