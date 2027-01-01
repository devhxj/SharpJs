using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>默认 HttpClient 使用宿主 Fetch。浏览器控制证书、缓存、跨域和重定向策略。</summary>
/// <remarks>请求参数在返回 Task 前验证，网络错误与非成功状态通过任务传播。
/// Dispose 只取消本客户端仍在等响应头或正文的请求，不影响其他客户端。</remarks>
[Jazor(Op.Allowed, "System.Net.Http.HttpClient")]
[Jazor(Op.Allowed, "System.Net.Http.HttpMessageInvoker")]
[Chunk("bcl/HttpClientModule.js")]
internal static class HttpClientModule
{
    private const string Probe = "HttpRequests.Validation";

    /// <summary>同一批请求共享取消信号。CancelPendingRequests 必须先切换批次再通知旧请求。</summary>
    internal sealed class Client : IDisposable
    {
        internal object? Base;
        internal bool Started;
        internal AbortController? Pending = new();

        public void Dispose()
        {
            var previous = Pending;
            Pending = null;
            previous?.Abort();
        }
    }

    [Jazor(Op.Import, "instance void System.Net.Http.HttpClient::.ctor()", Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Client Create(string types)
    {
        var client = new Client();
        MetadataModule.TagResult(client, types);
        return client;
    }

    private static AbortController Active(Client client) =>
        client.Pending ?? throw new ObjectDisposedException("System.Net.Http.HttpClient");

    // 显式调用解析到基类上的非虚入口。using 通过 IDisposable 进入相同的释放实现。
    [Jazor(Op.Import, "instance void System.Net.Http.HttpMessageInvoker::Dispose()", DifferentialCase = Probe)]
    public static void Dispose(Client client) => client.Dispose();

    [Jazor(Op.Import, "instance void System.Net.Http.HttpClient::CancelPendingRequests()", DifferentialCase = Probe)]
    public static void CancelPending(Client client)
    {
        var previous = Active(client);
        client.Pending = new AbortController();
        previous.Abort();
    }

    [Jazor(Op.Import, "instance void System.Net.Http.HttpClient::set_BaseAddress(System.Uri)", DifferentialCase = Probe)]
    public static void SetBase(Client client, object? address)
    {
        if (address != null && !UriModule.IsAbsolute(address))
            throw new ArgumentException(FrameworkResources.net_http_client_absolute_baseaddress_required, "value");
        Active(client);
        if (client.Started) throw new InvalidOperationException(FrameworkResources.net_http_operation_started);
        client.Base = address;
    }

    [Jazor(Op.Import, "instance System.Uri System.Net.Http.HttpClient::get_BaseAddress()", DifferentialCase = Probe)]
    public static object? GetBase(Client client) => client.Base;

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task<uint8[]> System.Net.Http.HttpClient::GetByteArrayAsync(string)", DifferentialCase = Probe)]
    public static Task<byte[]> DownloadText(Client client, string? text) =>
        Download(client, string.IsNullOrEmpty(text) ? null : UriModule.Construct(text, UriKind.RelativeOrAbsolute));

    [Jazor(Op.Import, "instance System.Threading.Tasks.Task<uint8[]> System.Net.Http.HttpClient::GetByteArrayAsync(System.Uri)", DifferentialCase = Probe)]
    public static Task<byte[]> Download(Client client, object? uri)
    {
        var source = Active(client);
        client.Started = true;
        if (uri == null || !UriModule.IsAbsolute(uri))
        {
            var basis = client.Base ?? throw new InvalidOperationException(FrameworkResources.net_http_client_invalid_requesturi);
            uri = uri == null ? basis : UriModule.Combine(basis, UriModule.Original(uri));
        }
        return Read(UriModule.AbsoluteUri(uri), UriModule.Scheme(uri), source.Signal);
    }

    // 全局 Fetch 同时适用于窗口、Worker 和 Node。只把 JS Promise 的完成值交给已有的托管等待器。
    [Snippet("globalThis.fetch(__arg1, { signal: __arg2 })")]
    private static extern Task<Response> Fetch(string url, AbortSignal signal);

    [Snippet("(__arg1).arrayBuffer()")]
    private static extern Task<SharpJs.Web.ArrayBuffer> ReadBuffer(Response response);

    [Snippet("new Uint8Array(__arg1)")]
    private static extern byte[] Bytes(SharpJs.Web.ArrayBuffer buffer);

    private static async Task<byte[]> Read(string url, string scheme, AbortSignal canceled)
    {
        if (scheme != "http" && scheme != "https")
            throw new NotSupportedException("The '" + scheme + "' scheme is not supported.");
        // 默认 HttpClient 超时为 100 秒，读取正文也计入同一个限时。
        var signal = AbortSignal.Any([canceled, AbortSignal.Timeout(100_000)]);
        Response response;
        try
        {
            response = await Fetch(url, signal);
            if (response.Ok) return Bytes(await ReadBuffer(response));
        }
        catch (Exception error)
        {
            if (signal.Aborted)
                throw JsRuntime.AsException(CancellationTokenModule.CreateCancellationError(true, FrameworkResources.net_http_request_aborted, null));
            throw RequestFailure(error.Message, null, error);
        }

        var code = response.Status.ToString();
        var reason = response.StatusText;
        throw RequestFailure(string.IsNullOrEmpty(reason)
            ? SRModule.net_http_message_not_success_statuscode(code)
            : SRModule.net_http_message_not_success_statuscode_reason(code, reason), JsRuntime.RawNumber(response.Status), null);
    }

    private static Exception RequestFailure(string message, object? status, Exception? inner)
    {
        var types = new SharpJs.Web.Array<string>();
        types.Push("System.Net.Http.HttpRequestException");
        types.Push("System.Exception");
        types.Push("System.Object");
        var error = ExceptionModule.CreateException(types, message, inner, null);
        JsRuntime.Set(error, "statusCode", status);
        return JsRuntime.AsException(error);
    }
}
