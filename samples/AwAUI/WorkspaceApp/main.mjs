// 保留上游嵌入页的消息协议。宿主只加载由 SharpJsEmit 生成的入口。
function notify(state) {
    if (parent !== window) parent.postMessage("workspace:" + state, location.origin);
}

addEventListener("keydown", event => {
    if (event.key === "Escape") notify("exit");
}, true);

try {
    const app = await import("./browser.js");
    await app.start();
    document.getElementById("loading")?.remove();
    notify("ready");
    addEventListener("pagehide", event => {
        if (!event.persisted) app.stop();
    });
} catch (error) {
    document.getElementById("loading").textContent = "Could not start Northwind Workspace.";
    notify("error");
    throw error;
}
