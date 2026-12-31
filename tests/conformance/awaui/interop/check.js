// Playwright 只在独立检查页求值此函数。测试不部署到 SharpJs 应用，也不替代 C# 回调。
async ({ imports, rgba, vertex, fragment, perspectiveVertex, perspectiveFragment }) => {
    const browser = await import("./awaui-browser.js");
    const webgl = await import("./awaui-webgl.js");
    const modules = { "./awaui-browser.js": browser, "./awaui-webgl.js": webgl };
    function check(condition, label) {
        if (!condition) throw new Error(label);
    }
    function equal(bytes, values, label) {
        check(bytes.length === values.length && bytes.every((b, i) => b === values[i]), label);
    }
    for (const { module, name } of imports)
        check(typeof modules[module]?.[name] === "function", module + " missing " + name);

    const input = Uint8Array.of(99, ...rgba, 98);
    const pixels = input.subarray(1, 17);
    const id = browser.clipboardStageImage(2, 2, pixels, 16);
    check(id > 0 && !browser.clipboardStageImage(2, 2, pixels.subarray(1), 16), "clipboard length");
    pixels.fill(0);
    check(browser.clipboardTakeImage(id, pixels, 16), "clipboard read");
    equal(input, [99, ...rgba, 98], "clipboard snapshot");
    check(!browser.clipboardTakeImage(id, pixels, 16), "clipboard reuse");

    // 在同一任务内完成附加、绘制和分离，避免触发需要完整应用的异步窗口回调。
    const canvasId = browser.createCanvas(2, 2);
    try {
        const metrics = browser.attachCanvas(1, canvasId, false, 0);
        check(metrics instanceof Float64Array && metrics.length === 7 && metrics[0] === 2 &&
            metrics[1] === 2 && Number.isNaN(metrics[3]) && Number.isNaN(metrics[4]), "canvas dimensions");
        check(browser.safeArea(1) instanceof Float64Array, "safe area");
        equal(browser.attachCanvas(2, canvasId, false, 0), [-1], "duplicate attach");
        const canvas = document.getElementById(canvasId);
        browser.present(1, pixels, 2, 2);
        equal(canvas.getContext("2d").getImageData(0, 0, 2, 2).data, rgba, "first frame");
        browser.present(1, input.subarray(9), 2, 1);
        equal(canvas.getContext("2d").getImageData(0, 0, 2, 1).data, rgba.slice(8), "resized frame");
        let rejected = false;
        try { browser.present(1, pixels.subarray(1), 2, 2); }
        catch (error) { rejected = error instanceof RangeError; }
        check(rejected, "short frame accepted");
    } finally {
        browser.detach(1, true);
    }

    const canvas = document.createElement("canvas");
    canvas.dataset.awauiHandle = "3";
    document.body.appendChild(canvas);
    check(webgl.create(3, vertex, fragment, true, false, false, perspectiveVertex, perspectiveFragment) === 1,
        "WebGL2 startup");
    const output = new Uint8Array(18).fill(32);
    const target = output.subarray(1, 17);
    const handle = webgl.pinReadback(target);
    const other = webgl.pinReadback(new Uint8Array(16));
    check(other > 0 && other !== handle, "readback handle collision");
    webgl.freeReadback(other);

    window.checkReadback = (commandBytes, dataBytes) => {
        // 有效命令之外放一个无效操作码，捕获把数组容量当作有效长度的回归。
        const commands = Uint8Array.of(99, ...commandBytes, 255).subarray(1);
        const data = Uint8Array.of(99, ...dataBytes, 98).subarray(1);
        const submit = () => webgl.submit(3, commands, commandBytes.length, data, dataBytes.length);
        try {
            check(submit() === 0, "WebGL submit");
            equal(output, [32, ...rgba, 32], "texture readback");
            webgl.freeReadback(handle);
            target.fill(32);
            check(submit() === 2, "released handle accepted");
            check(output.every(b => b === 32), "released buffer overwritten");
        } finally {
            webgl.freeReadback(handle);
            webgl.dispose(3);
            canvas.remove();
        }
    };

    let opened;
    window.chooseFile = () => { opened = browser.storageOpenFiles(null, false); };
    window.checkFileRead = async () => {
        const file = Number((await opened).split("\x1f")[0]);
        check(file > 0 && await browser.storageFileSize(file) === 16, "selected file");
        check(!await browser.storageReadFileInto(file, target, 15), "short read");
        check(!await browser.storageReadFileInto(file, target.subarray(1), 16), "short target");
        check(output.every(b => b === 32), "short read changed output");
        check(await browser.storageReadFileInto(file, target, 16), "file read");
        equal(output, [32, ...rgba, 32], "file slice");
    };
    window.checkFileWrite = async () => {
        const file = Number((await browser.storageSaveFile("pixels.bin")).split("\x1f")[0]);
        check(!await browser.storageFinishWrite(file, target, 17), "short write buffer");
        check(await browser.storageFinishWrite(file, output.subarray(1), 16), "file download");
    };
    return handle;
}
