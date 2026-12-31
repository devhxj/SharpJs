// The host owns scheduling. A queued item occupies no thread slot and has
// no stack. A running Worker retains its ABI handle, module graph and managed
// thread identity until retirement, even across many different delegates.
export function createPool(size, open, result) {
    const queue = [];
    const threads = new Set();
    const failures = [];
    const waiters = [];
    let active = 0, completed = 0, created = 0, shuttingDown = false;
    let compensation;
    const availableThreads = () => [...threads].filter(thread => !thread.closing);

    function settle(item, response) {
        item.finished = true;
        item.worker = null;
        ++completed;
        try { item.resolve(result(response)); }
        catch (error) {
            if (item.managed) failures.push(error);
            item.reject(error);
        }
    }

    function notify() {
        if (active || queue.length) return;
        for (const resolve of waiters.splice(0)) resolve();
    }

    function retire(thread, response) {
        if (!thread.closing) {
            thread.closing = true;
            thread.host.stop(response);
        }
        return thread.closed;
    }

    function create() {
        let close;
        const thread = { closed: new Promise(resolve => { close = resolve; }) };
        thread.host = open(response => {
            const item = thread.item;
            if (!item || thread.closing) return;
            thread.item = null;
            thread.blocked = false;
            --active;
            if (item.canceled && response.status === 3) response.status = 5;
            // A nearby completion may already have requested retirement.
            if (response.status !== 3 || availableThreads().length > size) retire(thread, response);
            settle(item, response);
            pump();
        }, blocked => {
            thread.blocked = blocked;
            if (blocked) pump();
        }, response => {
            threads.delete(thread);
            if (thread.item) {
                --active;
                settle(thread.item, response);
            }
            close();
            pump();
        });
        threads.add(thread);
        ++created;
        return thread;
    }

    function pump(compensate = false) {
        while (!shuttingDown && queue.length) {
            const item = queue[0];
            // Prefer the submitter when idle. Keep FIFO order even under a
            // stream of recursive preferLocal requests from the same Worker.
            const available = availableThreads();
            let thread = available.find(t => !t.item && t.host.id === item.preferred)
                ?? available.find(t => !t.item);
            if (!thread) {
                // A pool callback can synchronously wait for a queued child.
                // Let an extra Worker make progress while all consumers sleep.
                if (threads.size > available.length) break;
                if (available.length >= size) {
                    if (!available.every(t => t.blocked)) break;
                    // A short critical section should not spawn a Worker. Only
                    // compensate if every consumer is still blocked next turn.
                    if (!compensate) {
                        compensation ??= setTimeout(() => {
                            compensation = undefined;
                            pump(true);
                        }, 10);
                        break;
                    }
                }
                try { thread = create(); }
                catch (error) {
                    if (available.length && !available.every(t => t.blocked)) break;
                    queue.shift();
                    settle(item, { status: 4, error: String(error) });
                    continue;
                }
            }
            queue.shift();
            ++active;
            thread.item = item;
            item.worker = thread;
            try { thread.host.send(item.request); }
            catch (error) {
                // The exit handler releases the slot and settles this job once.
                thread.closing = true;
                thread.host.fail(error);
            }
        }
        notify();
    }

    function submit(request, preferred, managed = false) {
        if (shuttingDown) throw new Error("Thread pool is closed");
        const item = { request, preferred, managed };
        const done = new Promise((resolve, reject) => { item.resolve = resolve; item.reject = reject; });
        // QueueUserWorkItem is fire-and-forget. Report its uncaught errors at
        // drain instead of turning them into unhandled Promise rejections.
        done.catch(() => {});
        queue.push(item);
        pump();
        return Object.freeze({
            done,
            cancel() {
                if (item.finished || item.canceled) return false;
                item.canceled = true;
                if (item.worker) return item.worker.host.cancel();
                queue.splice(queue.indexOf(item), 1);
                settle(item, { status: 5 });
                notify();
                return true;
            }
        });
    }

    async function waitForIdle() {
        // A faulted or surplus Worker can still own locks and an ABI slot
        // after it has reported its last result. Its exit calls pump again.
        while (active || queue.length || [...threads].some(thread => thread.closing))
            await new Promise(resolve => waiters.push(resolve));
    }

    function reportFailures() {
        if (failures.length) throw new AggregateError(failures.splice(0), "Unhandled ThreadPool callback failure");
    }

    return {
        submit, waitForIdle, reportFailures,
        trim: () => Promise.all([...threads].map(thread => retire(thread))),
        get busy() { return active !== 0 || queue.length !== 0; },
        get stats() { return { created, threads: threads.size, active, pending: queue.length, completed }; },
        async shutdown() {
            shuttingDown = true;
            clearTimeout(compensation);
            await Promise.all([...threads].map(thread => retire(thread)));
            reportFailures();
        }
    };
}
