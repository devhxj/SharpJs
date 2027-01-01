using ICSharpCode.Decompiler.Metadata;
using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using MethodAttributes = System.Reflection.MethodAttributes;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    internal sealed partial class State
    {
        private readonly HashSet<string> _allocatedKeys = [];
        private readonly List<(LoadedAssembly Assembly, TypeDefinitionHandle Handle, Instantiation Inst,
            ModuleRecord Module, TypeInfo? Components)> _allocatedTypes = [];
        private readonly HashSet<(string Slot, string? Bridge, ReceiverLimit? Limit)> _virtualSlotKeys = [];
        private readonly List<VirtualSlot> _virtualSlots = [];
        private readonly HashSet<(LoadedAssembly, TypeDefinitionHandle)> _carrierInterfaces = [];
        private int _carrierImages;
        private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle)> _uncheckedReceivers = [];
        private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle),
            HashSet<(LoadedAssembly, MethodDefinitionHandle)>> _forwardedReceivers = [];
        private readonly HashSet<(MethodDispatch.Owner Receiver, MethodDispatch.Method Declaration,
            MethodDispatch.Method Implementation, string? FixedName)> _bridges = [];

        /// <summary>直接调用登记目标方法。动态调用用分配事实和虚槽补齐运行时可能调用的实现。</summary>
        private void ProcessMethodTarget(MethodItem item, ResolvedMethod target, CallSite site)
        {
            var (opcode, constrainedType, _) = site;
            // 模块函数、实例方法和闭包上的迭代器都可能由恢复阶段生成 generator。
            // 只有特性指向本次 newobj 的嵌套类时，才可略过编译器生成的私有构造器。
            if (opcode == ILOpCode.Newobj && item.Assembly == target.Assembly &&
                item.Assembly.Metadata.GetTypeDefinition(target.DeclaringType).GetDeclaringType() == item.DeclaringType &&
                ProcessIterator(item, target))
            {
                _iteratorImplementations.Add(target.Declaration.Owner.ClassKey);
                return;
            }

            var declaration = target.Declaration;
            var attributes = declaration.Definition.Attributes;
            bool virtualCall = opcode is ILOpCode.Callvirt or ILOpCode.Ldvirtftn && declaration.IsVirtual;
            // constrained. ldftn 也要保留闭合实现。只有接口声明可达时，委托能构造却无法调用。
            if (opcode is ILOpCode.Call or ILOpCode.Callvirt or ILOpCode.Ldftn && constrainedType is { } constraint &&
                MethodDispatch.IsStaticInterfaceMember(declaration))
                EnqueueStaticImplementation(declaration, constraint, item.Module);
            // 抽象类不能独立实例化。只有存在继承该实现的具体接收者时才展开它，
            // 包括先登记槽、后发现 newobj 的情形。base.M() 与 ldftn 仍然直接指向声明。
            // Object.ToString 的默认行为由载体提供，虚调用只需搜集用户重写。
            else if (!virtualCall || !DispatchThroughSlot(declaration))
                EnqueueMethod(target, opcode.GetDisplayName(), item.Module);

            // 任意一个可能传入 null 的调用点都足以保留方法体内的解引用检查。
            if (opcode is ILOpCode.Call or ILOpCode.Ldftn && !attributes.HasFlag(MethodAttributes.Static))
            {
                // 直接调用和实例方法指针引用声明类型的 prototype。即使整个闭包没有 newobj，
                // calli 也可以传入 null 并执行方法体。仅保留声明，不能引入分配、虚槽或初始化边。
                if (declaration.Definition.RelativeVirtualAddress != 0 && !FrameworkAssembly.IsFramework(target.Assembly))
                    RecordType(target.Assembly, target.DeclaringType, target.Inst.TypeArgs);

                var callee = (target.Assembly, target.Handle);
                if (site.Receiver == ILAstSites.ReceiverOrigin.Unknown)
                    _uncheckedReceivers.Add(callee);
                else if (site.Receiver == ILAstSites.ReceiverOrigin.This)
                {
                    var caller = (item.Assembly, item.Handle);
                    if (!_forwardedReceivers.TryGetValue(caller, out var edges)) _forwardedReceivers.Add(caller, edges = []);
                    edges.Add(callee);
                }
            }
            if (opcode == ILOpCode.Newobj)
                AllocateType(target.Assembly, target.DeclaringType, new(target.Inst.TypeArgs, []), item.Module);
            else if (virtualCall)
                ProcessVirtualCall(item, target, site);
        }

        private bool DispatchThroughSlot(MethodDispatch.Method declaration)
        {
            var owner = declaration.Owner;
            if (FrameworkAssembly.IsFramework(owner.Assembly))
            {
                if (!TypeFacts.IsInterfaceDefinition(owner.Assembly, owner.Type))
                    return IsObjectStringSlot(declaration) || IsManagedClassSlot(declaration);
                // 已绑定接口由 RecordBoundCall 直接登记。未绑定的纯托管接口即使
                // 还没有实例也保留 callvirt，包括参数求值和 null 检查。
                if (!_frameworkBodies.CanDispatchInterface(set, bindings, declaration, _formatter) ||
                    HasCarrierInterface(owner)) return false;
                _frameworkBodies.RegisterAbstractSlot(declaration);
                return true;
            }
            const System.Reflection.TypeAttributes mask =
                System.Reflection.TypeAttributes.Abstract | System.Reflection.TypeAttributes.Interface;
            return (owner.Definition.Attributes & mask) == System.Reflection.TypeAttributes.Abstract &&
                !WebProjection.IsHost(owner.Assembly, owner.Type);
        }

        // 数字、数组和宿主对象可能满足 CLR 接口，却没有托管原型可供调用。按实际映像
        // 和 InterfaceImpl 展开这些载体的接口，不能因某个调用点没有 newobj 就假定存在 JS 方法。
        private bool HasCarrierInterface(MethodDispatch.Owner contract)
        {
            while (_carrierImages < set.Assemblies.Count)
            {
                var image = set.Assemblies[_carrierImages++];
                var framework = FrameworkAssembly.IsFramework(image);
                foreach (var type in image.Metadata.TypeDefinitions)
                {
                    if (TypeFacts.IsInterfaceDefinition(image, type) ||
                        !(framework && (bindings.IsRuntimeInterceptedType(image, type) ||
                            TypeShapeInfo.PrimitiveCode(image.DefinitionType(type)) != default) ||
                          WebProjection.IsHost(image, type) || catalog.External.IsExternal(image, type))) continue;
                    foreach (var ancestor in TypeFacts.AssignableTypes(set, image, type, _formatter, []))
                        if (ancestor is { Owner: { } owner, Handle: { Kind: HandleKind.TypeDefinition } handle } &&
                            TypeFacts.IsInterfaceDefinition(owner, (TypeDefinitionHandle)handle))
                            _carrierInterfaces.Add((owner, (TypeDefinitionHandle)handle));
                }
            }
            return _carrierInterfaces.Contains((contract.Assembly, contract.Type));
        }

        private bool IsObjectStringSlot(MethodDispatch.Method declaration) =>
            ObjectSlot(RuntimeOp.ObjectString) is { } text &&
            declaration.Owner.Assembly == text.Owner.Assembly && declaration.Handle == text.Handle;

        // 只有普通托管对象的虚槽可沿原型链分派。接口、宿主载体和绑定负责的重写各有协议。
        private bool IsManagedClassSlot(MethodDispatch.Method declaration)
        {
            var owner = declaration.Owner;
            return (owner.Definition.Attributes &
                    (System.Reflection.TypeAttributes.Interface | System.Reflection.TypeAttributes.Sealed)) == 0 &&
                (declaration.Definition.Attributes & MethodAttributes.Final) == 0 &&
                FrameworkBodies.TryDescribeLayout(set, bindings, owner.Assembly, owner.Type,
                    new(owner.Inst.TypeArgs, []), _formatter, out _);
        }

        /// <summary>call 可以把 null 传给实例方法。沿同一 this 的转发关系传播到不动点，
        /// 包括递归、基类调用及闭合委托。callvirt 已在调用时判空，不传播这条边。</summary>
        private void PropagateUncheckedReceivers()
        {
            if (_forwardedReceivers.Count == 0) return;
            var work = new Queue<(LoadedAssembly, MethodDefinitionHandle)>(_uncheckedReceivers);
            while (work.TryDequeue(out var caller))
                if (_forwardedReceivers.TryGetValue(caller, out var targets))
                    foreach (var target in targets)
                        if (_uncheckedReceivers.Add(target)) work.Enqueue(target);
        }

        private void EnqueueStaticImplementation(MethodDispatch.Method declaration, TypeInfo constraint, ModuleRecord module)
        {
            var resolution = ReachabilityStaticDispatch.Resolve(set, _formatter, declaration, constraint);
            if (resolution is { } resolved)
            {
                var implementation = resolved.Implementation;
                if (resolved.InterfaceKey is { } interfaceJs)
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
                    {
                        // constrained. 在结构体自己实现方法时使用原地址，继承默认接口体则需要装箱后的分派桥。
                        if (TypeFacts.IsInterfaceDefinition(direct.Owner.Assembly, direct.Owner.Type))
                            RecordVirtualSlot(target.Declaration, sources: [new(type.Assembly, type.Handle, true, constraint.Args)]);
                        else EnqueueMethod(ResolvedMethod.From(direct), "constrained", item.Module);
                    }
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
                if (bindings.IsRuntimeInterceptedType(assembly, typeHandle)) return;
            }
            if (!_allocatedKeys.Add(InstanceKey(assembly, typeHandle, inst.Key))) return;
            _allocatedTypes.Add((assembly, typeHandle, inst, fromModule, components));
            _reflectionTypes.Add(assembly.DefinitionType(typeHandle) with { GenericArgs = inst.TypeArgs });
            if (components == null)
            {
                RecordType(assembly, typeHandle, inst.TypeArgs);
                // 即使基类没有字段或独立的 newobj，继承方法和基类构造器仍属于它的原型。
                var owner = new MethodDispatch.Owner(assembly, typeHandle, inst);
                // 值载体的原型方法由 JS 调用，CIL 中没有 callvirt。与内部辅助方法分开收集。
                if (bindings.ImplementsBuiltIn<IArrayValue>(assembly, typeHandle))
                {
                    const MethodAttributes mask = MethodAttributes.MemberAccessMask | MethodAttributes.Static | MethodAttributes.SpecialName;
                    foreach (var method in owner.Definition.GetMethods())
                        if ((assembly.Metadata.GetMethodDefinition(method).Attributes & mask) == MethodAttributes.Public)
                            EnqueueMethod(new(assembly, method, inst, typeHandle), "array value prototype", fromModule);
                }
                foreach (var parent in owner.Hierarchy(set, _formatter, includeSelf: false))
                {
                    MarkOwner(parent, fromModule);
                    // JS 通过 Wire 名调用宿主虚方法，应用本身不需要出现 callvirt。
                    // 只为这个闭合接收者检查槽。没有重写的槽必须保持缺席，让宿主采用原生默认行为。
                    if (!WebProjection.IsHost(parent.Assembly, parent.Type)) continue;
                    foreach (var handle in parent.Definition.GetMethods())
                    {
                        var declaration = new MethodDispatch.Method(parent, handle);
                        const MethodAttributes dispatch = MethodAttributes.Virtual | MethodAttributes.Static;
                        if ((declaration.Definition.Attributes & dispatch) != MethodAttributes.Virtual ||
                            WebProjection.Resolve(parent.Assembly, handle, _formatter, parent.Inst) is not
                                { Operation: HostOperation.Invoke, Global: null } callback) continue;
                        EnqueueOverrideIfMatch(assembly, typeHandle, inst,
                            new(declaration, callback.Name, null, null), fromModule);
                    }
                }
                QueueStaticConstructor(assembly, typeHandle, inst, fromModule);
            }
            // 发现字段的相等回调时可能追加其他虚槽。新增槽自行与所有已分配类型配对。
            var count = _virtualSlots.Count;
            for (int i = 0; i < count; i++)
                EnqueueOverrideIfMatch(assembly, typeHandle, inst, _virtualSlots[i], fromModule, components);
        }

        /// <summary>用原始声明登记虚槽。接口和已绑定的框架虚方法另需供发射器选择实现的桥接名。</summary>
        private void RecordVirtualSlot(MethodDispatch.Method declaration, string? boundClassSlot = null,
            ReceiverLimit[]? sources = null, RuntimeOp? operation = null)
        {
            var owner = declaration.Owner;
            var methodName = declaration.Name;
            var sig = declaration.Definition.DecodeSignature(_formatter, owner.Inst);
            // JS 载体的框架内部虚调用不进入应用闭包。普通托管布局仍要按实际分配类型选择实现。
            // 接口声明不受此限：接收者可能是实现了该接口的用户类型，白名单只覆盖原生载体。
            if (boundClassSlot == null && FrameworkAssembly.IsFramework(owner.Assembly) &&
                !TypeFacts.IsInterfaceDefinition(owner.Assembly, owner.Type))
            {
                // 原始栈适配保留 Object.ToString 的声明。其对象槽与比较器回调共用同一个元数据身份。
                if (IsObjectStringSlot(declaration))
                {
                    operation = RuntimeOp.ObjectString;
                    boundClassSlot = ObjectCallbackSlot(operation.Value);
                }
                else if (!MethodDispatch.IsResourceSlot(owner.Assembly, owner.Type, methodName, sig))
                {
                    if (!IsManagedClassSlot(declaration)) return;
                    if ((declaration.Definition.Attributes & MethodAttributes.Abstract) != 0)
                        _frameworkBodies.RegisterAbstractSlot(declaration);
                }
            }
            // 这里只保存宿主和运行时约定的固定名。普通接口槽尚未看完全部闭合实参。
            var bridge = boundClassSlot;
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
                    case RuntimeOp.ObjectEquals: DiscoverEquality(components, fromModule); break;
                    case RuntimeOp.ObjectHash: DiscoverHash(components, fromModule); break;
                    case RuntimeOp.ObjectString: DiscoverText(components, fromModule); break;
                }
                return;
            }
            var receiver = new MethodDispatch.Owner(candidateAsm, candidateType,
                new(candidateInst.TypeArgs, contract.Inst.MethodArgs));
            // 业务派生类可以继承中间框架类的重写，例如 Stream 的抽象槽在 MemoryStream 中实现。
            // 只跨越布局已验证的框架父类。宿主载体和装箱类型仍由各自的桥处理。
            var chain = slot.Bridge == null && FrameworkAssembly.IsFramework(contract.Assembly)
                ? ManagedImplementations(receiver) : null;
            if (MethodDispatch.Resolve(set, _formatter, receiver, declaration, chain) is not { } impl) return;
            // InterfaceImpl 可以落在自举载体的基类上。继承者没有该 CLR 方法的 JS 原型，
            // 生成转发桥反而会遮住接口绑定。派生类重新实现接口时仍会选中它自己的方法。
            if (TypeFacts.IsInterfaceDefinition(contract.Assembly, contract.Type) &&
                FrameworkAssembly.IsFramework(impl.Owner.Assembly) &&
                bindings.IsRuntimeInterceptedType(impl.Owner.Assembly, impl.Owner.Type))
                return;
            // 未重写的框架成员继续由载体提供。把原始声明入队会拉入 CoreLib IL，且生成不存在的用户方法。
            if (slot.Bridge != null && impl == declaration && !TypeFacts.IsInterfaceDefinition(contract.Assembly, contract.Type))
            {
                // 只有实际继承默认实现的值类型才需要发现子字段回调。
                if (slot.Operation is RuntimeOp.ObjectEquals or RuntimeOp.ObjectHash &&
                    TypeFacts.IsValueTypeDefinition(set, candidateAsm, candidateType, _formatter))
                    DiscoverStructComparison(receiver, slot.Operation.Value, fromModule);
                return;
            }
            EnqueueMethod(ResolvedMethod.From(impl), "virtual", fromModule);
            if (slot.Bridge == null && FrameworkAssembly.IsFramework(contract.Assembly) &&
                (!TypeFacts.IsInterfaceDefinition(contract.Assembly, contract.Type) ||
                 _frameworkBodies.HasDispatch(contract.Assembly, declaration.Handle, contract.Inst)))
                _frameworkBodies.RegisterDispatch(declaration, impl);
            if (TypeFacts.IsInterfaceDefinition(impl.Owner.Assembly, impl.Owner.Type))
                MarkOwner(impl.Owner, fromModule);
            _bridges.Add((receiver, declaration, impl, slot.Bridge));
        }

        private IEnumerable<MethodDispatch.Owner> ManagedImplementations(MethodDispatch.Owner receiver)
        {
            foreach (var owner in receiver.Hierarchy(set, _formatter, includeFramework: true))
            {
                if (FrameworkAssembly.IsFramework(owner.Assembly) &&
                    !_frameworkBodies.RegisterLayout(set, bindings, owner.Assembly, owner.Type,
                        new(owner.Inst.TypeArgs, []), _formatter)) yield break;
                yield return owner;
            }
        }

        /// <summary>类、接口和默认实现共享完整可达集合。相同的 JS 槽由原型链直接提供，无需转发。</summary>
        private IEnumerable<DispatchBridge> ResolveBridges()
        {
            foreach (var (receiver, declaration, impl, fixedName) in _bridges)
            {
                var contract = declaration.Owner;
                var slot = fixedName ?? session.MemberNames.Slot(declaration);
                var target = session.MemberNames.Slot(impl);
                var defaultBody = TypeFacts.IsInterfaceDefinition(impl.Owner.Assembly, impl.Owner.Type);
                if (fixedName == null && !defaultBody && slot == target) continue;
                var arity = declaration.Definition.DecodeSignature(_formatter, contract.Inst).ParameterTypes.Length;
                yield return new DispatchBridge(receiver, slot, target, arity, defaultBody ? impl.Owner.ClassKey : null)
                {
                    HostDeclaration = WebProjection.IsHost(contract.Assembly, contract.Type) ? declaration : null
                };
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
