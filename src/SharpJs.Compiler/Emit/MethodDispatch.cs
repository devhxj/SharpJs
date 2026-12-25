using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Emit;

/// <summary>
/// The same slot identity is used by RTA, method declarations, ordinary calls and
/// delegates. A callvirt null check alone does not make a method overridable.
/// </summary>
internal static partial class MethodDispatch
{
    // Calls over a framework interface still dispatch to a translated
    // implementation. Do not import or translate the framework body.
    internal static bool IsResourceSlot(LoadedAssembly assembly, TypeDefinitionHandle type, string name,
        MethodSignature<TypeInfo> signature)
    {
        if (!signature.Header.IsInstance || !TypePlan.IsInterfaceDefinition(assembly, type)) return false;
        return (assembly.TypeName(type), name) switch
        {
            ("System.IDisposable", "Dispose") =>
                signature.ParameterTypes.IsEmpty && signature.ReturnType.Display == "void",
            ("System.IAsyncDisposable", "DisposeAsync") =>
                signature.ParameterTypes.IsEmpty && signature.ReturnType.Display == "System.Threading.Tasks.ValueTask",
            ("System.Collections.Generic.IAsyncEnumerator`1", "get_Current") =>
                signature.ParameterTypes.IsEmpty,
            ("System.Collections.Generic.IAsyncEnumerator`1", "MoveNextAsync") =>
                signature.ParameterTypes.IsEmpty && signature.ReturnType.Display == "System.Threading.Tasks.ValueTask<bool>",
            ("System.Collections.Generic.IAsyncEnumerable`1", "GetAsyncEnumerator") =>
                signature.ParameterTypes is [{ Display: "System.Threading.CancellationToken" }],
            _ => false
        };
    }

    internal static bool IsConfiguredAsyncCall(TypeInfo owner, string method)
    {
        const string configured = "System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable`1";
        return owner.DefinitionName switch
        {
            configured => method == "GetAsyncEnumerator",
            configured + "/Enumerator" => method is "MoveNextAsync" or "get_Current" or "DisposeAsync",
            _ => false
        };
    }

    internal static string AsyncSlot(AssemblySet set, TypeInfo element, string name) =>
        AsyncDeclaration(set, element, name).Slot(set, new TypeNameFormatter(set));

    internal static Method AsyncDeclaration(AssemblySet set, TypeInfo element, string name)
    {
        string type = name switch
        {
            "GetAsyncEnumerator" => "System.Collections.Generic.IAsyncEnumerable`1",
            "DisposeAsync" => "System.IAsyncDisposable",
            _ => "System.Collections.Generic.IAsyncEnumerator`1"
        };
        if (!set.TryFindType(type, out var assembly, out var definition))
            throw new InvalidOperationException($"Cannot resolve {type}::{name}.");
        var owner = new Owner(assembly, definition, new(name == "DisposeAsync" ? [] : [element], []));
        var handle = owner.Definition.GetMethods().Single(h => assembly.Metadata.StringComparer.Equals(
            assembly.Metadata.GetMethodDefinition(h).Name, name));
        return new Method(owner, handle);
    }

    internal readonly record struct Owner(LoadedAssembly Assembly, TypeDefinitionHandle Type, Instantiation Inst)
    {
        internal TypeDefinition Definition => Assembly.Metadata.GetTypeDefinition(Type);

        internal Owner? Parent(AssemblySet set, TypeNameFormatter formatter) =>
            TypePlan.HasDirectBaseInSameSet(set, Assembly, Type, formatter, out var parent, out var type,
                out var args, Inst.TypeArgs) ? new Owner(parent, type, new(args, Inst.MethodArgs)) : null;

        internal string ClassName => TypePlan.InternalTypeJsName(Assembly, Type, Inst.TypeArgs);
    }

    internal readonly record struct Method(Owner Owner, MethodDefinitionHandle Handle)
    {
        internal MethodDefinition Definition => Owner.Assembly.Metadata.GetMethodDefinition(Handle);
        internal string Name => Owner.Assembly.Metadata.GetString(Definition.Name);
        internal bool IsVirtual => (Definition.Attributes & MethodAttributes.Virtual) != 0;
        internal bool Overrides => IsVirtual && (Definition.Attributes & MethodAttributes.NewSlot) == 0;
        internal string Slot(AssemblySet set, TypeNameFormatter formatter) =>
            SlotName(set, Owner.Assembly, Handle, Name, Definition.DecodeSignature(formatter, Owner.Inst), Owner.Inst, formatter);
    }

    internal static string SlotName(AssemblySet set, LoadedAssembly assembly, MethodDefinitionHandle handle,
        string name, MethodSignature<TypeInfo> signature, Instantiation inst, TypeNameFormatter formatter)
    {
        var simple = TypePlan.MangledMethodName(name, signature, inst.MethodArgs);
        if (!signature.Header.IsInstance || name == ".ctor") return simple;
        var owner = new Owner(assembly, assembly.Metadata.GetMethodDefinition(handle).GetDeclaringType(), inst);
        if (TypePlan.IsInterfaceDefinition(assembly, owner.Type))
            return "$i" + owner.ClassName + "$" + simple;

        // A hiding declaration gets its own property, including a new virtual
        // slot. Only overrides inherit that property's identity.
        var root = new Method(owner, handle);
        string? text = null;
        for (int i = 0; i < 64 && owner.Parent(set, formatter) is { } parent; i++)
        {
            owner = parent;
            text ??= Naming.MethodSignatureText(signature, name);
            if (owner.Assembly.FindMethod(owner.Type, name, text, owner.Inst, formatter) is not { } found) continue;
            var inherited = new Method(owner, found);
            if (!inherited.Definition.DecodeSignature(formatter, owner.Inst).Header.IsInstance) continue;
            if (!root.Overrides) return simple + "$" + root.Owner.ClassName;
            if (inherited.IsVirtual) root = inherited;
        }
        return simple;
    }

    internal static Method? Resolve(AssemblySet set, TypeNameFormatter formatter, Owner receiver, Method declaration)
    {
        var name = declaration.Name;
        var signature = declaration.Definition.DecodeSignature(formatter, declaration.Owner.Inst);
        var text = Naming.MethodSignatureText(signature, name);
        if (!TypePlan.IsInterfaceDefinition(declaration.Owner.Assembly, declaration.Owner.Type))
            return FindVirtual(set, formatter, receiver, declaration, name, text);

        // Re-implementation begins at the most derived declaration of this
        // closed interface. A derived 'new' method alone cannot remap it.
        var owner = receiver;
        for (var depth = 0; depth < 64; depth++)
        {
            if (Declares(set, formatter, owner, declaration.Owner)) break;
            if (owner.Parent(set, formatter) is not { } parent) return null;
            owner = parent;
        }
        for (var depth = 0; depth < 64; depth++)
        {
            if (ExplicitBody(set, formatter, owner, declaration, name, text) is { } explicitBody)
                return explicitBody;
            if (owner.Assembly.FindMethod(owner.Type, name, text, owner.Inst, formatter) is { } method)
            {
                var candidate = new Method(owner, method);
                if ((candidate.Definition.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public)
                    return FindVirtual(set, formatter, receiver, candidate, name, text);
            }
            if (owner.Parent(set, formatter) is not { } parent) break;
            owner = parent;
        }
        // A derived interface can explicitly override an inherited default
        // or provide a body for an abstract slot. Look for the most specific
        // implementation only after exhausting class implementations.
        Method? best = null;
        owner = receiver;
        for (var depth = 0; depth < 64; depth++)
        {
            foreach (var entry in owner.Definition.GetInterfaceImplementations())
            {
                var handle = owner.Assembly.Metadata.GetInterfaceImplementation(entry).Interface;
                var info = TokenResolver.TypeOf(owner.Assembly, handle, formatter, owner.Inst);
                if (!TypePlan.TryResolve(set, owner.Assembly, info, out var assembly, out var type)) continue;
                var iface = new Owner(assembly, type, new(info.Args, receiver.Inst.MethodArgs));
                if (ExplicitBody(set, formatter, iface, declaration, name, text) is not { } method) continue;
                if (best == null || Declares(set, formatter, iface, best.Value.Owner)) best = method;
            }
            if (owner.Parent(set, formatter) is not { } parent) break;
            owner = parent;
        }
        var body = best ?? declaration;
        return body.Definition.RelativeVirtualAddress != 0 ? body : null;
    }

    private static Method? ExplicitBody(AssemblySet set, TypeNameFormatter formatter, Owner owner,
        Method declaration, string name, string text)
    {
        var metadata = owner.Assembly.Metadata;
        foreach (var entry in owner.Definition.GetMethodImplementations())
        {
            var impl = metadata.GetMethodImplementation(entry);
            if (impl.MethodBody.Kind != HandleKind.MethodDefinition) continue;
            bool matches = impl.MethodDeclaration.Kind == HandleKind.MethodDefinition &&
                owner.Assembly == declaration.Owner.Assembly && impl.MethodDeclaration == declaration.Handle;
            if (impl.MethodDeclaration.Kind == HandleKind.MemberReference)
            {
                var reference = metadata.GetMemberReference((MemberReferenceHandle)impl.MethodDeclaration);
                matches = metadata.StringComparer.Equals(reference.Name, name) &&
                    Matches(set, formatter, owner, reference.Parent, declaration.Owner) &&
                    Naming.MethodSignatureText(reference.DecodeMethodSignature(formatter, declaration.Owner.Inst), name) == text;
            }
            if (matches) return new Method(owner, (MethodDefinitionHandle)impl.MethodBody);
        }
        return null;
    }

    private static Method FindVirtual(AssemblySet set, TypeNameFormatter formatter, Owner receiver,
        Method declaration, string name, string text)
    {
        if (!declaration.IsVirtual || (declaration.Definition.Attributes & MethodAttributes.Final) != 0) return declaration;
        string? slot = null;
        for (var depth = 0; depth < 64; depth++)
        {
            if (receiver.Type == declaration.Owner.Type && receiver.Assembly == declaration.Owner.Assembly) break;
            // A covariant return is a MethodImpl mapping to the base slot.
            // Its body can be marked NewSlot and has a different return type.
            if (ExplicitBody(set, formatter, receiver, declaration, name, text) is { } body)
                return body;
            if (receiver.Assembly.FindMethod(receiver.Type, name, text, receiver.Inst, formatter) is { } handle)
            {
                var candidate = new Method(receiver, handle);
                if (candidate.Overrides && candidate.Slot(set, formatter) == (slot ??= declaration.Slot(set, formatter)))
                    return candidate;
            }
            if (receiver.Parent(set, formatter) is not { } parent) break;
            receiver = parent;
        }
        return declaration;
    }

    private static bool Declares(AssemblySet set, TypeNameFormatter formatter, Owner owner, Owner contract)
    {
        foreach (var entry in owner.Definition.GetInterfaceImplementations())
            if (Matches(set, formatter, owner, owner.Assembly.Metadata.GetInterfaceImplementation(entry).Interface, contract))
                return true;
        return false;
    }

    private static bool Matches(AssemblySet set, TypeNameFormatter formatter, Owner owner, EntityHandle handle, Owner contract)
    {
        var info = TokenResolver.TypeOf(owner.Assembly, handle, formatter, owner.Inst);
        if (!TypePlan.TryResolve(set, owner.Assembly, info, out var assembly, out var type) ||
            assembly != contract.Assembly || type != contract.Type || info.Args.Length != contract.Inst.TypeArgs.Length)
            return false;
        for (int i = 0; i < info.Args.Length; i++)
            if (info.Args[i].Display != contract.Inst.TypeArgs[i].Display) return false;
        return true;
    }
}
