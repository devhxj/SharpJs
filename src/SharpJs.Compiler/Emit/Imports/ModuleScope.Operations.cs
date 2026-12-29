using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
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

            if (ir.StateMachine?.Kind == StateMachineKind.AsyncIterator)
                UseHelper(RuntimeOp.AsyncIterable);
            if (ir.Iterator != null && ir.IsInstance && ir.Parameters[0].IsValueType)
                UseHelper(RuntimeOp.CopyValue);
            var (sites, helpers, locals) = Frontend.Dependencies(ir);
            foreach (var local in locals)
                if (local.StructInitJsType is { } initType)
                    ReferencedTypes.Add(initType);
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
            foreach (var helper in helpers) UseHelper(helper);
            foreach (var site in sites)
                foreach (var op in site)
                    CollectOperation(op, cctorFieldReads);
        }

        /// <summary>看完跨模块调用和委托后决定是否需要托管游标。收集依赖和生成包装使用同一决策。</summary>
        public void CollectIterator(IrMethod ir, bool isExport)
        {
            if (ir.Iterator is not { } iterator || isExport && !Frontend.HasManagedCaller(ir)) return;
            // 纯查询直接消费 Symbol.iterator。只有显式接口枚举、类型测试或直接游标会观察托管状态。
            if (SuspensionShape.Classify(ir.ReturnType).Reusable && iterator.Interfaces == null && !requirements.OpensIterators)
                return;
            requirements.ManagedIterators.Add(ir);
            UseHelper(RuntimeOp.IteratorCursor);
            if (iterator.ElementBox is IrBuilder.EnumDescriptor) UseHelper(RuntimeOp.EnumToString);
            if (iterator.ElementBox != null) CollectDefault(iterator.Element!);
        }

        private void CollectArray(IrArrayLayout layout, int rank)
        {
            UseHelper(IrArrayLayout.Allocation(rank));
            if (layout.NeedsTags) UseHelper(RuntimeOp.TagArray);
            if (layout.ElementBox is IrBuilder.EnumDescriptor) UseHelper(RuntimeOp.EnumToString);
            if (layout.ElementDefault is { } element) CollectDefault(element);
        }

        private void CollectOperation(BoundOperation op, HashSet<string>? cctorFieldReads, bool addressTaken = false)
        {
            if (op is BoundCall { Target: IrModuleCallTarget referenced })
                Frontend.ObserveCall(referenced, addressTaken);
            // 接口和框架虚调用在槽缺失时回退到载体实现，两条分支共用接收者判空。
            if (op is BoundCall { DispatchSlot: not null } or BoundRuntimeCall { DispatchSlot: not null })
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
                case BoundLoadConst { Value: IrBuilder.EnumDescriptor }:
                    // 格式化函数是表中的共享引用。没有枚举表的 Object.ToString 不引入枚举算法。
                    UseHelper(RuntimeOp.EnumToString);
                    break;
                case BoundMakeRef r:
                    UseHelper(RuntimeOp.ManagedReference);
                    if (r.TypeJsName is { } rtj) ReferencedTypes.Add(rtj);
                    break;
                case BoundMakeModuleFieldRef r:
                    UseHelper(RuntimeOp.ManagedReference);
                    _imports.AddPeer(r.FromModulePath, r.JsName);
                    if (r.SetterName is { } setter)
                        _imports.AddPeer(r.FromModulePath, setter);
                    break;
                case BoundMakeFieldRef mf:
                    UseHelper(RuntimeOp.ManagedReference);
                    if (mf.FieldIsStruct)
                    {
                        UseHelper(RuntimeOp.CopyValue);
                        UseHelper(RuntimeOp.StoreStructField);
                    }
                    if (!mf.ReceiverIsByRef && !mf.ReceiverIsValueType) UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundLoadStaticField { IsInternalTypeField: true, InternalTypeJsName: { } lti }:
                    ReferencedTypes.Add(lti);
                    break;
                case BoundStoreStaticField { IsInternalTypeField: true, InternalTypeJsName: { } sti }:
                    ReferencedTypes.Add(sti);
                    break;
                case BoundLoadStaticField { IsCrossModule: true, FromModulePath: { } target, JsName: var name }:
                    _imports.AddPeer(target, name);
                    cctorFieldReads?.Add(target);
                    break;
                case BoundStoreStaticField { IsCrossModule: true, FromModulePath: { } target, FieldName: var name }:
                    _imports.AddPeer(target, JsNaming.SetterName(name));
                    break;
                case BoundStoreField store:
                    if (store.NeedsClone) UseHelper(RuntimeOp.StoreStructField);
                    if (!store.ReceiverIsByRef && !store.ReceiverIsValueType) UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundLoadField { ReceiverIsByRef: false, ReceiverIsValueType: false }:
                    UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundNewObj n:
                    ReferencedTypes.Add(n.TypeJsName);
                    break;
                case BoundInitObj i:
                    ReferencedTypes.Add(i.TypeJsName);
                    break;
                case BoundBox { Nullable: true }:
                    UseHelper(RuntimeOp.NullableBox);
                    break;
                case BoundBox { ReferenceIdentity: false }:
                    UseHelper(RuntimeOp.Box);
                    break;
                case BoundUnboxAny unbox:
                    UseHelper(unbox.Helper);
                    if (unbox is { IsValueType: true, Nullable: false, Type: StackType.ManagedRef or StackType.ValueType })
                        UseHelper(RuntimeOp.UnboxValue);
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
                case BoundCall { Target: { Web: { Arguments.IsDefault: false } host } target }:
                    if (target is IrHostCallTarget { RequiresNullCheck: true }) UseHelper(RuntimeOp.NullCheck);
                    // 数组展开后只对单个动态值投影。最终 ESTree 未引用的名字由 ModulePruning 删除。
                    foreach (var argument in host.Arguments)
                    {
                        if (argument == HostArgument.SpreadValues) UseHelper(RuntimeOp.HostArguments);
                        if (argument is HostArgument.Value or HostArgument.SpreadValues) UseHelper(RuntimeOp.HostValue);
                    }
                    break;
                case BoundCall { Target: IrBoundCallTarget target }:
                    UseSelfHosted(target.Binding.SelfHosted!);
                    if (target.OpensIterator) requirements.OpensIterators = true;
                    if (target.TaskType != null) UseHelper(RuntimeOp.TagTask);
                    if (target.ArrayFactory is { } factory)
                    {
                        Reserve("$length");
                        CollectArray(factory, 1);
                    }
                    break;
                case BoundCall { Target: IrModuleCallTarget { IsCrossModule: true, FromModulePath: { } target, JsName: var name } }:
                    _imports.AddPeer(target, name);
                    break;
                case BoundCall { Target: IrInternalStaticCallTarget { TypeJsName: var tj } }:
                    ReferencedTypes.Add(tj);
                    break;
                case BoundCall { Target: IrInstanceCallTarget inst }:
                    if (inst.HasManagedOwner && (!inst.UseMemberAccess || inst.ConstrainedNeedsBox)) ReferencedTypes.Add(inst.DeclaringTypeJsName);
                    if (inst.ConstrainedNeedsBox) UseHelper(RuntimeOp.Box);
                    else if (inst.RequiresNullCheck && !inst.ReceiverIsValueType) UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundRuntimeCall rc:
                    UseHelper(rc.Operation);
                    if (rc.StorageRead is { } read) UseHelper(read.Operation);
                    if (rc.TaskType != null) UseHelper(RuntimeOp.TagTask);
                    if (rc.CloneReturn) UseHelper(RuntimeOp.CopyValue);
                    break;
                case BoundLoadFunction { Invocation: var body } lf:
                    // 委托的词法作用域可能遮蔽同名导入。调用体没有立即执行的静态初始化读边。
                    foreach (var name in body.Parameters) Reserve(name);
                    foreach (var (name, value) in body.Prefix)
                    {
                        if (name != null) Reserve(name);
                        CollectOperation(value.Operation, null);
                    }
                    if (body.Result is Instruction result)
                        CollectOperation(result.Operation, null, addressTaken: true);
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
                    CollectArray(na.Layout, na.Rank);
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
                case BoundArrayElemRef address:
                    UseHelper(RuntimeOp.LdElemA);
                    // 即时读取和结构体接收者可共用受检的元素读取。最终只保留 ESTree 中实际引用的入口。
                    if (address.ExpectedElementType == null) UseHelper(RuntimeOp.LdElem);
                    break;
            }
        }
    }
}
