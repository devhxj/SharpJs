using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>为框架内部资源访问器提供构建时选定的中性文本。</summary>
/// <remarks>多个框架程序集定义了 System.SR。逐项限定声明方，避免把同名键映射到不同资源。</remarks>
[SharpJs.Web.Chunk("bcl/SRModule.js")]
internal static partial class SRModule
{
    private const string MessageCase = "FrameworkMessages.Read";

    // 自举只提供中性资源，不提供 ResourceManager 的进程状态。参数仍按闭合装箱类型格式化。
    [Jazor(Op.Import, "string System.SR::Format(string, object)", TargetAssembly = "System.Private.CoreLib", DifferentialCase = MessageCase)]
    public static string Format(string format, object? first) => StringModule.FormatOne(format, first);

    [Jazor(Op.Import, "string System.SR::Format(string, object)", TargetAssembly = "System.Net.Mail", DifferentialCase = "TextEditing.Address")]
    public static string MailFormat(string format, object? first) => StringModule.FormatOne(format, first);

    [Jazor(Op.Import, "string System.SR::Format(string, object, object)", TargetAssembly = "System.Private.CoreLib", DifferentialCase = MessageCase)]
    public static string Format(string format, object? first, object? second) => StringModule.FormatTwo(format, first, second);

    [Jazor(Op.Import, "string System.SR::Format(string, object, object, object)", TargetAssembly = "System.Private.CoreLib", DifferentialCase = MessageCase)]
    public static string Format(string format, object? first, object? second, object? third) =>
        StringModule.FormatThree(null, format, first, second, third);
}
