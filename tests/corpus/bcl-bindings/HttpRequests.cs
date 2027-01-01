using SharpJs.Web;

[Chunk("http-requests.js")]
public static class HttpRequests
{
    // Exercise the synchronous checks without sending requests beyond this process.
    public static int Validation(int mode)
    {
        using var client = new HttpClient();
        var relative = new Uri("assets/a.bin", UriKind.Relative);
        if (mode == 0) return client.BaseAddress is null ? 1 : -1;
        if (mode == 1) client.BaseAddress = relative;
        if (mode == 2) _ = client.GetByteArrayAsync(relative);
        if (mode == 3) _ = client.GetByteArrayAsync((Uri?)null);
        if (mode == 4) _ = client.GetByteArrayAsync("relative.dat");
        if (mode == 5) client.CancelPendingRequests();
        var address = new Uri("https://example.test/demo/");
        client.BaseAddress = address;
        if (mode == 6) client.Dispose();
        if (mode == 6) client.CancelPendingRequests();
        return ReferenceEquals(client.BaseAddress, address) ? 1 : -2;
    }
}
