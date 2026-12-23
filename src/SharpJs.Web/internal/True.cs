// Adapted from Jazor ECMAScript/True.cs by scripts/csharp/sync-ecmascript.cs.
namespace SharpJs.Web;

/// <summary>The JavaScript literal <c>true</c> in closed host value domains.</summary>
[ESHost]
public sealed class True
{
    private True() { }

    /// <summary>Emits the JavaScript literal <c>true</c>.</summary>
    public static extern True Value { [ESInline("true")] get; }
}
