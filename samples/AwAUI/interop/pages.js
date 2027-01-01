import { Application } from "./AwAUI/UI/Application.js";
import { routes } from "./routes.js";

// 静态依赖由最终分包图给出。只在首次选页时解析，预取不执行模块，
// 实际求值顺序和失败行为仍由同一个 import() 决定。
let dependencies;
const requested = new Set();
function preload(id) {
    dependencies ??= JSON.parse(document.getElementById("page-dependencies").textContent);
    if (!Object.hasOwn(dependencies.pages, id)) return;
    for (const index of dependencies.pages[id]) {
        if (requested.has(index)) continue;
        requested.add(index);
        const link = document.createElement("link");
        link.rel = "modulepreload";
        link.href = new URL(dependencies.files[index], import.meta.url);
        document.head.append(link);
    }
}

// 只在等模块时逐帧重读选页。用户可直接切到另一页，不必等旧网络请求完成。
// 异步回调只记录结果，取消帧、卸载和过时的失败均不会触发绘制或弹窗。
const loading = new Map();
export function preparePage() {
    if (routes.size === 0) return "ready";
    const id = Application.get_Current()?.get_Lifetime()?.get_MainView()?.get_ActivePageId();
    const load = routes.get(id);
    if (!load) return "ready";
    const state = loading.get(id);
    if (!state) {
        const request = {};
        loading.set(id, request);
        load().then(() => {
            routes.delete(id);
            loading.delete(id);
        }, error => { request.error = error; });
        preload(id);
    } else if (Object.hasOwn(state, "error")) {
        showPageError(id, state.error);
        return "failed";
    }
    return "loading";
}

// 模块图中的失败可能被浏览器缓存，重新加载才能重新请求。
function showPageError(id, error) {
    if (!document.getElementById("page-load-error")) {
        console.error("Failed to load " + id, error);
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
}
