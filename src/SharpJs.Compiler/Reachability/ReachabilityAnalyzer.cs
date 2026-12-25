using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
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
    internal IReadOnlyDictionary<string, List<JsonGetter>> JsonGetters { get; init; } = new Dictionary<string, List<JsonGetter>>();
    internal IReadOnlySet<string> FieldEquality { get; init; } = new HashSet<string>();
    internal IReadOnlyDictionary<string, string[]> DelegateConversions { get; init; } = new Dictionary<string, string[]>();
    internal IReadOnlySet<string>? DynamicTypes { get; init; }
    internal ImmutableArray<InterfaceBridge> InterfaceBridges { get; init; } = [];
    internal IReadOnlySet<string>? StaticInterfaceTypes { get; init; }
    internal IReadOnlySet<string>? IteratorImplementations { get; init; }
    internal IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? UncheckedReceivers { get; init; }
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

internal readonly record struct InterfaceBridge(string Class, string Slot, string Method, int Arity, string? DefaultOwner);

/// <summary>
/// Pipeline stage [3] (GOAL §5.3, D7): closed-world reachability from the modules' export surfaces.
/// Generic instantiations are enumerated per (method, type-args, method-args); binding-table hits stop IL traversal;
/// remaining unresolved references become <see cref="ExternalReference"/> rows for diagnostics (GOAL §8). Output order is deterministic.
/// </summary>
public static partial class ReachabilityAnalyzer
{
    public static ReachabilityResult Analyze(AssemblySet set, IReadOnlyList<ModuleRecord> modules, IEnumerable<Diagnostic>? priorDiagnostics = null, BindingTable? bindings = null, bool enableRta = false)
    {
        var state = new State(set, modules, [.. priorDiagnostics ?? []], bindings, enableRta);
        state.Run();
        return state.BuildResult();
    }

    private readonly record struct ResolvedMethod(LoadedAssembly Assembly, MethodDefinitionHandle Handle, Instantiation Inst, TypeDefinitionHandle DeclaringType);

    private readonly record struct MethodItem(LoadedAssembly Assembly, MethodDefinitionHandle Handle, TypeDefinitionHandle DeclaringType, Instantiation Inst, ModuleRecord Module);

    private readonly record struct VirtualSlot(MethodDispatch.Method Declaration, bool Interface);

    private sealed partial class State(AssemblySet set, IReadOnlyList<ModuleRecord> modules, List<Diagnostic> diagnostics, BindingTable? bindings, bool enableRta)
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
        private readonly HashSet<InterfaceBridge> _bridges = [];
        private readonly HashSet<string> _iteratorImplementations = new(StringComparer.Ordinal);
        private readonly HashSet<string> _staticInterfaceTypes = new(StringComparer.Ordinal);
        private readonly HashSet<string> _dynamicNames = new(StringComparer.Ordinal);
        private readonly HashSet<string> _dynamicTypes = new(StringComparer.Ordinal);
        private readonly HashSet<MethodItem> _dynamicSites = [];
        private bool _hasDynamicSite;
        private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle)> _uncheckedReceivers = [];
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

            while (_queue.Count > 0)
            {
                while (_queue.TryDequeue(out var item)) Process(item);
                if (_dynamicSites.Count == 0 && _dynamicNames.Count == 0 && _dynamicTypes.Count == 0) break;
                DiscoverDynamicMembers();
            }
        }

        // The IL contains a binder factory, not a MethodRef for the selected
        // member. Use ILSpy's call-site recovery to retain only candidate names.
        private void DiscoverDynamicMembers()
        {
            if (_dynamicSites.Count > 0)
            {
                using var session = new Ir.ILAstSession(set, execution: true);
                foreach (var site in _dynamicSites)
                {
                    var tree = session.Read(site.Assembly, site.Handle);
                    if (tree.Function == null) continue;
                    foreach (var node in tree.Function.Descendants)
                    {
                        switch (node)
                        {
                            case ICSharpCode.Decompiler.IL.DynamicInvokeConstructorInstruction ctor:
                                _dynamicTypes.Add(ctor.Type.ReflectionName.Replace('+', '/'));
                                break;
                            case ICSharpCode.Decompiler.IL.DynamicInvokeMemberInstruction invoke:
                                _dynamicNames.Add(invoke.Name);
                                if (invoke.StaticTargetType != null)
                                    _dynamicTypes.Add(invoke.StaticTargetType.ReflectionName.Replace('+', '/'));
                                break;
                            case ICSharpCode.Decompiler.IL.DynamicGetMemberInstruction get: _dynamicNames.Add("get_" + get.Name); break;
                            case ICSharpCode.Decompiler.IL.DynamicSetMemberInstruction put: _dynamicNames.Add("set_" + put.Name); break;
                            case ICSharpCode.Decompiler.IL.DynamicGetIndexInstruction: _dynamicNames.Add("get_Item"); break;
                            case ICSharpCode.Decompiler.IL.DynamicSetIndexInstruction: _dynamicNames.Add("set_Item"); break;
                            case ICSharpCode.Decompiler.IL.DynamicIsEventInstruction ev:
                                _dynamicNames.Add("add_" + ev.Name);
                                _dynamicNames.Add("remove_" + ev.Name);
                                break;
                        }
                    }
                }
                _dynamicSites.Clear();
            }
            foreach (var type in _types.Values.ToArray())
            {
                var assembly = type.Assembly;
                if (IsFrameworkAssembly(assembly.Name) || _moduleByType.ContainsKey((set.IndexOf(assembly), type.Token))) continue;
                var metadata = assembly.Metadata;
                var inst = new Instantiation(type.TypeArgs, []);
                var registration = _dynamicTypes.Contains(type.DisplayName);
                foreach (var handle in metadata.GetTypeDefinition(type.Handle).GetMethods())
                {
                    var method = metadata.GetMethodDefinition(handle);
                    if (method.RelativeVirtualAddress == 0 || method.GetGenericParameters().Count != 0 ||
                        (method.Attributes & System.Reflection.MethodAttributes.MemberAccessMask) != System.Reflection.MethodAttributes.Public)
                        continue;
                    var name = metadata.GetString(method.Name);
                    if (name == ".ctor" ? !registration : !_dynamicNames.Contains(name)) continue;
                    EnqueueMethod(new ResolvedMethod(assembly, handle, inst, type.Handle), "dynamic", modules[0]);
                }
            }
        }

        private void Process(MethodItem item)
        {
            // Framework members are resolved by bindings and typed intrinsics.
            // Keep their declarations for dispatch, never compile their BCL dependencies.
            if (enableRta && IsFrameworkAssembly(item.Assembly.Name)) return;
            _currentModule = item.Module;
            _hasDynamicSite = false;
            var metadata = item.Assembly.Metadata;
            IlMethodBody body;
            try
            {
                body = item.Assembly.ReadBody(item.Handle);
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
                            if (ResolveMethod(item.Assembly, item.DeclaringType, handle, item.Inst, constrainedType) is { } target)
                            {
                                // A cursor export must be recovered as a generator or fail compilation.
                                // Its private compiler-generated constructor is not a JS dependency.
                                if (instruction.OpCode.Mnemonic == "newobj" && enableRta &&
                                    item.Assembly == target.Assembly && item.DeclaringType == item.Module.TypeHandle &&
                                    metadata.GetTypeDefinition(target.DeclaringType).GetDeclaringType() == item.DeclaringType &&
                                    IsIteratorImplementation(item, target))
                                {
                                    _iteratorImplementations.Add(TypePlan.InternalTypeJsName(
                                        target.Assembly, target.DeclaringType, target.Inst.TypeArgs));
                                    break;
                                }
                                var targetDef = target.Assembly.Metadata.GetMethodDefinition(target.Handle);
                                var declaration = Declaration(target);
                                if (instruction.OpCode.Mnemonic is "call" or "callvirt" &&
                                    constrainedType is { } staticConstraint &&
                                    targetDef.Attributes.HasFlag(System.Reflection.MethodAttributes.Static) &&
                                    MethodDispatch.IsStaticInterfaceMember(declaration))
                                {
                                    var staticResolution = ReachabilityStaticDispatch.Resolve(set, _formatter, declaration, staticConstraint);
                                    if (staticResolution is { } resolved)
                                    {
                                        var implementation = resolved.Implementation;
                                        if (resolved.InterfaceJsName is { } interfaceJs)
                                        {
                                            _staticInterfaceTypes.Add(interfaceJs);
                                            MarkTypeInfo(new TypeInfo(
                                                implementation.Owner.Assembly.TypeName(implementation.Owner.Type),
                                                TypeSource.Definition, implementation.Owner.Type,
                                                implementation.Owner.Assembly, implementation.Owner.Inst.TypeArgs),
                                                implementation.Owner.Assembly.Metadata, item.Module);
                                        }
                                        EnqueueMethod(new ResolvedMethod(implementation.Owner.Assembly, implementation.Handle,
                                            implementation.Owner.Inst, implementation.Owner.Type), "static-interface", item.Module);
                                    }
                                    else if (!MethodDispatch.IsFrameworkGenericMathOperator(declaration))
                                    {
                                        External(target.Assembly.Name, "static-interface",
                                            target.Assembly.MethodDisplayName(target.Handle, _formatter, target.Inst));
                                    }
                                }
                                else
                                {
                                    EnqueueMethod(target, instruction.OpCode.Mnemonic, item.Module);
                                }
                                if (enableRta)
                                {
                                    if (instruction.OpCode.Mnemonic is "call" or "ldftn" &&
                                        !targetDef.Attributes.HasFlag(System.Reflection.MethodAttributes.Static))
                                        _uncheckedReceivers.Add((target.Assembly, target.Handle));
                                    if (instruction.OpCode.Mnemonic == "newobj")
                                        AllocateType(target.Assembly, target.DeclaringType, new Instantiation(target.Inst.TypeArgs, ImmutableArray<TypeInfo>.Empty), item.Module);
                                    else if (instruction.OpCode.Mnemonic is "callvirt" or "ldvirtftn" && targetDef.Attributes.HasFlag(System.Reflection.MethodAttributes.Virtual))
                                    {
                                        if (constrainedType is { } ct && DefinitionOf(ct, metadata) is { } ctDef)
                                        {
                                            AllocateType(ctDef.Assembly, ctDef.Handle, new Instantiation(ct.Args, ImmutableArray<TypeInfo>.Empty), item.Module);
                                            if (TypePlan.IsValueTypeDefinition(set, ctDef.Assembly, ctDef.Handle, _formatter))
                                            {
                                                var receiver = new MethodDispatch.Owner(ctDef.Assembly, ctDef.Handle, new(ct.Args, target.Inst.MethodArgs));
                                                if (MethodDispatch.Resolve(set, _formatter, receiver, Declaration(target)) is { } direct)
                                                    EnqueueMethod(new ResolvedMethod(direct.Owner.Assembly, direct.Handle, direct.Owner.Inst, direct.Owner.Type), "constrained", item.Module);
                                            }
                                            else RecordVirtualSlot(target);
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
                        var field = metadata.GetFieldDefinition(fieldHandle);
                        if (instruction.OpCode.Mnemonic == "ldtoken" && field.GetRelativeVirtualAddress() != 0) break;
                        // The address of a fixed-size RVA blob is lowered from the PE bytes.
                        // No constructor or JS storage exists for the compiler's layout type.
                        if (instruction.OpCode.Mnemonic == "ldsflda" && field.GetRelativeVirtualAddress() != 0 &&
                            TypePlan.TryResolve(set, item.Assembly, field.DecodeSignature(_formatter, item.Inst),
                                out var layout, out var definition) &&
                            layout.Metadata.GetTypeDefinition(definition).GetLayout().Size > 0) break;
                        var declaringType = field.GetDeclaringType();
                        MarkField(item.Assembly, fieldHandle, new Instantiation(EnclosingTypeArgs(metadata, declaringType, item.DeclaringType, item.Inst.TypeArgs), ImmutableArray<TypeInfo>.Empty), item.Module);
                        break;
                    }
                    case HandleKind.TypeDefinition:
                    case HandleKind.TypeReference:
                    case HandleKind.TypeSpecification:
                    {
                        var typeInfo = TokenResolver.TypeOf(item.Assembly, handle, _formatter, item.Inst);
                        if (enableRta && instruction.OpCode.Mnemonic is "isinst" or "castclass" && !typeInfo.Args.IsEmpty)
                            _testedTypes.TryAdd(TypePlan.RuntimeTypeTag(typeInfo), typeInfo);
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
            if (enableRta && _hasDynamicSite) _dynamicSites.Add(item);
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

        private ResolvedMethod? ResolveMethod(LoadedAssembly from, TypeDefinitionHandle caller, EntityHandle handle,
            Instantiation context, TypeInfo? constrainedType, ImmutableArray<TypeInfo>? methodArguments = null)
        {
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
                    var enclosingArgs = EnclosingTypeArgs(metadata, declaringType, caller, context.TypeArgs);
                    var targetContext = new Instantiation(enclosingArgs, methodArguments ?? []);
                    if (bindings is not null)
                    {
                        var signature = mDef.DecodeSignature(_formatter, targetContext);
                        var fullSignature = Naming.MethodSignatureText(
                            signature,
                            Naming.TypeWithArgs(from.TypeName(declaringType), enclosingArgs) + "::" + mName);
                        if (bindings.TryGetCall(fullSignature, signature, mName, constrainedType, out var matchedSignature, out var binding) &&
                            (binding.SelfHosted is not { } sh || !ReferenceEquals(sh.Assembly, from) || sh.Handle != methodHandle))
                        {
                            RecordBindingHit(matchedSignature, binding, _currentModule);
                            return null;
                        }
                    }
                    return new ResolvedMethod(from, methodHandle, targetContext, declaringType);
                }
                case HandleKind.MethodSpecification:
                {
                    var specification = metadata.GetMethodSpecification((MethodSpecificationHandle)handle);
                    var arguments = specification.DecodeSignature(_formatter, context);
                    var underlying = ResolveMethod(from, caller, specification.Method, context, constrainedType, [.. arguments]);
                    return underlying is null ? null : underlying.Value with { Inst = new Instantiation(underlying.Value.Inst.TypeArgs, [.. arguments]) };
                }
                case HandleKind.MemberReference:
                {
                    var reference = metadata.GetMemberReference((MemberReferenceHandle)handle);
                    var name = metadata.GetString(reference.Name);
                    var (parentType, site) = ParentType(from, caller, reference.Parent, context);
                    if (enableRta && name == ".ctor" && !parentType.Args.IsEmpty &&
                        TypePlan.IsDelegateType(set, from, parentType, _formatter))
                        _constructedDelegates.TryAdd(TypePlan.RuntimeTypeTag(parentType), parentType);
                    var signatureContext = new Instantiation(site.TypeArgs, methodArguments ?? ImmutableArray<TypeInfo>.Empty);
                    var signature = reference.DecodeMethodSignature(_formatter, signatureContext);
                    var signatureText = Naming.MethodSignatureText(signature, name);
                    var parentFullSignature = Naming.MethodSignatureText(signature, parentType.Display + "::" + name);
                    if (enableRta && _currentModule is { } origin && IsFrameworkAssembly(parentType.ReferenceAssemblyName ?? ""))
                        DiscoverImplicitCalls(parentType, name, signatureContext, origin);

                    if (bindings is not null && bindings.TryGetCall(parentFullSignature, signature, name, constrainedType,
                        out var matchedSignature, out var parentBinding))
                    {
                        RecordBindingHit(matchedSignature, parentBinding, _currentModule);
                        if (parentBinding.CompileOperation is Ir.RuntimeOp.AsyncBuilderStart or Ir.RuntimeOp.AsyncBuilderAwait &&
                            signatureContext.MethodArgs is [.., var stateMachine] && _currentModule is { } module)
                            EnqueueAsyncStateMachine(stateMachine, metadata, module);
                        return null;
                    }

                    if (Ir.IrBuilder.IsExpressionFactory(parentType, name)) return null;
                    if (Ir.IrBuilder.IsDynamicSiteFactory(parentType, name))
                    {
                        _hasDynamicSite = true;
                        return null;
                    }
                    if (NullableTypeInfo.IsStaticHelper(parentType) && name is "Compare" or "Equals") return null;
                    if (NullableTypeInfo.TryGetUnderlying(set, parentType, out var underlying))
                    {
                        if (_currentModule != null) MarkTypeInfo(underlying, metadata, _currentModule);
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
                    var resolvedFullSignature = Naming.MethodSignatureText(signature, Naming.TypeWithArgs(assembly.TypeName(typeHandle), site.TypeArgs) + "::" + name);
                    if (bindings is not null && bindings.IsRuntimeInterceptedType(assembly.TypeName(typeHandle)))
                        return null;
                    if (bindings is not null && TypeShape.IsDelegate(assembly, typeHandle, _formatter))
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
            if (TypePlan.IsInterfaceDefinition(assembly, declaring) &&
                field.Attributes.HasFlag(System.Reflection.FieldAttributes.Static))
                _staticInterfaceTypes.Add(TypePlan.InternalTypeJsName(assembly, declaring, inst.TypeArgs));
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

        private void EnqueueAsyncStateMachine(TypeInfo smType, MetadataReader metadata, ModuleRecord module)
        {
            MarkTypeInfo(smType, metadata, module);
            if (DefinitionOf(smType, metadata) is not { } smDef) return;
            var smInst = new Instantiation(smType.Args, ImmutableArray<TypeInfo>.Empty);
            if (enableRta) AllocateType(smDef.Assembly, smDef.Handle, smInst, module);
            // The JS builder keeps the original state machine alive. Only MoveNext
            // is called implicitly. Other interface methods need an actual call site.
            foreach (var mh in smDef.Assembly.Metadata.GetTypeDefinition(smDef.Handle).GetMethods())
            {
                var name = smDef.Assembly.Metadata.GetString(smDef.Assembly.Metadata.GetMethodDefinition(mh).Name);
                if (name == "MoveNext" || name.EndsWith(".MoveNext", StringComparison.Ordinal))
                {
                    EnqueueMethod(new ResolvedMethod(smDef.Assembly, mh, smInst, smDef.Handle), "async-sm", module);
                }
            }
        }

        private static bool IsFrameworkAssembly(string name)
            => TypePlan.IsFrameworkAssembly(name);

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
            // Even a base with no fields and no direct allocations owns the
            // prototype for inherited calls and the base constructor.
            var owner = new MethodDispatch.Owner(assembly, typeHandle, inst);
            for (var depth = 0; depth < 64 && owner.Parent(set, _formatter) is { } parent; depth++)
            {
                owner = parent;
                MarkTypeInfo(new TypeInfo(owner.Assembly.TypeName(owner.Type), TypeSource.Definition, owner.Type,
                    owner.Assembly, owner.Inst.TypeArgs), owner.Assembly.Metadata, fromModule);
            }
            QueueStaticConstructor(assembly, typeHandle, inst, fromModule);
            foreach (var slot in _virtualSlots.Values)
                EnqueueOverrideIfMatch(assembly, typeHandle, inst, slot, fromModule);
        }

        private bool IsIteratorImplementation(MethodItem item, ResolvedMethod target)
        {
            var metadata = item.Assembly.Metadata;
            var method = metadata.GetMethodDefinition(item.Handle);
            if (method.GetGenericParameters().Count != 0 ||
                method.DecodeSignature(_formatter, item.Inst).ReturnType.DefinitionName is not
                ("System.Collections.Generic.IEnumerator`1" or "System.Collections.Generic.IEnumerable`1" or
                 "System.Collections.Generic.IAsyncEnumerator`1" or "System.Collections.Generic.IAsyncEnumerable`1"))
                return false;
            foreach (var handle in method.GetCustomAttributes())
            {
                var attr = metadata.GetCustomAttribute(handle);
                if (Ir.StateMachineAdoption.AttributeTypeName(metadata, attr.Constructor) is not
                    (Ir.StateMachineAdoption.IteratorAttribute or Ir.StateMachineAdoption.AsyncIteratorAttribute)) continue;
                var blob = metadata.GetBlobReader(attr.Value);
                if (blob.RemainingBytes >= 3 && blob.ReadUInt16() == 1 &&
                    blob.ReadSerializedString() == item.Assembly.TypeName(target.DeclaringType).Replace('/', '+'))
                    return true;
            }
            return false;
        }

        private static MethodDispatch.Method Declaration(ResolvedMethod method) =>
            new(new(method.Assembly, method.DeclaringType, method.Inst), method.Handle);

        private void RecordVirtualSlot(ResolvedMethod target)
        {
            var methodDef = target.Assembly.Metadata.GetMethodDefinition(target.Handle);
            var methodName = target.Assembly.Metadata.GetString(methodDef.Name);
            var sig = methodDef.DecodeSignature(_formatter, target.Inst);
            if (IsFrameworkAssembly(target.Assembly.Name) &&
                !(target.Assembly.TypeName(target.DeclaringType) == "System.Object" && methodName == "ToString" &&
                  sig.ParameterTypes.IsEmpty) &&
                !MethodDispatch.IsResourceSlot(target.Assembly, target.DeclaringType, methodName, sig))
                return;
            var slot = new VirtualSlot(Declaration(target), TypePlan.IsInterfaceDefinition(target.Assembly, target.DeclaringType));
            var key = $"{set.IndexOf(target.Assembly)}|{MetadataTokens.GetToken(target.Handle):X8}|{target.Inst.Key}";
            if (!_virtualSlots.TryAdd(key, slot)) return;
            foreach (var (asm, th, inst, mod) in _allocatedTypes)
                EnqueueOverrideIfMatch(asm, th, inst, slot, mod);
        }

        private void EnqueueOverrideIfMatch(LoadedAssembly candidateAsm, TypeDefinitionHandle candidateType, Instantiation candidateInst, VirtualSlot slot, ModuleRecord fromModule)
        {
            var declaration = slot.Declaration;
            var contract = declaration.Owner;
            if (!IsAssignableTo(candidateAsm, candidateType, contract.Assembly, contract.Type)) return;
            var receiver = new MethodDispatch.Owner(candidateAsm, candidateType,
                new(candidateInst.TypeArgs, contract.Inst.MethodArgs));
            if (MethodDispatch.Resolve(set, _formatter, receiver, declaration) is not { } impl) return;
            EnqueueMethod(new ResolvedMethod(impl.Owner.Assembly, impl.Handle, impl.Owner.Inst, impl.Owner.Type), "virtual", fromModule);
            if (slot.Interface || impl.Slot(set, _formatter) != declaration.Slot(set, _formatter))
            {
                var arity = declaration.Definition.DecodeSignature(_formatter, contract.Inst).ParameterTypes.Length;
                var defaultBody = TypePlan.IsInterfaceDefinition(impl.Owner.Assembly, impl.Owner.Type);
                if (defaultBody)
                    MarkTypeInfo(new TypeInfo(impl.Owner.Assembly.TypeName(impl.Owner.Type), TypeSource.Definition, impl.Owner.Type,
                        impl.Owner.Assembly, impl.Owner.Inst.TypeArgs), impl.Owner.Assembly.Metadata, fromModule);
                _bridges.Add(new InterfaceBridge(receiver.ClassName, declaration.Slot(set, _formatter),
                    impl.Slot(set, _formatter), arity, defaultBody ? impl.Owner.ClassName : null));
            }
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
            if (type.ReferenceAssemblyName is { } scope) return scope;
            if (type.Source == TypeSource.Other && type.Display.EndsWith(']')) return "System.Runtime";
            return type.Owner?.Name ?? "?";
        }

        private void External(string assembly, string kind, string fullName)
        {
            _external.TryAdd($"{assembly}|{kind}|{fullName}", new ExternalReference(assembly, kind, fullName));
        }

        public ReachabilityResult BuildResult() => new()
        {
            InterfaceBridges = [.. _bridges.OrderBy(b => b.Class, StringComparer.Ordinal).ThenBy(b => b.Slot, StringComparer.Ordinal)],
            StaticInterfaceTypes = _staticInterfaceTypes.Count == 0 ? null : _staticInterfaceTypes,
            DynamicTypes = _dynamicTypes.Count == 0 ? null : _dynamicTypes,
            JsonGetters = _jsonGetters,
            FieldEquality = _fieldEquality,
            DelegateConversions = DelegateConversions(),
            UncheckedReceivers = enableRta ? _uncheckedReceivers : null,
            IteratorImplementations = _iteratorImplementations.Count == 0 ? null : _iteratorImplementations,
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
