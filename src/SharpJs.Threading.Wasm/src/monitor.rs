//! The owner serializes depth changes and condition-queue operations. Signal
//! before unlock is safe: a woken waiter must reacquire the full recursion
//! depth. A notification is never saved for a future waiter.
use crate::thread::{self, MAIN, SLOTS};
use crate::{CANCELLED, Deadline, INVALID, LIMIT, NOT_OWNER, WOULD_BLOCK, caller, notify};
use core::sync::atomic::{AtomicI32, AtomicU64, Ordering::SeqCst};

struct Monitor {
    owner: AtomicI32,
    depth: AtomicI32,
}

// Public slots and object identities have disjoint address spaces. Object
// offsets never change within an arena. Claiming the same empty bucket with
// CAS makes concurrent first acquisitions resolve to exactly one monitor.
const EXPLICIT: usize = 256;
const OBJECTS: usize = 4096;
static KEYS: [AtomicI32; OBJECTS] = [const { AtomicI32::new(0) }; OBJECTS];
static LOCKS: [Monitor; EXPLICIT + OBJECTS] = [const {
    Monitor {
        owner: AtomicI32::new(0),
        depth: AtomicI32::new(0),
    }
}; EXPLICIT + OBJECTS];
static TICKET: AtomicU64 = AtomicU64::new(0);

#[unsafe(no_mangle)]
pub extern "C" fn monitor_capacity() -> usize {
    LOCKS.len()
}

#[unsafe(no_mangle)]
pub extern "C" fn monitor_slots() -> usize {
    EXPLICIT
}

#[unsafe(no_mangle)]
pub extern "C" fn monitor_for_object(key: i32) -> i32 {
    if key <= 0 {
        return INVALID;
    }
    loop {
        let mut vacant = None;
        for step in 0..OBJECTS {
            let index = (key as usize + step) % OBJECTS;
            let old = KEYS[index].load(SeqCst);
            if old == key {
                return (EXPLICIT + index) as i32;
            }
            if old <= 0 {
                // A removed entry can precede a live, colliding key. Only an
                // unused bucket lets us stop looking for the original slot.
                vacant.get_or_insert((index, old));
                if old == 0 {
                    break;
                }
            }
        }
        let Some((index, old)) = vacant else {
            return LIMIT;
        };
        if KEYS[index]
            .compare_exchange(old, key, SeqCst, SeqCst)
            .is_ok()
        {
            return (EXPLICIT + index) as i32;
        }
    }
}

#[unsafe(no_mangle)]
pub extern "C" fn monitor_key(index: usize) -> i32 {
    if caller() != MAIN || !(EXPLICIT..LOCKS.len()).contains(&index) {
        return INVALID;
    }
    KEYS[index - EXPLICIT].load(SeqCst).max(0)
}

/// Only the broker can prove a key unreachable, after retiring every Worker.
/// A surviving key must keep its slot even when its probe chain is shortened.
#[unsafe(no_mangle)]
pub extern "C" fn monitor_collect(index: usize) -> i32 {
    if monitor_key(index) <= 0 || !thread::idle() {
        return INVALID;
    }
    unlock(&LOCKS[index]);
    KEYS[index - EXPLICIT].store(-1, SeqCst);
    1
}

/// A pool thread keeps its handle across jobs. Never pass a previous job's
/// lock ownership to the next callback. The host retires an unbalanced Worker.
#[unsafe(no_mangle)]
pub extern "C" fn monitor_end_job() -> i32 {
    let id = caller();
    if id == MAIN {
        return INVALID;
    }
    if abandon(id) { NOT_OWNER } else { 1 }
}

fn unlock(lock: &Monitor) {
    lock.depth.store(0, SeqCst);
    lock.owner.store(0, SeqCst);
    notify(&lock.owner, 1);
}

fn acquire(lock: &Monitor, id: i32, timeout_ms: i32, depth: i32) -> i32 {
    let deadline = Deadline::after(timeout_ms);
    loop {
        let owner = match lock.owner.compare_exchange(0, id, SeqCst, SeqCst) {
            Ok(_) => {
                lock.depth.store(depth, SeqCst);
                return 1;
            }
            Err(owner) => owner,
        };
        if owner == id {
            if lock.depth.load(SeqCst) == i32::MAX {
                return LIMIT;
            }
            lock.depth.fetch_add(1, SeqCst);
            return 1;
        }
        if timeout_ms == 0 {
            return 0;
        }
        if id == MAIN {
            return WOULD_BLOCK;
        }
        if !deadline.sleep(&lock.owner, owner) {
            return 0;
        }
    }
}

#[unsafe(no_mangle)]
pub extern "C" fn monitor_enter(index: usize, timeout_ms: i32) -> i32 {
    let Some(lock) = LOCKS.get(index) else {
        return INVALID;
    };
    if timeout_ms < -1 {
        return INVALID;
    }
    acquire(lock, caller(), timeout_ms, 1)
}

#[unsafe(no_mangle)]
pub extern "C" fn monitor_is_entered(index: usize) -> i32 {
    let Some(lock) = LOCKS.get(index) else {
        return INVALID;
    };
    (lock.owner.load(SeqCst) == caller()) as i32
}

#[unsafe(no_mangle)]
pub extern "C" fn monitor_exit(index: usize) -> i32 {
    let Some(lock) = LOCKS.get(index) else {
        return INVALID;
    };
    if lock.owner.load(SeqCst) != caller() {
        return NOT_OWNER;
    }
    if lock.depth.load(SeqCst) > 1 {
        lock.depth.fetch_sub(1, SeqCst);
    } else {
        unlock(lock);
    }
    1
}

#[unsafe(no_mangle)]
pub extern "C" fn monitor_wait(index: usize, timeout_ms: i32) -> i32 {
    let Some(lock) = LOCKS.get(index) else {
        return INVALID;
    };
    if timeout_ms < -1 {
        return INVALID;
    }
    let id = caller();
    if lock.owner.load(SeqCst) != id {
        return NOT_OWNER;
    }
    // A zero timeout also requires reacquisition, which may block.
    if id == MAIN {
        return WOULD_BLOCK;
    }
    let worker = thread::slot(id);
    let deadline = Deadline::after(timeout_ms);
    let depth = lock.depth.load(SeqCst);
    worker.monitor.store(index as i32, SeqCst);
    worker.ticket.store(TICKET.fetch_add(1, SeqCst), SeqCst);
    worker.waiting.store(id, SeqCst);
    if thread::cancellation_requested() {
        worker.waiting.store(CANCELLED, SeqCst);
    }
    unlock(lock);
    while worker.waiting.load(SeqCst) == id {
        if !deadline.sleep(&worker.waiting, id) {
            // The pulse may have won between timeout and this comparison.
            let _ = worker.waiting.compare_exchange(id, 0, SeqCst, SeqCst);
            break;
        }
    }
    let result = worker.waiting.swap(0, SeqCst);
    acquire(lock, id, -1, depth);
    result
}

#[unsafe(no_mangle)]
pub extern "C" fn monitor_pulse(index: usize, all: bool) -> i32 {
    let Some(lock) = LOCKS.get(index) else {
        return INVALID;
    };
    if lock.owner.load(SeqCst) != caller() {
        return NOT_OWNER;
    }
    // One slot per Worker bounds the scan. The oldest registered waiter wins,
    // even if a different Worker actually entered memory.atomic.wait32 first.
    let mut count = 0;
    loop {
        let next = SLOTS
            .iter()
            .filter_map(|worker| {
                let id = worker.waiting.load(SeqCst);
                if id > MAIN && worker.monitor.load(SeqCst) == index as i32 {
                    Some((worker, id, worker.ticket.load(SeqCst)))
                } else {
                    None
                }
            })
            .min_by_key(|entry| entry.2);
        let Some((worker, id, _)) = next else { break };
        if worker
            .waiting
            .compare_exchange(id, 1, SeqCst, SeqCst)
            .is_ok()
        {
            notify(&worker.waiting, 1);
            count += 1;
            if !all {
                break;
            }
        }
    }
    count
}

/// A failed Worker must not leave all surviving Workers blocked indefinitely.
pub fn abandon(id: i32) -> bool {
    let mut held = false;
    for lock in &LOCKS {
        if lock.owner.load(SeqCst) == id {
            held = true;
            unlock(lock);
        }
    }
    held
}
