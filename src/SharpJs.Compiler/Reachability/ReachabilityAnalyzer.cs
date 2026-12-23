using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Reachability;

/// <summary>A method reached from a module root. <see cref="Inst"/> carries the generic arguments of this instantiation; empty for non-generic code.</summary>
public sealed record ReachedMethod(LoadedAssembly Assembly, MethodDefinitionHandle Handle, int Token, string DisplayName, Instantiation Inst, string Reason);

/// <summary>A field reached from a module root, with the type arguments of its declaring type: one row per (field, type-args).</summary>
public sealed record ReachedField(LoadedAssembly Assembly, FieldDefinitionHandle Handle, int Token, string DisplayName, Instantiation Inst);

public sealed record ReachedType(LoadedAssembly Assembly, TypeDefinitionHandle Handle, int Token, string DisplayName, string InstantiationKey, ImmutableArray<TypeInfo> TypeArgs = default);

/// <summary>A member the set could not resolve to IL: an unreferenced assembly, a missing member, or an extern method without a body.</summary>
public sealed record ExternalReference(string Assembly, string Kind, string FullName);

/// <summary>A call intercepted by the binding table (GOAL §5.3, §8): IL traversal stops here.</summary>
public sealed record BoundReference(string FullSignature, BindingEntry Binding);

/// <summary>A cross-module reference; together the edges must be isomorphic to the emitted import graph (GOAL §7.1, §10.4).</summary>
public sealed record ModuleEdge(string FromModule, string ToModule, string Member);

public sealed class ReachabilityResult
{
    public required ImmutableArray<ModuleRecord> Modules { get; init; }
    public required ImmutableArray<ReachedMethod> Methods { get; init; }
    public required ImmutableArray<ReachedField> Fields { get; init; }
    public required ImmutableArray<ReachedType> Types { get; init; }
    public required ImmutableArray<ExternalReference> ExternalReferences { get; init; }
    public required ImmutableArray<BoundReference> BoundReferences { get; init; }
    public required ImmutableArray<ModuleEdge> Edges { get; init; }
    public required ImmutableArray<Diagnostic> Diagnostics { get; init; }
    public required int StringLiterals { get; init; }
    public required int Instructions { get; init; }
    internal bool HasExceptionFilters { get; init; }

    public int InstantiatedMethods => Methods.Count(method => !method.Inst.IsEmpty);
}

/// <summary>
/// Pipeline stage [3] (GOAL §5.3, D7): closed-world reachability from the modules' export surfaces.
/// Generic instantiations are enumerated per (method, type-args, method-args); binding-table hits stop IL traversal;
/// remaining unresolved references become <see cref="ExternalReference"/> rows for diagnostics (GOAL §8). Output order is deterministic.
/// </summary>
public static class ReachabilityAnalyzer
{
    public static ReachabilityResult Analyze(AssemblySet set, IReadOnlyList<ModuleRecord> modules, IEnumerable<Diagnostic>? priorDiagnostics = null, BindingTable? bindings = null, bool enableRta = false)
    {
        var state = new State(set, modules, [.. priorDiagnostics ?? []], bindings, enableRta);
        state.Run();
        return state.BuildResult();
    }

    private readonly record struct ResolvedMethod(LoadedAssembly Assembly, MethodDefinitionHandle Handle, Instantiation Inst, TypeDefinitionHandle DeclaringType);

    private readonly record struct MethodItem(LoadedAssembly Assembly, MethodDefinitionHandle Handle, TypeDefinitionHandle DeclaringType, Instantiation Inst, ModuleRecord Module);

    private readonly record struct VirtualSlot(int AssemblyIndex, int DeclaringTypeToken, string MethodName, string SignatureText, Instantiation DeclaringInst);

    private sealed class State(AssemblySet set, IReadOnlyList<ModuleRecord> modules, List<Diagnostic> diagnostics, BindingTable? bindings, bool enableRta)
    {
        private readonly TypeNameFormatter _formatter = new(set);
        private readonly Dictionary<(int Assembly, int Type), ModuleRecord> _moduleByType = [];
        private readonly Queue<MethodItem> _queue = new();
        private readonly Dictionary<(int Assembly, int Token, string Inst), ReachedMethod> _methods = [];
        private readonly Dictionary<string, ReachedField> _fields = [];
        private readonly Dictionary<string, ReachedType> _types = [];
        private readonly Dictionary<string, ExternalReference> _external = [];
        private readonly Dictionary<string, BoundReference> _bound = [];
        private readonly HashSet<ModuleEdge> _edges = [];
        private readonly HashSet<string> _allocatedKeys = [];
        private readonly List<(LoadedAssembly Assembly, TypeDefinitionHandle Handle, Instantiation Inst, ModuleRecord Module)> _allocatedTypes = [];
        private readonly Dictionary<string, VirtualSlot> _virtualSlots = [];
        private readonly HashSet<string> _cctorsQueued = [];
        private int _stringLiterals;
        private int _instructions;
        private bool _hasExceptionFilters;
        private ModuleRecord? _currentModule;

        public void Run()
        {
            foreach (var module in modules.OrderBy(module => module.Assembly.Name, StringComparer.Ordinal).ThenBy(module => module.TypeName, StringComparer.Ordinal))
            {
                _moduleByType[(set.IndexOf(module.Assembly), module.TypeToken)] = module;
                var metadata = module.Assembly.Metadata;
                var definition = metadata.GetTypeDefinition(module.TypeHandle);
                MarkTypeInfo(new TypeInfo(module.TypeName, TypeSource.Definition, module.TypeHandle, module.Assembly), metadata);

                foreach (var handle in definition.GetMethods())
                {
                    var method = metadata.GetMethodDefinition(handle);
                    var target = new ResolvedMethod(module.Assembly, handle, Instantiation.Empty, module.TypeHandle);
                    if (ModuleRecord.IsExport(method))
                    {
                        if (method.GetGenericParameters().Count > 0)
                            diagnostics.Add(new Diagnostic(DiagnosticIds.ExportedGenericMethod, DiagnosticSeverity.Warning, $"{module.Assembly.Name}::{module.TypeName}::{metadata.GetString(method.Name)} 是公开泛型导出，所有调用共享一个擦除类型参数的 JS 函数，方法体须与具体类型无关。"));
                        EnqueueMethod(target, "export", module);
                    }
                    else if (metadata.GetString(method.Name) == ".cctor") EnqueueMethod(target, ".cctor", module);
                }

                foreach (var handle in definition.GetFields())
                {
                    var field = metadata.GetFieldDefinition(handle);
                    if (field.Attributes.HasFlag(System.Reflection.FieldAttributes.Public) && field.Attributes.HasFlag(System.Reflection.FieldAttributes.Static)) MarkField(module.Assembly, handle, Instantiation.Empty, module);
                }
            }

            while (_queue.Count > 0) Process(_queue.Dequeue());
        }

        private void Process(MethodItem item)
        {
            _currentModule = item.Module;
            var metadata = item.Assembly.Metadata;
            IlMethodBody body;
            try
            {
                body = IlReader.Read(item.Assembly.PE.GetMethodBody(metadata.GetMethodDefinition(item.Handle).RelativeVirtualAddress));
            }
            catch (Exception exception) when (exception is BadImageFormatException or IlFormatException)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)}：{exception.Message}"));
                return;
            }

            _instructions += body.Instructions.Length;
            if (!_hasExceptionFilters && !body.ExceptionRegions.IsDefaultOrEmpty)
                _hasExceptionFilters = body.ExceptionRegions.Any(r => r.Kind == ExceptionRegionKind.Filter);

            if (body.LocalSignatureToken != 0)
            {
                try
                {
                    var locals = metadata.GetStandaloneSignature((StandaloneSignatureHandle)MetadataTokens.EntityHandle(body.LocalSignatureToken)).DecodeLocalSignature(_formatter, item.Inst);
                    foreach (var local in locals) MarkTypeInfo(local, metadata, item.Module);
                }
                catch (BadImageFormatException exception)
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)} 局部变量签名解码失败：{exception.Message}"));
                }
            }

            TypeInfo? constrainedType = null;
            for (var index = 0; index < body.Instructions.Length; index++)
            {
                var instruction = body.Instructions[index];
                if (instruction.OpCode.Mnemonic == "constrained." && instruction.Operand.Kind == OperandKind.Token)
                {
                    constrainedType = TokenResolver.TypeOf(item.Assembly, MetadataTokens.EntityHandle(instruction.Operand.Token), _formatter, item.Inst);
                    MarkTypeInfo(constrainedType, metadata, item.Module);
                    continue;
                }

                if (instruction.Operand.Kind != OperandKind.Token)
                {
                    constrainedType = null;
                    continue;
                }
                var token = instruction.Operand.Token;
                if ((token & 0xFF000000) == 0x70000000)
                {
                    _stringLiterals++;
                    constrainedType = null;
                    continue;
                }

                var handle = MetadataTokens.EntityHandle(token);
                if (bindings is not null && bindings.TryResolve(item.Assembly, handle, item.Inst, _formatter,
                    instruction.OpCode.Mnemonic, out var fieldBinding, out _))
                {
                    RecordBindingHit(fieldBinding.FullSignature, fieldBinding, item.Module);
                    constrainedType = null;
                    continue;
                }
                switch (handle.Kind)
                {
                    case HandleKind.MethodDefinition:
                    case HandleKind.MemberReference:
                    case HandleKind.MethodSpecification:
                        if (handle.Kind == HandleKind.MemberReference && metadata.GetMemberReference((MemberReferenceHandle)handle).GetKind() == MemberReferenceKind.Field)
                            ResolveFieldReference(item.Assembly, item.DeclaringType, (MemberReferenceHandle)handle, item.Inst, item.Module);
                        else
                        {
                            if (bindings is not null && handle.Kind == HandleKind.MethodSpecification)
                                EnqueueAsyncStateMachineIfStart(item, (MethodSpecificationHandle)handle);
                            if (ResolveMethod(item.Assembly, item.DeclaringType, handle, item.Inst) is { } target)
                            {
                                EnqueueMethod(target, instruction.OpCode.Mnemonic, item.Module);
                                if (enableRta)
                                {
                                    var targetDef = target.Assembly.Metadata.GetMethodDefinition(target.Handle);
                                    if (instruction.OpCode.Mnemonic == "newobj")
                                        AllocateType(target.Assembly, target.DeclaringType, new Instantiation(target.Inst.TypeArgs, ImmutableArray<TypeInfo>.Empty), item.Module);
                                    else if (instruction.OpCode.Mnemonic is "callvirt" or "ldvirtftn" && targetDef.Attributes.HasFlag(System.Reflection.MethodAttributes.Virtual))
                                    {
                                        if (constrainedType is { } ct && DefinitionOf(ct, metadata) is { } ctDef)
                                        {
                                            AllocateType(ctDef.Assembly, ctDef.Handle, new Instantiation(ct.Args, ImmutableArray<TypeInfo>.Empty), item.Module);
                                            var methodName = target.Assembly.Metadata.GetString(targetDef.Name);
                                            var sig = targetDef.DecodeSignature(_formatter, target.Inst);
                                            var sigText = Naming.MethodSignatureText(sig, methodName);
                                            if (TryFindOverride(ctDef.Assembly, ctDef.Handle, target.Assembly, target.DeclaringType, methodName, sigText, target.Inst) is { } direct)
                                                EnqueueMethod(new ResolvedMethod(ctDef.Assembly, direct, new Instantiation(ct.Args, target.Inst.MethodArgs), ctDef.Handle), "constrained", item.Module);
                                        }
                                        else
                                        {
                                            RecordVirtualSlot(target);
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case HandleKind.FieldDefinition:
                    {
                        var fieldHandle = (FieldDefinitionHandle)handle;
                        var declaringType = metadata.GetFieldDefinition(fieldHandle).GetDeclaringType();
                        MarkField(item.Assembly, fieldHandle, new Instantiation(EnclosingTypeArgs(metadata, declaringType, item.DeclaringType, item.Inst.TypeArgs), ImmutableArray<TypeInfo>.Empty), item.Module);
                        break;
                    }
                    case HandleKind.TypeDefinition:
                    case HandleKind.TypeReference:
                    case HandleKind.TypeSpecification:
                    {
                        var typeInfo = TokenResolver.TypeOf(item.Assembly, handle, _formatter, item.Inst);
                        if (instruction.OpCode.Mnemonic == "initobj" && bindings is not null &&
                            bindings.TryGetDefaultValue(typeInfo.Display, out var factory))
                        {
                            RecordBindingHit(factory.FullSignature, factory, item.Module);
                            break;
                        }
                        MarkTypeInfo(typeInfo, metadata, item.Module);
                        if (enableRta && instruction.OpCode.Mnemonic is "initobj" or "box" or "newarr" && DefinitionOf(typeInfo, metadata) is { } allocDef)
                            AllocateType(allocDef.Assembly, allocDef.Handle, new Instantiation(typeInfo.Args, ImmutableArray<TypeInfo>.Empty), item.Module);
                        break;
                    }
                    case HandleKind.StandaloneSignature:
                        try
                        {
                            var signature = metadata.GetStandaloneSignature((StandaloneSignatureHandle)handle).DecodeMethodSignature(_formatter, item.Inst);
                            MarkTypeInfo(signature.ReturnType, metadata, item.Module);
                            foreach (var parameter in signature.ParameterTypes) MarkTypeInfo(parameter, metadata, item.Module);
                        }
                        catch (BadImageFormatException exception)
                        {
                            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)} 独立签名 IL_{instruction.Offset:X4} 解码失败：{exception.Message}"));
                        }
                        break;
                }
                constrainedType = null;
            }
        }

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
        private void RecordBindingHit(string fullSignature, BindingEntry binding, ModuleRecord? fromModule)
        {
            _bound.TryAdd(fullSignature, new BoundReference(fullSignature, binding));
            if (binding.SelfHosted is { } sh && fromModule is not null)
            {
                var declaring = sh.Assembly.Metadata.GetMethodDefinition(sh.Handle).GetDeclaringType();
                EnqueueMethod(new ResolvedMethod(sh.Assembly, sh.Handle, Instantiation.Empty, declaring), "binding:" + fullSignature, fromModule, isBinding: true);
            }
        }

        private ResolvedMethod? ResolveMethod(LoadedAssembly from, TypeDefinitionHandle caller, EntityHandle handle, Instantiation context, ImmutableArray<TypeInfo>? methodArguments = null)
        {
            var metadata = from.Metadata;
            switch (handle.Kind)
            {
                case HandleKind.MethodDefinition:
                {
                    var methodHandle = (MethodDefinitionHandle)handle;
                    var mDef = metadata.GetMethodDefinition(methodHandle);
                    var mName = metadata.GetString(mDef.Name);
                    if (bindings is not null && mName is "InlineArrayElementRef" or "InlineArrayAsReadOnlySpan")
                        return null;
                    if (BindingScanner.TryReadInlineAttribute(from, methodHandle, _formatter, out _))
                        return null;
                    var declaringType = mDef.GetDeclaringType();
                    var enclosingArgs = EnclosingTypeArgs(metadata, declaringType, caller, context.TypeArgs);
                    if (bindings is not null)
                    {
                        var fullSignature = Naming.MethodSignatureText(
                            mDef.DecodeSignature(_formatter, context),
                            Naming.TypeWithArgs(from.TypeName(declaringType), enclosingArgs) + "::" + mName);
                        if (bindings.TryGet(fullSignature, out var binding) &&
                            (binding.SelfHosted is not { } sh || !ReferenceEquals(sh.Assembly, from) || sh.Handle != methodHandle))
                        {
                            RecordBindingHit(fullSignature, binding, _currentModule);
                            return null;
                        }
                    }
                    return new ResolvedMethod(from, methodHandle, new Instantiation(enclosingArgs, ImmutableArray<TypeInfo>.Empty), declaringType);
                }
                case HandleKind.MethodSpecification:
                {
                    var specification = metadata.GetMethodSpecification((MethodSpecificationHandle)handle);
                    var arguments = specification.DecodeSignature(_formatter, context);
                    var underlying = ResolveMethod(from, caller, specification.Method, context, [.. arguments]);
                    return underlying is null ? null : underlying.Value with { Inst = new Instantiation(underlying.Value.Inst.TypeArgs, [.. arguments]) };
                }
                case HandleKind.MemberReference:
                {
                    var reference = metadata.GetMemberReference((MemberReferenceHandle)handle);
                    var name = metadata.GetString(reference.Name);
                    var (parentType, site) = ParentType(from, caller, reference.Parent, context);
                    var signatureContext = new Instantiation(site.TypeArgs, methodArguments ?? ImmutableArray<TypeInfo>.Empty);
                    var signature = reference.DecodeMethodSignature(_formatter, signatureContext);
                    var signatureText = Naming.MethodSignatureText(signature, name);
                    var parentFullSignature = Naming.MethodSignatureText(signature, parentType.Display + "::" + name);

                    if (bindings is not null && bindings.TryGet(parentFullSignature, out var parentBinding))
                    {
                        RecordBindingHit(parentFullSignature, parentBinding, _currentModule);
                        return null;
                    }

                    if (bindings is not null && (bindings.IsRuntimeInterceptedType(parentType.Display) || IsTargetedRuntimeMethod(parentType.Display, name, parentFullSignature)))
                        return null;

                    if (DefinitionOf(parentType, metadata) is not { } definition)
                    {
                        External(AssemblyOf(parentType), "method", parentFullSignature);
                        return null;
                    }
                    var (assembly, typeHandle) = definition;
                    var resolvedFullSignature = Naming.MethodSignatureText(signature, Naming.TypeWithArgs(assembly.TypeName(typeHandle), site.TypeArgs) + "::" + name);
                    if (bindings is not null && (bindings.IsRuntimeInterceptedType(assembly.TypeName(typeHandle)) || IsTargetedRuntimeMethod(assembly.TypeName(typeHandle), name, resolvedFullSignature)))
                        return null;
                    if (bindings is not null && IsDelegateType(assembly, typeHandle))
                        return null;
                    if (bindings is not null && bindings.TryGet(resolvedFullSignature, out var resolvedBinding))
                    {
                        RecordBindingHit(resolvedFullSignature, resolvedBinding, _currentModule);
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
                default:
                    return null;
            }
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

        private void EnqueueMethod(ResolvedMethod target, string reason, ModuleRecord fromModule, bool isBinding = false)
        {
            var assemblyIndex = set.IndexOf(target.Assembly);
            var token = MetadataTokens.GetToken(target.Handle);
            var key = (assemblyIndex, token, target.Inst.Key);
            _moduleByType.TryGetValue((assemblyIndex, MetadataTokens.GetToken(target.DeclaringType)), out var module);
            // Export roots are queued before calls are visited. Deduplicate bodies, never their incoming edges.
            _methods.TryGetValue(key, out var existing);
            var display = existing?.DisplayName ?? target.Assembly.MethodDisplayName(target.Handle, _formatter, target.Inst);
            if (module is not null && module != fromModule)
                _edges.Add(new ModuleEdge(fromModule.OutputPath, module.OutputPath, display));
            if (existing is not null) return;
            _methods.Add(key, new ReachedMethod(target.Assembly, target.Handle, token, display, target.Inst, reason));

            var method = target.Assembly.Metadata.GetMethodDefinition(target.Handle);
            if (method.RelativeVirtualAddress == 0)
            {
                var attributes = string.Join(", ", AttributeDecoder.Decode(target.Assembly, method.GetCustomAttributes(), _formatter).Select(attribute => attribute.FullTypeName));
                External(target.Assembly.Name, "extern", display + (attributes.Length > 0 ? " [" + attributes + "]" : string.Empty));
                return;
            }

            // A static call may be the only reference to its owning type. No newobj or
            // field token will register that type or pull in its static initializer.
            if (module is null && !isBinding && method.Attributes.HasFlag(System.Reflection.MethodAttributes.Static)
                && !IsFrameworkAssembly(target.Assembly.Name))
                MarkTypeInfo(new TypeInfo(target.Assembly.TypeName(target.DeclaringType), TypeSource.Definition,
                    target.DeclaringType, target.Assembly, target.Inst.TypeArgs), target.Assembly.Metadata, fromModule);
            _queue.Enqueue(new MethodItem(target.Assembly, target.Handle, target.DeclaringType, target.Inst, module ?? fromModule));
        }

        /// <summary>
        /// Records a reached field. Fields are keyed by (field, type arguments): <c>List&lt;int32&gt;::Empty</c> and
        /// <c>List&lt;string&gt;::Empty</c> are different statics at runtime, so they are different rows here.
        /// </summary>
        private void MarkField(LoadedAssembly assembly, FieldDefinitionHandle handle, Instantiation inst, ModuleRecord? fromModule)
        {
            var field = assembly.Metadata.GetFieldDefinition(handle);
            var token = MetadataTokens.GetToken(handle);
            var declaring = field.GetDeclaringType();
            var display = assembly.FieldDisplayName(handle, _formatter, inst);
            if (fromModule is not null && _moduleByType.TryGetValue((set.IndexOf(assembly), MetadataTokens.GetToken(declaring)), out var fieldModule) && fieldModule != fromModule)
                _edges.Add(new ModuleEdge(fromModule.OutputPath, fieldModule.OutputPath, display));
            if (!_fields.TryAdd($"{set.IndexOf(assembly)}|{token:X8}|{inst.Key}", new ReachedField(assembly, handle, token, display, inst))) return;
            MarkTypeInfo(new TypeInfo(assembly.TypeName(declaring), TypeSource.Definition, declaring, assembly, inst.TypeArgs), assembly.Metadata);
        }

        private void ResolveFieldReference(LoadedAssembly from, TypeDefinitionHandle caller, MemberReferenceHandle handle, Instantiation context, ModuleRecord? fromModule)
        {
            var metadata = from.Metadata;
            var reference = metadata.GetMemberReference(handle);
            var name = metadata.GetString(reference.Name);
            var (parentType, declaring) = ParentType(from, caller, reference.Parent, context);
            var fieldType = reference.DecodeFieldSignature(_formatter, declaring).Display;
            if (DefinitionOf(parentType, metadata) is not { } definition)
            {
                External(AssemblyOf(parentType), "field", parentType.Display + "::" + name);
                return;
            }
            var (assembly, typeHandle) = definition;
            if (assembly.FindField(typeHandle, name, fieldType, _formatter, declaring) is { } match)
                MarkField(assembly, match, new Instantiation(declaring.TypeArgs, ImmutableArray<TypeInfo>.Empty), fromModule);
            else External(assembly.Name, "field", assembly.TypeName(typeHandle) + "::" + name + " : " + fieldType);
        }

        private void MarkTypeInfo(TypeInfo type, MetadataReader fallbackReader, ModuleRecord? fromModule = null)
        {
            foreach (var argument in type.Args) MarkTypeInfo(argument, fallbackReader, fromModule);
            // A generic parameter that no instantiation substituted: the closure reached open generic code.
            if (type.Source is TypeSource.GenericParameter or TypeSource.GenericMethodParameter)
            {
                External(type.Owner?.Name ?? "?", "open-generic", type.Display);
                return;
            }
            if (!type.IsNamed) return;
            if (DefinitionOf(type, fallbackReader) is not { } definition)
            {
                External(AssemblyOf(type), "type", type.Display);
                return;
            }
            var (assembly, typeHandle) = definition;
            if (fromModule is not null && _moduleByType.TryGetValue((set.IndexOf(assembly), MetadataTokens.GetToken(typeHandle)), out var typeModule) && typeModule != fromModule)
                _edges.Add(new ModuleEdge(fromModule.OutputPath, typeModule.OutputPath, type.Display));
            var token = MetadataTokens.GetToken(typeHandle);
            var instantiationKey = type.Args.IsEmpty ? string.Empty : "<" + string.Join(",", type.Args.Select(argument => argument.Display)) + ">";
            _types.TryAdd($"{set.IndexOf(assembly)}|{token:X8}|{instantiationKey}", new ReachedType(assembly, typeHandle, token, assembly.TypeName(typeHandle) + instantiationKey, instantiationKey, type.Args));
            if (enableRta && fromModule is not null && !IsFrameworkAssembly(assembly.Name))
                QueueStaticConstructor(assembly, typeHandle, new Instantiation(type.Args, ImmutableArray<TypeInfo>.Empty), fromModule);
        }

        private static bool IsTargetedRuntimeMethod(string fullTypeName, string methodName, string fullSignature)
            => fullTypeName == "System.String" && methodName == ".ctor" && fullSignature.EndsWith("::.ctor(System.ReadOnlySpan<char>)", StringComparison.Ordinal);

        private bool IsDelegateType(LoadedAssembly assembly, TypeDefinitionHandle typeHandle)
        {
            var baseHandle = assembly.Metadata.GetTypeDefinition(typeHandle).BaseType;
            if (baseHandle.IsNil) return false;
            var baseInfo = TokenResolver.TypeOf(assembly, baseHandle, _formatter, Instantiation.Empty);
            if (baseInfo.Display is "System.MulticastDelegate" or "System.Delegate") return true;
            if (DefinitionOf(baseInfo, assembly.Metadata) is { } bDef)
                return IsDelegateType(bDef.Assembly, bDef.Handle);
            return false;
        }

        private void EnqueueAsyncStateMachineIfStart(MethodItem item, MethodSpecificationHandle specHandle)
        {
            var metadata = item.Assembly.Metadata;
            var spec = metadata.GetMethodSpecification(specHandle);
            if (spec.Method.Kind != HandleKind.MemberReference) return;
            var mr = metadata.GetMemberReference((MemberReferenceHandle)spec.Method);
            var mName = metadata.GetString(mr.Name);
            if (mName != "Start") return;
            var (parentType, _) = ParentType(item.Assembly, item.DeclaringType, mr.Parent, item.Inst);
            if (!BindingTable.IsAsyncRuntimeType(parentType.Display)) return;
            var typeArgs = spec.DecodeSignature(_formatter, item.Inst);
            if (typeArgs.Length != 1) return;
            var smType = typeArgs[0];
            MarkTypeInfo(smType, metadata, item.Module);
            if (DefinitionOf(smType, metadata) is not { } smDef) return;
            var smInst = new Instantiation(smType.Args, ImmutableArray<TypeInfo>.Empty);
            if (enableRta) AllocateType(smDef.Assembly, smDef.Handle, smInst, item.Module);
            foreach (var mh in smDef.Assembly.Metadata.GetTypeDefinition(smDef.Handle).GetMethods())
            {
                var name = smDef.Assembly.Metadata.GetString(smDef.Assembly.Metadata.GetMethodDefinition(mh).Name);
                if (name is "MoveNext" or "SetStateMachine" ||
                    name.EndsWith(".MoveNext", StringComparison.Ordinal) ||
                    name.EndsWith(".SetStateMachine", StringComparison.Ordinal))
                {
                    EnqueueMethod(new ResolvedMethod(smDef.Assembly, mh, smInst, smDef.Handle), "async-sm", item.Module);
                }
            }
        }

        private static bool IsFrameworkAssembly(string name)
            => name is "System.Private.CoreLib" or "System.Runtime" or "mscorlib" or "netstandard";

        private void QueueStaticConstructor(LoadedAssembly assembly, TypeDefinitionHandle typeHandle, Instantiation inst, ModuleRecord fromModule)
        {
            var key = $"{set.IndexOf(assembly)}|{MetadataTokens.GetToken(typeHandle):X8}|{inst.Key}";
            if (!_cctorsQueued.Add(key)) return;
            var def = assembly.Metadata.GetTypeDefinition(typeHandle);
            foreach (var mh in def.GetMethods())
            {
                if (assembly.Metadata.GetString(assembly.Metadata.GetMethodDefinition(mh).Name) == ".cctor")
                {
                    EnqueueMethod(new ResolvedMethod(assembly, mh, inst, typeHandle), ".cctor", fromModule);
                    break;
                }
            }
        }

        private void AllocateType(LoadedAssembly assembly, TypeDefinitionHandle typeHandle, Instantiation inst, ModuleRecord fromModule)
        {
            if (IsFrameworkAssembly(assembly.Name)) return;
            var fullName = assembly.TypeName(typeHandle);
            if (bindings is not null && bindings.IsRuntimeInterceptedType(fullName)) return;
            var key = $"{set.IndexOf(assembly)}|{MetadataTokens.GetToken(typeHandle):X8}|{inst.Key}";
            if (!_allocatedKeys.Add(key)) return;
            var typeToken = MetadataTokens.GetToken(typeHandle);
            var instKey = inst.TypeArgs.IsEmpty ? string.Empty : "<" + string.Join(",", inst.TypeArgs.Select(static a => a.Display)) + ">";
            _types.TryAdd($"{set.IndexOf(assembly)}|{typeToken:X8}|{instKey}", new ReachedType(assembly, typeHandle, typeToken, assembly.TypeName(typeHandle) + instKey, instKey, inst.TypeArgs));
            _allocatedTypes.Add((assembly, typeHandle, inst, fromModule));
            QueueStaticConstructor(assembly, typeHandle, inst, fromModule);
            foreach (var slot in _virtualSlots.Values)
                EnqueueOverrideIfMatch(assembly, typeHandle, inst, slot, fromModule);
        }

        private void RecordVirtualSlot(ResolvedMethod target)
        {
            if (IsFrameworkAssembly(target.Assembly.Name)) return;
            var methodDef = target.Assembly.Metadata.GetMethodDefinition(target.Handle);
            var methodName = target.Assembly.Metadata.GetString(methodDef.Name);
            var sig = methodDef.DecodeSignature(_formatter, target.Inst);
            var sigText = Naming.MethodSignatureText(sig, methodName);
            var slot = new VirtualSlot(set.IndexOf(target.Assembly), MetadataTokens.GetToken(target.DeclaringType), methodName, sigText, target.Inst);
            var key = $"{slot.AssemblyIndex}|{slot.DeclaringTypeToken:X8}|{methodName}|{sigText}";
            if (!_virtualSlots.TryAdd(key, slot)) return;
            foreach (var (asm, th, inst, mod) in _allocatedTypes)
                EnqueueOverrideIfMatch(asm, th, inst, slot, mod);
        }

        private void EnqueueOverrideIfMatch(LoadedAssembly candidateAsm, TypeDefinitionHandle candidateType, Instantiation candidateInst, VirtualSlot slot, ModuleRecord fromModule)
        {
            var slotAsm = set.Assemblies[slot.AssemblyIndex];
            var slotType = (TypeDefinitionHandle)MetadataTokens.EntityHandle(slot.DeclaringTypeToken);
            if (!IsAssignableTo(candidateAsm, candidateType, slotAsm, slotType)) return;
            if (TryFindOverride(candidateAsm, candidateType, slotAsm, slotType, slot.MethodName, slot.SignatureText, candidateInst) is { } impl)
                EnqueueMethod(new ResolvedMethod(candidateAsm, impl, new Instantiation(candidateInst.TypeArgs, slot.DeclaringInst.MethodArgs), candidateType), "virtual", fromModule);
        }

        private MethodDefinitionHandle? TryFindOverride(LoadedAssembly candidateAsm, TypeDefinitionHandle candidateType, LoadedAssembly slotAsm, TypeDefinitionHandle slotType, string methodName, string signatureText, Instantiation inst)
        {
            var currentAsm = candidateAsm;
            var currentType = candidateType;
            for (var depth = 0; depth < 16; depth++)
            {
                if (currentAsm.FindMethod(currentType, methodName, signatureText, inst, _formatter) is { } match)
                    return match;
                var slotFullName = slotAsm.TypeName(slotType) + "." + methodName;
                foreach (var mh in currentAsm.Metadata.GetTypeDefinition(currentType).GetMethods())
                {
                    var name = currentAsm.Metadata.GetString(currentAsm.Metadata.GetMethodDefinition(mh).Name);
                    if (name == slotFullName || name.EndsWith("." + methodName, StringComparison.Ordinal))
                    {
                        var sig = currentAsm.Metadata.GetMethodDefinition(mh).DecodeSignature(_formatter, inst);
                        if (Naming.MethodSignatureText(sig, methodName) == signatureText) return mh;
                    }
                }
                if (TryGetBaseType(currentAsm, currentType, out var baseAsm, out var baseType))
                {
                    currentAsm = baseAsm;
                    currentType = baseType;
                    continue;
                }
                break;
            }
            return null;
        }

        private bool IsAssignableTo(LoadedAssembly candidateAsm, TypeDefinitionHandle candidateType, LoadedAssembly targetAsm, TypeDefinitionHandle targetType)
        {
            var currentAsm = candidateAsm;
            var currentType = candidateType;
            for (var depth = 0; depth < 16; depth++)
            {
                if (ReferenceEquals(currentAsm, targetAsm) && currentType == targetType) return true;
                foreach (var ifaceHandle in currentAsm.Metadata.GetTypeDefinition(currentType).GetInterfaceImplementations())
                {
                    var iface = currentAsm.Metadata.GetInterfaceImplementation(ifaceHandle).Interface;
                    var info = TokenResolver.TypeOf(currentAsm, iface, _formatter, Instantiation.Empty);
                    if (DefinitionOf(info, currentAsm.Metadata) is { } def && IsAssignableTo(def.Assembly, def.Handle, targetAsm, targetType))
                        return true;
                }
                if (!TryGetBaseType(currentAsm, currentType, out var baseAsm, out var baseType)) break;
                currentAsm = baseAsm;
                currentType = baseType;
            }
            return false;
        }

        private bool TryGetBaseType(LoadedAssembly assembly, TypeDefinitionHandle typeHandle, out LoadedAssembly baseAsm, out TypeDefinitionHandle baseType)
        {
            var baseHandle = assembly.Metadata.GetTypeDefinition(typeHandle).BaseType;
            if (!baseHandle.IsNil)
            {
                var info = TokenResolver.TypeOf(assembly, baseHandle, _formatter, Instantiation.Empty);
                if (DefinitionOf(info, assembly.Metadata) is { } def)
                {
                    baseAsm = def.Assembly;
                    baseType = def.Handle;
                    return true;
                }
            }
            baseAsm = null!;
            baseType = default;
            return false;
        }

        /// <summary>The assembly a type reference points at: its reference scope for TypeRefs, System.Runtime for array pseudo-methods, else the owning assembly.</summary>
        private string AssemblyOf(TypeInfo type)
        {
            if (type.Source == TypeSource.Reference && type.Owner is { } owner && type.Handle is { } handle)
            {
                var scope = owner.Metadata.GetTypeReference((TypeReferenceHandle)handle).ResolutionScope;
                if (scope.Kind == HandleKind.AssemblyReference) return owner.Metadata.GetString(owner.Metadata.GetAssemblyReference((AssemblyReferenceHandle)scope).Name);
            }
            if (type.Source == TypeSource.Other && type.Display.EndsWith(']')) return "System.Runtime";
            return type.Owner?.Name ?? "?";
        }

        private void External(string assembly, string kind, string fullName)
        {
            _external.TryAdd($"{assembly}|{kind}|{fullName}", new ExternalReference(assembly, kind, fullName));
        }

        public ReachabilityResult BuildResult() => new()
        {
            Modules = [.. modules],
            Methods = [.. _methods.Values.OrderBy(method => method.Assembly.Name, StringComparer.Ordinal).ThenBy(method => method.DisplayName, StringComparer.Ordinal).ThenBy(method => method.Inst.Key, StringComparer.Ordinal)],
            Fields = [.. _fields.Values.OrderBy(field => field.Assembly.Name, StringComparer.Ordinal).ThenBy(field => field.DisplayName, StringComparer.Ordinal).ThenBy(field => field.Inst.Key, StringComparer.Ordinal)],
            Types = [.. _types.Values.OrderBy(type => type.Assembly.Name, StringComparer.Ordinal).ThenBy(type => type.DisplayName, StringComparer.Ordinal).ThenBy(type => type.InstantiationKey, StringComparer.Ordinal)],
            ExternalReferences = [.. _external.Values.OrderBy(reference => reference.Assembly, StringComparer.Ordinal).ThenBy(reference => reference.Kind, StringComparer.Ordinal).ThenBy(reference => reference.FullName, StringComparer.Ordinal)],
            BoundReferences = [.. _bound.Values.OrderBy(reference => reference.FullSignature, StringComparer.Ordinal)],
            Edges = [.. _edges.OrderBy(edge => edge.FromModule, StringComparer.Ordinal).ThenBy(edge => edge.ToModule, StringComparer.Ordinal).ThenBy(edge => edge.Member, StringComparer.Ordinal)],
            Diagnostics = [.. diagnostics],
            StringLiterals = _stringLiterals,
            Instructions = _instructions,
            HasExceptionFilters = _hasExceptionFilters,
        };
    }
}
