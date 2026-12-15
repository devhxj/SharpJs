namespace SyntaxCases;

/// <summary xml:lang='en'>
/// Uses &lt; &amp; &gt; and <see cref="int"/>.
/// <see cref="Version15.extension(Row).Length"/>
/// <see cref="Meter.this[int]"/>
/// <see cref="Number.operator +(Number, Number)"/>
/// <see cref="Number.explicit operator int(Number)"/>
/// <see cref="Functions.Add(int, int)"/>
/// <![CDATA[code]]> <!-- note --> <?target data?>
/// </summary>
public static class Documentation
{
    /// <param name="value">The input.</param>
    public static int Echo(int value) => value;
}
