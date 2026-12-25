using System.Collections.Concurrent;
using System.Reflection.Metadata;
using SharpJs.Compiler.Il;

namespace SharpJs.Compiler.Metadata;

public sealed partial class LoadedAssembly
{
    // The IL bytes, tokens, local signature and EH table are immutable for
    // this PE. Generic instantiation and binding are deliberately downstream.
    private ConcurrentDictionary<MethodDefinitionHandle, IlMethodBody>? _bodies;

    internal IlMethodBody ReadBody(MethodDefinitionHandle method) =>
        LazyInitializer.EnsureInitialized(ref _bodies).GetOrAdd(method, static (handle, image) =>
            IlReader.Read(image.PE.GetMethodBody(image.Metadata.GetMethodDefinition(handle).RelativeVirtualAddress)), this);

    partial void ReleaseBodies() => _bodies = null;
}
