using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        private readonly GeneratedModulePaths generatedPaths = new(symbols.IncludePositions);

        /// <summary>以命名空间和文档名组织声明。显式入口控制本文件的路径，引用方只决定需要哪些导入。</summary>
        /// <remarks>没有文档的内部类型可归入唯一使用它的模块。共享类型必须独立于无关入口的初始化，
        /// 因此使用声明类型自身作为文件名。闭合实例共享 C# 文件，但在 JS 中仍须有独立静态存储。</remarks>
        private Dictionary<string, ModuleEmitPlan> PlaceTypes(List<ModuleEmitPlan> modules, InternalTypePlan[] types)
        {
            var declared = new Dictionary<string, ModuleEmitPlan>(ModuleOutputPath.Comparer);
            foreach (var plan in modules)
                if (!declared.TryAdd(plan.ModulePath, plan))
                    diagnostics.Add(new(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error,
                        $"模块输出路径冲突：{plan.ModulePath}。"));
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];

            var owners = new Dictionary<string, ModuleEmitPlan>(StringComparer.Ordinal);
            foreach (var plan in modules)
            {
                generatedPaths.ReserveModule(plan.ModulePath);
                if (plan.IsEntry) generatedPaths.Reserve(ModuleOutputPath.DeclarationPath(plan.ModulePath));
            }
            foreach (var path in catalog.External.Files) generatedPaths.Reserve(path);
            var documents = new Dictionary<(LoadedAssembly Image, string Path), List<InternalTypePlan>>();

            foreach (var item in types)
            {
                var image = item.Type.Assembly;
                var document = symbols.SourceModule(image, item.Type.Handle);
                if (item.Users.Count == 1)
                {
                    var user = declared[item.Users.Single()].Declaration!;
                    if (document == null || image == user.Assembly && document == symbols.SourceModule(image, user.TypeHandle))
                    {
                        owners.Add(item.Key, declared[user.OutputPath]);
                        continue;
                    }
                }
                var path = document ?? TypeFile(item);
                if (!ModuleOutputPath.TryNormalize(path, out path, out var reason))
                {
                    diagnostics.Add(new(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error,
                        $"{item.Type.DisplayName} 的源文件模块路径无效（{reason}）。"));
                    continue;
                }
                if (!documents.TryGetValue((image, path), out var group)) documents.Add((image, path), group = []);
                group.Add(item);
            }
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];

            // 必须先保留所有源文件的真实路径。跨程序集同名文件和泛型实例的伴随模块才使用空闲文件名。
            foreach (var (_, path) in documents.Keys) generatedPaths.Prefer(path);
            ModuleEmitPlan CreateFile(string path)
            {
                var candidate = generatedPaths.Claim(path);
                return new(candidate, [], [], null, CreateModuleScope(candidate, reachability.UncheckedReceivers), null, false);
            }
            foreach (var ((_, path), group) in documents.OrderBy(p => p.Key.Path, StringComparer.Ordinal)
                         .ThenBy(p => p.Key.Image.Name, StringComparer.Ordinal))
            {
                var plan = CreateFile(path);
                foreach (var item in group) owners.Add(item.Key, plan);
            }

            // 同一文件内不能声明两次 class A。将多余声明放在独立文件，由消费方按需 import { A as A$1 }。
            // 对同名竞争者，调用方已按闭合声明身份排序，不能使用 TypeDef 表的物理顺序决定归属。
            foreach (var group in types.GroupBy(t => owners[t.Key].ModulePath, StringComparer.Ordinal))
            {
                var scope = owners[group.First().Key].Imports;
                var taken = new HashSet<string>(StringComparer.Ordinal);
                foreach (var item in group)
                    if (scope.Reserved(item.Name) || scope.CapturesType(item.Key, item.Name) ||
                        group.Any(t => t.Imports.CapturesType(item.Key, item.Name)) || !taken.Add(item.Name))
                        owners[item.Key] = CreateFile(TypeFile(item));
            }
            OrderBaseDeclarations(declared, types, owners, CreateFile);
            modules.AddRange(owners.Values.DistinctBy(m => m.ModulePath)
                .Where(m => !declared.ContainsKey(m.ModulePath)).OrderBy(m => m.ModulePath, StringComparer.Ordinal));
            return owners;
        }

        /// <summary>extends 在模块求值时就读取基类。源文件拆分出的第二个闭合实例不能反向依赖尚未完成的入口。</summary>
        /// <remarks>只修正涉及继承的文件环。若只是共用文档造成的环，移出基类即可。基类方法本身会创建派生类时，
        /// 把相互依赖的类放回同一文件，由 OrderInternalTypes 保证声明顺序。普通方法间的循环引用可以继续使用 ESM。</remarks>
        private static void OrderBaseDeclarations(Dictionary<string, ModuleEmitPlan> declared, InternalTypePlan[] types,
            Dictionary<string, ModuleEmitPlan> owners, Func<string, ModuleEmitPlan> createFile)
        {
            // 宿主基类由全局环境提供，没有参与 ESM 初始化的声明文件。
            var derived = types.Where(t => t.BaseKey != null && owners.TryGetValue(t.BaseKey, out var parent) &&
                !ReferenceEquals(owners[t.Key], parent)).ToArray();
            if (derived.Length == 0) return;
            var paths = owners.Values.Select(p => p.ModulePath).Concat(declared.Keys).ToHashSet(ModuleOutputPath.Comparer);
            IEnumerable<ModuleDependency> Dependencies(string path, ModuleScope imports)
            {
                foreach (var target in imports.ModuleDependencies)
                    if (paths.Contains(target)) yield return new(path, target);
                foreach (var key in imports.ReferencedTypes)
                    if (owners.TryGetValue(key, out var owner)) yield return new(path, owner.ModulePath);
            }
            var edges = declared.Values.SelectMany(m => Dependencies(m.ModulePath, m.Imports))
                .Concat(types.SelectMany(t => Dependencies(owners[t.Key].ModulePath, t.Imports)));
            var files = ModuleGraph.Components(paths, edges, ModuleOutputPath.Comparer);
            var bases = derived.Where(t => ReferenceEquals(files[owners[t.Key].ModulePath], files[owners[t.BaseKey!].ModulePath]))
                .Select(t => t.BaseKey!).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
            if (bases.Length == 0) return;

            var byKey = types.ToDictionary(t => t.Key, StringComparer.Ordinal);
            var groups = ModuleGraph.Components(owners.Keys, types.SelectMany(t => t.Imports.ReferencedTypes
                .Where(owners.ContainsKey).Select(k => new ModuleDependency(t.Key, k))), StringComparer.Ordinal);
            var isolated = new HashSet<string>(StringComparer.Ordinal);
            foreach (var key in bases)
            {
                if (isolated.Contains(key)) continue;
                var members = groups[key].Select(k => byKey[k]).ToArray();
                var taken = new HashSet<string>(StringComparer.Ordinal);
                // 不为了合并文件而让同名类型共享一个声明，或让实参遮住类绑定。
                if (members.Any(t => !taken.Add(t.Name) || members.Any(m => m.Imports.CapturesType(t.Key, t.Name))))
                    members = [byKey[key]];
                var current = owners[key];
                var target = !declared.ContainsKey(current.ModulePath) &&
                    types.All(t => !ReferenceEquals(owners[t.Key], current) || groups[key].Contains(t.Key))
                    ? current : createFile(TypeFile(byKey[key]));
                foreach (var member in members)
                {
                    owners[member.Key] = target;
                    isolated.Add(member.Key);
                }
            }
        }

        private static string TypeFile(InternalTypePlan item)
        {
            var metadata = item.Type.Assembly.Metadata;
            var definition = metadata.GetTypeDefinition(item.Type.Handle);
            while (definition.IsNested) definition = metadata.GetTypeDefinition(definition.GetDeclaringType());
            var ns = metadata.GetString(definition.Namespace);
            return ModuleOutputPath.FromSource(ns, item.Name, [item.Name])!;
        }
    }
}
