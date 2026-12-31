import { attach } from "./host.mjs";

function describeFailure(cause) {
    let message = "Unprintable Worker exception";
    try {
        message = String(cause) || message;
        // Firefox can omit the error name and message from Error.stack.
        const stack = String(cause?.stack ?? "");
        if (stack) return stack.startsWith(message) ? stack : message + "\n" + stack;
    } catch {
        // A thrown value can have a failing toString or stack accessor.
        // The broker still needs a terminal reply to release the slot.
    }
    return message;
}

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
        try {
            let value, address;
            if (!runtime.cancellationRequested) {
                const result = await execute(task);
                address = shared(result);
                if (address === undefined) value = result;
            }
            if (pooled) {
                // Cloning a graph can invoke getters that acquire locks. Run
                // those before checking a reusable Worker's balance. Scalars
                // and typed views can go straight to the port's single clone.
                if (value !== null && typeof value === "object" && !ArrayBuffer.isView(value))
                    value = structuredClone(value);
                balanced();
            }
            // A failed post is a job failure. Join cannot observe completion
            // until the broker has received this message and retired the Worker.
            const status = runtime.cancellationRequested ? 5 : 3;
            port.postMessage({ handleId, status, value, address, job: pooled });
        } catch (cause) {
            const status = interrupted(cause) ? 5 : 4;
            port.postMessage({ handleId, status, error: describeFailure(cause), job: pooled });
        }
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
