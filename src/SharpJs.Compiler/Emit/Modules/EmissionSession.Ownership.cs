using SharpJs.Compiler.Diagnostics;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>从实际引用传播使用者。基类、字段、接口桥和方法体均可使一个类型被多个入口共享。</summary>
        /// <remarks>使用者集合决定共享范围。只有同一文件中无法共存的声明才拆出独立模块。
        /// 归属确定前，依赖、基类和闭合实例均使用 CIL 身份，导入局部名不参与计算。</remarks>
        private void AssignTypes(List<ModuleEmitPlan> modules, List<InternalTypePlan> types)
        {
            var byKey = types.ToDictionary(t => t.Key, StringComparer.Ordinal);
            if (reachability.DynamicTargets is { } targets)
            {
                var registrations = types.ToLookup(t => t.Type.RuntimeTag, t => t.Key, StringComparer.Ordinal);
                var dynamicModules = modules.Where(m => m.Dynamic != null)
                    .ToDictionary(m => m.Dynamic!.Tag, m => m.ModulePath, StringComparer.Ordinal);
                void Include(ModuleScope scope, Ir.IrMethod method)
                {
                    foreach (var name in targets[(method.Assembly!, method.MethodHandle)])
                    {
                        if (dynamicModules.TryGetValue(name, out var path)) scope.Evaluate(path);
                        scope.ReferencedTypes.UnionWith(registrations[name]);
                    }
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
                    if (!byKey.TryGetValue(name, out var type) || !type.Users.Add(module.ModulePath)) continue;
                    foreach (var dependency in type.Imports.ReferencedTypes) pending.Push(dependency);
                }
            }

            var emitted = types.Where(t => t.Users.Count != 0).OrderBy(t => t.Key, StringComparer.Ordinal).ToArray();
            // 先确定所有文件，再将闭合类型键映射到其声明。类方法和入口共用同一个文件导入表。
            var locations = PlaceTypes(modules, emitted);
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return;
            var plans = modules.ToDictionary(m => m.ModulePath, ModuleOutputPath.Comparer);
            foreach (var type in emitted)
            {
                var owner = locations[type.Key];
                catalog.TypeOwners.Add(type.Key, new(owner.ModulePath, type.Name));
                owner.Imports.Include(type.Imports);
                owner.Imports.Reserve(type.Name);
            }

            // 只有被别的文件读取的类需要导出。同一文件内的其他声明不进入 ESM 导出面。
            foreach (var plan in modules)
                foreach (var key in plan.Imports.ReferencedTypes)
                    if (locations.TryGetValue(key, out var target) && target != plan)
                        byKey[key].Exported = true;
            // 各类的方法体也可能首先消费导入。必须在任何方法被发射前统一决定别名。
            foreach (var plan in modules) plan.Imports.BindImports();
            foreach (var plan in modules)
                if (plan.Dynamic != null) BuildDynamicModule(plan, plan.Dynamic);
            BuildClasses(types, plans);
        }
    }
}
