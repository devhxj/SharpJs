# 验证目录

布局按 [GOAL §10](../GOAL.md)：

```
tests/
  corpus/          # Jazor 现有测试集（三方差分语料）
  differential/    # 三方管线
  fuzz/            # 子集生成器
  conformance/
    il-reader/  module-graph/  loud-failure/  dts-consistency/  tla-cycle/
  bindings/        # 逐 API 差分
```

目前只有 [`conformance/il-reader/`](conformance/il-reader/README.md) 有内容，其余目录由[计划 00](../plan/00-verification-baseline.md)建立。`bin/` 与 `obj/` 已忽略。
