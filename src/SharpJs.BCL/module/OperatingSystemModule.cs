using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>平台查询描述 SharpJs 编译目标。构建机 CoreLib 中的平台常量不能跨目标复用。</summary>
[Chunk("bcl/OperatingSystemModule.js")]
internal static class OperatingSystemModule
{
    // Node 运行相同的浏览器目标产物。DOM 等具体能力另由宿主提供。
    [Jazor(Op.Inline, "bool System.OperatingSystem::IsBrowser()", "true",
        DifferentialCase = ThreadModule.Probe)]
    public static extern bool IsBrowser();
}
