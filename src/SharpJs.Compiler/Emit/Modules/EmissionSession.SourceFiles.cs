using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>以命名空间和文档名组织声明。显式入口控制本文件的路径，引用方只决定需要哪些导入。</summary>
        /// <remarks>没有文档的内部类型可归入唯一使用它的模块。共享类型必须独立于无关入口的初始化，
        /// 因此使用声明类型自身作为文件名。闭合实例共享 C# 文件，但在 JS 中仍须有独立静态存储。</remarks>
        private Dictionary<string, ModuleEmitPlan> PlaceTypes(List<ModuleEmitPlan> modules, InternalTypePlan[] types,
            GeneratedModulePaths generatedPaths)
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
            var documents = new Dictionary<(LoadedAssembly Image, string Document, string Path), List<InternalTypePlan>>();
            var unlocated = new Dictionary<string, InternalTypePlan>(StringComparer.Ordinal);
            var entries = modules.SelectMany(plan => plan.Declarations
                    .Select(m => (Plan: plan, m.Assembly, Source: symbols.SourceModule(m.Assembly, m.TypeHandle))))
                .Where(e => e.Source != null)
                .ToLookup(e => (e.Assembly, e.Source!.Document, e.Source.Path), e => e.Plan);

            foreach (var item in types)
            {
                var image = item.Type.Assembly;
                var document = symbols.SourceModule(image, item.Type.Handle);
                if (document == null)
                {
                    unlocated.Add(item.Key, item);
                    continue;
                }
                var files = entries[(image, document.Document, document.Path)].DistinctBy(p => p.ModulePath).ToArray();
                var owner = files.FirstOrDefault(p => p.ModulePath == document.Path)
                    ?? (files.Length == 1 ? files[0] : files.SingleOrDefault(p => item.Users.Count == 1 && item.Users.Contains(p.ModulePath)));
                if (owner != null)
                {
                    owners.Add(item.Key, owner);
                    continue;
                }
                if (!ModuleOutputPath.TryNormalize(document.Path, out var path, out var reason))
                {
                    diagnostics.Add(new(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error,
                        $"{item.Type.DisplayName} 的源文件模块路径无效（{reason}）。"));
                    continue;
                }
                var key = (image, document.Document, path);
                if (!documents.TryGetValue(key, out var group)) documents.Add(key, group = []);
                group.Add(item);
            }
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];

            // 必须先保留所有源文件的真实路径。跨程序集同名文件和泛型实例的伴随模块才使用空闲文件名。
            foreach (var (_, _, path) in documents.Keys) generatedPaths.Prefer(path);
            ModuleEmitPlan CreateFile(string path)
            {
                var candidate = generatedPaths.Claim(path);
                return new(candidate, [], [], [], CreateModuleScope(candidate, reachability.UncheckedReceivers), false);
            }
            foreach (var ((_, _, path), group) in documents.OrderBy(p => p.Key.Path, StringComparer.Ordinal)
                         .ThenBy(p => p.Key.Image.Name, StringComparer.Ordinal).ThenBy(p => p.Value[0].Key, StringComparer.Ordinal))
            {
                var plan = CreateFile(path);
                foreach (var item in group) owners.Add(item.Key, plan);
            }
            AssignUnlocated(modules, types, unlocated, owners, CreateFile);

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

        /// <summary>从已定位的文件向没有符号的依赖传播实际使用者。穿过另一个已定位类型时由其所属文件重新开始。</summary>
        /// <remarks>例如入口调用两个不同文档的类，两者再调用同一个框架实现。
        /// 将该实现塞回入口会生成两条反向导入，使无关的模块初始化相互依赖。</remarks>
        private static void AssignUnlocated(List<ModuleEmitPlan> modules, InternalTypePlan[] types,
            Dictionary<string, InternalTypePlan> unlocated, Dictionary<string, ModuleEmitPlan> owners,
            Func<string, ModuleEmitPlan> createFile)
        {
            if (unlocated.Count == 0) return;
            var consumers = new Dictionary<string, ModuleEmitPlan?>(StringComparer.Ordinal);
            var pending = new Stack<(string Key, ModuleEmitPlan? File)>();
            void Include(ModuleScope imports, ModuleEmitPlan? file)
            {
                foreach (var key in imports.ReferencedTypes)
                    if (unlocated.ContainsKey(key)) pending.Push((key, file));
            }
            foreach (var module in modules) Include(module.Imports, module);
            foreach (var type in types)
                if (owners.TryGetValue(type.Key, out var file)) Include(type.Imports, file);
            while (pending.TryPop(out var reference))
            {
                var (key, file) = reference;
                // 每个类型只需从未访问变为独占、再变为共享。循环引用也会收敛。
                if (consumers.TryGetValue(key, out var previous))
                {
                    if (previous == null || ReferenceEquals(previous, file)) continue;
                    file = null;
                }
                consumers[key] = file;
                Include(unlocated[key].Imports, file);
            }
            foreach (var (key, type) in unlocated)
                owners.Add(key, consumers[key] ?? createFile(TypeFile(type)));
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
            // 文件环既可能只是其他同文档声明造成的，也可能穿过入口或自举模块再回到派生类。
            // 每个闭合类型在合并前都有独立的导入作用域，可以用来区分这两种情况。
            var scopes = types.Select(t => t.Imports).Concat(declared.Values.Select(m => m.Imports)).ToArray();
            IEnumerable<(ModuleScope, ModuleScope)> References(ModuleScope source)
            {
                foreach (var path in source.ModuleDependencies)
                    if (declared.TryGetValue(path, out var module)) yield return (source, module.Imports);
                foreach (var name in source.ReferencedTypes)
                    if (byKey.TryGetValue(name, out var type)) yield return (source, type.Imports);
            }
            var groups = ModuleGraph.Components(scopes, scopes.SelectMany(References));
            // 只沿同一分量内的继承边合组。普通方法间的环可能覆盖整个应用，不能把它们全部合并。
            // 文件名分配按声明身份排序，此处基类未必在前。先沿已验证的继承链找到同分量中最高的基类。
            string Root(InternalTypePlan type)
            {
                var group = groups[type.Imports];
                while (type.BaseKey is { } parent && byKey.TryGetValue(parent, out var ancestor) &&
                    ReferenceEquals(group, groups[ancestor.Imports])) type = ancestor;
                return type.Key;
            }
            var families = types.ToLookup(Root, StringComparer.Ordinal);
            foreach (var key in bases.Select(k => Root(byKey[k])).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
            {
                var members = families[key].OrderBy(t => t.Key, StringComparer.Ordinal).ToArray();
                var current = owners[key];
                var target = !declared.ContainsKey(current.ModulePath) &&
                    types.All(t => !ReferenceEquals(owners[t.Key], current) || members.Contains(t))
                    ? current : createFile(TypeFile(byKey[key]));
                // 多个闭合派生类可能具有同一个首选名。按稳定类型身份分配，不能因冲突
                // 拆回相互依赖的文件，否则任一入口都可能在基类声明之前求值 extends。
                var scope = new JsNameScope();
                foreach (var (member, name) in scope.DeclareNumbered(members, t => t.Name,
                             unavailable: (t, n) => members.Any(m => m.Imports.CapturesType(t.Key, n))))
                {
                    member.Name = name;
                    owners[member.Key] = target;
                }
            }
        }

        private static string TypeFile(InternalTypePlan item)
        {
            var metadata = item.Type.Assembly.Metadata;
            var definition = metadata.GetTypeDefinition(item.Type.Handle);
            while (definition.IsNested) definition = metadata.GetTypeDefinition(definition.GetDeclaringType());
            var ns = metadata.GetString(definition.Namespace);
            return ModuleOutputPath.FromSource(ns, item.Name, [item.Name])!.Path;
        }
    }
}
