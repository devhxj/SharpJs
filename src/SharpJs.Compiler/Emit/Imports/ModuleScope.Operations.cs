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
        /// <summary>在渲染前收集显式调用和隐式操作的依赖。初始化时实际执行的读边由模块图分析。</summary>
        public void CollectImports(IrMethod ir, bool isExport = false)
        {
            using var scope = EnterMethod(ir);
            if (isExport)
            {
                CollectProjection(ir.ReturnMarshal);
                if (ir.ReturnMarshal.IteratorElement is { } element) CollectProjection(element);
                foreach (var parameter in ir.Parameters) CollectProjection(parameter.Marshal);
            }

            if (ir.StateMachine?.Kind == StateMachineKind.AsyncIterator)
                UseHelper(RuntimeOp.AsyncIterable);
            if (ir.AsyncResult != null)
            {
                // 在闭包确定前登记恢复点。托管入口和独立导出共享 GetResult，最终只保留实际调用。
                UseHelper(RuntimeOp.StartAsync);
                if (ir.ReturnMarshal.PromiseResult is { } result) CollectProjection(result);
            }
            if (ir.Iterator != null && ir.IsInstance && ir.Parameters[0].IsValueType)
                UseHelper(RuntimeOp.CopyValue);
            var (sites, helpers, locals) = Frontend.Dependencies(ir);
            CollectBody(ir, sites, helpers, locals, Frontend.IteratorBody(ir));
        }

        /// <summary>由最终 ILAst 补充依赖。原始调用站点已登记，不能把改写结果再当成新的托管调用。</summary>
        private sealed class FinalDependencies(ModuleScope module, StructuredMethodIr method) : LexicalFlowVisitor
        {
            private readonly HashSet<ILInstruction> visited = new(ReferenceEqualityComparer.Instance);
            private HashSet<(ILVariable Receiver, string Field)>? addressedFields;
            private bool repeating;

            internal void Collect() => Visit(method.Body, Root);

            protected override void Visit(Flow? flow, Scope scope)
            {
                var outer = repeating;
                repeating |= flow is For or ForEach or While or DoWhile or Forever or Dispatch;
                base.Visit(flow, scope);
                repeating = outer;
            }

            protected override void Read(ILInstruction instruction, Scope scope) => Read(instruction, scope, null);

            private void Read(ILInstruction instruction, Scope scope, Instruction? parent)
            {
                // 共享常量可能出现在不同实参位置。先按调用登记，再对指令本身去重。
                if (instruction is Instruction { Operation: BoundLoadConst { Value: ReflectionInput data } })
                    module.UseReflection(data, parent);
                if (!visited.Add(instruction)) return;
                if (instruction is DelegateValue binding)
                {
                    // 合并取址和构造后，方法指针不再是 Children 的一项。保留其实际调用目标。
                    module.CollectOperation(binding.Method, observeCall: false);
                    if (!module.UsesWorkers && binding.FixedMethod != null)
                        module.UseHelper(RuntimeOp.DelegateBindInstance);
                }
                if (instruction is Instruction node)
                {
                    module.CollectOperation(node.Operation, observeCall: false);
                    // CopyFacts 可把提前统计的地址消成普通读。只为最终仍会反复传出的存储生成共享引用。
                    if (repeating && node.Operation is BoundMakeRef address && method.LocalStorage(address) is { } slot)
                        slot.MayRepeatAddress = true;
                    if (!module.UsesWorkers && node.Operation is BoundMakeFieldRef field &&
                        node.StableFieldReceiver is { } owner &&
                        (repeating || !(addressedFields ??= []).Add((owner, field.FieldJsName))))
                        (owner.RepeatedFields ??= new(StringComparer.Ordinal)).TryAdd(field.FieldJsName, field);
                }
                if (instruction is ContainerValue region) Visit(region.Body, scope);
                var outer = repeating;
                repeating |= instruction is ExpressionFactoryValue;
                foreach (var child in instruction.Children) Read(child, scope, instruction as Instruction);
                repeating = outer;
            }
        }

        private void UseReflection(ReflectionInput data, Instruction? parent)
        {
            var table = requirements.Reflection;
            table.Request(data, parent);
            _imports.AddPeer(table.Path, table.Name(data));
        }

        /// <summary>恢复的 async 正文可能会因协议不等价而拒绝。先登记候选依赖，实际引用由最终 ESTree 裁剪。</summary>
        public void CollectStateMachine(IrMethod ir, StateMachineBindings body)
        {
            using var scope = EnterMethod(ir);
            if (body.ManagedAsync)
            {
                UseHelper(RuntimeOp.StartAsync);
                if (ir.ReturnMarshal.PromiseResult is { } result) CollectProjection(result);
            }
            else if (body.Awaits.Count != 0) UseHelper(RuntimeOp.AwaiterPromise);
            CollectBody(ir, body.Operations, body.Body.Dependencies.Helpers(new(set, ir.Instantiation)), body.Locals, body);
        }

        private void CollectBody(IrMethod ir, IEnumerable<BoundOperation[]> sites, IReadOnlyList<RuntimeOp> helpers,
            IEnumerable<IrLocal> locals, StateMachineBindings? iteration)
        {
            foreach (var local in locals)
                if (local.StructInitTypeKey is { } initType)
                    UseType(initType);
                else
                    CollectDefault(local.Type);

            var regions = iteration?.Clauses ?? ir.ExceptionRegions;
            if (!regions.IsDefaultOrEmpty)
            {
                if (regions.Any(static r => r.Kind == ExceptionRegionKind.Catch && r.CatchTypeTag is not null))
                    UseHelper(RuntimeOp.IsInst);
                // The import list and the emitted body must agree on CLR search and cleanup policy.
                var plan = iteration == null ? PlanExceptionScopes(ir, hasFilters) : iteration.PlanExceptionScopes(hasFilters);
                ExceptionPlans.Add(ir, plan);
                if (plan.Register)
                {
                    UseHelper(RuntimeOp.HandlerEnter);
                    UseHelper(RuntimeOp.HandlerLeave);
                    UseHelper(RuntimeOp.HandlerMatch);
                    if (iteration != null || ir.AsyncResult != null) UseHelper(RuntimeOp.HandlerResume);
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
                    CollectOperation(op);
        }

        /// <summary>看完跨模块调用和委托后决定是否需要托管游标。收集依赖和生成包装使用同一决策。</summary>
        public void CollectIterator(IrMethod ir, bool isExport)
        {
            if (ir.Iterator is not { } iterator || isExport && !Frontend.HasManagedCaller(ir)) return;
            using var scope = EnterMethod(ir);
            // 纯查询直接消费 Symbol.iterator。只有显式接口枚举、类型测试或直接游标会观察托管状态。
            if (SuspensionShape.Classify(ir.ReturnType).Reusable && iterator.Interfaces == null && !requirements.OpensIterators &&
                !(isExport && ir.ReturnMarshal.IteratorElement?.NeedsBoundaryWrapper == true))
                return;
            requirements.ManagedIterators.Add(ir);
            UseHelper(RuntimeOp.IteratorCursor);
            if (iterator.ElementBox is IrBuilder.EnumDescriptor) UseHelper(RuntimeOp.EnumToString);
            if (iterator.ElementBox != null) CollectDefault(iterator.Element!);
        }

        internal void CollectArray(IrArrayLayout layout, int rank)
        {
            if (UsesWorkers && layout.TypedArrayCtor != null) UseHelper(RuntimeOp.WorkerVectorConstructor);
            UseHelper(IrArrayLayout.Allocation(rank));
            if (layout.ElementBox != null || !ArrayTags(layout, rank).IsEmpty) UseHelper(RuntimeOp.TagArray);
            if (layout.ElementBox is IrBuilder.EnumDescriptor) UseHelper(RuntimeOp.EnumToString);
            if (layout.ElementDefault is { } element) CollectDefault(element);
        }

        /// <summary>按最终 IR 的值转换登记所需类型。嵌套布局由外层类型的方法引用，不进入调用模块的导入表。</summary>
        public void CollectProjection(MarshalSpec spec)
        {
            if ((spec.NullableValue ?? spec).Kind == ValueKind.Decimal) UseHelper(RuntimeOp.DecimalInput);
            if (spec.ArrayElement != null) UseHelper(RuntimeOp.ExportArray);
            if (spec.InboundArray is { } array)
            {
                requirements.InboundVectors.Add(formatter.GetSZArrayType(array.Element));
                UseHelper(RuntimeOp.AdoptArray);
                CollectArray(array, 1);
            }
            if ((spec.InboundArray?.Nested ?? spec.ArrayElement) is { } item) CollectProjection(item);
            if (spec.StructLayout is not { } layout) return;
            UseType(layout.ClassKey);
            Register(layout);

            void Register(StructProjection.Layout current)
            {
                if (!requirements.Structures.TryAdd(current.ClassKey, current)) return;
                foreach (var field in current.Members)
                {
                    var component = field.Marshal;
                    while (component.ArrayElement is { } element) component = element;
                    if (component.StructLayout is { } child) Register(child);
                }
            }
        }

        public void CollectProjection(WebSignature signature)
        {
            CollectProjection(signature.Result);
            foreach (var parameter in signature.Parameters) CollectProjection(parameter);
        }

        public void CollectModuleCall(IrModuleCallTarget target, bool addressTaken, bool observeCall = true)
        {
            if (observeCall) Frontend.ObserveCall(target, addressTaken);
            if (target.Web != null) CollectProjection(target.Web);
            if (target is { IsBoundary: true, ReturnMarshal.ArrayElement: not null })
                UseHelper(RuntimeOp.ArraySource);
        }

        private void CollectOperation(BoundOperation op, bool addressTaken = false, bool observeCall = true)
        {
            var projection = op switch
            {
                BoundCall call when call.Target is not IrModuleCallTarget => call.Target.Web,
                BoundNewDelegate creation => creation.Boundary,
                BoundInvokeDelegate invocation => invocation.Boundary,
                _ => null
            };
            if (projection != null) CollectProjection(projection);
            if (op is BoundCall { Target: IrHostCallTarget { Member: { Import: { } source, Name: var imported } } })
                _imports.AddExternal(source, imported);
            if (op is BoundCall { Target: IrModuleCallTarget referenced })
                CollectModuleCall(referenced, addressTaken, observeCall);
            if (observeCall && op is BoundCall { Target: IrInternalStaticCallTarget local })
                Frontend.ObserveCall(local, addressTaken);
            // 接口和框架虚调用在槽缺失时回退到载体实现，两条分支共用接收者判空。
            // Shape 的 callvirt 判空与宿主实参投影相互独立，内部存储访问同样需要判空。
            if (op is BoundDispatchCall { DispatchSlot: not null } or
                BoundCall { Target: IrHostCallTarget { RequiresNullCheck: true } })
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
                    CollectReference(r.Target is IrMemberReferenceTarget or IrNamedReferenceTarget, r.Target is IrThisReferenceTarget);
                    if (r.TypeKey is { } rtj) UseType(rtj);
                    break;
                case BoundMakeModuleFieldRef r:
                    CollectReference(field: true);
                    CollectModuleField(r.FromModulePath, r.JsName);
                    if (r.SetterName is { } setter)
                        _imports.AddPeer(r.FromModulePath, setter);
                    break;
                case BoundMakeFieldRef mf:
                    CollectReference(field: true);
                    if (mf.FieldIsStruct)
                    {
                        UseHelper(RuntimeOp.CopyValue);
                        UseHelper(RuntimeOp.StoreStructField);
                    }
                    if (!mf.ReceiverIsByRef && !mf.ReceiverIsValueType) UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundLoadStaticField { IsInternalTypeField: true, InternalTypeKey: { } lti }:
                    UseType(lti);
                    break;
                case BoundStoreStaticField { IsInternalTypeField: true, InternalTypeKey: { } sti }:
                    UseType(sti);
                    break;
                case BoundLoadStaticField { IsCrossModule: true, FromModulePath: { } target, JsName: var name }:
                    CollectModuleField(target, name);
                    break;
                case BoundStoreStaticField { IsCrossModule: true, FromModulePath: { } target, SetterName: { } setterName }:
                    _imports.AddFieldStore(target, setterName);
                    break;
                case BoundStoreField store:
                    if (store.NeedsClone) UseHelper(RuntimeOp.StoreStructField);
                    if (!store.ReceiverIsByRef && !store.ReceiverIsValueType) UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundLoadField { ReceiverIsByRef: false, ReceiverIsValueType: false }:
                    UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundNewObj n:
                    UseType(n.TypeKey);
                    break;
                case BoundInitObj i:
                    UseType(i.TypeKey);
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
                case BoundCall { Target.Web: { Arguments.IsDefault: false } host }:
                    // 数组展开后只对单个动态值投影。最终 ESTree 未引用的名字由 ModulePruning 删除。
                    foreach (var argument in host.Arguments)
                    {
                        if (argument == HostArgument.SpreadValues) UseHelper(RuntimeOp.HostArguments);
                        if (argument is HostArgument.Value or HostArgument.SpreadValues) UseHelper(RuntimeOp.HostValue);
                    }
                    break;
                case BoundCall { Target: IrBoundCallTarget target }:
                    UseSelfHosted(target.Binding.SelfHosted!);
                    foreach (var (_, signature, _) in target.Callbacks)
                        if (signature != null) CollectProjection(signature);
                    if (target.OpensIterator) requirements.OpensIterators = true;
                    if (target.TaskType != null) UseHelper(RuntimeOp.TagTask);
                    if (target.ArrayFactory is { } factory) CollectArray(factory, 1);
                    foreach (var storage in target.Storage)
                        if (storage.Format == null) CollectDefault(storage.Type);
                    if (target.ValueProjection is { } resultProjection) CollectProjection(resultProjection);
                    break;
                case BoundCall { Target: IrModuleCallTarget { IsCrossModule: true, FromModulePath: { } target, JsName: var name } }:
                    _imports.AddPeer(target, name);
                    break;
                case BoundCall { Target: IrInternalStaticCallTarget { TypeKey: var tj } }:
                    UseType(tj);
                    break;
                case BoundCall { Target: IrInstanceCallTarget inst }:
                    if (!observeCall) Frontend.Bindings.Lambdas.ObserveUse(inst);
                    if (inst.HasManagedOwner && (!inst.UseMemberAccess || inst.ConstrainedNeedsBox)) UseType(inst.DeclaringTypeKey);
                    if (inst.ConstrainedNeedsBox) UseHelper(RuntimeOp.Box);
                    else if (inst.RequiresNullCheck && !inst.ReceiverIsValueType) UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundRuntimeCall rc:
                    if (rc.Storage is { Format: null } binaryLayout) CollectDefault(binaryLayout.Type);
                    if (rc.Operation == RuntimeOp.SuspendAwaiter) UseHelper(RuntimeOp.AwaiterPromise);
                    if (rc.Operation == RuntimeOp.AwaitTask)
                    {
                        var protocol = TaskAwaitProtocol.Direct(rc);
                        CollectOperation(protocol.Acquire);
                        CollectOperation(protocol.Completed);
                        CollectOperation(protocol.Result);
                        UseHelper(RuntimeOp.AwaiterPromise);
                        break;
                    }
                    UseHelper(rc.Operation);
                    if (rc.StorageRead is { } read) UseHelper(read.Operation);
                    if (rc.TaskType != null) UseHelper(RuntimeOp.TagTask);
                    if (rc.CloneReturn) UseHelper(RuntimeOp.CopyValue);
                    break;
                case BoundLoadFunction or BoundLoadCallback:
                    // 独立调用体在调用时才执行。这里只收集依赖，参数和中间值由箭头函数的子作用域分配。
                    var body = op is BoundLoadFunction method ? method.Invocation : ((BoundLoadCallback)op).Invocation;
                    foreach (var (_, value) in body.Prefix)
                        CollectOperation(value.Operation, addressTaken: true, observeCall: observeCall);
                    if (body.Result is Instruction result)
                        CollectOperation(result.Operation, addressTaken: true, observeCall: observeCall);
                    if (op is BoundLoadFunction { IsVirtual: true }) UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundNewDelegate:
                    UseHelper(RuntimeOp.DelegateCreate);
                    break;
                case BoundInvokeDelegate id:
                    UseHelper(RuntimeOp.NullCheck);
                    if (id.CloneReturn) UseHelper(RuntimeOp.CopyValue);
                    break;
                case BoundNewArray na:
                    // 绑定站点先于局部向量分析。先为两种访问预留名称，之后按实际引用裁剪。
                    CollectArray(na.Layout, na.Rank);
                    if (na is { Rank: 1, Layout: { HasScalarElements: true } or { HasReferenceElements: true } })
                    {
                        UseHelper(RuntimeOp.CheckArrayLength);
                        if (na.Layout.TypedArrayCtor != null) UseHelper(RuntimeOp.ArrayBoundsFailure);
                    }
                    break;
                case BoundArrayLength:
                    UseHelper(RuntimeOp.NullCheck);
                    break;
                case BoundLoadElem:
                    UseHelper(RuntimeOp.LdElem);
                    if (op is BoundLoadElem { Access: ArrayAccess.Checked })
                        UseHelper(RuntimeOp.ArrayBoundsFailure);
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

        private void CollectReference(bool field, bool instance = false)
        {
            UseHelper((field || instance) && ComparesAddresses ? RuntimeOp.ManagedStorageReference : RuntimeOp.ManagedReference);
            if (field && UsesWorkers) UseHelper(RuntimeOp.WorkerFieldAddress);
        }
    }
}
