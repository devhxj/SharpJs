using ICSharpCode.Decompiler.Metadata;
using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using MethodAttributes = System.Reflection.MethodAttributes;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        private readonly HashSet<string> _allocatedKeys = [];
        private readonly List<(LoadedAssembly Assembly, TypeDefinitionHandle Handle, Instantiation Inst,
            ModuleRecord Module, TypeInfo? Components)> _allocatedTypes = [];
        private readonly HashSet<(string Slot, string? Bridge, ReceiverLimit? Limit)> _virtualSlotKeys = [];
        private readonly List<VirtualSlot> _virtualSlots = [];
        private readonly HashSet<DispatchBridge> _bridges = [];
        private readonly HashSet<(LoadedAssembly Assembly, TypeDefinitionHandle Handle)> _testedInterfaces = [];

        private bool _unknownIdentity;

        private void ObserveIdentity(LoadedAssembly assembly, TypeDefinitionHandle handle)
        {
            if (TypeFacts.IsInterfaceDefinition(assembly, handle))
                _testedInterfaces.Add((assembly, handle));
            else if (!WebProjection.IsPlatform(assembly) && session.Records.Resolve(assembly, handle, _formatter) is { } record)
                record.Root.Managed = true;
        }

        /// <summary>接口测试和构造可能以任意顺序进入闭包。接收者退化为 object 时，任何已分配的业务记录都可能被观察。</summary>
        private void ResolveRecordIdentities()
        {
            if (!_unknownIdentity && _testedInterfaces.Count == 0) return;
            foreach (var (assembly, handle, _, _, _) in _allocatedTypes)
                if (!WebProjection.IsPlatform(assembly) && session.Records.Resolve(assembly, handle, _formatter) is { } record &&
                    (_unknownIdentity || _testedInterfaces.Any(i => IsAssignableTo(assembly, handle, i.Assembly, i.Handle))))
                    record.Root.Managed = true;
        }

        /// <summary>先登记直接目标，再用分配事实和虚槽补齐运行时可能调用的实现。</summary>
        private void ProcessMethodTarget(MethodItem item, ResolvedMethod target, CallSite site)
        {
            var (opcode, constrainedType, _) = site;
            // 导出迭代器由恢复阶段生成 generator，恢复失败时由该阶段报告错误。
            // 只有特性指向本次 newobj 的嵌套类时，才可略过编译器生成的私有构造器。
            if (opcode == ILOpCode.Newobj && item.Assembly == target.Assembly &&
                item.DeclaringType == item.Module.TypeHandle &&
                item.Assembly.Metadata.GetTypeDefinition(target.DeclaringType).GetDeclaringType() == item.DeclaringType &&
                ProcessIterator(item, target))
            {
                _iteratorImplementations.Add(target.Declaration.Owner.ClassName);
                return;
            }

            var declaration = target.Declaration;
            var attributes = declaration.Definition.Attributes;
            // constrained. ldftn 也要保留闭合实现。只有接口声明可达时，委托能构造却无法调用。
            if (opcode is ILOpCode.Call or ILOpCode.Callvirt or ILOpCode.Ldftn && constrainedType is { } constraint &&
                MethodDispatch.IsStaticInterfaceMember(declaration))
                EnqueueStaticImplementation(declaration, constraint, item.Module);
            else
                EnqueueMethod(target, opcode.GetDisplayName(), item.Module);

            if (opcode is ILOpCode.Call or ILOpCode.Ldftn && !attributes.HasFlag(MethodAttributes.Static))
                _uncheckedReceivers.Add((target.Assembly, target.Handle));
            if (opcode == ILOpCode.Newobj)
                AllocateType(target.Assembly, target.DeclaringType, new(target.Inst.TypeArgs, []), item.Module);
            else if (opcode is ILOpCode.Callvirt or ILOpCode.Ldvirtftn && attributes.HasFlag(MethodAttributes.Virtual))
                ProcessVirtualCall(item, target, site);
        }

        private void EnqueueStaticImplementation(MethodDispatch.Method declaration, TypeInfo constraint, ModuleRecord module)
        {
            var resolution = ReachabilityStaticDispatch.Resolve(set, _formatter, declaration, constraint);
            if (resolution is { } resolved)
            {
                var implementation = resolved.Implementation;
                if (resolved.InterfaceJsName is { } interfaceJs)
                {
                    _staticInterfaceTypes.Add(interfaceJs);
                    MarkOwner(implementation.Owner, module);
                }
                EnqueueMethod(ResolvedMethod.From(implementation), "static-interface", module);
            }
            else
            {
                var owner = declaration.Owner;
                External(owner.Assembly.Name, "static-interface",
                    owner.Assembly.MethodDisplayName(declaration.Handle, _formatter, owner.Inst));
            }
        }

        private void ProcessVirtualCall(MethodItem item, ResolvedMethod target, CallSite site)
        {
            if (site.Constraint is { } constraint && DefinitionOf(constraint, item.Assembly.Metadata) is { } type)
            {
                // 值类型接收者已经确定。即使没有匹配的直接实现，也不能向其他分配类型广播该槽。
                if (TypeFacts.IsValueTypeDefinition(set, type.Assembly, type.Handle, _formatter))
                {
                    AllocateType(type.Assembly, type.Handle, new(constraint.Args, []), item.Module);
                    var receiver = new MethodDispatch.Owner(type.Assembly, type.Handle, new(constraint.Args, target.Inst.MethodArgs));
                    if (MethodDispatch.Resolve(set, _formatter, receiver, target.Declaration) is { } direct &&
                        !WebProjection.IsNativeMember(direct.Owner.Assembly, direct.Owner.Type, direct.Handle))
                        EnqueueMethod(ResolvedMethod.From(direct), "constrained", item.Module);
                    return;
                }
                // 闭合为引用类型的约束只给出上界。它可以是接口或抽象基类，
                // 登记为实际分配会误触发静态初始化，也可能让不存在的实现进入虚槽。
                if (site.Sources == null)
                {
                    RecordVirtualSlot(target.Declaration, sources: [new(type.Assembly, type.Handle, false, constraint.Args)]);
                    return;
                }
            }
            RecordVirtualSlot(target.Declaration, sources: site.Sources);
        }

        /// <summary>新分配类型与已知槽配对。反向配对由 <see cref="RecordVirtualSlot"/> 完成。</summary>
        /// <remarks>两边都按发现顺序遍历，确保首次入队的来源模块和原因稳定。</remarks>
        private void AllocateType(LoadedAssembly assembly, TypeDefinitionHandle typeHandle, Instantiation inst,
            ModuleRecord fromModule, TypeInfo? components = null)
        {
            if (WebProjection.IsHost(assembly, typeHandle)) return;
            if (components == null)
            {
                if (FrameworkAssembly.IsFramework(assembly) &&
                    !_frameworkBodies.RegisterLayout(set, bindings, assembly, typeHandle, inst, _formatter)) return;
                if (bindings.IsRuntimeInterceptedType(assembly.TypeName(typeHandle), FrameworkAssembly.IsFramework(assembly), assembly.Name)) return;
            }
            if (!_allocatedKeys.Add(InstanceKey(assembly, typeHandle, inst.Key))) return;
            _allocatedTypes.Add((assembly, typeHandle, inst, fromModule, components));
            if (components == null)
            {
                RecordType(assembly, typeHandle, inst.TypeArgs);
                // 即使基类没有字段或独立的 newobj，继承方法和基类构造器仍属于它的原型。
                var owner = new MethodDispatch.Owner(assembly, typeHandle, inst);
                foreach (var parent in owner.Hierarchy(set, _formatter, includeSelf: false))
                    MarkOwner(parent, fromModule);
                QueueStaticConstructor(assembly, typeHandle, inst, fromModule);
            }
            // 发现字段的相等回调时可能追加其他虚槽。新增槽自行与所有已分配类型配对。
            var count = _virtualSlots.Count;
            for (int i = 0; i < count; i++)
                EnqueueOverrideIfMatch(assembly, typeHandle, inst, _virtualSlots[i], fromModule, components);
        }

        /// <summary>用原始声明登记虚槽。接口和已绑定的框架虚方法另需供发射器选择实现的桥接名。</summary>
        private void RecordVirtualSlot(MethodDispatch.Method declaration, string? boundClassSlot = null,
            ReceiverLimit[]? sources = null, Ir.RuntimeOp? operation = null)
        {
            var owner = declaration.Owner;
            var methodName = declaration.Name;
            var sig = declaration.Definition.DecodeSignature(_formatter, owner.Inst);
            // 框架内部的虚调用不进入应用闭包。ToString 和资源协议仍会回调用户实现。
            // 接口声明不受此限：接收者可能是实现了该接口的用户类型，白名单只覆盖原生载体。
            if (boundClassSlot == null && FrameworkAssembly.IsFramework(owner.Assembly) &&
                !TypeFacts.IsInterfaceDefinition(owner.Assembly, owner.Type))
            {
                // 原始栈适配保留 Object.ToString 的声明。其对象槽与比较器回调共用同一个元数据身份。
                if (ObjectSlot(Ir.RuntimeOp.ObjectString) is { } text &&
                    owner.Assembly == text.Owner.Assembly && declaration.Handle == text.Handle)
                    operation = Ir.RuntimeOp.ObjectString;
                else if (!MethodDispatch.IsResourceSlot(owner.Assembly, owner.Type, methodName, sig)) return;
            }
            var bridge = boundClassSlot ?? (TypeFacts.IsInterfaceDefinition(owner.Assembly, owner.Type)
                ? declaration.Slot(set, _formatter) : null);
            var key = InstanceKey(owner.Assembly, declaration.Handle, owner.Inst.Key);
            // 同一槽可以先从 A 调用，再从 B 或未知参数调用。按来源分别登记，不能让首个
            // 调用点限制后续实现。没有上界的槽已覆盖其后的所有来源。
            // 同一对象槽还可由默认比较器隐式调用，两种入口各自需要可调用的桥。
            if (_virtualSlotKeys.Contains((key, bridge, null))) return;
            if (sources == null) AddSlot(null);
            else foreach (var source in sources) AddSlot(source);

            void AddSlot(ReceiverLimit? limit)
            {
                var slot = new VirtualSlot(declaration, bridge, limit, operation);
                if (!_virtualSlotKeys.Add((key, bridge, limit))) return;
                _virtualSlots.Add(slot);
                foreach (var (asm, th, inst, mod, components) in _allocatedTypes)
                    EnqueueOverrideIfMatch(asm, th, inst, slot, mod, components);
            }
        }

        private void EnqueueOverrideIfMatch(LoadedAssembly candidateAsm, TypeDefinitionHandle candidateType,
            Instantiation candidateInst, VirtualSlot slot, ModuleRecord fromModule, TypeInfo? components = null)
        {
            if (slot.Limit is { } limit && !MatchesReceiver(candidateAsm, candidateType, candidateInst, limit)) return;
            var declaration = slot.Declaration;
            var contract = declaration.Owner;
            if (!IsAssignableTo(candidateAsm, candidateType, contract.Assembly, contract.Type)) return;
            if (components != null)
            {
                // 载体没有用户类原型。只在实际观察相应对象槽时沿分量的声明类型发现回调。
                switch (slot.Operation)
                {
                    case Ir.RuntimeOp.ObjectEquals: DiscoverEquality(components, fromModule); break;
                    case Ir.RuntimeOp.ObjectHash: DiscoverHash(components, fromModule); break;
                    case Ir.RuntimeOp.ObjectString: DiscoverText(components, fromModule); break;
                }
                return;
            }
            var receiver = new MethodDispatch.Owner(candidateAsm, candidateType,
                new(candidateInst.TypeArgs, contract.Inst.MethodArgs));
            if (MethodDispatch.Resolve(set, _formatter, receiver, declaration) is not { } impl) return;
            // 即使实现仅为自动属性，接口调用仍须通过类型上的分派桥访问它。
            if (slot.Bridge != null && session.Records.Resolve(candidateAsm, candidateType, _formatter) is { } record)
                record.Root.Managed = true;
            // 未重写的框架成员继续由载体提供。把原始声明入队会拉入 CoreLib IL，且生成不存在的用户方法。
            if (slot.Bridge != null && impl == declaration && !TypeFacts.IsInterfaceDefinition(contract.Assembly, contract.Type))
            {
                // 只有实际继承默认实现的值类型才需要发现子字段回调。
                if (slot.Operation is Ir.RuntimeOp.ObjectEquals or Ir.RuntimeOp.ObjectHash &&
                    TypeFacts.IsValueTypeDefinition(set, candidateAsm, candidateType, _formatter))
                    DiscoverStructComparison(receiver, slot.Operation.Value, fromModule);
                return;
            }
            EnqueueMethod(ResolvedMethod.From(impl), "virtual", fromModule);
            if (slot.Bridge != null || impl.Slot(set, _formatter) != declaration.Slot(set, _formatter))
            {
                var arity = declaration.Definition.DecodeSignature(_formatter, contract.Inst).ParameterTypes.Length;
                var defaultBody = TypeFacts.IsInterfaceDefinition(impl.Owner.Assembly, impl.Owner.Type);
                if (defaultBody)
                    MarkOwner(impl.Owner, fromModule);
                _bridges.Add(new DispatchBridge(receiver, slot.Bridge ?? declaration.Slot(set, _formatter),
                    impl.Slot(set, _formatter), arity, defaultBody ? impl.Owner.ClassName : null));
            }
        }

        /// <summary>隐式对象槽本身没有泛型实参。沿调用点的闭合上界检查派生类型，避免引入其他实例的重写。</summary>
        private bool MatchesReceiver(LoadedAssembly assembly, TypeDefinitionHandle type, Instantiation inst, ReceiverLimit limit)
        {
            if (limit.Exact) return limit.Matches(set, assembly, type, inst.TypeArgs);
            if (!limit.HasInvariantArguments) return IsAssignableTo(assembly, type, limit.Assembly, limit.Type);
            return MethodDispatch.Implements(set, _formatter, new(assembly, type, inst),
                new(limit.Assembly, limit.Type, new(limit.Arguments, [])));
        }

        /// <summary>按开放定义预筛接收类型，闭合接口实参留给分派器匹配。</summary>
        /// <remarks>
        /// 这里还要沿 InterfaceImpl 和框架基类寻找契约，不能在可发射的基类链末端停止。
        /// 同一开放定义的出边与调用点无关，按定义去重可同时处理菱形继承和循环元数据。
        /// </remarks>
        private bool IsAssignableTo(LoadedAssembly candidateAsm, TypeDefinitionHandle candidateType, LoadedAssembly targetAsm, TypeDefinitionHandle targetType)
        {
            if (ReferenceEquals(candidateAsm, targetAsm) && candidateType == targetType) return true;
            var visited = new HashSet<(LoadedAssembly, TypeDefinitionHandle)> { (candidateAsm, candidateType) };
            var pending = new Stack<(LoadedAssembly Assembly, EntityHandle Reference)>();
            PushSupertypes(candidateAsm, candidateType);
            while (pending.TryPop(out var edge))
            {
                var info = TokenResolver.TypeOf(edge.Assembly, edge.Reference, _formatter, Instantiation.Empty);
                if (DefinitionOf(info, edge.Assembly.Metadata) is not { } definition) continue;
                if (ReferenceEquals(definition.Assembly, targetAsm) && definition.Handle == targetType) return true;
                if (visited.Add(definition)) PushSupertypes(definition.Assembly, definition.Handle);
            }
            return false;

            void PushSupertypes(LoadedAssembly assembly, TypeDefinitionHandle handle)
            {
                // 逆序入栈，仍按元数据顺序先查各接口，最后查基类。
                var type = assembly.Metadata.GetTypeDefinition(handle);
                if (!type.BaseType.IsNil) pending.Push((assembly, type.BaseType));
                var interfaces = type.GetInterfaceImplementations();
                if (interfaces.Count == 0) return;
                foreach (var entry in interfaces.Reverse())
                    pending.Push((assembly, assembly.Metadata.GetInterfaceImplementation(entry).Interface));
            }
        }
    }
}
