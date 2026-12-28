using System.Reflection;
using System.Reflection.Metadata;
using Acornima.Ast;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        private List<ModuleEmitPlan> PlanModules(IReadOnlySet<string>? topLevelAwaitModules)
        {
            var modulePlans = new List<ModuleEmitPlan>();
            var tlaPaths = new HashSet<string>(ModuleOutputPath.Comparer);
            if (topLevelAwaitModules is not null)
            {
                foreach (var path in topLevelAwaitModules)
                    if (ModuleOutputPath.TryNormalize(path, out var normalized, out _, catalog.Outputs.Paths))
                        tlaPaths.Add(normalized);
            }

            var modules = reachability.Modules
                .Select(static module => (Module: module, Path: JsNaming.NormalizePosix(module.OutputPath)))
                .OrderBy(static item => item.Path, StringComparer.Ordinal);
            foreach (var (module, normalizedPath) in modules)
            {
                if (string.IsNullOrEmpty(module.OutputPath)) continue;
                var plan = PlanModule(module, normalizedPath, tlaPaths.Contains(normalizedPath));
                if (plan is null) continue;
                if (reachability.IteratorImplementations != null)
                    plan.Imports.ReferencedTypes.ExceptWith(reachability.IteratorImplementations);
                modulePlans.Add(plan);
            }
            return modulePlans;
        }

        /// <summary>先规划闭包中的声明，再处理类型布局与局部初始化隐式引入的工厂。</summary>
        private List<InternalTypePlan> PlanDependencies(List<ModuleEmitPlan> plans)
        {
            var producers = catalog.Producers.OrderBy(m => m.OutputPath, StringComparer.Ordinal).ToArray();
            var declared = bindings.Entries.Where(e => e.SelfHosted != null)
                .ToLookup(e => (e.SelfHosted!.Assembly, e.SelfHosted.Handle));
            // 闭包中的直接调用先确定可见符号，避免无关声明影响内部方法的形参名。
            // 类型布局、默认值或另一模块可能稍后再请求同一生产者的其他方法。
            // 请求集合只增不减，按方法集合判定是否需要更新，最终每个声明类只保留一份计划。
            var planned = new Dictionary<ModuleRecord, (int Count, ModuleEmitPlan Plan)>();
            IncludeRequested();
            var types = PlanInternalTypes(plans.Concat(planned.Values.Select(item => item.Plan)));
            IncludeRequested();
            foreach (var module in producers)
                if (planned.TryGetValue(module, out var item)) plans.Add(item.Plan);
            return types;

            void IncludeRequested()
            {
                int before;
                do
                {
                    before = requirements.SelfHosted.Count;
                    foreach (var module in producers)
                    {
                        var assembly = module.Assembly;
                        var handles = assembly.Metadata.GetTypeDefinition(module.TypeHandle).GetMethods()
                            .Where(h => reachedPrivateMethods.Contains((assembly, h)) || requirements.SelfHosted.Contains((assembly, h)))
                            .ToArray();
                        if (handles.Length == 0 || planned.TryGetValue(module, out var prior) && prior.Count == handles.Length)
                            continue;
                        var implementations = handles.SelectMany(h => declared[(assembly, h)]).ToLookup(e => e.SelfHosted!.Handle);
                        var plan = PlanModule(module, module.OutputPath, false, implementations);
                        if (plan is null) return;
                        planned[module] = (handles.Length, plan);
                    }
                } while (before != requirements.SelfHosted.Count);
            }
        }

        private ModuleEmitPlan? PlanModule(ModuleRecord module, string modulePath, bool hasTopLevelAwait,
            ILookup<MethodDefinitionHandle, BindingEntry>? implementations = null)
        {
            var assembly = module.Assembly;
            var metadata = assembly.Metadata;
            var typeDef = metadata.GetTypeDefinition(module.TypeHandle);

            var memberNames = new Dictionary<string, string>(StringComparer.Ordinal);
            var hasOverloadError = false;
            void ReserveMember(string jsName, string display)
            {
                if (memberNames.TryAdd(jsName, display)) return;
                diagnostics.Add(new Diagnostic(DiagnosticIds.ExportedMethodOverload, DiagnosticSeverity.Error,
                    $"模块 {assembly.Name}::{module.TypeName} 存在同名方法重载或转义冲突：{memberNames[jsName]} 与 {display}（JS 标识符 '{jsName}'）。"));
                hasOverloadError = true;
            }
            // 先按元数据顺序检查冲突，保留诊断顺序。通过后按 JS 名称排序，固定输出顺序。
            var fields = PlanFields(module, ReserveMember);
            if (fields is null) return null;
            var methodsToEmit = new List<(MethodDefinitionHandle Handle, string JsName, Instantiation Inst, bool IsExport)>();
            MethodDefinitionHandle? cctorHandle = null;
            var emittedPrivateKeys = new HashSet<(MethodDefinitionHandle, string)>();

            foreach (var handle in typeDef.GetMethods())
            {
                var method = metadata.GetMethodDefinition(handle);
                var rawName = metadata.GetString(method.Name);
                if (rawName == ".cctor")
                {
                    cctorHandle = handle;
                    continue;
                }
                if (implementations is null ? ModuleRecord.IsExport(method) : implementations.Contains(handle))
                {
                    var jsName = TypePlan.ModuleMethodName(module, handle, rawName, [], formatter);
                    var sigText = assembly.MethodDisplayName(handle, formatter, Instantiation.Empty);
                    ReserveMember(jsName, sigText);
                    methodsToEmit.Add((handle, jsName, Instantiation.Empty, true));
                    continue;
                }

                foreach (var rm in reachedPrivateMethods[(assembly, handle)])
                {
                    if (!emittedPrivateKeys.Add((handle, rm.Inst.Key))) continue;
                    var jsName = TypePlan.ModuleMethodName(module, handle, rawName, rm.Inst.MethodArgs, formatter);
                    ReserveMember(jsName, rm.DisplayName);
                    methodsToEmit.Add((handle, jsName, rm.Inst, false));
                }
            }

            if (hasOverloadError) return null;
            methodsToEmit.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            var moduleImports = CreateModuleScope(modulePath, reachability.UncheckedReceivers);
            // 在分配导入别名之前预留全部成员，包括由字段隐式产生的 setter。
            foreach (var field in fields)
            {
                moduleImports.Reserve(field.JsName);
                if (field.Writable) moduleImports.Reserve(field.SetterName);
            }
            foreach (var entry in methodsToEmit) moduleImports.Reserve(entry.JsName);
            var loweredMethods = new List<(IrMethod Ir, bool IsExport)>();
            var cctorFieldReads = new HashSet<string>(StringComparer.Ordinal);

            foreach (var field in fields)
            {
                if (field.StructTypeJs is { } stj)
                    moduleImports.ReferencedTypes.Add(stj);
                else if (field.Literal is null)
                    moduleImports.CollectDefault(field.Type);
                if (field.IsStruct && field.Writable)
                    moduleImports.UseHelper(RuntimeOp.CopyValue);
            }

            var scope = NewScope(memberNames.Keys.ToHashSet(StringComparer.Ordinal));
            IrMethod? cctorIr = null;
            if (cctorHandle is { } ch)
            {
                cctorIr = Lower(scope, module, assembly, ch);
                if (cctorIr is null) return null;
                moduleImports.CollectImports(cctorIr, cctorFieldReads);
            }

            foreach (var entry in methodsToEmit)
            {
                var ir = Lower(scope, module, assembly, entry.Handle, entry.Inst);
                if (ir is null) return null;
                moduleImports.CollectImports(ir);
                loweredMethods.Add((ir, entry.IsExport));
            }

            var plan = new ModuleEmitPlan(modulePath, fields, loweredMethods, cctorIr, moduleImports, cctorFieldReads,
                hasTopLevelAwait, IsEntry: implementations is null);
            // 即使目标方法是纯叶函数，消去最后一次导入也会跳过模块初始化及其可能抛出的异常。
            if (implementations != null && !plan.HasInitializer)
                foreach (var (ir, _) in loweredMethods)
                    foreach (var entry in implementations[ir.MethodHandle])
                        frontend.Bindings.Observe(entry, ir);
            return plan;
        }

        private List<FieldPlan>? PlanFields(ModuleRecord module, Action<string, string> reserveMember)
        {
            var assembly = module.Assembly;
            var metadata = assembly.Metadata;
            var typeDef = metadata.GetTypeDefinition(module.TypeHandle);

            var fields = new List<FieldPlan>();
            foreach (var handle in typeDef.GetFields())
            {
                var field = metadata.GetFieldDefinition(handle);
                if (!field.Attributes.HasFlag(FieldAttributes.Static)) continue;
                var name = module.NameOf(handle, metadata.GetString(field.Name));
                var isPublic = field.Attributes.HasFlag(FieldAttributes.Public);
                var isReadOnly = field.Attributes.HasFlag(FieldAttributes.InitOnly);
                var isLiteral = field.Attributes.HasFlag(FieldAttributes.Literal);
                var type = field.DecodeSignature(formatter, Instantiation.Empty);
                var isStruct = TypeFacts.IsStructType(set, type, formatter);
                string? structTypeJs = null;
                if (isStruct && TypeFacts.TryResolve(set, assembly, type, out var fAsm, out var fDef))
                    structTypeJs = TypePlan.InternalTypeJsName(fAsm, fDef, type.Args);
                var jsName = JsNaming.EscapeModuleMember(name);
                reserveMember(jsName, name);
                Expression? literal = null;
                if (isLiteral)
                {
                    try
                    {
                        var constantHandle = field.GetDefaultValue();
                        if (constantHandle.IsNil) throw new BadImageFormatException("缺少 Constant 行");
                        var constant = metadata.GetConstant(constantHandle);
                        literal = Constant(metadata.GetBlobReader(constant.Value).ReadConstant(constant.TypeCode));
                    }
                    catch (Exception ex) when (ex is BadImageFormatException or ArgumentOutOfRangeException)
                    {
                        diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error,
                            $"模块 {module.TypeName} 的常量字段 {name} 无法解码：{ex.Message}"));
                        return null;
                    }
                }
                fields.Add(new FieldPlan(name, jsName, type, MarshallingTable.Field(type, formatter, isPublic),
                    isPublic, isReadOnly, literal, isStruct, structTypeJs));
            }
            fields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            return fields;
        }
    }
}
