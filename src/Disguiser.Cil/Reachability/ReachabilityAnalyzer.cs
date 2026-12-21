using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.Metadata;
using Disguiser.Cil.Diagnostics;
using Disguiser.Cil.Il;
using Disguiser.Cil.Metadata;
using Disguiser.Cil.Modules;

namespace Disguiser.Cil.Reachability;

/// <summary>A method reached from a module root. <see cref="Inst"/> carries the generic arguments of this instantiation; empty for non-generic code.</summary>
public sealed record ReachedMethod(LoadedAssembly Assembly, MethodDefinitionHandle Handle, int Token, string DisplayName, Instantiation Inst, string Reason);

/// <summary>A field reached from a module root, with the type arguments of its declaring type: one row per (field, type-args).</summary>
public sealed record ReachedField(LoadedAssembly Assembly, FieldDefinitionHandle Handle, int Token, string DisplayName, Instantiation Inst);

public sealed record ReachedType(LoadedAssembly Assembly, TypeDefinitionHandle Handle, int Token, string DisplayName, string InstantiationKey);

/// <summary>A member the set could not resolve to IL: an unreferenced assembly, a missing member, or an extern method without a body.</summary>
public sealed record ExternalReference(string Assembly, string Kind, string FullName);

/// <summary>A cross-module reference; together the edges must be isomorphic to the emitted import graph (GOAL §7.1, §10.4).</summary>
public sealed record ModuleEdge(string FromModule, string ToModule, string Member);

public sealed class ReachabilityResult
{
    public required ImmutableArray<ModuleRecord> Modules { get; init; }
    public required ImmutableArray<ReachedMethod> Methods { get; init; }
    public required ImmutableArray<ReachedField> Fields { get; init; }
    public required ImmutableArray<ReachedType> Types { get; init; }
    public required ImmutableArray<ExternalReference> ExternalReferences { get; init; }
    public required ImmutableArray<ModuleEdge> Edges { get; init; }
    public required ImmutableArray<Diagnostic> Diagnostics { get; init; }
    public required int StringLiterals { get; init; }
    public required int Instructions { get; init; }

    public int InstantiatedMethods => Methods.Count(method => !method.Inst.IsEmpty);
}

/// <summary>
/// Pipeline stage [3] (GOAL §5.4, D7): closed-world reachability from the modules' export surfaces.
/// Generic instantiations are enumerated per (method, type-args, method-args); references the set cannot follow become
/// <see cref="ExternalReference"/> rows for the binding table to decide on (GOAL §8.4). Output order is deterministic.
/// </summary>
public static class ReachabilityAnalyzer
{
    public static ReachabilityResult Analyze(AssemblySet set, IReadOnlyList<ModuleRecord> modules, IEnumerable<Diagnostic>? priorDiagnostics = null)
    {
        var state = new State(set, modules, [.. priorDiagnostics ?? []]);
        state.Run();
        return state.BuildResult();
    }

    private readonly record struct ResolvedMethod(LoadedAssembly Assembly, MethodDefinitionHandle Handle, Instantiation Inst, TypeDefinitionHandle DeclaringType);

    private readonly record struct MethodItem(LoadedAssembly Assembly, MethodDefinitionHandle Handle, TypeDefinitionHandle DeclaringType, Instantiation Inst, ModuleRecord Module);

    private sealed class State(AssemblySet set, IReadOnlyList<ModuleRecord> modules, List<Diagnostic> diagnostics)
    {
        private readonly TypeNameFormatter _formatter = new(set);
        private readonly Dictionary<(int Assembly, int Type), ModuleRecord> _moduleByType = [];
        private readonly Queue<MethodItem> _queue = new();
        private readonly HashSet<string> _visited = [];
        private readonly List<ReachedMethod> _methods = [];
        private readonly Dictionary<string, ReachedField> _fields = [];
        private readonly Dictionary<string, ReachedType> _types = [];
        private readonly Dictionary<string, ExternalReference> _external = [];
        private readonly HashSet<ModuleEdge> _edges = [];
        private int _stringLiterals;
        private int _instructions;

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
                    var isExport = method.Attributes.HasFlag(System.Reflection.MethodAttributes.Public) && method.Attributes.HasFlag(System.Reflection.MethodAttributes.Static);
                    var target = new ResolvedMethod(module.Assembly, handle, Instantiation.Empty, module.TypeHandle);
                    if (isExport)
                    {
                        if (method.GetGenericParameters().Count > 0)
                            diagnostics.Add(new Diagnostic(DiagnosticIds.ExportedGenericMethod, DiagnosticSeverity.Warning, $"{module.Assembly.Name}::{module.TypeName}::{metadata.GetString(method.Name)} 是导出的泛型方法：没有调用点，闭包只能到达开放泛型定义，无法静态单态化。"));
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

            foreach (var instruction in body.Instructions)
            {
                if (instruction.Operand.Kind != OperandKind.Token) continue;
                var token = instruction.Operand.Token;
                if ((token & 0xFF000000) == 0x70000000)
                {
                    _stringLiterals++;
                    continue;
                }

                var handle = MetadataTokens.EntityHandle(token);
                switch (handle.Kind)
                {
                    case HandleKind.MethodDefinition:
                    case HandleKind.MemberReference:
                    case HandleKind.MethodSpecification:
                        if (handle.Kind == HandleKind.MemberReference && metadata.GetMemberReference((MemberReferenceHandle)handle).GetKind() == MemberReferenceKind.Field)
                            ResolveFieldReference(item.Assembly, item.DeclaringType, (MemberReferenceHandle)handle, item.Inst, item.Module);
                        else if (ResolveMethod(item.Assembly, item.DeclaringType, handle, item.Inst) is { } target)
                            EnqueueMethod(target, instruction.OpCode.Mnemonic, item.Module);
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
                        MarkTypeInfo(TokenResolver.TypeOf(item.Assembly, handle, _formatter, item.Inst), metadata, item.Module);
                        break;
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
        private ResolvedMethod? ResolveMethod(LoadedAssembly from, TypeDefinitionHandle caller, EntityHandle handle, Instantiation context, ImmutableArray<TypeInfo>? methodArguments = null)
        {
            var metadata = from.Metadata;
            switch (handle.Kind)
            {
                case HandleKind.MethodDefinition:
                {
                    var methodHandle = (MethodDefinitionHandle)handle;
                    var declaringType = metadata.GetMethodDefinition(methodHandle).GetDeclaringType();
                    return new ResolvedMethod(from, methodHandle, new Instantiation(EnclosingTypeArgs(metadata, declaringType, caller, context.TypeArgs), ImmutableArray<TypeInfo>.Empty), declaringType);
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

                    if (DefinitionOf(parentType, metadata) is not { } definition)
                    {
                        External(AssemblyOf(parentType), "method", signatureText.Replace(name + "(", parentType.Display + "::" + name + "(", StringComparison.Ordinal));
                        return null;
                    }
                    var (assembly, typeHandle) = definition;
                    if (assembly.FindMethod(typeHandle, name, signatureText, signatureContext, _formatter) is not { } match)
                    {
                        External(assembly.Name, "method", Naming.MethodSignatureText(signature, assembly.TypeName(typeHandle) + "::" + name));
                        return null;
                    }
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

        private void EnqueueMethod(ResolvedMethod target, string reason, ModuleRecord fromModule)
        {
            var assemblyIndex = set.IndexOf(target.Assembly);
            var token = MetadataTokens.GetToken(target.Handle);
            if (!_visited.Add($"{assemblyIndex}|{token:X8}|{target.Inst.Key}")) return;

            var display = target.Assembly.MethodDisplayName(target.Handle, _formatter, target.Inst);
            _methods.Add(new ReachedMethod(target.Assembly, target.Handle, token, display, target.Inst, reason));

            var method = target.Assembly.Metadata.GetMethodDefinition(target.Handle);
            if (method.RelativeVirtualAddress == 0)
            {
                var attributes = string.Join(", ", AttributeDecoder.Decode(target.Assembly, method.GetCustomAttributes(), _formatter).Select(attribute => attribute.FullTypeName));
                External(target.Assembly.Name, "extern", display + (attributes.Length > 0 ? " [" + attributes + "]" : string.Empty));
                return;
            }

            if (_moduleByType.TryGetValue((assemblyIndex, MetadataTokens.GetToken(target.DeclaringType)), out var module))
            {
                if (module != fromModule) _edges.Add(new ModuleEdge(fromModule.OutputPath, module.OutputPath, display));
                _queue.Enqueue(new MethodItem(target.Assembly, target.Handle, target.DeclaringType, target.Inst, module));
                return;
            }
            _queue.Enqueue(new MethodItem(target.Assembly, target.Handle, target.DeclaringType, target.Inst, fromModule));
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
            _types.TryAdd($"{set.IndexOf(assembly)}|{token:X8}|{instantiationKey}", new ReachedType(assembly, typeHandle, token, assembly.TypeName(typeHandle) + instantiationKey, instantiationKey));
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
            Methods = [.. _methods.OrderBy(method => method.Assembly.Name, StringComparer.Ordinal).ThenBy(method => method.DisplayName, StringComparer.Ordinal).ThenBy(method => method.Inst.Key, StringComparer.Ordinal)],
            Fields = [.. _fields.Values.OrderBy(field => field.Assembly.Name, StringComparer.Ordinal).ThenBy(field => field.DisplayName, StringComparer.Ordinal).ThenBy(field => field.Inst.Key, StringComparer.Ordinal)],
            Types = [.. _types.Values.OrderBy(type => type.Assembly.Name, StringComparer.Ordinal).ThenBy(type => type.DisplayName, StringComparer.Ordinal).ThenBy(type => type.InstantiationKey, StringComparer.Ordinal)],
            ExternalReferences = [.. _external.Values.OrderBy(reference => reference.Assembly, StringComparer.Ordinal).ThenBy(reference => reference.Kind, StringComparer.Ordinal).ThenBy(reference => reference.FullName, StringComparer.Ordinal)],
            Edges = [.. _edges.OrderBy(edge => edge.FromModule, StringComparer.Ordinal).ThenBy(edge => edge.ToModule, StringComparer.Ordinal).ThenBy(edge => edge.Member, StringComparer.Ordinal)],
            Diagnostics = [.. diagnostics],
            StringLiterals = _stringLiterals,
            Instructions = _instructions,
        };
    }
}
