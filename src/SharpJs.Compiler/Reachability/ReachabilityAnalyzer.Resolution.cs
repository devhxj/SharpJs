using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Reachability;

public static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        /// <summary>
        /// Resolves a method token to a definition plus the instantiation it is reached with. The instantiation belongs
        /// to the target, never to the caller: its type arguments come only from a TypeSpec parent or from enclosing
        /// types the target shares with the caller, its method arguments only from a MethodSpec.
        /// </summary>
        /// <remarks>
        /// Under a MethodSpec two contexts meet (ECMA-335 II.23.2.15). The base reference's own signature names the
        /// target's generic parameters (<c>!!0</c>…), which <paramref name="methodArguments"/> supplies; its parent type
        /// is written in the caller's context, where <c>!!k</c> is the caller's parameter k. They must not be merged:
        /// <c>INumberBase&lt;!!1&gt;::CreateTruncating(!!0)&lt;uint32&gt;</c> inside <c>M&lt;T0, T1&gt;</c> means
        /// <c>INumberBase&lt;T1&gt;</c>, and the method's single parameter never shifts the caller's indices.
        /// </remarks>
        private ResolvedMethod? ResolveMethod(MethodItem item, EntityHandle handle, TypeInfo? constrainedType, string opcode,
            ImmutableArray<TypeInfo>? methodArguments = null)
        {
            var from = item.Assembly;
            var metadata = from.Metadata;
            switch (handle.Kind)
            {
                case HandleKind.MethodDefinition:
                {
                    var methodHandle = (MethodDefinitionHandle)handle;
                    var mDef = metadata.GetMethodDefinition(methodHandle);
                    var mName = metadata.GetString(mDef.Name);
                    if (BindingScanner.TryReadInlineAttribute(from, methodHandle, _formatter, out _))
                        return null;
                    var declaringType = mDef.GetDeclaringType();
                    var enclosingArgs = EnclosingTypeArgs(metadata, declaringType, item.DeclaringType, item.Inst.TypeArgs);
                    var targetContext = new Instantiation(enclosingArgs, methodArguments ?? []);
                    if (bindings is not null)
                    {
                        var signature = mDef.DecodeSignature(_formatter, targetContext);
                        var owner = new TypeInfo(Naming.TypeWithArgs(from.TypeName(declaringType), enclosingArgs),
                            TypeSource.Definition, declaringType, from, enclosingArgs);
                        var fullSignature = Naming.MethodSignatureText(signature, owner.Display + "::" + mName);
                        var lookup = WhiteListLookup.Resolve(set, _formatter, bindings, owner, mName, signature,
                            fullSignature, targetContext.MethodArgs, opcode == "callvirt" ? constrainedType : null);
                        // 自托管实现必须能进入自己的方法体，不能被同一条绑定再次截断。
                        if (lookup.Entry is { } binding &&
                            (binding.SelfHosted is not { } sh || !ReferenceEquals(sh.Assembly, from) || sh.Handle != methodHandle))
                        {
                            RecordBindingHit(lookup.Signature, binding, item.Module);
                            RecordBoundCall(item, owner, mName, signature, targetContext, opcode, constrainedType, lookup);
                            return null;
                        }
                        if (lookup.RawOperation is not (null or Ir.RuntimeOp.ObjectString)) return null;
                    }
                    return new ResolvedMethod(from, methodHandle, targetContext, declaringType);
                }
                case HandleKind.MethodSpecification:
                {
                    var specification = metadata.GetMethodSpecification((MethodSpecificationHandle)handle);
                    var arguments = specification.DecodeSignature(_formatter, item.Inst);
                    var underlying = ResolveMethod(item, specification.Method, constrainedType, opcode, [.. arguments]);
                    return underlying is null ? null : underlying.Value with { Inst = new Instantiation(underlying.Value.Inst.TypeArgs, [.. arguments]) };
                }
                case HandleKind.MemberReference:
                    return ResolveMethodReference(item, (MemberReferenceHandle)handle, constrainedType, opcode, methodArguments ?? []);
                default:
                    return null;
            }
        }

        /// <summary>先按调用点签名匹配绑定，再用解析出的声明类型查找实际定义。</summary>
        /// <remarks>类型转发可能改变签名中的声明名称。缺少类型时保留原引用，缺少成员时报告已解析的签名。</remarks>
        private ResolvedMethod? ResolveMethodReference(MethodItem item, MemberReferenceHandle handle,
            TypeInfo? constrainedType, string opcode, ImmutableArray<TypeInfo> methodArguments)
        {
            var from = item.Assembly;
            var metadata = from.Metadata;
            var reference = metadata.GetMemberReference(handle);
            var name = metadata.GetString(reference.Name);
            var (parentType, site) = ParentType(from, item.DeclaringType, reference.Parent, item.Inst);
            if (enableRta && name == ".ctor" && !parentType.Args.IsEmpty &&
                TypeFacts.IsDelegateType(set, from, parentType, _formatter))
                _constructedDelegates.TryAdd(TypeFacts.RuntimeTypeTag(parentType), parentType);
            var signatureContext = new Instantiation(site.TypeArgs, methodArguments);
            var signature = reference.DecodeMethodSignature(_formatter, signatureContext);
            var signatureText = Naming.MethodSignatureText(signature, name);
            var parentFullSignature = Naming.MethodSignatureText(signature, parentType.Display + "::" + name);
            // 框架绑定会截断后续解析。先保留运行时仍会回调的用户成员。
            var framework = FrameworkAssembly.IsFramework(set, parentType);
            if (enableRta && framework)
                DiscoverImplicitCalls(parentType, name, signature, signatureContext, item.Module);

            var lookup = WhiteListLookup.Resolve(set, _formatter, bindings, parentType, name, signature,
                parentFullSignature, methodArguments, opcode == "callvirt" ? constrainedType : null, reference);
            if (lookup.Entry is { } parentBinding)
            {
                RecordBindingHit(lookup.Signature, parentBinding, item.Module);
                RecordBoundCall(item, parentType, name, signature, signatureContext, opcode, constrainedType, lookup);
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
            var directStatic = framework && !signature.Header.IsInstance && opcode is "call" or "ldftn";
            if (!directStatic && bindings is not null && bindings.IsRuntimeInterceptedType(parentType.Display, framework,
                WhiteListLookup.AssemblyName(set, parentType)))
                return null;

            if (DefinitionOf(parentType, metadata) is not { } definition)
            {
                External(AssemblyOf(parentType), "method", parentFullSignature);
                return null;
            }
            var (assembly, typeHandle) = definition;
            var typeName = assembly.TypeName(typeHandle);
            var resolvedFullSignature = Naming.MethodSignatureText(signature, Naming.TypeWithArgs(typeName, site.TypeArgs) + "::" + name);
            if (!directStatic && bindings is not null && bindings.IsRuntimeInterceptedType(typeName, framework, assembly.Name))
                return null;
            if (bindings is not null && TypeFacts.IsDelegateDefinition(set, assembly, typeHandle, _formatter))
                return null;
            if (assembly.FindMethod(typeHandle, name, signatureText, signatureContext, _formatter) is not { } match)
            {
                // MemberRef 可指向继承方法的派生类。Fallback 已让位时沿用解析出的最近声明。
                if (lookup is { UsesManagedBody: true, InheritedDeclaration: { } inherited }) return ResolvedMethod.From(inherited);
                External(assembly.Name, "method", resolvedFullSignature);
                return null;
            }
            // The runtime closure is built separately from the actual emitted calls.
            if (RuntimeModuleCatalog.IsRuntimeAssembly(assembly))
                return null;
            if (BindingScanner.TryReadInlineAttribute(assembly, match, _formatter, out _))
                return null;
            return new ResolvedMethod(assembly, match, new Instantiation(site.TypeArgs, ImmutableArray<TypeInfo>.Empty), typeHandle);
        }

        /// <summary>白名单只描述载体。接口实现和框架虚方法的用户重写仍需与分配类型配对后进入发射。</summary>
        /// <remarks>值类型接收者沿用 <see cref="ProcessVirtualCall"/> 的 constrained. 规则，只登记直接实现，不向其他分配类型广播。</remarks>
        private void RecordBoundCall(MethodItem item, TypeInfo parent, string name, MethodSignature<TypeInfo> signature,
            Instantiation context, string opcode, TypeInfo? constrainedType, WhiteListLookup.Result lookup)
        {
            if (lookup.Entry is not { Status: BindingStatus.Bound } binding) return;
            // CIL 中没有显式的 initobj。声明需要默认值时也必须扫描它的工厂和依赖。
            if (binding.ExtraArguments == ImportArguments.ResultDefault)
            {
                MarkTypeInfo(signature.ReturnType, item.Assembly.Metadata, item.Module);
                RecordConstructedDefault(signature.ReturnType, item.Module);
            }
            if (MethodDispatch.ResolveBuilderCallback(set, _formatter, binding.CompileOperation, signature, enableRta) is { } callback)
                EnqueueAsyncStateMachine(callback, item.Assembly.Metadata, item.Module);
            if (!enableRta || opcode is not ("callvirt" or "ldvirtftn") || !signature.Header.IsInstance) return;
            if (lookup.InheritedDeclaration is not { } declaration)
            {
                if (DefinitionOf(parent, item.Assembly.Metadata) is not { } definition) return;
                var (assembly, type) = definition;
                if (assembly.FindMethod(type, name, Naming.MethodSignatureText(signature, name), context, _formatter)
                    is not { } method) return;
                declaration = new(new(assembly, type, context), method);
            }
            if (TypeFacts.IsInterfaceDefinition(declaration.Owner.Assembly, declaration.Owner.Type))
                ProcessVirtualCall(item, ResolvedMethod.From(declaration), constrainedType);
            else if (declaration.BoundClassSlot(set, _formatter) is { } slot)
                RecordVirtualSlot(declaration, slot);
        }

        private (TypeInfo Type, Instantiation Declaring) ParentType(LoadedAssembly from, TypeDefinitionHandle caller, EntityHandle parent, Instantiation context)
        {
            switch (parent.Kind)
            {
                case HandleKind.TypeSpecification:
                {
                    var type = from.Metadata.GetTypeSpecification((TypeSpecificationHandle)parent).DecodeSignature(_formatter, context);
                    return (type, new Instantiation(type.Args, context.MethodArgs));
                }
                case HandleKind.TypeDefinition:
                {
                    var definition = (TypeDefinitionHandle)parent;
                    return (new TypeInfo(from.TypeName(definition), TypeSource.Definition, parent, from), new Instantiation(EnclosingTypeArgs(from.Metadata, definition, caller, context.TypeArgs), context.MethodArgs));
                }
                case HandleKind.TypeReference:
                    return (new TypeInfo(Naming.TypeReferenceFullName(from.Metadata, (TypeReferenceHandle)parent), TypeSource.Reference, parent, from), new Instantiation(ImmutableArray<TypeInfo>.Empty, context.MethodArgs));
                default:
                    return (new TypeInfo("?", TypeSource.Other), context);
            }
        }

        /// <summary>
        /// The type arguments a member declared in the caller's own module sees. A MethodDef token or a TypeDef parent
        /// carries no instantiation: the target's generic parameters are the caller's only when the caller is the target
        /// or nested inside it, in which case they are the first <paramref name="callerTypeArgs"/> up to the target's count
        /// (ECMA-335 II.10.7: a nested type's GenericParam table already includes all enclosing types' generic parameters).
        /// </summary>
        private static ImmutableArray<TypeInfo> EnclosingTypeArgs(MetadataReader metadata, TypeDefinitionHandle target, TypeDefinitionHandle caller, ImmutableArray<TypeInfo> callerTypeArgs)
        {
            var count = metadata.GetTypeDefinition(target).GetGenericParameters().Count;
            if (count == 0 || callerTypeArgs.IsDefaultOrEmpty || callerTypeArgs.Length < count) return ImmutableArray<TypeInfo>.Empty;
            for (var type = caller; !type.IsNil; type = metadata.GetTypeDefinition(type).GetDeclaringType())
                if (type == target) return callerTypeArgs.Length == count ? callerTypeArgs : [.. callerTypeArgs.Take(count)];
            return ImmutableArray<TypeInfo>.Empty;
        }

        private (LoadedAssembly Assembly, TypeDefinitionHandle Handle)? DefinitionOf(TypeInfo type, MetadataReader fallbackReader)
        {
            switch (type.Source)
            {
                case TypeSource.Definition:
                    return (type.Owner!, (TypeDefinitionHandle)type.Handle!);
                case TypeSource.Reference:
                    var reader = type.Owner?.Metadata ?? fallbackReader;
                    return set.TryResolveType(reader, (TypeReferenceHandle)type.Handle!, out var assembly, out var definition) ? (assembly, definition) : null;
                default:
                    return null;
            }
        }

        private void ResolveFieldReference(MethodItem item, MemberReferenceHandle handle)
        {
            var metadata = item.Assembly.Metadata;
            var reference = metadata.GetMemberReference(handle);
            var name = metadata.GetString(reference.Name);
            var (parentType, declaring) = ParentType(item.Assembly, item.DeclaringType, reference.Parent, item.Inst);
            var fieldType = reference.DecodeFieldSignature(_formatter, declaring).Display;
            if (DefinitionOf(parentType, metadata) is not { } definition)
            {
                External(AssemblyOf(parentType), "field", parentType.Display + "::" + name);
                return;
            }
            var (assembly, typeHandle) = definition;
            if (assembly.FindField(typeHandle, name, fieldType, _formatter, declaring) is { } match)
                MarkField(assembly, match, new Instantiation(declaring.TypeArgs, []), item.Module);
            else External(assembly.Name, "field", assembly.TypeName(typeHandle) + "::" + name + " : " + fieldType);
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
