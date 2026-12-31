//! A slot is reused only after the host has observed completion. A positive
//! generation in the state word prevents a stale handle from joining or
//! cancelling the next occupant of the slot.
use crate::{
    CANCELLED, Deadline, INVALID, LIMIT, WOULD_BLOCK, caller, monitor, notify, notify_joiners,
};
use core::sync::atomic::{AtomicI32, AtomicI64, AtomicU64, Ordering::SeqCst};

pub const MAIN: i32 = 1;
const CAPACITY: usize = 64;
const STARTING: i32 = 1;
const RUNNING: i32 = 2;
const FINISHED: i32 = 3;
const FAULTED: i32 = 4;
const ABORTED: i32 = 5;
const CANCEL: i64 = 8;
const ID_SHIFT: u32 = 4;
const MAX_ID: i32 = i32::MAX >> ID_SHIFT;

pub struct Slot {
    // Publish the parent, generation and phase in *one* CAS. The broker
    // must still find a reservation if its creator stops inside thread_create.
    state: AtomicI64,
    // A Worker can wait on only one condition at a time. The monitor owner
    // serializes registration and pulse. Timeout/cancellation race via CAS.
    pub waiting: AtomicI32,
    pub monitor: AtomicI32,
    pub ticket: AtomicU64,
    // Count distinct locks, not recursive entries. Only the running Worker
    // uses this fast path. Forced exit still checks every owner in the table.
    pub held: AtomicI32,
}

pub static SLOTS: [Slot; CAPACITY] = [const {
    Slot {
        state: AtomicI64::new(0),
        waiting: AtomicI32::new(0),
        monitor: AtomicI32::new(0),
        ticket: AtomicU64::new(0),
        held: AtomicI32::new(0),
    }
}; CAPACITY];
static NEXT: AtomicI32 = AtomicI32::new(0);
static IDENTITIES: AtomicI32 = AtomicI32::new(0);

/// Thread.ManagedThreadId is observable before Start. A dormant Thread
/// reserves an identity only, never a Worker slot or stack.
#[unsafe(no_mangle)]
pub extern "C" fn thread_identity() -> i32 {
    match IDENTITIES.try_update(SeqCst, SeqCst, |n| (n < i32::MAX - 1).then_some(n + 1)) {
        Ok(n) => n + 2,
        Err(_) => LIMIT,
    }
}

pub fn slot(id: i32) -> &'static Slot {
    &SLOTS[id as usize % CAPACITY]
}

/// The broker removes the previous occupant's wait bit before reusing a slot.
pub fn slot_bit(id: i32) -> u64 {
    const { assert!(CAPACITY <= u64::BITS as usize) };
    1 << (id as usize % CAPACITY)
}

pub fn running(id: i32) -> bool {
    let state = slot(id).state.load(SeqCst);
    id > MAIN && handle(state) == id && phase(state) == RUNNING
}

fn phase(state: i64) -> i32 {
    (state & (CANCEL - 1)) as i32
}

pub fn idle() -> bool {
    SLOTS.iter().all(|slot| phase(slot.state.load(SeqCst)) == 0)
}

fn handle(state: i64) -> i32 {
    (state as i32) >> ID_SHIFT
}

fn parent(state: i64) -> i32 {
    (state >> 32) as i32
}

fn encode(parent: i32, id: i32, phase: i32) -> i64 {
    (i64::from(parent) << 32) | i64::from((id << ID_SHIFT) | phase)
}

fn owns(state: i64) -> bool {
    let current = caller();
    current == MAIN || parent(state) == current
}

#[unsafe(no_mangle)]
pub extern "C" fn thread_capacity() -> usize {
    CAPACITY
}

#[unsafe(no_mangle)]
pub extern "C" fn thread_create() -> i32 {
    // Rotate the starting slot and scan locally. A second creator
    // advancing NEXT must not cause this scan to skip every other free slot.
    let first = NEXT.fetch_add(1, SeqCst) as usize;
    for offset in 0..CAPACITY {
        let index = (first + offset) % CAPACITY;
        let worker = &SLOTS[index];
        let previous = worker.state.load(SeqCst);
        if phase(previous) != 0 {
            continue;
        }
        let id = if previous == 0 {
            (index + CAPACITY) as i32
        } else {
            handle(previous) + CAPACITY as i32
        };
        if id > MAX_ID {
            continue;
        }
        let state = encode(caller(), id, STARTING);
        if worker
            .state
            .compare_exchange(previous, state, SeqCst, SeqCst)
            .is_ok()
        {
            return id;
        }
    }
    LIMIT
}

/// The broker can find a reservation even if its creator died between
/// thread_create and sending the spawn request. Read only after it stopped.
#[unsafe(no_mangle)]
pub extern "C" fn thread_child(owner: i32, index: usize) -> i32 {
    let Some(worker) = SLOTS.get(index) else {
        return INVALID;
    };
    let state = worker.state.load(SeqCst);
    if owner <= MAIN || caller() != MAIN {
        INVALID
    } else if phase(state) != 0 && parent(state) == owner {
        handle(state)
    } else {
        0
    }
}

#[unsafe(no_mangle)]
pub extern "C" fn thread_start() -> i32 {
    let id = caller();
    if !(2..=MAX_ID).contains(&id) {
        return INVALID;
    }
    let owner = parent(slot(id).state.load(SeqCst));
    let start = encode(owner, id, STARTING);
    let running = encode(owner, id, RUNNING);
    match slot(id)
        .state
        .compare_exchange(start, running, SeqCst, SeqCst)
    {
        Ok(_) => 1,
        Err(value) if value == (start | CANCEL) => CANCELLED,
        _ => INVALID,
    }
}

#[unsafe(no_mangle)]
pub extern "C" fn thread_state(id: i32) -> i32 {
    let value = slot(id).state.load(SeqCst);
    if id <= MAIN || handle(value) != id || phase(value) == 0 || !owns(value) {
        INVALID
    } else {
        phase(value)
    }
}

#[unsafe(no_mangle)]
pub extern "C" fn cancellation_requested() -> bool {
    let id = caller();
    let value = slot(id).state.load(SeqCst);
    handle(value) == id && value & CANCEL != 0
}

#[unsafe(no_mangle)]
pub extern "C" fn thread_cancel(id: i32) -> i32 {
    if id <= MAIN {
        return INVALID;
    }
    let worker = slot(id);
    let mut value = worker.state.load(SeqCst);
    loop {
        if handle(value) != id || phase(value) == 0 || !owns(value) {
            return INVALID;
        }
        if phase(value) >= FINISHED || value & CANCEL != 0 {
            return 0;
        }
        match worker
            .state
            .compare_exchange(value, value | CANCEL, SeqCst, SeqCst)
        {
            Ok(_) => break,
            Err(actual) => value = actual,
        }
    }
    if worker
        .waiting
        .compare_exchange(id, CANCELLED, SeqCst, SeqCst)
        .is_ok()
    {
        notify(&worker.waiting, 1);
    }
    1
}

// The broker publishes exit after the Worker has stopped using its stack.
// A successful Join can therefore release the slot before a JS callback runs.
#[unsafe(no_mangle)]
pub extern "C" fn thread_exit(id: i32, status: i32) -> i32 {
    if id <= MAIN || !(FINISHED..=ABORTED).contains(&status) || caller() != MAIN {
        return INVALID;
    }
    let worker = slot(id);
    let mut value = worker.state.load(SeqCst);
    if handle(value) != id
        || !matches!(phase(value), STARTING | RUNNING)
        || (phase(value) == STARTING && status == FINISHED)
    {
        return INVALID;
    }
    let unbalanced = monitor::abandon(id);
    worker.waiting.store(0, SeqCst);
    loop {
        if handle(value) != id || !matches!(phase(value), STARTING | RUNNING) {
            return INVALID;
        }
        // Cancellation and completion race on the same state word. A request
        // acknowledged before successful exit must not be lost.
        let result = if unbalanced {
            FAULTED
        } else if value & CANCEL != 0 && status == FINISHED {
            ABORTED
        } else {
            status
        };
        match worker.state.compare_exchange(
            value,
            encode(parent(value), id, result),
            SeqCst,
            SeqCst,
        ) {
            Ok(_) => {
                notify_joiners(&worker.state);
                return result;
            }
            Err(actual) => value = actual,
        }
    }
}

#[unsafe(no_mangle)]
pub extern "C" fn thread_join(id: i32, timeout_ms: i32) -> i32 {
    if id <= MAIN || id == caller() || timeout_ms < -1 {
        return INVALID;
    }
    let deadline = Deadline::after(timeout_ms);
    let word = &slot(id).state;
    loop {
        let value = word.load(SeqCst);
        if handle(value) != id || phase(value) == 0 || !owns(value) {
            return INVALID;
        }
        if phase(value) >= FINISHED {
            return 1;
        }
        if timeout_ms == 0 {
            return 0;
        }
        if caller() == MAIN {
            return WOULD_BLOCK;
        }
        if !deadline.join(word, value) {
            return 0;
        }
    }
}

#[unsafe(no_mangle)]
pub extern "C" fn thread_release(id: i32) -> i32 {
    let word = &slot(id).state;
    let value = word.load(SeqCst);
    if id <= MAIN || handle(value) != id || phase(value) < FINISHED || !owns(value) {
        return INVALID;
    }
    // Retain the generation in a free slot so an old handle is never reused.
    if word
        .compare_exchange(value, encode(0, id, 0), SeqCst, SeqCst)
        .is_ok()
    {
        1
    } else {
        INVALID
    }
}
