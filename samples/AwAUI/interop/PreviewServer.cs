using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

/// <summary>本地预览和浏览器回归共用静态文件服务，只公开各示例的 Release 站点。</summary>
internal static class PreviewServer
{
    internal static WebApplication Create(string directory, int port, bool requireBoth)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        var app = builder.Build();
        app.Urls.Add($"http://127.0.0.1:{port}");
        string? first = null;
        foreach ((string path, string sample) in new[] { ("/workspace", "WorkspaceApp"), ("/shadcn", "ShadcnGallery") })
        {
            string root = Path.Join(directory, sample, "bin", "Release", "wwwroot");
            if (new[] { "index.html", "main.mjs", "browser.js", "browser.js.br" }.Any(file => !File.Exists(Path.Join(root, file))))
            {
                string message = $"Build samples/AwAUI/{sample} in Release to enable {path}/.";
                if (requireBoth) throw new FileNotFoundException(message);
                Console.WriteLine(message);
                continue;
            }

            MapSite(app, root, path);
            first ??= path + "/";
            if (port != 0) Console.WriteLine($"{sample}  http://127.0.0.1:{port}{path}/");
        }
        if (first == null) throw new FileNotFoundException("Build a SharpJs sample before starting the local server.");
        app.MapGet("/", () => Results.Redirect(first));
        app.MapGet("/favicon.ico", () => Results.NoContent());
        return app;
    }

    /// <summary>只对分包器成对写出的 ESM 协商压缩。未哈希的 main.js、main.mjs 和 HTML 由静态服务重新验证。</summary>
    internal static void MapSite(WebApplication app, string root, PathString path = default)
    {
        var types = new FileExtensionContentTypeProvider();
        types.Mappings[".mjs"] = "text/javascript";
        // 根据浏览器协商结果选择构建时压缩的同一份 ESM，避免首次请求在服务器上同步压缩。
        var files = new PhysicalFileProvider(root);
        app.Lifetime.ApplicationStopped.Register(files.Dispose);
        app.Use(async (context, next) =>
        {
            var request = context.Request;
            var relative = request.Path;
            if ((HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method)) &&
                (!path.HasValue || request.Path.StartsWithSegments(path, out relative)) &&
                relative.Value is string script && script.EndsWith(".js", StringComparison.Ordinal) &&
                files.GetFileInfo(script + ".br") is { Exists: true } compressed &&
                files.GetFileInfo(script) is { Exists: true } plain)
            {
                var headers = context.Response.Headers;
                headers.CacheControl = script == "/browser.js" ? "no-cache" : "public, max-age=31536000, immutable";
                headers.Vary = "Accept-Encoding";
                bool brotli = request.GetTypedHeaders().AcceptEncoding?.Any(item =>
                    item.Value.Equals("br", StringComparison.OrdinalIgnoreCase) && item.Quality != 0) == true;
                var file = brotli ? compressed : plain;
                if (brotli) headers.ContentEncoding = "br";
                await Results.File(file.PhysicalPath!, "text/javascript").ExecuteAsync(context);
                return;
            }
            await next(context);
        });
        app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files, RequestPath = path });
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = files,
            RequestPath = path,
            ContentTypeProvider = types,
            OnPrepareResponse = context => context.Context.Response.Headers.CacheControl = "no-cache"
        });
    }
}
