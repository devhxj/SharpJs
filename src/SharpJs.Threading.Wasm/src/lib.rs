//! SharpJs threading ABI 1. All shared state lives in zero-initialized atomic
//! storage. There is no allocator. Each Worker instantiates the same module
//! with a different thread identity and its own reserved stack.
#![no_std]
#![feature(stdarch_wasm_atomic_wait)]

mod atomic;
mod monitor;
mod thread;

use core::arch::wasm32::{memory_atomic_notify, memory_atomic_wait32, memory_atomic_wait64};
use core::sync::atomic::{AtomicI32, AtomicI64};

const INVALID: i32 = -1;
const WOULD_BLOCK: i32 = -2;
const NOT_OWNER: i32 = -3;
const CANCELLED: i32 = -4;
const LIMIT: i32 = -5;

#[panic_handler]
fn panic(_: &core::panic::PanicInfo) -> ! {
    core::arch::wasm32::unreachable()
}

#[link(wasm_import_module = "env")]
unsafe extern "C" {
    fn thread_id() -> i32;
    fn now_ms() -> f64;
}

fn caller() -> i32 {
    // SAFETY: the host captures an immutable positive ID in each instance.
    unsafe { thread_id() }
}

#[unsafe(no_mangle)]
pub extern "C" fn abi_version() -> i32 {
    1
}

struct Deadline(f64);

impl Deadline {
    fn after(ms: i32) -> Self {
        // SAFETY: now_ms is performance.now in this instance's realm.
        Self(if ms < 0 {
            -1.0
        } else {
            (unsafe { now_ms() }) + f64::from(ms)
        })
    }

    fn remaining(&self) -> Option<i64> {
        if self.0 < 0.0 {
            return Some(-1);
        }
        // Recompute after each notification, including spurious wakeups.
        let remaining = self.0 - unsafe { now_ms() };
        (remaining > 0.0).then_some((remaining * 1_000_000.0) as i64)
    }

    fn sleep(&self, word: &AtomicI32, expected: i32) -> bool {
        // SAFETY: all wait addresses are naturally aligned, static atomic
        // cells in the imported shared memory. The host thread never sleeps.
        self.remaining().is_some_and(|nanos| unsafe {
            memory_atomic_wait32(word.as_ptr(), expected, nanos) != 2
        })
    }

    fn join(&self, state: &AtomicI64, expected: i64) -> bool {
        // SAFETY: each slot owns a single aligned 64-bit state. Waiting on
        // the entire value prevents a missed exit between load and sleep.
        self.remaining().is_some_and(|nanos| unsafe {
            memory_atomic_wait64(state.as_ptr(), expected, nanos) != 2
        })
    }
}

fn notify_joiners(state: &AtomicI64) {
    // SAFETY: memory.atomic.notify identifies a queue by address for both
    // wait widths. It never reads the state through the narrower pointer.
    unsafe { memory_atomic_notify(state.as_ptr().cast(), u32::MAX) };
}

fn notify(word: &AtomicI32, count: u32) {
    // SAFETY: the address satisfies the same invariant as Deadline::sleep.
    unsafe { memory_atomic_notify(word.as_ptr(), count) };
}
