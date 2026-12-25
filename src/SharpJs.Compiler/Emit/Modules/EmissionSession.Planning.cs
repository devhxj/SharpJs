using System.Reflection;
using System.Reflection.Metadata;
using Acornima.Ast;
using SharpJs.Compiler.Diagnostics;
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
                    plan.Imports.TypeImports.ExceptWith(reachability.IteratorImplementations);
                modulePlans.Add(plan);
            }
            return modulePlans;
        }

        private ModuleEmitPlan? PlanModule(ModuleRecord module, string modulePath, bool hasTopLevelAwait)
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
                if (ModuleRecord.IsExport(method))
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
            var moduleImports = CreateModuleScope(modulePath);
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
                    moduleImports.TypeImports.Add(stj);
                else if (field.Literal is null)
                    moduleImports.CollectDefault(field.Type);
                if (field.IsStruct && field.Writable)
                    moduleImports.UseHelper(RuntimeOp.CopyValue);
            }

            var scope = new IrBuilder.LoweringScope(memberNames.Keys.ToHashSet(StringComparer.Ordinal), symbols: symbols);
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

            return new ModuleEmitPlan(modulePath, fields, loweredMethods, cctorIr, moduleImports, cctorFieldReads, hasTopLevelAwait);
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
                fields.Add(new FieldPlan(name, jsName, type, MarshallingTable.For(type), isPublic, isReadOnly, literal, isStruct, structTypeJs));
            }
            fields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            return fields;
        }
    }
}
