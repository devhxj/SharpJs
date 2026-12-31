//! 计时对照。计算 x + (y - x) * factor，三个步骤分别舍入。
//! 此表达式只供基准使用，未绑定到 TensorPrimitives.Lerp。

use core::arch::wasm32::*;

/// # Safety
/// x 和 y 各有 n 个可读元素，dst 有 n 个可写元素。均按元素对齐。
/// dst 与每个输入必须同起点或完全分离。
#[unsafe(no_mangle)]
pub unsafe extern "C" fn mix_f32(
    dst: *mut f32,
    x: *const f32,
    y: *const f32,
    factor: f32,
    n: usize,
) {
    let mut i = 0;
    let k = f32x4_splat(factor);
    unsafe {
        while n - i >= 4 {
            let a = v128_load(x.add(i).cast());
            let b = v128_load(y.add(i).cast());
            let value = f32x4_add(a, f32x4_mul(f32x4_sub(b, a), k));
            v128_store(dst.add(i).cast(), value);
            i += 4;
        }
        while i < n {
            let a = *x.add(i);
            *dst.add(i) = a + (*y.add(i) - a) * factor;
            i += 1;
        }
    }
}
