using SharpJs.Web;

namespace AwAUI.Rhi.WebGL;

/// <summary>为 WebGL 回读保存目标数组，句柄沿用原命令中地址字段的宽度，生命周期由 WebGLReadback 管理。</summary>
[Chunk(Import = "./awaui-webgl.js")]
internal static class ReadbackBuffers
{
    [Wire("pinReadback")] internal static extern int Pin(byte[] pixels);
    [Wire("freeReadback")] internal static extern void Free(int id);
}
