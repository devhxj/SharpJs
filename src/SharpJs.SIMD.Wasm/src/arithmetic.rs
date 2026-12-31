//! 连续浮点数组的逐元素运算。每次先取完当前向量的全部输入再写回，
//! 允许与任意输入同起点的原地写入。尾部逐元素处理，不要求补齐缓冲区。

use core::arch::wasm32::*;

// 原始指针允许 dst 与输入指向同一位置。构造 &mut 和共享切片会破坏该约定。
macro_rules! binary {
    ($name:ident, $t:ty, $lanes:expr, $op:ident, $scalar:tt) => {
        /// # Safety
        /// x 和 y 各有 n 个可读元素，dst 有 n 个可写元素。均按元素对齐。
        /// dst 与每个输入必须同起点或完全分离。
        #[unsafe(no_mangle)]
        pub unsafe extern "C" fn $name(dst: *mut $t, x: *const $t, y: *const $t, n: usize) {
            let mut i = 0;
            unsafe {
                while n - i >= $lanes {
                    let a = v128_load(x.add(i).cast());
                    let b = v128_load(y.add(i).cast());
                    v128_store(dst.add(i).cast(), $op(a, b));
                    i += $lanes;
                }
                while i < n {
                    *dst.add(i) = *x.add(i) $scalar *y.add(i);
                    i += 1;
                }
            }
        }
    };
}

binary!(add_f32, f32, 4, f32x4_add, +);
binary!(sub_f32, f32, 4, f32x4_sub, -);
binary!(mul_f32, f32, 4, f32x4_mul, *);
binary!(div_f32, f32, 4, f32x4_div, /);
binary!(add_f64, f64, 2, f64x2_add, +);
binary!(sub_f64, f64, 2, f64x2_sub, -);
binary!(mul_f64, f64, 2, f64x2_mul, *);
binary!(div_f64, f64, 2, f64x2_div, /);

macro_rules! scale {
    ($name:ident, $t:ty, $lanes:expr, $splat:ident, $mul:ident) => {
        /// # Safety
        /// x 有 n 个可读元素，dst 有 n 个可写元素。均按元素对齐，
        /// 两段必须同起点或完全分离。
        #[unsafe(no_mangle)]
        pub unsafe extern "C" fn $name(dst: *mut $t, x: *const $t, factor: $t, n: usize) {
            let mut i = 0;
            let k = $splat(factor);
            unsafe {
                while n - i >= $lanes {
                    let a = v128_load(x.add(i).cast());
                    v128_store(dst.add(i).cast(), $mul(a, k));
                    i += $lanes;
                }
                while i < n {
                    *dst.add(i) = *x.add(i) * factor;
                    i += 1;
                }
            }
        }
    };
}

scale!(scale_f32, f32, 4, f32x4_splat, f32x4_mul);
scale!(scale_f64, f64, 2, f64x2_splat, f64x2_mul);
