//! The ABI takes word indices, never arbitrary byte pointers into the runtime.
use core::sync::atomic::{AtomicI32, Ordering::SeqCst};

static WORDS: [AtomicI32; 1024] = [const { AtomicI32::new(0) }; 1024];

#[unsafe(no_mangle)]
pub extern "C" fn words_offset() -> usize {
    WORDS.as_ptr() as usize
}

#[unsafe(no_mangle)]
pub extern "C" fn words_len() -> usize {
    WORDS.len()
}

#[unsafe(no_mangle)]
pub extern "C" fn atomic_load(index: usize) -> i32 {
    WORDS[index].load(SeqCst)
}

/// CompareExchange and Exchange return the old value, Add returns the new one.
#[unsafe(no_mangle)]
pub extern "C" fn atomic_compare_exchange(index: usize, value: i32, expected: i32) -> i32 {
    WORDS[index]
        .compare_exchange(expected, value, SeqCst, SeqCst)
        .unwrap_or_else(|old| old)
}

#[unsafe(no_mangle)]
pub extern "C" fn atomic_exchange(index: usize, value: i32) -> i32 {
    WORDS[index].swap(value, SeqCst)
}

#[unsafe(no_mangle)]
pub extern "C" fn atomic_add(index: usize, delta: i32) -> i32 {
    WORDS[index].fetch_add(delta, SeqCst).wrapping_add(delta)
}
