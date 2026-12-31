using System.Threading.Tasks;
using SharpJs.Web;

/// <summary>仅替代 dotnet.runMain 的入口。原始 Main 及其全部可达代码来自官方项目的实现程序集。</summary>
[Chunk("browser.js")]
public static class Entry
{
    public static Task<int> Start(string[] args) => AwAUIBrowserApp.Program.Main(args);
}
