using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Reachability;

public static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        /// <summary>直接定义保留自举递归入口。MemberRef 先按原始声明查表，再处理转发和继承。</summary>
        private ResolvedMethod? ResolveMethod(MethodItem item, RawCall call, TypeInfo? constrainedType, ILOpCode opcode)
        {
            var from = item.Assembly;
            var metadata = from.Metadata;
            var parentType = call.Parent;
            var name = call.Name;
            var signatureContext = call.Context;
            var signature = call.Signature;
            var receiver = opcode == ILOpCode.Callvirt ? constrainedType : null;
            if (!call.Definition.IsNil)
            {
                var method = call.Definition;
                if (BindingScanner.TryReadInlineAttribute(from, method, _formatter, out _)) return null;
                if (bindings is not null)
                {
                    var direct = WhiteListLookup.Resolve(set, _formatter, bindings, call, receiver);
                    // 自托管实现必须能进入自己的方法体，不能被同一条绑定再次截断。
                    if (direct.Entry is { } binding &&
                        (binding.SelfHosted is not { } sh || !ReferenceEquals(sh.Assembly, from) || sh.Handle != method))
                    {
                        RecordBindingHit(direct.Signature, binding, item.Module);
                        RecordBoundCall(item, call, opcode, constrainedType, direct);
                        return null;
                    }
                    if (direct.RawOperation is not (null or Ir.RuntimeOp.ObjectString)) return null;
                }
                return new ResolvedMethod(from, method, signatureContext, call.DirectOwner);
            }

            if (enableRta && name == ".ctor" && !parentType.Args.IsEmpty &&
                TypeFacts.IsDelegateType(set, from, parentType, _formatter))
                _constructedDelegates.TryAdd(TypeFacts.RuntimeTypeTag(parentType), parentType);
            // 框架绑定会截断后续解析。先保留运行时仍会回调的用户成员。
            var framework = FrameworkAssembly.IsFramework(set, parentType);
            if (enableRta && framework)
                DiscoverImplicitCalls(parentType, name, signature, signatureContext, item.Module);

            var lookup = WhiteListLookup.Resolve(set, _formatter, bindings, call, receiver);
            if (lookup.Entry is { } parentBinding)
            {
                RecordBindingHit(lookup.Signature, parentBinding, item.Module);
                RecordBoundCall(item, call, opcode, constrainedType, lookup);
                if (enableRta && parentBinding.CompileOperation == Ir.RuntimeOp.JsonSerialize &&
                    signatureContext.MethodArgs is [var root])
                    DiscoverJson(root, item.Module);
                return null;
            }

            // VM 原语没有需要扫描的框架实现。ObjectString 仍要登记 ToString 槽，保留用户重写。
            if (bindings != null && lookup.RawOperation is not (null or Ir.RuntimeOp.ObjectString)) return null;
            if (PrimitiveMath.Resolve(parentType, name, signature, constrainedType) != null) return null;
            if (lookup.Protocol != WhiteListLookup.Factory.None)
            {
                if (enableRta && lookup.Protocol == WhiteListLookup.Factory.Dynamic) _dynamicSites.Add(item);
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
            if (!directStatic && bindings is not null && bindings.IsRuntimeInterceptedType(parentType.Display, framework,
                WhiteListLookup.AssemblyName(set, parentType)))
                return null;

            if (DefinitionOf(parentType, metadata) is not { } definition)
            {
                External(AssemblyOf(parentType), "method", call.FullSignature);
                return null;
            }
            var (assembly, typeHandle) = definition;
            var typeName = assembly.TypeName(typeHandle);
            if (!directStatic && bindings is not null && bindings.IsRuntimeInterceptedType(typeName, framework, assembly.Name))
                return null;
            if (bindings is not null && TypeFacts.IsDelegateDefinition(set, assembly, typeHandle, _formatter))
                return null;
            if (call.Resolve(assembly, typeHandle, _formatter) is not { } match)
            {
                // MemberRef 可指向继承方法的派生类。Fallback 已让位时沿用解析出的最近声明。
                if (lookup is { UsesManagedBody: true, InheritedDeclaration: { } inherited }) return ResolvedMethod.From(inherited);
                External(assembly.Name, "method", call.SignatureOn(assembly, typeHandle, signatureContext));
                return null;
            }
            // The runtime closure is built separately from the actual emitted calls.
            if (RuntimeModuleCatalog.IsRuntimeAssembly(assembly))
                return null;
            if (BindingScanner.TryReadInlineAttribute(assembly, match, _formatter, out _))
                return null;
            return new ResolvedMethod(assembly, match, signatureContext, typeHandle);
        }

        /// <summary>白名单只描述载体。接口实现和框架虚方法的用户重写仍需与分配类型配对后进入发射。</summary>
        /// <remarks>值类型接收者沿用 <see cref="ProcessVirtualCall"/> 的 constrained. 规则，只登记直接实现，不向其他分配类型广播。</remarks>
        private void RecordBoundCall(MethodItem item, RawCall call, ILOpCode opcode,
            TypeInfo? constrainedType, WhiteListLookup.Result lookup)
        {
            if (lookup.Entry is not { Status: BindingStatus.Bound } binding) return;
            var signature = call.Signature;
            // CIL 中没有显式的 initobj。声明需要默认值时也必须扫描它的工厂和依赖。
            if (binding.ExtraArguments == ImportArguments.ResultDefault)
            {
                MarkTypeInfo(signature.ReturnType, item.Assembly.Metadata, item.Module);
                RecordConstructedDefault(signature.ReturnType, item.Module);
            }
            if (MethodDispatch.ResolveBuilderCallback(set, _formatter, binding.CompileOperation, signature, enableRta) is { } callback)
                EnqueueAsyncStateMachine(callback, item.Assembly.Metadata, item.Module);
            if (!enableRta || opcode is not (ILOpCode.Callvirt or ILOpCode.Ldvirtftn) || !signature.Header.IsInstance) return;
            if (lookup.InheritedDeclaration is not { } declaration)
            {
                if (DefinitionOf(call.Parent, item.Assembly.Metadata) is not { } definition) return;
                var (assembly, type) = definition;
                if (call.Resolve(assembly, type, _formatter) is not { } method) return;
                declaration = new(new(assembly, type, call.Context), method);
            }
            if (TypeFacts.IsInterfaceDefinition(declaration.Owner.Assembly, declaration.Owner.Type))
                ProcessVirtualCall(item, ResolvedMethod.From(declaration), constrainedType);
            else if (declaration.BoundClassSlot(set, _formatter) is { } slot)
                RecordVirtualSlot(declaration, slot);
        }

        private (LoadedAssembly Assembly, TypeDefinitionHandle Handle)? DefinitionOf(TypeInfo type, MetadataReader fallbackReader) =>
            TypeFacts.TryResolve(set, type.Owner ?? set[fallbackReader], type, out var assembly, out var definition)
                ? (assembly, definition) : null;

        private void ResolveFieldReference(MethodItem item, FieldSite field)
        {
            if (DefinitionOf(field.Parent, item.Assembly.Metadata) is not { } definition)
            {
                External(AssemblyOf(field.Parent), "field", field.Parent.Display + "::" + field.Name);
                return;
            }
            var (assembly, typeHandle) = definition;
            if (field.Resolve(assembly, typeHandle, _formatter) is { } match)
                MarkField(assembly, match, field.Context, item.Module);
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
