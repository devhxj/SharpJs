// Adapted from Jazor ECMAScript/False.cs by scripts/csharp/sync-ecmascript.cs.
namespace SharpJs.Web;

/// <summary>The JavaScript literal <c>false</c> in closed host value domains.</summary>
[ESHost]
public sealed class False
{
    private False() { }

    /// <summary>Emits the JavaScript literal <c>false</c>.</summary>
    public static extern False Value { [ESInline("false")] get; }
}
