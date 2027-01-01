using AwAUI.Graphics;

namespace AwAUI.Browser;

/// <summary>Canvas 2D 接收紧密排列的 RGBA 字节。保留原有 alpha 处理，按实际行跨度读取位图。</summary>
internal static class FrameBytes
{
    internal static byte[] Copy(Bitmap source)
    {
        int stride = checked(source.Width * 4);
        var bytes = new byte[checked(stride * source.Height)];
        for (int y = 0; y < source.Height; y++)
            source.GetRow(y).CopyTo(new System.Span<byte>(bytes, y * stride, stride));
        return bytes;
    }
}
