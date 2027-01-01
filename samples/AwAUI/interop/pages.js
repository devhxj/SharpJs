import { Application } from "./AwAUI/UI/Application.js";
import { routes } from "./routes.js";

// 两个单视图宿主在分派帧之前读取已选页。首屏和加载过的页面保持同步，
// 工厂第一次运行时才能看到完整的实际构造器、变体和嵌入资源。
function activePage() {
    return Application.get_Current()?.get_Lifetime()?.get_MainView()?.get_ActivePageId();
}

export function preparePage() {
    const id = activePage();
    const load = routes.get(id);
    if (load) return load().then(() => {
        routes.delete(id);
    }, error => ({ id, error }));
}

// 过时的请求不会打断后来的导航。模块图中的失败可能被浏览器缓存，重新加载才能重新请求。
export function showPageError(failure) {
    if (!failure || failure.id !== activePage()) return false;
    if (!document.getElementById("page-load-error")) {
        console.error("Failed to load " + failure.id, failure.error);
        const dialog = document.createElement("dialog");
        dialog.id = "page-load-error";
        dialog.setAttribute("role", "alertdialog");
        dialog.setAttribute("aria-label", "Page unavailable");
        const reload = document.createElement("button");
        reload.textContent = "Reload";
        reload.addEventListener("click", () => location.reload());
        dialog.append("Could not load this page. Check your connection and try again. ", reload);
        dialog.addEventListener("cancel", event => event.preventDefault());
        document.body.append(dialog);
        dialog.showModal();
    }
    return true;
}
