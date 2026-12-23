// Adapted from Jazor ECMAScript/NullableValue.cs by scripts/csharp/sync-ecmascript.cs.
namespace SharpJs.Web;

/// <summary>Exposes a JavaScript value that can also be null for any payload type.</summary>
[ESHost]
public sealed class NullableValue<T>
{
    private NullableValue() { }

    /// <summary>Preserves the original JavaScript payload when assigning to a nullable host field.</summary>
    [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(value))]
[ESInline("__arg1")]     public static extern implicit operator NullableValue<T>?(T value);

    /// <summary>Reads the payload after the caller has checked for null. Zero and false retain their values.</summary>
    public extern T Value
    {
        [ESInline("__arg1")]
        get;
    }
}
