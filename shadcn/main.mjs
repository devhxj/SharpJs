const loading = document.getElementById("loading");
try {
    const app = await import("./browser.js");
    await app.start();
    addEventListener("pagehide", event => {
        if (!event.persisted) app.stop();
    });
    if (loading) {
        requestAnimationFrame(() => {
            loading.classList.add("hide");
            setTimeout(() => loading.remove(), 220);
        });
    }
} catch (error) {
    const text = document.getElementById("loading-text");
    if (text) text.textContent = "Failed to start AwAUI Shadcn Gallery. Check the console for details.";
    throw error;
}
