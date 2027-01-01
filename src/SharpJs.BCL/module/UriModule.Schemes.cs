using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class UriModule
{
    // 公共只读协议名由 UriParser 的初始化器提供。宿主 URL 自行解析协议，读取这些字段无需创建解析器注册表。
    [Jazor(Op.Inline, "ldsfld string System.Uri::SchemeDelimiter", "\"://\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string SchemeDelimiter();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeData", "\"data\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeData();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeFile", "\"file\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeFile();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeFtp", "\"ftp\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeFtp();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeFtps", "\"ftps\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeFtps();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeGopher", "\"gopher\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeGopher();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeHttp", "\"http\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeHttp();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeHttps", "\"https\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeHttps();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeMailto", "\"mailto\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeMailto();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeNetPipe", "\"net.pipe\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeNetPipe();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeNetTcp", "\"net.tcp\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeNetTcp();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeNews", "\"news\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeNews();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeNntp", "\"nntp\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeNntp();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeSftp", "\"sftp\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeSftp();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeSsh", "\"ssh\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeSsh();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeTelnet", "\"telnet\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeTelnet();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeWs", "\"ws\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeWs();
    [Jazor(Op.Inline, "ldsfld string System.Uri::UriSchemeWss", "\"wss\"", DifferentialCase = "ResourceUris.Schemes")]
    public static extern string UriSchemeWss();
}
