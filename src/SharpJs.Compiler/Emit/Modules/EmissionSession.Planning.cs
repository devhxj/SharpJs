using System.Reflection;
using System.Reflection.Metadata;
using Acornima.Ast;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Reachability;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>直接调用由可达性队列发现。布局、隐式操作和恢复出的迭代器可再请求同一队列中的实现。</summary>
        /// <remarks>仅应用入口自动导出公开方法。自举方法按方法身份参与规划，最终公开性由跨模块引用决定。</remarks>
        private (List<ModuleEmitPlan> Modules, List<InternalTypePlan> Types) PlanDependencies(
            IReadOnlySet<string>? topLevelAwaitModules)
        {
            var tlaPaths = new HashSet<string>(ModuleOutputPath.Comparer);
            if (topLevelAwaitModules is not null)
            {
                foreach (var path in topLevelAwaitModules)
                    if (ModuleOutputPath.TryNormalize(path, out var normalized, out _))
                        tlaPaths.Add(normalized);
            }

            var declared = bindings.Entries.Where(e => e.SelfHosted != null)
                .ToLookup(e => (e.SelfHosted!.Assembly, e.SelfHosted.Handle));
            List<ModuleEmitPlan> plans;
            List<InternalTypePlan> types;
            do
            {
                var graphView = reachability;
                frontend.DelegateConversions = graphView.DelegateConversions;
                dispatchBridges = graphView.DispatchBridges.ToLookup(static b => b.Slot, static b => b.Receiver, StringComparer.Ordinal);
                reachedPrivateMethods = graphView.Methods
                    .Where(static m => m.Reason != "export" && !TypeFacts.IsOpenGeneric(m.Inst.TypeArgs) &&
                        !TypeFacts.IsOpenGeneric(m.Inst.MethodArgs))
                    .ToLookup(static m => (m.Assembly, m.Handle));
                var fields = graphView.Fields.Select(f => (f.Assembly, f.Handle)).ToHashSet();
                plans = [];
                foreach (var module in catalog.Roots.Concat(catalog.Producers).OrderBy(m => m.OutputPath, StringComparer.Ordinal))
                {
                    var entry = !bindings.IsProducer(module.Assembly);
                    var definition = module.Assembly.Metadata.GetTypeDefinition(module.TypeHandle);
                    if (!entry && !definition.GetMethods().Any(h => reachedPrivateMethods.Contains((module.Assembly, h))) &&
                        !definition.GetFields().Any(h => fields.Contains((module.Assembly, h)))) continue;
                    var plan = PlanModule(module, entry, entry && tlaPaths.Contains(module.OutputPath), fields);
                    if (plan == null) return (plans, []);
                    if (graphView.IteratorImplementations != null)
                        plan.Imports.ReferencedTypes.ExceptWith(graphView.IteratorImplementations);
                    plans.Add(plan);
                }

                types = PlanInternalTypes(plans);
                // 接口调用可能来自其他模块、内部类或委托，必须先看完本轮所有使用方。
                foreach (var plan in plans)
                    foreach (var (method, export) in plan.Methods)
                        plan.Imports.CollectIterator(method, export);
                foreach (var type in types)
                    foreach (var (method, _, _) in type.Methods)
                        type.Imports.CollectIterator(method, false);
            } while (!diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error) && graph.Include(requirements.Requested));

            // 初始化有可观察行为时，即便所有调用都能内联也不能省去模块求值。
            foreach (var plan in plans.Where(p => !p.IsEntry && !p.HasInitializer))
                foreach (var (ir, _) in plan.Methods)
                {
                    frontend.ObserveReferenceRead(ir);
                    foreach (var entry in declared[(ir.Assembly!, ir.MethodHandle)])
                        frontend.Bindings.Observe(entry, ir);
                }
            return (plans, types);
        }

        private ModuleEmitPlan? PlanModule(ModuleRecord module, bool entryModule, bool hasTopLevelAwait,
            HashSet<(LoadedAssembly, FieldDefinitionHandle)> reachedFields)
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
            var fields = PlanFields(module, ReserveMember, entryModule ? null : reachedFields);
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
                if (entryModule && ModuleRecord.IsExport(method))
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
            var moduleImports = CreateModuleScope(module.OutputPath, reachability.UncheckedReceivers);
            // 在分配导入别名之前预留全部成员，包括由字段隐式产生的 setter。
            foreach (var field in fields)
            {
                moduleImports.Reserve(field.JsName);
                if (field.Writable) moduleImports.Reserve(field.SetterName);
            }
            foreach (var entry in methodsToEmit) moduleImports.Reserve(entry.JsName);
            var loweredMethods = new List<(IrMethod Ir, bool IsExport)>();
            var cctorFieldReads = new HashSet<string>(StringComparer.Ordinal);

            var constructsDefault = false;
            foreach (var field in fields)
            {
                if (field.Literal is null) constructsDefault |= moduleImports.CollectDefault(field.Type).RequiresConstruction;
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

            return new ModuleEmitPlan(module.OutputPath, fields, loweredMethods, cctorIr, moduleImports, cctorFieldReads,
                hasTopLevelAwait, IsEntry: entryModule, ConstructsDefault: constructsDefault);
        }

        private List<FieldPlan>? PlanFields(ModuleRecord module, Action<string, string> reserveMember,
            HashSet<(LoadedAssembly, FieldDefinitionHandle)>? reachedFields)
        {
            var assembly = module.Assembly;
            var metadata = assembly.Metadata;
            var typeDef = metadata.GetTypeDefinition(module.TypeHandle);

            var fields = new List<FieldPlan>();
            foreach (var handle in typeDef.GetFields())
            {
                if (reachedFields != null && !reachedFields.Contains((assembly, handle))) continue;
                var field = metadata.GetFieldDefinition(handle);
                if (!field.Attributes.HasFlag(FieldAttributes.Static)) continue;
                var name = module.NameOf(handle, metadata.GetString(field.Name));
                var isPublic = field.Attributes.HasFlag(FieldAttributes.Public);
                var isReadOnly = field.Attributes.HasFlag(FieldAttributes.InitOnly);
                var isLiteral = field.Attributes.HasFlag(FieldAttributes.Literal);
                var type = field.DecodeSignature(formatter, Instantiation.Empty);
                var isStruct = TypeFacts.NeedsValueCopy(set, type, formatter);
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
                    isPublic, isReadOnly, literal, isStruct));
            }
            fields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            return fields;
        }
    }
}
