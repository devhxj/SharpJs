namespace SyntaxCases.Scope;

extern alias samples;
using Sample = samples::Node;

public sealed class Container
{
    public Sample? Item { get; set; }
}
