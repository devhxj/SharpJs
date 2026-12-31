import { attach } from "./host.mjs";

async function execute({ module, memory, handleId, id, entry, argument, port }) {
    // On Node, a Worker may exit before the parent receives its last port
    // message. Keep the channel live until the host terminates the Worker.
    port.ref?.();
    const { runtime, begin, interrupted } = attach(module, memory, handleId, id, null, port);
    runtime.install();
    let status = 3;
    let value, error;
    try {
        if (!begin()) status = 5;
        else {
            const exports = await runtime.load(entry.href);
            if (runtime.cancellationRequested) status = 5;
            else {
                // Report uncloneable results as Worker failures before joiners
                // can observe a successful terminal state.
                const result = await exports[entry.name](argument);
                if (result !== undefined) value = structuredClone(result);
                if (runtime.cancellationRequested) status = 5;
            }
        }
    } catch (cause) {
        status = interrupted(cause) ? 5 : 4;
        // Firefox omits the error name and message from Error.stack.
        const message = String(cause);
        const stack = String(cause?.stack ?? "");
        error = stack.startsWith(message) ? stack : message + "\n" + stack;
    }
    // The broker owns descendants. Waiting for them here can deadlock a
    // child waiting for an abandoned monitor or for this thread to finish.
    port.postMessage({ handleId, status, value, error });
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
