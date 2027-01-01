using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    internal sealed partial class State
    {
        /// <summary>直接定义保留自举递归入口。MemberRef 先按原始声明查表，再处理转发和继承。</summary>
        private ResolvedMethod? ResolveMethod(MethodItem item, RawCall call, CallSite site)
        {
            var (opcode, constrainedType, _) = site;
            var from = item.Assembly;
            var metadata = from.Metadata;
            var parentType = call.Parent;
            var name = call.Name;
            var signatureContext = call.Context;
            var signature = call.Signature;
            var receiver = opcode == ILOpCode.Callvirt ? constrainedType : null;
            bool IsMemoryOperation()
            {
                var memory = MemoryCallMatcher.Match(set, parentType, name, signature);
                if (memory is { Protocol: MemoryProtocol.SpanFromPointer, Element: { } storage })
                    RecordConstructedDefault(storage, item.Module);
                return memory.Protocol != MemoryProtocol.None;
            }
            // 矩形数组的 .ctor 只存在于 TypeSpec 上。它和 newarr 一样需要元素的默认值依赖。
            if (opcode == ILOpCode.Newobj && TypeShapeInfo.TryGetArray(parentType, out var element, out var rank) && rank > 1)
            {
                RecordConstructedDefault(element, item.Module);
                return null;
            }
            // C# 已选定扩展实现所在的类型。原生声明没有需要追踪的托管实现，
            // 具体操作和实参形状由验证阶段按同一映像的 MethodDef 解释。
            if (TypeFacts.TryResolve(set, from, parentType, out var image, out var type) &&
                (WebProjection.IsPlatform(image) || catalog.External.IsExternal(image, type) ||
                 session.Shapes.Resolve(image, type, _formatter) != null) &&
                call.Resolve(image, type, _formatter) is { } member &&
                (WebProjection.IsNativeMember(image, type, member) || catalog.External.IsExternal(image, type) ||
                 CheckShape(image, type, member)))
            {
                if (bindings.Restriction(set, call) is { } denied)
                    RecordBindingHit(call.FullSignature, denied, item.Module);
                return null;
            }
            // 表达式树和泛型构造工厂能直接给出外部 MethodDef，其令牌仍属于声明映像。
            if (!call.Definition.IsNil && call.Parent.Owner == from)
            {
                var method = call.Definition;
                if (BindingScanner.TryReadInlineAttribute(from, method, _formatter, out _)) return null;
                var direct = WhiteListLookup.Resolve(set, _formatter, bindings, call, receiver, receiver != null);
                // 自托管实现必须能进入自己的方法体，不能被同一条绑定再次截断。
                if (direct.Entry is { } binding &&
                    (binding.SelfHosted is not { } sh || !ReferenceEquals(sh.Assembly, from) || sh.Handle != method))
                {
                    RecordBindingHit(direct.Signature, binding, item.Module);
                    RecordBoundCall(item, call, site, direct);
                    return null;
                }
                if (direct.RawOperation is not (null or RuntimeOp.ObjectString)) return null;
                if (IsMemoryOperation()) return null;
                return new ResolvedMethod(from, method, signatureContext, call.DirectOwner);
            }

            if (name == ".ctor" && !parentType.Args.IsEmpty &&
                TypeFacts.IsDelegateType(set, from, parentType, _formatter))
                _constructedDelegates.TryAdd(TypeFacts.RuntimeTypeTag(parentType), parentType);
            // 框架绑定会截断后续解析。先保留运行时仍会回调的用户成员。
            var framework = FrameworkAssembly.IsFramework(set, parentType);
            if (framework)
                DiscoverImplicitCalls(parentType, name, signature, signatureContext, receiver, item.Module);

            var lookup = WhiteListLookup.Resolve(set, _formatter, bindings, call, receiver, receiver != null);
            if (lookup.Entry is { } parentBinding)
            {
                RecordBindingHit(lookup.Signature, parentBinding, item.Module);
                RecordBoundCall(item, call, site, lookup);
                return null;
            }

            // VM 原语没有需要扫描的框架实现。ObjectString 仍要登记 ToString 槽，保留用户重写。
            if (lookup.RawOperation is not (null or RuntimeOp.ObjectString)) return null;
            // Span 指针构造、固定和 ArgIterator 由同一个内存协议在验证阶段接管。
            // 扫描其 VM 私有实现会引入无关的原生依赖，尤其是 varargs 的平台诊断。
            if (IsMemoryOperation()) return null;
            if (lookup.RawOperation == RuntimeOp.ObjectString && receiver != null &&
                NullableTypeInfo.TryGetUnderlying(set, receiver, out var payload))
            {
                // Nullable<T> 无值时返回空串，有值时由载荷的对象槽负责格式化。
                DiscoverText(payload, item.Module);
                return null;
            }
            if (PrimitiveMath.Resolve(parentType, name, signature, constrainedType) != null) return null;
            if (lookup.Protocol != WhiteListLookup.Factory.None)
            {
                if (lookup.Protocol == WhiteListLookup.Factory.Dynamic) RecordDynamicSites(item);
                return null;
            }
            if (NullableTypeInfo.IsStaticHelper(parentType) && name is "Compare" or "Equals") return null;
            if (NullableTypeInfo.TryGetUnderlying(set, parentType, out var underlying))
            {
                MarkTypeInfo(underlying, metadata, item.Module);
                if (NullableTypeInfo.NeedsDefault(set, from, underlying, name, signature))
                    RecordConstructedDefault(underlying, item.Module);
                return null;
            }
            // 原生载体保护实例布局。无接收者的静态调用可以独立核实真实方法体。
            var directStatic = framework && !signature.Header.IsInstance && opcode is ILOpCode.Call or ILOpCode.Ldftn;
            if (!directStatic && bindings.IsRuntimeInterceptedType(parentType.Display, framework,
                WhiteListLookup.AssemblyName(set, parentType)))
                return null;

            if (DefinitionOf(parentType, metadata) is not { } definition)
            {
                External(AssemblyOf(parentType), "method", call.FullSignature);
                return null;
            }
            var (assembly, typeHandle) = definition;
            if (!directStatic && bindings.IsRuntimeInterceptedType(assembly, typeHandle))
                return null;
            if (TypeFacts.IsDelegateDefinition(set, assembly, typeHandle, _formatter))
                return null;
            if (call.Resolve(assembly, typeHandle, _formatter) is not { } match)
            {
                External(assembly.Name, "method", call.SignatureOn(assembly, typeHandle, signatureContext));
                return null;
            }
            if (BindingScanner.TryReadInlineAttribute(assembly, match, _formatter, out _))
                return null;
            return new ResolvedMethod(assembly, match, signatureContext, typeHandle);
        }

        /// <summary>白名单只描述载体。接口实现和框架虚方法的用户重写仍需与分配类型配对后进入发射。</summary>
        /// <remarks>值类型接收者沿用 <see cref="ProcessVirtualCall"/> 的 constrained. 规则，只登记直接实现，不向其他分配类型广播。</remarks>
        private void RecordBoundCall(MethodItem item, RawCall call, CallSite site, WhiteListLookup.Result lookup)
        {
            if (lookup.Entry is not { Status: BindingStatus.Bound } binding) return;
            RecordTaskEffect(item, site, binding, lookup.Signature);
            var signature = call.Signature;
            if (site.OpCode == ILOpCode.Newobj) _reflectionTypes.Add(call.Parent);
            else if (binding.ExtraArguments.Payload is ImportPayload.ResultType or ImportPayload.Sequence ||
                TypeShapeInfo.IsSZArray(signature.ReturnType, out _)) _reflectionTypes.Add(signature.ReturnType);
            foreach (int index in binding.SequenceArguments)
            {
                if (MethodDispatch.ResolveEnumeration(set, _formatter, item.Assembly, signature.ParameterTypes[index]) is not { } slots)
                    continue; // 调用验证在原 CIL 位置报告缺失的接口。
                RecordVirtualSlot(slots.Open);
                RecordVirtualSlot(slots.Current);
                var cursor = slots.Current.Owner;
                ReceiverLimit[] limits = [new(cursor.Assembly, cursor.Type, false, cursor.Inst.TypeArgs)];
                RecordVirtualSlot(slots.Move, sources: limits);
                RecordVirtualSlot(slots.Dispose, sources: limits);
            }
            if (binding.ExtraArguments.Payload is ImportPayload.ReferenceStorage or ImportPayload.BinaryStorage)
                foreach (var argument in call.MethodArgs) RecordConstructedDefault(argument, item.Module);
            if (binding.ExtraArguments.Payload == ImportPayload.DeclaringStorage)
            {
                RecordConstructedDefault(call.Parent, item.Module);
                foreach (var argument in call.Parent.Args) RecordConstructedDefault(argument, item.Module);
            }
            if (binding.ExtraArguments.Payload == ImportPayload.FormatValue)
                DiscoverText(signature.ParameterTypes[0], item.Module);
            if (binding.ExtraArguments.Payload == ImportPayload.ResultFactory)
                RecordResultFactory(item, signature.ReturnType);
            if (binding.ExtraArguments.Payload == ImportPayload.ValueTaskSource &&
                MethodDispatch.ResolveSourceSlots(set, _formatter, item.Assembly, signature.ParameterTypes[0]) is { } source)
            {
                RecordVirtualSlot(source.Status);
                RecordVirtualSlot(source.Continuation);
                RecordVirtualSlot(source.Result);
            }
            if (binding.RuntimeOperation == RuntimeOp.JsonSerialize && call.MethodArgs is [var root])
                DiscoverJson(root, item.Module);
            if (binding.ResultDefinition == typeof(EqualityComparer<>).FullName &&
                signature.ReturnType.Args is [var payloadType])
                RecordComparisonPayload(payloadType);
            else if (binding.ResultDefinition == typeof(StringComparer).FullName)
                RecordObjectComparerType(_formatter.GetPrimitiveType(PrimitiveTypeCode.Object));
            if (MethodDispatch.ObjectComparerOperation(set, item.Assembly, call.Parent, call.Name, signature) is { } comparisonOp)
                RecordObjectComparerUse(comparisonOp, item.Module);
            if (binding.Comparison is { } comparison)
            {
                var element = comparison.Resolve(signature.ParameterTypes, lookup.BindingOwner ?? call.Parent);
                var extra = binding.ExtraArguments;
                if (extra.RequiresKey)
                    DiscoverCollectionKey(element, signature.Header.IsInstance ? call.Parent : signature.ParameterTypes[0], item.Module);
                if (extra.RequiresOrdering)
                {
                    var ordering = MethodDispatch.ResolveOrdering(set, _formatter, item.Assembly, element,
                        extra.Comparer == ComparerUse.None ? null : signature.ParameterTypes[^1]);
                    if (ordering.Comparable is { } comparable) RecordVirtualSlot(comparable);
                    if (ordering.Comparer is { } comparer) RecordVirtualSlot(comparer);
                }
                else if (extra.Comparer != ComparerUse.None &&
                    MethodDispatch.ResolveComparerSlots(set, _formatter, item.Assembly, signature.ParameterTypes[comparison.Parameter]) is { } slots)
                {
                    // 仅存储比较器的工厂不会执行比较。即时查询（如 Contains）只登记实际使用的槽。
                    if (!extra.RequiresComparison) RecordStoredComparer(element, slots, item.Assembly);
                    else
                    {
                        RecordVirtualSlot(slots.Equality);
                        if (extra.RequiresHash) RecordVirtualSlot(slots.Hash);
                        if (extra.Comparer == ComparerUse.WithDefault)
                        {
                            RecordComparisonPayload(element);
                            RecordObjectCallback(signature.ParameterTypes[comparison.Parameter], RuntimeOp.ObjectEquals, item.Module);
                        }
                    }
                }
                if (extra.RequiresEquality)
                {
                    DiscoverEquality(element, item.Module);
                    if (extra.RequiresHash || extra.Comparer != ComparerUse.None ||
                        FrameworkTypeInfo.IsCoreIdentity(set, item.Assembly, call.Parent, typeof(IEqualityComparer<>).FullName!))
                        RecordComparisonInput(element, item.Module);
                }
                if (extra.RequiresHash) DiscoverHash(element, item.Module);
                if (extra.MayUseArrayEquality && !TypeFacts.IsValueType(set, element, _formatter))
                    DiscoverEquality(element, item.Module, objectComparison: true);
            }
            // CIL 中没有显式的 initobj。声明需要默认值时也必须扫描它的工厂和依赖。
            if (binding.DefaultArgumentType(signature.ReturnType, signature.ParameterTypes,
                signature.Header.IsInstance ? lookup.BindingOwner ?? call.Parent : null) is { } defaultType)
            {
                MarkTypeInfo(defaultType, item.Assembly.Metadata, item.Module);
                RecordConstructedDefault(defaultType, item.Module);
            }
            if (MethodDispatch.ResolveBuilderCallback(set, _formatter, binding.RuntimeOperation, signature) is { } callback)
            {
                if (binding.RuntimeOperation == RuntimeOp.AsyncBuilderStart && callback.Target is { } resume)
                    _asyncEntries.TryAdd(ResolvedMethod.From(resume), item);
                EnqueueAsyncCallback(callback, item.Assembly.Metadata, item.Module);
            }
            if (MethodDispatch.ResolveAwaiterCallback(set, _formatter, binding.RuntimeOperation, signature) is { } notify)
                EnqueueAsyncCallback(notify, item.Assembly.Metadata, item.Module);
            if (site.OpCode is not (ILOpCode.Callvirt or ILOpCode.Ldvirtftn) || !signature.Header.IsInstance) return;
            if (binding.RuntimeOperation is RuntimeOp.ObjectEquals or RuntimeOp.ObjectHash && site.Constraint is { } constraint &&
                TypeFacts.IsValueType(set, constraint, _formatter))
            {
                var payload = NullableTypeInfo.TryGetUnderlying(set, constraint, out var element) ? element : constraint;
                if (binding.RuntimeOperation == RuntimeOp.ObjectEquals)
                    DiscoverEquality(payload, item.Module, objectComparison: true);
                else DiscoverHash(payload, item.Module);
            }
            if (lookup.InheritedDeclaration is not { } declaration)
            {
                if (DefinitionOf(call.Parent, item.Assembly.Metadata) is not { } definition) return;
                var (assembly, type) = definition;
                if (call.Resolve(assembly, type, _formatter) is not { } method) return;
                declaration = new(new(assembly, type, call.Context), method);
            }
            if (TypeFacts.IsInterfaceDefinition(declaration.Owner.Assembly, declaration.Owner.Type))
                ProcessVirtualCall(item, ResolvedMethod.From(declaration), site);
            // 值类型的直接重写已经由 ResolveKnownOverride 解析。其余 constrained. 调用只可能
            // 使用该值的协议或基实现。登记全局虚槽会让无关记录也被迫生成重写和托管布局。
            else if ((site.Constraint == null || !TypeFacts.IsValueType(set, site.Constraint, _formatter)) &&
                session.MemberNames.BoundClassSlot(declaration) is { } slot)
                RecordVirtualSlot(declaration, slot, site.Sources, binding.RuntimeOperation);
        }

        /// <summary>工厂体虽然没有对应的 newobj 站点，实例化、静态初始化和虚槽仍按真实分配登记。</summary>
        private void RecordResultFactory(MethodItem item, TypeInfo result)
        {
            var plan = ParameterlessConstruction.Resolve(set, _formatter, item.Assembly, result);
            if (plan.Mode == ParameterlessConstruction.Kind.Default)
            {
                MarkTypeInfo(result, item.Assembly.Metadata, item.Module);
                RecordConstructedDefault(result, item.Module);
                return;
            }
            if (plan.Mode != ParameterlessConstruction.Kind.Constructor) return;
            var call = plan.Constructor;
            var site = new CallSite(ILOpCode.Newobj, null, null);
            if (ResolveMethod(item, call, site) is { } target)
                ProcessMethodTarget(item, target, site);
        }

        private (LoadedAssembly Assembly, TypeDefinitionHandle Handle)? DefinitionOf(TypeInfo type, MetadataReader fallbackReader) =>
            TypeFacts.TryResolve(set, type.Owner ?? set[fallbackReader], type, out var assembly, out var definition)
                ? (assembly, definition) : null;

        private void ResolveFieldReference(MethodItem item, FieldSite field, ILOpCode opcode)
        {
            if (DefinitionOf(field.Parent, item.Assembly.Metadata) is not { } definition)
            {
                External(AssemblyOf(field.Parent), "field", field.Parent.Display + "::" + field.Name);
                return;
            }
            var (assembly, typeHandle) = definition;
            if (field.Resolve(assembly, typeHandle, _formatter) is { } match)
                FollowField(assembly, match, field.Context, item.Module, opcode);
            else External(assembly.Name, "field", assembly.TypeName(typeHandle) + "::" + field.Name + " : " + field.Type.Display);
        }

        /// <summary>The assembly a type reference points at: its reference scope for TypeRefs, System.Runtime for array pseudo-methods, else the owning assembly.</summary>
        private string AssemblyOf(TypeInfo type)
        {
            if (type.ReferenceAssemblyName is { } scope) return scope;
            if (TypeShapeInfo.TryGetArray(type, out _, out _)) return "System.Runtime";
            return type.Owner?.Name ?? "?";
        }

        private void External(string assembly, string kind, string fullName)
        {
            _external.TryAdd($"{assembly}|{kind}|{fullName}", new ExternalReference(assembly, kind, fullName));
        }
    }
}
