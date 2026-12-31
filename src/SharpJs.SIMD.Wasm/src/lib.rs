//! 无宿主导入和分配器的批量运算。地址为当前实例线性内存中的字节偏移，
//! 长度为元素数。调用方使用 __heap_base 以上的工作区，函数不保留指针。
//! 所有 v128 值均留在模块内部。
#![no_std]

#[cfg(not(all(target_arch = "wasm32", target_feature = "simd128")))]
compile_error!(
    "Build SharpJs.SIMD.Wasm from its Cargo project directory with wasm32 and +simd128."
);

mod arithmetic;
#[cfg(feature = "measure")]
mod measure;

#[panic_handler]
fn panic(_: &core::panic::PanicInfo) -> ! {
    core::arch::wasm32::unreachable()
}
