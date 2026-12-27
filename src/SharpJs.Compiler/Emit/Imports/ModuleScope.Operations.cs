using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class ModuleScope
    {
        /// <summary>在渲染前收集显式调用和隐式操作的依赖，仅为立即执行的初始化器记录跨模块读边。</summary>
        public void CollectImports(IrMethod ir, HashSet<string>? cctorFieldReads = null)
        {
            foreach (var parameter in ir.Parameters) Reserve(parameter.Name);

            if (ir.Assembly != null && StateMachineAdoption.Classify(ir.Assembly.Metadata, ir.MethodHandle).Kind == StateMachineKind.AsyncIterator)
                UseHelper(RuntimeOp.AsyncIterable);
            foreach (var local in ir.Locals)
                if (local.StructInitJsType is { } initType)
                    TypeImports.Add(initType);
                else
                    CollectDefault(local.Type);

            if (!ir.ExceptionRegions.IsDefaultOrEmpty)
            {
                if (ir.ExceptionRegions.Any(static r => r.Kind == ExceptionRegionKind.Catch && r.CatchTypeTag is not null))
                    UseHelper(RuntimeOp.IsInst);
                // The import list and the emitted body must agree on CLR search and cleanup policy.
                var plan = PlanExceptionScopes(ir, hasFilters);
                ExceptionPlans.Add(ir, plan);
                if (plan.Register)
                {
                    UseHelper(RuntimeOp.HandlerEnter);
                    UseHelper(RuntimeOp.HandlerLeave);
                    UseHelper(RuntimeOp.HandlerMatch);
                }
                if (plan is { SearchBeforeCleanup: true })
                {
                    UseHelper(RuntimeOp.UnwindSearch);
                    UseHelper(RuntimeOp.UnwindResume);
                }
            }
            foreach (var helper in Frontend.RecoveredHelpers(ir))
            {
                UseHelper(helper);
                if (helper is RuntimeOp.MemoryPinnedReference or RuntimeOp.MemoryGetPinnableReference) UseMemoryScope(ir);
            }
            foreach (var site in Frontend.Prepare(ir).Sites.Values)
                foreach (var op in site)
                    CollectOperation(ir, op, cctorFieldReads);
        }

        private void UseMemoryScope(IrMethod ir)
        {
            if (!MemoryScopes.Add(ir)) return;
            UseHelper(RuntimeOp.MemoryMark);
            UseHelper(RuntimeOp.MemoryRelease);
        }

        private void CollectOperation(IrMethod ir, BoundOperation op, HashSet<string>? cctorFieldReads)
        {
            if (op is BoundCall { Target: IrModuleCallTarget referenced }) Frontend.ObserveCall(referenced);
            if (op is BoundLoadFunction pointer) Frontend.ObservePointer(pointer);
            // 接口分派在槽缺失时回退到载体实现，两条分支共用一次接收者判空。
            if (op is BoundCall { InterfaceSlot: not null } or BoundRuntimeCall { InterfaceSlot: not null })
                UseHelper(RuntimeOp.NullCheck);
            // 复制与操作自身的依赖可以同时存在。跨模块写入的值由目标 setter 复制一次。
            switch (op)
            {
                case BoundLoadArg { NeedsClone: true }:
                case BoundStoreArg { NeedsClone: true }:
                case BoundLoadLocal { NeedsClone: true }:
                case BoundStoreLocal { NeedsClone: true }:
                case BoundLoadIndirect { NeedsClone: true }:
                case BoundStoreIndirect { NeedsClone: true }:
                case BoundLoadField { NeedsClone: true }:
                case BoundStoreField { NeedsClone: true }:
                case BoundMakeRef { NeedsClone: true }:
                case BoundLoadStaticField { NeedsClone: true }:
                case BoundStoreStaticField { NeedsClone: true, IsCrossModule: false }:
                case BoundCall { CloneReturn: true }:
                    UseHelper(RuntimeOp.CopyValue);
                    break;
            }

            switch (op)
            {
                case BoundMakeRef r:
                    UseHelper(RuntimeOp.ManagedReference);
                    if (r.NeedsTypesImport && r.TypeJsName is { } rtj) TypeImports.Add(rtj);
                    break;
                case BoundMakeModuleFieldRef r:
                    UseHelper(RuntimeOp.ManagedReference);
                    _imports.AddPeer(r.FromModulePath, r.JsName);
                    if (r.SetterName is { } setter)
                        _imports.AddPeer(r.FromModulePath, setter);
                    break;
                case BoundMakeFieldRef mf:
                    UseHelper(RuntimeOp.ManagedReference);
                    if (mf.FieldIsStruct) UseHelper(RuntimeOp.CopyValue);
                    if (!mf.ReceiverIsByRef && !mf.ReceiverIsValueType) UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundLoadStaticField { IsInternalTypeField: true, InternalTypeJsName: { } lti }:
                    TypeImports.Add(lti);
                    break;
                case BoundStoreStaticField { IsInternalTypeField: true, InternalTypeJsName: { } sti }:
                    TypeImports.Add(sti);
                    break;
                case BoundLoadStaticField { IsCrossModule: true, FromModulePath: { } target, JsName: var name }:
                    _imports.AddPeer(target, name);
                    cctorFieldReads?.Add(target);
                    break;
                case BoundStoreStaticField { IsCrossModule: true, FromModulePath: { } target, FieldName: var name }:
                    _imports.AddPeer(target, JsNaming.SetterName(name));
                    break;
                case BoundLoadField { ReceiverIsByRef: false, ReceiverIsValueType: false }:
                case BoundStoreField { ReceiverIsByRef: false, ReceiverIsValueType: false }:
                    UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundNewObj n:
                    TypeImports.Add(n.TypeJsName);
                    break;
                case BoundInitObj i:
                    TypeImports.Add(i.TypeJsName);
                    break;
                case BoundBox { Nullable: true }:
                    UseHelper(RuntimeOp.NullableBox);
                    break;
                case BoundUnboxAny { Nullable: true }:
                    UseHelper(RuntimeOp.NullableUnbox);
                    break;
                case BoundBox { ReferenceIdentity: false }:
                    UseHelper(RuntimeOp.Box);
                    break;
                case BoundUnboxAny { Type: StackType.ManagedRef }:
                    UseHelper(RuntimeOp.UnboxReference);
                    break;
                case BoundUnboxAny:
                    UseHelper(RuntimeOp.UnboxAny);
                    break;
                case BoundIsInst:
                    UseHelper(RuntimeOp.IsInst);
                    break;
                case BoundCastClass:
                    UseHelper(RuntimeOp.CastClass);
                    break;
                case BoundNewException:
                    UseHelper(RuntimeOp.NewException);
                    break;
                case BoundBinary b:
                    if (b.RequiredHelper is { } bh) UseHelper(bh);
                    break;
                case BoundConv c:
                    if (c.RequiredHelper is { } ch) UseHelper(ch);
                    break;
                case BoundCall { Target: IrBoundCallTarget { Binding: var binding } }:
                    CollectBinding(binding);
                    break;
                case BoundCall { Target: IrModuleCallTarget { IsCrossModule: true, FromModulePath: { } target, JsName: var name } }:
                    _imports.AddPeer(target, name);
                    break;
                case BoundCall { Target: IrInternalStaticCallTarget { TypeJsName: var tj, NeedsTypesImport: true } }:
                    TypeImports.Add(tj);
                    break;
                case BoundCall { Target: IrInstanceCallTarget inst }:
                    if (inst.NeedsTypesImport && (!inst.UseMemberAccess || inst.ConstrainedNeedsBox)) TypeImports.Add(inst.DeclaringTypeJsName);
                    if (inst.ConstrainedNeedsBox) UseHelper(RuntimeOp.Box);
                    else if (inst.RequiresNullCheck && !inst.ReceiverIsValueType) UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundRuntimeCall rc:
                    UseHelper(rc.Operation);
                    if (rc.Operation is RuntimeOp.MemoryLocAlloc or RuntimeOp.MemoryPinnedReference or RuntimeOp.MemoryRvaPointer)
                        UseMemoryScope(ir);
                    if (rc.StructFactory is { } factoryType) TypeImports.Add(factoryType);
                    if (rc.TaskType != null) UseHelper(RuntimeOp.TagTask);
                    if (rc.CloneReturn) UseHelper(RuntimeOp.CopyValue);
                    break;
                case BoundLoadFunction lf:
                    if (lf.IsCrossModule && lf.FromModulePath is { } lfTarget && lf.MethodJsName is { } lfName)
                    {
                        _imports.AddPeer(lfTarget, lfName);
                    }
                    if (lf.NeedsTypesImport && lf.InternalTypeJsName is { } lfType) TypeImports.Add(lfType);
                    if (lf.IsVirtual) UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundNewDelegate:
                    UseHelper(RuntimeOp.DelegateCreate);
                    break;
                case BoundInvokeDelegate id:
                    UseHelper(RuntimeOp.NullCheck);
                    if (id.CloneReturn) UseHelper(RuntimeOp.CopyValue);
                    break;
                case BoundNewArray na:
                    UseHelper(RuntimeOp.NewArr);
                    if (!na.CovariantTags.IsDefaultOrEmpty) UseHelper(RuntimeOp.TagArray);
                    if (na.StructTypeJs is { } nast) TypeImports.Add(nast);
                    break;
                case BoundArrayLength:
                    UseHelper(RuntimeOp.LdLen);
                    break;
                case BoundLoadElem:
                    UseHelper(RuntimeOp.LdElem);
                    break;
                case BoundStoreElem:
                    UseHelper(RuntimeOp.StElem);
                    break;
                case BoundArrayElemRef:
                    UseHelper(RuntimeOp.LdElemA);
                    break;
            }
        }

        private void CollectBinding(BindingEntry binding)
        {
            if (binding.Kind is BindingKind.Inline or BindingKind.Alias) return;
            if (binding.SelfHosted is not null)
            {
                UseSelfHosted(binding);
                return;
            }

            _imports.AddNamed(JsNaming.RelativeSpecifier(fromModulePath, Outputs.Runtime), binding.RuntimeExport);
            requirements.Bindings.TryAdd(binding.RuntimeExport, binding);
            if (binding.HelperDependencies is { Length: > 0 } deps)
                requirements.Helpers.UnionWith(deps);
        }
    }
}
