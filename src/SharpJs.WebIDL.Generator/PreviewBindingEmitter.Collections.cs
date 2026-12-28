using System.Text;
using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private string EmitAsyncIterableMember(JsonElement member, string? namespaceName, WebIdlDocumentation? documentation)
    {
        var types = member.GetArray("idlType");
        var element = types.Count == 1
            ? ResolveInlineType(types[0], namespaceName, "AsyncIterableItem")
            : $"({ResolveInlineType(types[0], namespaceName, "AsyncIterableKey")}, {ResolveInlineType(types[1], namespaceName, "AsyncIterableValue")})";
        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation);
        // await foreach 要求无参入口。显式迭代选项使用同一个 Symbol.asyncIterator 协议。
        Emit([]);
        if (member.GetArray("arguments") is { Count: > 0 } arguments)
            Emit(BuildMethodParameters(arguments, namespaceName, "AsyncIterable"));
        return builder.ToString();

        void Emit(IReadOnlyList<MethodParameterEmission> parameters)
        {
            var call = $"({{iterator: __arg1[Symbol.asyncIterator]({BuildInlineArguments(2, parameters)})}})";
            builder.AppendLine($"[ESInline({EscapeInlineTemplate(call)})]");
            var signature = string.Join(", ", parameters.Select(p => $"{p.Type} {p.Name}"));
            builder.AppendLine($"public extern AsyncIterator<{element}> GetAsyncEnumerator({signature});");
        }
    }

    private string EmitIterableMember(JsonElement member, string? namespaceName, WebIdlDocumentation? documentation)
    {
        var types = member.GetArray("idlType");
        var returnType = types.Count == 1
            ? ResolveInlineType(types[0], namespaceName, "IterableItem")
            : $"({ResolveInlineType(types[0], namespaceName, "IterableKey")}, {ResolveInlineType(types[1], namespaceName, "IterableValue")})";

        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation);
        builder.Append($"extern IEnumerator<{returnType}> IEnumerable<{returnType}>.GetEnumerator();{Environment.NewLine}extern IEnumerator IEnumerable.GetEnumerator();");
        return builder.ToString();
    }

    private string EmitMaplikeMember(JsonElement member, string? namespaceName, WebIdlDocumentation? documentation)
    {
        var keyType = ResolveInlineType(member.GetArray("idlType")[0], namespaceName, "MaplikeKey");
        var valueType = ResolveInlineType(member.GetArray("idlType")[1], namespaceName, "MaplikeValue");
        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation);
        builder.Append("#region Dictionary\n")
            .Append($"extern {valueType} IDictionary<{keyType}, {valueType}>.this[{keyType} key] {{ get; set; }}\n")
            .Append($"extern ICollection<{keyType}> IDictionary<{keyType}, {valueType}>.Keys {{ get; }}\n")
            .Append($"extern ICollection<{valueType}> IDictionary<{keyType}, {valueType}>.Values {{ get; }}\n")
            .Append($"extern int ICollection<KeyValuePair<{keyType}, {valueType}>>.Count {{ get; }}\n")
            .Append($"extern bool ICollection<KeyValuePair<{keyType}, {valueType}>>.IsReadOnly {{ get; }}\n")
            .Append($"extern void IDictionary<{keyType}, {valueType}>.Add({keyType} key, {valueType} value);\n")
            .Append($"extern void ICollection<KeyValuePair<{keyType}, {valueType}>>.Add(KeyValuePair<{keyType}, {valueType}> item);\n")
            .Append($"extern void ICollection<KeyValuePair<{keyType}, {valueType}>>.Clear();\n")
            .Append($"extern bool ICollection<KeyValuePair<{keyType}, {valueType}>>.Contains(KeyValuePair<{keyType}, {valueType}> item);\n")
            .Append($"extern bool IDictionary<{keyType}, {valueType}>.ContainsKey({keyType} key);\n")
            .Append($"extern void ICollection<KeyValuePair<{keyType}, {valueType}>>.CopyTo(KeyValuePair<{keyType}, {valueType}>[] array, int arrayIndex);\n")
            .Append($"extern IEnumerator<KeyValuePair<{keyType}, {valueType}>> IEnumerable<KeyValuePair<{keyType}, {valueType}>>.GetEnumerator();\n")
            .Append($"extern bool IDictionary<{keyType}, {valueType}>.Remove({keyType} key);\n")
            .Append($"extern bool ICollection<KeyValuePair<{keyType}, {valueType}>>.Remove(KeyValuePair<{keyType}, {valueType}> item);\n")
            .Append($"extern bool IDictionary<{keyType}, {valueType}>.TryGetValue({keyType} key, [MaybeNullWhen(false)] out {valueType} value);\n")
            .Append("extern IEnumerator IEnumerable.GetEnumerator();\n")
            .Append("#endregion");
        return builder.ToString();
    }

    private string EmitSetlikeMember(JsonElement member, string? namespaceName, WebIdlDocumentation? documentation)
    {
        var type = ResolveInlineType(member.GetArray("idlType")[0], namespaceName, "SetlikeItem");
        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation);
        builder.Append("#region Set\n")
            .Append($"extern int ICollection<{type}>.Count {{ get; }}\n")
            .Append($"extern bool ICollection<{type}>.IsReadOnly {{ get; }}\n")
            .Append($"extern bool ISet<{type}>.Add({type} item);\n")
            .Append($"extern void ICollection<{type}>.Clear();\n")
            .Append($"extern bool ICollection<{type}>.Contains({type} item);\n")
            .Append($"extern void ICollection<{type}>.CopyTo({type}[] array, int arrayIndex);\n")
            .Append($"extern void ISet<{type}>.ExceptWith(IEnumerable<{type}> other);\n")
            .Append($"extern IEnumerator<{type}> IEnumerable<{type}>.GetEnumerator();\n")
            .Append($"extern void ISet<{type}>.IntersectWith(IEnumerable<{type}> other);\n")
            .Append($"extern bool ISet<{type}>.IsProperSubsetOf(IEnumerable<{type}> other);\n")
            .Append($"extern bool ISet<{type}>.IsProperSupersetOf(IEnumerable<{type}> other);\n")
            .Append($"extern bool ISet<{type}>.IsSubsetOf(IEnumerable<{type}> other);\n")
            .Append($"extern bool ISet<{type}>.IsSupersetOf(IEnumerable<{type}> other);\n")
            .Append($"extern bool ISet<{type}>.Overlaps(IEnumerable<{type}> other);\n")
            .Append($"extern bool ICollection<{type}>.Remove({type} item);\n")
            .Append($"extern bool ISet<{type}>.SetEquals(IEnumerable<{type}> other);\n")
            .Append($"extern void ISet<{type}>.SymmetricExceptWith(IEnumerable<{type}> other);\n")
            .Append($"extern void ISet<{type}>.UnionWith(IEnumerable<{type}> other);\n")
            .Append($"extern void ICollection<{type}>.Add({type} item);\n")
            .Append("extern IEnumerator IEnumerable.GetEnumerator();\n")
            .Append("#endregion");
        return builder.ToString();
    }

    private string GetIterableInterface(JsonElement member, string? namespaceName)
    {
        var types = member.GetArray("idlType");
        var returnType = types.Count == 1
            ? ResolveInlineType(types[0], namespaceName, "IterableItem")
            : $"({ResolveInlineType(types[0], namespaceName, "IterableKey")}, {ResolveInlineType(types[1], namespaceName, "IterableValue")})";
        return $"IEnumerable<{returnType}>";
    }

    private string GetMaplikeInterface(JsonElement member, string? namespaceName)
    {
        var keyType = ResolveInlineType(member.GetArray("idlType")[0], namespaceName, "MaplikeKey");
        var valueType = ResolveInlineType(member.GetArray("idlType")[1], namespaceName, "MaplikeValue");
        return $"IDictionary<{keyType}, {valueType}>";
    }

    private string GetSetlikeInterface(JsonElement member, string? namespaceName)
    {
        var type = ResolveInlineType(member.GetArray("idlType")[0], namespaceName, "SetlikeItem");
        return $"ISet<{type}>";
    }
}
