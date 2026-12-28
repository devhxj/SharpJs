namespace SharpJs.Compiler.Metadata;

/// <summary>区分核心类型的合法声明范围和编译器可识别的框架库。</summary>
/// <remarks>
/// 引用程序集中的 TypeRef 可经门面转发到核心库。Nullable 和 Object 的身份检查
/// 只接受核心库及其门面，不能因为某个库也有内建操作就放宽这项检查。
/// </remarks>
internal static partial class FrameworkAssembly
{
    internal static bool IsCore(string? name) =>
        name is "System.Private.CoreLib" or "System.Runtime" or "mscorlib" or "netstandard";

    internal static bool IsFramework(string? name) => IsCore(name) || name is
        "System.Linq" or "System.Linq.Expressions" or "System.Text.Json" or "Microsoft.CSharp" or
        "System.Collections" or "System.Runtime.Extensions" or "System.Threading" or "System.Core";
}
