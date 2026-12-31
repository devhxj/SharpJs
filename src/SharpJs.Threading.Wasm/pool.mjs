// The host owns scheduling. A queued item occupies no thread slot and has
// no stack. A running Worker retains its ABI handle, module graph and managed
// thread identity until retirement, even across many different delegates.
export function createPool(size, open, result) {
    const threads = new Set();
    const failures = [];
    const waiters = [];
    let active = 0, completed = 0, created = 0, shuttingDown = false;
    let first, last, compensation;
    let pending = 0, retiring = 0;

    // A handle already points to its job. Link the pending jobs directly so
    // canceling one or removing the head never shifts the rest of a burst.
    function remove(item) {
        if (item.previous) item.previous.next = item.next;
        else first = item.next;
        if (item.next) item.next.previous = item.previous;
        else last = item.previous;
        item.previous = item.next = null;
        --pending;
    }

    function settle(item, response) {
        item.finished = true;
        item.worker = null;
        item.request = null;
        ++completed;
        try {
            const value = result(response);
            item.resolve?.(value);
        }
        catch (error) {
            if (item.reject) item.reject(error);
            else failures.push(error);
        }
    }

    function notify() {
        if (active || first || retiring || !waiters.length) return;
        for (const resolve of waiters.splice(0)) resolve();
    }

    function retire(thread, response) {
        if (!thread.closing) {
            thread.closing = true;
            ++retiring;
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
            thread.blocked = false;
            if (item.canceled && response.status === 3) response.status = 5;
            if (response.status !== 3 || threads.size - retiring > size) {
                // Keep the job active until the broker has actually released
                // locks and the ABI slot. The caller may retry as soon as
                // done rejects, before a separate drain() has run.
                retire(thread, response);
                return;
            }
            thread.item = null;
            --active;
            settle(item, response);
            pump();
        }, blocked => {
            thread.blocked = blocked;
            if (blocked) pump();
        }, response => {
            threads.delete(thread);
            if (thread.closing) --retiring;
            if (thread.item) {
                --active;
                settle(thread.item, response);
                thread.item = null;
            }
            close();
            pump();
        });
        threads.add(thread);
        ++created;
        return thread;
    }

    function pump(compensate = false) {
        while (!shuttingDown && first) {
            const item = first;
            // Prefer the submitter when idle. Keep FIFO order even under a
            // stream of recursive preferLocal requests from the same Worker.
            let thread, allBlocked = true;
            for (const candidate of threads) {
                if (candidate.closing) continue;
                if (!candidate.blocked) allBlocked = false;
                if (candidate.item) continue;
                thread ??= candidate;
                if (item.preferred == null || candidate.host.id === item.preferred) {
                    thread = candidate;
                    break;
                }
            }
            if (!thread) {
                // A pool callback can synchronously wait for a queued child.
                // Let an extra Worker make progress while all consumers sleep.
                if (retiring) break;
                if (threads.size >= size) {
                    if (!allBlocked) break;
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
                    if (threads.size && !allBlocked) break;
                    remove(item);
                    settle(item, { status: 4, error: String(error) });
                    continue;
                }
            }
            remove(item);
            ++active;
            thread.item = item;
            item.worker = thread;
            try { thread.host.send(item.request); }
            catch (error) {
                // The exit handler releases the slot and settles this job once.
                thread.closing = true;
                ++retiring;
                thread.host.fail(error);
            }
        }
        notify();
    }

    function submit(request, preferred, managed = false) {
        if (shuttingDown) throw new Error("Thread pool is closed");
        const item = { request, preferred, previous: last, next: null };
        // QueueUserWorkItem returns a bool. Only JS handles need a Promise.
        // Uncaught managed errors stay observable through drain().
        let done;
        if (!managed) {
            done = new Promise((resolve, reject) => { item.resolve = resolve; item.reject = reject; });
            done.catch(() => {});
        }
        if (last) last.next = item;
        else first = item;
        last = item;
        ++pending;
        // Once a job is waiting, all usable Workers are occupied. Their
        // completion, blocking or exit will restart dispatch for the queue.
        if (first === item) pump();
        if (managed) return;
        return Object.freeze({
            done,
            cancel() {
                if (item.finished || item.canceled) return false;
                if (item.worker) {
                    item.canceled = item.worker.host.cancel();
                    return item.canceled;
                }
                remove(item);
                settle(item, { status: 5 });
                notify();
                return true;
            }
        });
    }

    async function waitForIdle() {
        // A faulted or surplus Worker can still own locks and an ABI slot
        // after it has reported its last result. Its exit calls pump again.
        while (active || first || retiring)
            await new Promise(resolve => waiters.push(resolve));
    }

    function reportFailures() {
        if (failures.length) throw new AggregateError(failures.splice(0), "Unhandled ThreadPool callback failure");
    }

    return {
        submit, waitForIdle, reportFailures,
        trim: () => Promise.all([...threads].map(thread => retire(thread))),
        get busy() { return active !== 0 || pending !== 0; },
        get stats() { return { created, threads: threads.size, active, pending, completed }; },
        async shutdown() {
            shuttingDown = true;
            clearTimeout(compensation);
            await Promise.all([...threads].map(thread => retire(thread)));
            reportFailures();
        }
    };
}
