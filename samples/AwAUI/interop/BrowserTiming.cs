using Microsoft.Playwright;

/// <summary>在导航前设置 Chromium 的网络条件，统一记录各示例相对于导航开始的首帧时间。</summary>
internal static class BrowserTiming
{
    internal static async Task Observe(IPage page, bool network)
    {
        if (network)
        {
            // 10 Mbit/s 下行、5 Mbit/s 上行和 140 ms 延迟，让一次额外的依赖发现等待可观察。
            var session = await page.Context.NewCDPSessionAsync(page);
            await session.SendAsync("Network.enable");
            await session.SendAsync("Network.emulateNetworkConditions", new Dictionary<string, object>
            {
                ["offline"] = false, ["latency"] = 140, ["downloadThroughput"] = 1_250_000, ["uploadThroughput"] = 625_000
            });
        }

        // 无障碍节点来自已挂载的 AwAUI 视图。给画布留一次绘制机会，不把检查端的轮询算进首帧。
        await page.AddInitScriptAsync("""
            new MutationObserver((_, observer) => {
                if (!document.querySelector("[data-awaui-a11y] [aria-label]")) return;
                observer.disconnect();
                requestAnimationFrame(() => requestAnimationFrame(() => window.firstFrame = performance.now()));
            }).observe(document, {childList: true, subtree: true});
            """);
    }
}
