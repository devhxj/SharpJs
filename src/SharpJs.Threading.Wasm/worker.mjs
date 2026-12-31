import { attach } from "./host.mjs";

async function execute(request) {
    const { port, handleId, pooled } = request;
    // On Node, a Worker may exit before the parent receives its last port
    // message. Keep the channel live until the host terminates the Worker.
    port.ref?.();
    const { runtime, begin, interrupted, execute, balanced, shared } = attach(request);
    runtime.install();
    if (!begin()) {
        port.postMessage({ handleId, status: 5 });
        return;
    }
    async function run(task) {
        let status = 3;
        let value, address, error;
        try {
            if (!runtime.cancellationRequested) {
                const result = await execute(task);
                // Detect uncloneable results before a synchronous join can
                // observe success. Shared side effects are already visible.
                address = shared(result);
                if (address === undefined && result !== undefined) value = structuredClone(result);
            }
            if (pooled) balanced();
            if (runtime.cancellationRequested) status = 5;
        } catch (cause) {
            status = interrupted(cause) ? 5 : 4;
            // Firefox omits the error name and message from Error.stack.
            const message = String(cause);
            const stack = String(cause?.stack ?? "");
            error = stack.startsWith(message) ? stack : message + "\n" + stack;
        }
        // The broker owns descendants. Waiting here can deadlock a child
        // waiting for an abandoned monitor or for this thread to finish.
        port.postMessage({ handleId, status, value, address, error, job: pooled });
    }
    if (pooled) port.onmessage = event => run(event.data);
    else await run(request);
}

if (typeof globalThis.postMessage === "function") {
    globalThis.onmessage = event => {
        globalThis.onmessage = null;
        execute(event.data)
            .catch(error => setTimeout(() => { throw error; }));
    };
} else {
    const { parentPort } = await import("node:worker_threads");
    parentPort.once("message", execute);
}
