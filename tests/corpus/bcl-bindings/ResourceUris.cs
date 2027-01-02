using SharpJs.Web;

[Chunk("resource-uris.js")]
public static class ResourceUris
{
    public static string Schemes() => string.Join("|", new[]
    {
        Uri.SchemeDelimiter, Uri.UriSchemeData, Uri.UriSchemeFile, Uri.UriSchemeFtp, Uri.UriSchemeFtps,
        Uri.UriSchemeGopher, Uri.UriSchemeHttp, Uri.UriSchemeHttps, Uri.UriSchemeMailto, Uri.UriSchemeNetPipe,
        Uri.UriSchemeNetTcp, Uri.UriSchemeNews, Uri.UriSchemeNntp, Uri.UriSchemeSftp, Uri.UriSchemeSsh,
        Uri.UriSchemeTelnet, Uri.UriSchemeWs, Uri.UriSchemeWss
    });

    public static string Resolve(int mode)
    {
        var location = new Uri("https://Example.COM:443/demo/entry.html?test=1#top");
        if (mode == 0) return location.Scheme + "|" + location.AbsoluteUri;
        if (mode == 1) return new Uri(location, "../assets/a b.ttf").AbsoluteUri;
        if (mode == 2) return new Uri(location, "https://other.test/x?q=1#s").AbsoluteUri;
        if (mode == 3) return new Uri(location, "//static.example.org/fonts/").AbsoluteUri;
        if (mode == 4) return new Uri("no base").Scheme;
        if (mode == 5) return new Uri((string)null!).Scheme;
        if (mode == 6) return new Uri(null!, "item").Scheme;
        if (mode == 19) return new Uri("abc", UriKind.Relative).Scheme;
        if (mode == 20) return new Uri("HTTP://Localhost:80/path", UriKind.Absolute).OriginalString;
        if (mode == 21) return new Uri("http://example.org", UriKind.Relative).OriginalString;
        if (mode == 22) return new Uri("abc", (UriKind)12).OriginalString;
        string? text = mode switch
        {
            7 => "https://EXAMPLE.com/ö",
            8 => "img/a.png",
            9 => "mailto:user@example.org",
            10 => null,
            11 => "http://",
            12 => "file:///tmp/item",
            13 => "data:image/png;base64,AA==",
            14 => "http://[::1]:8090/../a",
            15 => "http://site:65536/a",
            16 => Path.GetFullPath("/images/a.png"),
            17 => "https:example.com",
            _ => "a file"
        };
        var kind = mode == 18 ? UriKind.RelativeOrAbsolute : UriKind.Absolute;
        if (!Uri.TryCreate(text, kind, out var uri)) return uri is null ? "invalid" : "stale";
        if (mode == 16)
            return uri.Scheme + "|" + (uri.AbsoluteUri.StartsWith("file:///", StringComparison.Ordinal) &&
                uri.AbsoluteUri.EndsWith("/images/a.png", StringComparison.Ordinal) ? "ok" : uri.AbsoluteUri);
        return uri.IsAbsoluteUri ? uri.Scheme + "|" + uri.AbsoluteUri : uri.OriginalString;
    }

    public static string Decode(int mode) => Uri.UnescapeDataString(mode switch
    {
        0 => "x%2Fy+z%20%25",
        1 => "%E4%B8%AD%F0%9F%99%82",
        2 => "%ZZ%2%41",
        3 => "%FF%20x%80%41",
        4 => "%%25%252F",
        5 => "%ED%A0%80",
        6 => "a%00b%2fpath",
        _ => null!
    });
}
