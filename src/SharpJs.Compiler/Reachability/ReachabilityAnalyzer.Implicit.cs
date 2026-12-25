using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using MethodAttributes = System.Reflection.MethodAttributes;

namespace SharpJs.Compiler.Reachability;

internal sealed record JsonGetter(string Name, string Method, bool Boolean);

public static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        private readonly Dictionary<string, List<JsonGetter>> _jsonGetters = new(StringComparer.Ordinal);
        private readonly HashSet<string> _equalityTypes = new(StringComparer.Ordinal);
        private readonly HashSet<string> _fieldEquality = new(StringComparer.Ordinal);

        private void DiscoverImplicitCalls(TypeInfo parent, string name, Instantiation site, ModuleRecord module)
        {
            if (MethodDispatch.IsConfiguredAsyncCall(parent, name) && parent.Args is [var element])
            {
                var declaration = MethodDispatch.AsyncDeclaration(set, element, name);
                var owner = declaration.Owner;
                RecordVirtualSlot(new ResolvedMethod(owner.Assembly, declaration.Handle, owner.Inst, owner.Type));
            }
            if (parent.DefinitionName == "System.Text.Json.JsonSerializer" && name == "Serialize" &&
                site.MethodArgs is [var root]) DiscoverJson(root, module);
            if (parent.DefinitionName is "System.Collections.Generic.EqualityComparer`1" or
                "System.Collections.Generic.Dictionary`2" or "System.Collections.Generic.HashSet`1" &&
                site.TypeArgs is [var key, ..]) DiscoverEquality(key, module);
            if (parent.DefinitionName is "System.Nullable" or "System.Linq.Enumerable" or "System.ValueTuple" ||
                parent.DefinitionName.StartsWith("System.ValueTuple`", StringComparison.Ordinal))
                foreach (var argument in site.MethodArgs.Concat(site.TypeArgs)) DiscoverEquality(argument, module);
        }

        private void DiscoverEquality(TypeInfo type, ModuleRecord module)
        {
            if (type.DefinitionName.StartsWith("System.ValueTuple`", StringComparison.Ordinal))
                foreach (var argument in type.Args) DiscoverEquality(argument, module);
            if (type.Owner == null || !TypePlan.TryResolve(set, type.Owner, type, out var assembly, out var handle)
                || IsFrameworkAssembly(assembly.Name)) return;
            var owner = new MethodDispatch.Owner(assembly, handle, new(type.Args, []));
            if (!_equalityTypes.Add(owner.ClassName)) return;
            var tags = TypePlan.CollectAssignableTypeTags(set, assembly, handle, _formatter, type.Args);
            bool typed = tags.Contains("System.IEquatable<" + type.Display + ">");
            foreach (var method in owner.Definition.GetMethods())
            {
                var candidate = new MethodDispatch.Method(owner, method);
                if (candidate.Name != "Equals" && !candidate.Name.EndsWith(".Equals", StringComparison.Ordinal)) continue;
                var signature = candidate.Definition.DecodeSignature(_formatter, owner.Inst);
                if (!signature.Header.IsInstance || signature.ReturnType.Display != "bool" ||
                    signature.ParameterTypes is not [var other] ||
                    (typed ? other.Display != type.Display : other.Display != "object" || !candidate.Overrides)) continue;
                EnqueueMethod(new ResolvedMethod(assembly, method, owner.Inst, handle), "equality", module);
                _bridges.Add(new InterfaceBridge(owner.ClassName, "$equals", candidate.Slot(set, _formatter), 1, null));
                return;
            }
            // ValueType.Equals compares the instance fields when a struct
            // supplies neither IEquatable<T> nor its own Equals(object).
            if (!TypePlan.IsStructType(set, type, _formatter)) return;
            _fieldEquality.Add(owner.ClassName);
            foreach (var fieldHandle in owner.Definition.GetFields())
            {
                var field = assembly.Metadata.GetFieldDefinition(fieldHandle);
                if ((field.Attributes & System.Reflection.FieldAttributes.Static) == 0)
                    DiscoverEquality(field.DecodeSignature(_formatter, owner.Inst), module);
            }
        }

        private void DiscoverJson(TypeInfo type, ModuleRecord module)
        {
            if (type.Source == TypeSource.Other && type.Args is [var element])
            {
                DiscoverJson(element, module);
                return;
            }
            if (type.Owner == null || !TypePlan.TryResolve(set, type.Owner, type, out var assembly, out var handle) ||
                IsFrameworkAssembly(assembly.Name)) return;
            var owner = new MethodDispatch.Owner(assembly, handle, new(type.Args, []));
            var getters = new List<JsonGetter>();
            if (!_jsonGetters.TryAdd(owner.ClassName, getters)) return;
            MarkTypeInfo(type, assembly.Metadata, module);
            for (int depth = 0; depth < 64; depth++)
            {
                var metadata = owner.Assembly.Metadata;
                foreach (var property in owner.Definition.GetProperties())
                {
                    var row = metadata.GetPropertyDefinition(property);
                    var getter = row.GetAccessors().Getter;
                    if (getter.IsNil) continue;
                    var method = new MethodDispatch.Method(owner, getter);
                    if ((method.Definition.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public) continue;
                    var signature = method.Definition.DecodeSignature(_formatter, owner.Inst);
                    if (!signature.Header.IsInstance || !signature.ParameterTypes.IsEmpty) continue;
                    var name = metadata.GetString(row.Name);
                    if (getters.Any(g => g.Name == name)) continue;
                    getters.Add(new(name, method.Slot(set, _formatter), signature.ReturnType.Display == "bool"));
                    EnqueueMethod(new ResolvedMethod(owner.Assembly, getter, owner.Inst, owner.Type), "json", module);
                    DiscoverJson(signature.ReturnType, module);
                }
                if (owner.Parent(set, _formatter) is not { } parent) break;
                owner = parent;
            }
        }
    }
}
