using System.Reflection;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>从实际引用传播使用者。基类、字段、接口桥和方法体均可使一个类型被多个入口共享。</summary>
        /// <remarks>使用者集合决定共享范围。只有同一文件中无法共存的声明才拆出独立模块。
        /// 归属确定前，依赖、基类和闭合实例均使用 CIL 身份，导入局部名不参与计算。</remarks>
        private void AssignTypes(List<ModuleEmitPlan> modules, List<InternalTypePlan> types, GeneratedModulePaths paths)
        {
            var byKey = types.ToDictionary(t => t.Key, StringComparer.Ordinal);
            if (reachability.DynamicTargets is { } targets)
            {
                var registrations = types.ToLookup(t => t.Type.RuntimeTag, t => t.Key, StringComparer.Ordinal);
                var dynamicModules = modules.SelectMany(m => m.Dynamic.Select(d => (d.Tag, m.ModulePath)))
                    .ToDictionary(m => m.Tag, m => m.ModulePath, StringComparer.Ordinal);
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
                    foreach (var initializer in module.Initializers) Include(module.Imports, initializer);
                    foreach (var (ir, _) in module.Methods) Include(module.Imports, ir);
                }
                foreach (var type in types)
                    foreach (var (ir, _, _) in type.Methods) Include(type.Imports, ir);
            }
            var pending = new Stack<string>();
            var constructors = types.Where(t => t.Type.Handle == t.Type.Assembly.ModuleType && t.Methods.Any(m => m.IsCctor))
                .ToDictionary(t => t.Type.Assembly, t => t.Key);
            foreach (var module in modules)
            {
                foreach (var name in module.Imports.ReferencedTypes) pending.Push(name);
                foreach (var declaration in module.Declarations) IncludeConstructor(declaration.Assembly);
                while (pending.TryPop(out var name))
                {
                    if (!byKey.TryGetValue(name, out var type) || !type.Users.Add(module.ModulePath)) continue;
                    IncludeConstructor(type.Type.Assembly);
                    foreach (var dependency in type.Imports.ReferencedTypes) pending.Push(dependency);
                }

                // 同一托管映像可分散在多个 ESM。所有入口共用模块类型的单次初始化和失败缓存，
                // 也要把初始化器独有的依赖放入归属计算。真实调用顺序保留在原 .cctor 的 CIL 中。
                void IncludeConstructor(LoadedAssembly assembly)
                {
                    if (!constructors.TryGetValue(assembly, out var key) || module.ModuleConstructors.Contains(key)) return;
                    module.ModuleConstructors.Add(key);
                    module.Imports.ReferencedTypes.Add(key);
                    pending.Push(key);
                }
            }

            var emitted = types.Where(t => t.Users.Count != 0).OrderBy(t => t.Key, StringComparer.Ordinal).ToArray();
            // 先确定所有文件，再将闭合类型键映射到其声明。类方法和入口共用同一个文件导入表。
            var locations = PlaceTypes(modules, emitted, paths);
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return;
            var plans = modules.ToDictionary(m => m.ModulePath, ModuleOutputPath.Comparer);
            frontend.Bindings.Components.BeginPlan();
            foreach (var type in emitted)
            {
                var owner = locations[type.Key];
                catalog.TypeOwners.Add(type.Key, new(owner.ModulePath, type.Name));
                if (type is { Initializer: Initialization.StaticBlock, BaseKey: null, InstanceFields.Count: 0,
                        RegisterDynamicType: false, DynamicMembers: null, Bridges.Count: 0 })
                    frontend.Bindings.Lambdas.RegisterCache(type.Type.Assembly, type.Type.Handle, type.Key,
                        type.Methods.Single(m => m.IsCctor).Method, type.StaticFields.Select(f => (f.Handle, f.JsName)));
                else if (type is { Initializer: Initialization.None, BaseKey: null, InstanceFields.Count: 0,
                        StaticFields.Count: > 0, Methods.Count: 0, RegisterDynamicType: false, DynamicMembers: null, Bridges.Count: 0 })
                    frontend.Bindings.MethodGroups.Register(type.Type.Assembly, type.Type.Handle, type.Key,
                        type.StaticFields.Select(f => (f.Handle, f.JsName)));
                else if (type is { Initializer: Initialization.None, BaseKey: null, StaticFields.Count: 0,
                         InstanceFields.Count: > 0, IsStruct: false, RegisterDynamicType: false, DynamicMembers: null,
                         Bridges.Count: 0 } && type.Methods.Count(m => m.Factory != null) == 1)
                {
                    var (constructor, _, factory) = type.Methods.Single(m => m.Factory != null);
                    if (type.CanAllocateDuringDeclaration(factory!))
                        frontend.Bindings.Lambdas.RegisterFrame(type.Type.Assembly, type.Type.Handle, type.Key,
                            type.InstanceFields.Select(f => (f.Handle, f.JsName)));
                    else if (CanSplit(type))
                        frontend.Bindings.Components.Register(type.Key, factory!, constructor, type.InstanceFields.Count,
                            type.Methods.Select(m => m.Method));
                }
                owner.Imports.Include(type.Imports);
                owner.Imports.Reserve(type.Name);
            }
            frontend.VerifyMethodGroupCaches();

            // 只读、密封且直接继承 object 才能把已验证的读取绑定到构造时的确切槽。
            bool CanSplit(InternalTypePlan type)
            {
                var image = type.Type.Assembly;
                var definition = image.Metadata.GetTypeDefinition(type.Type.Handle);
                return !type.ArrayValue && !type.PrivateSlot && (definition.Attributes & TypeAttributes.Sealed) != 0 &&
                    type.InstanceFields.TrueForAll(f => !f.RequiresConstruction && !f.IsStruct &&
                        (image.Metadata.GetFieldDefinition(f.Handle).Attributes & FieldAttributes.InitOnly) != 0) &&
                    !definition.BaseType.IsNil && FrameworkTypeInfo.IsObject(set, image,
                        TokenResolver.TypeOf(image, definition.BaseType, formatter, new(type.Type.TypeArgs, [])));
            }

            // 只有被别的文件读取的类需要导出。同一文件内的其他声明不进入 ESM 导出面。
            foreach (var plan in modules)
                foreach (var key in plan.Imports.ReferencedTypes)
                    if (locations.TryGetValue(key, out var target) && target != plan)
                        byKey[key].Exported = true;
            // 初始化入口需要在最终构造阶段使用，但导入绑定由 EmitModules 在最终 ILAst
            // 依赖收集完成后统一执行。
            foreach (var plan in modules) plan.Imports.PrepareInitializers(plan);
        }
    }
}
