using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    internal sealed partial class State
    {
        private readonly HashSet<(LoadedAssembly, TypeDefinitionHandle, string)> _shapeErrors = [];

        /// <summary>签名中的 Shape 即使只透传到 JavaScript，也要先验证布局。这里不把签名当作分配。</summary>
        private void CheckShapeSignature(TypeInfo type)
        {
            foreach (var arg in type.Args) CheckShapeSignature(arg);
            if (_formatter.ResolveDefinition(type) is { Owner: { } image, Handle: { Kind: HandleKind.TypeDefinition } handle })
                CheckShape(image, (TypeDefinitionHandle)handle);
        }

        /// <summary>Shape 声明由同一份布局解释。无法表达的成员或身份观察必须在原始调用点失败。</summary>
        private bool CheckShape(LoadedAssembly image, TypeDefinitionHandle type, MethodDefinitionHandle method = default,
            string? observation = null)
        {
            if (session.Shapes.Resolve(image, type, _formatter) is not { } layout) return false;
            var error = layout.Error;
            if (error == null && !method.IsNil && !layout.Members.ContainsKey(method))
                error = $"不能映射成员 {image.Metadata.GetString(image.Metadata.GetMethodDefinition(method).Name)}";
            if (error == null && observation != null) error = $"没有 {observation} 所需的托管类型身份或虚槽";
            if (error != null && _shapeErrors.Add((image, type, error)))
                diagnostics.Add(new(DiagnosticIds.InvalidContractArgument, DiagnosticSeverity.Error,
                    $"[Shape] {image.TypeName(type)} {error}。"));
            return true;
        }
    }
}
