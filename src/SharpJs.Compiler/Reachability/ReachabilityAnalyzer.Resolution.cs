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
                        var fullSignature = Naming.MethodSignatureText(
                            signature,
                            Naming.TypeWithArgs(from.TypeName(declaringType), enclosingArgs) + "::" + mName);
                        // 自托管实现必须能进入自己的方法体，不能被同一条绑定再次截断。
                        if (bindings.TryGetCall(fullSignature, signature, mName, constrainedType, out var matchedSignature, out var binding) &&
                            (binding.SelfHosted is not { } sh || !ReferenceEquals(sh.Assembly, from) || sh.Handle != methodHandle))
                        {
                            RecordBindingHit(matchedSignature, binding, item.Module);
                            RecordInterfaceCall(item, new TypeInfo(Naming.TypeWithArgs(from.TypeName(declaringType), enclosingArgs),
                                TypeSource.Definition, declaringType, from), mName, signature, targetContext, opcode, constrainedType);
                            return null;
                        }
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
            var declaration = FrameworkAssembly.IsFramework(parentType.ReferenceAssemblyName)
                ? FrameworkCall.Declaration(reference, _formatter, parentType, name, parentFullSignature,
                    !methodArguments.IsDefaultOrEmpty) : null;
            if (enableRta && declaration != null)
                DiscoverImplicitCalls(parentType, name, signature, signatureContext, item.Module);

            if (bindings is not null && bindings.TryGetCall(parentFullSignature, signature, name, constrainedType,
                out var matchedSignature, out var parentBinding))
            {
                RecordBindingHit(matchedSignature, parentBinding, item.Module);
                RecordInterfaceCall(item, parentType, name, signature, signatureContext, opcode, constrainedType);
                if (parentBinding.CompileOperation is Ir.RuntimeOp.AsyncBuilderStart or Ir.RuntimeOp.AsyncBuilderAwait &&
                    signatureContext.MethodArgs is [.., var stateMachine])
                    EnqueueAsyncStateMachine(stateMachine, metadata, item.Module);
                if (enableRta && parentBinding.CompileOperation == Ir.RuntimeOp.JsonSerialize &&
                    signatureContext.MethodArgs is [var root])
                    DiscoverJson(root, item.Module);
                return null;
            }

            if (PrimitiveMath.Resolve(parentType, name, signature, constrainedType) != null) return null;
            if (declaration != null && FrameworkCall.Classify(parentType, declaration) is var factory &&
                factory != FrameworkCall.Factory.None)
            {
                if (enableRta && factory == FrameworkCall.Factory.Dynamic) _dynamicSites.Add(item);
                return null;
            }
            if (NullableTypeInfo.IsStaticHelper(parentType) && name is "Compare" or "Equals") return null;
            if (NullableTypeInfo.TryGetUnderlying(set, parentType, out var underlying))
            {
                MarkTypeInfo(underlying, metadata, item.Module);
                return null;
            }
            if (bindings is not null && bindings.IsRuntimeInterceptedType(parentType.Display))
                return null;

            if (DefinitionOf(parentType, metadata) is not { } definition)
            {
                External(AssemblyOf(parentType), "method", parentFullSignature);
                return null;
            }
            var (assembly, typeHandle) = definition;
            var typeName = assembly.TypeName(typeHandle);
            var resolvedFullSignature = Naming.MethodSignatureText(signature, Naming.TypeWithArgs(typeName, site.TypeArgs) + "::" + name);
            if (bindings is not null && bindings.IsRuntimeInterceptedType(typeName))
                return null;
            if (bindings is not null && TypeShape.IsDelegate(assembly, typeHandle, _formatter))
                return null;
            if (bindings is not null && bindings.TryGet(resolvedFullSignature, out var resolvedBinding))
            {
                RecordBindingHit(resolvedFullSignature, resolvedBinding, item.Module);
                return null;
            }
            if (assembly.FindMethod(typeHandle, name, signatureText, signatureContext, _formatter) is not { } match)
            {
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

        /// <summary>命中白名单的接口虚调用仍按槽登记。白名单只描述原生载体，闭包内的用户实现要靠槽与分配类型配对后才进入发射。</summary>
        /// <remarks>值类型接收者沿用 <see cref="ProcessVirtualCall"/> 的 constrained. 规则，只登记直接实现，不向其他分配类型广播。</remarks>
        private void RecordInterfaceCall(MethodItem item, TypeInfo parent, string name, MethodSignature<TypeInfo> signature,
            Instantiation context, string opcode, TypeInfo? constrainedType)
        {
            if (!enableRta || opcode != "callvirt" || !signature.Header.IsInstance ||
                DefinitionOf(parent, item.Assembly.Metadata) is not { } definition) return;
            var (assembly, type) = definition;
            if (!TypeFacts.IsInterfaceDefinition(assembly, type) ||
                assembly.FindMethod(type, name, Naming.MethodSignatureText(signature, name),
                    new(context.TypeArgs, context.MethodArgs), _formatter) is not { } method) return;
            ProcessVirtualCall(item, new ResolvedMethod(assembly, method, new(context.TypeArgs, ImmutableArray<TypeInfo>.Empty), type),
                constrainedType);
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
