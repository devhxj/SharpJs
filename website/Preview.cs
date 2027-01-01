using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

/// <summary>按项目子路径提供发布目录。首页及两个子应用必须独立解析所有相对 URL。</summary>
internal static class Preview
{
    internal static WebApplication Create(int port)
    {
        string here = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
        string root = Path.GetFullPath(Path.Join(here, "../artifacts/website"));
        if (!File.Exists(Path.Join(root, "index.html")))
            throw new FileNotFoundException("Run dotnet run --file website/build.cs -c Release first.");

        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        var app = builder.Build();
        app.Urls.Add($"http://127.0.0.1:{port}");
        var files = new PhysicalFileProvider(root);
        app.Lifetime.ApplicationStopped.Register(files.Dispose);
        var types = new FileExtensionContentTypeProvider();
        types.Mappings[".mjs"] = "text/javascript";
        types.Mappings[".ts"] = "text/plain";
        app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files, RequestPath = "/SharpJs" });
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = files,
            RequestPath = "/SharpJs",
            ContentTypeProvider = types,
            OnPrepareResponse = context => context.Context.Response.Headers.CacheControl = "no-cache"
        });
        app.MapGet("/", () => Results.Redirect("/SharpJs/"));
        app.MapGet("/favicon.ico", () => Results.NoContent());
        return app;
    }
}
