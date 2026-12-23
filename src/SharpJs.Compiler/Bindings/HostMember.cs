namespace SharpJs.Compiler.Bindings;

internal enum HostOperation { Construct, Invoke, Read, Write }
internal sealed record HostMember(HostOperation Operation, string? Global, string Name,
    bool IsComputed = false, bool SpreadLast = false, int OptionalCount = 0);
