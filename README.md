# Disguiser

Disguiser 是一个关于 C# 对象图语义与编译期内存释放的研究项目。该项目探索如何通过静态分析技术，在编译期确定对象图的可达性，从而实现安全自动的内存管理。

## 项目目标

本项目旨在解决 C# 中对象生命周期管理的核心问题：

1. **对象图分析**：从 C# 源码推导对象之间的引用关系
2. **编译期释放**：在编译期确定对象何时可以安全释放
3. **循环检测**：验证对象图中的循环是否有界
4. **异常处理**：正确处理异常情况下的清理逻辑

## 核心特性

- **基于 Roslyn 的静态分析**：利用 Microsoft Roslyn 编译器 API 进行深度代码分析
- **形式化验证**：使用 Lean 定理证明器进行数学验证
- **完整语法覆盖**：支持 C# 15 语言规范的全面分析
- **多种分析模式**：
  - 调用摘要分析（Call Summary）
  - 清理路径分析（Cleanup）
  - 异常过滤器分析（Filter）
  - 恢复路径分析（Resume）

## 项目结构

```
disguiser/
├── plan/                    # 研究计划文档
│   ├── 00-memory-model.md   # C# 对象图与编译期释放
│   ├── 01-dotnet-ecosystem.md
│   ├── 02-validation.md
│   ├── 03-points-to.md      # 从 C# 推导对象图
│   ├── 04-call-summaries.md # 调用摘要
│   ├── 05-cleanup.md        # 清理期间的对象图
│   ├── 06-exception-search.md
│   ├── 07-csharp15.md       # C# 15 验证基线
│   ├── 08-native-traces.md
│   ├── 09-rethrow.md        # 重新抛出异常
│   ├── 10-implicit-exceptions.md
│   ├── 11-resume.md         # 暂停帧恢复
│   └── checks/              # 验证代码
│       ├── GraphCases/      # 测试用例
│       ├── GraphProbe/      # 分析引擎
│       └── *.lean           # Lean 形式化证明
└── AGENTS.md                # 项目指南
├── GOAL.md                  # 项目目标
└── HANDOFF.md               # 工作交接文档
```

## 主要组件

### GraphProbe 分析引擎

位于 `plan/checks/GraphProbe/`，是项目的核心静态分析引擎：

- **Analysis.cs**: 主分析类，负责协调各模块
- **Heap.cs**: 堆内存模型，管理对象顶点
- **ControlFlow.cs**: 控制流分析，处理异常传播
- **CallSummary.cs**: 调用摘要构建与重放
- **ExceptionSearch.cs**: 异常搜索算法
- **Liveness.java**: 活跃性分析

### 测试用例

`plan/checks/GraphCases/` 包含丰富的测试场景：

- **GraphCases.cs**: 基本对象图测试
- **CycleCases.cs**: 循环引用检测
- **FilterCases.cs**: 异常过滤器测试
- **CleanupCases.cs**: 清理路径测试
- **RethrowCases.cs**: 异常重新抛出测试
- **ImplicitCases.cs**: 隐式异常测试
- **ResumeCases.cs**: 恢复路径测试
- **SummaryCases.cs**: 调用摘要测试

## 技术原理

### 对象图语义

项目建立了一套完整的对象图理论：

1. **顶点（Vertex）**：表示堆上的对象实例
2. **槽（Slot）**：表示局部变量或字段引用的位置
3. **引用（References）**：从槽到顶点的映射
4. **快照（Snapshot）**：程序某一点的对象图状态

### 安全不变量

- 编译期分析必须证明：所有可达对象在释放后都不再被访问
- 循环必须有明确的上界，防止无限增长
- 异常路径必须正确清理资源

## 使用说明

### 环境要求

- .NET 8.0 SDK 或更高版本
- Visual Studio 2022 或 VS Code（带 C# 扩展）
- Lean 4（用于形式化证明验证）

### 构建项目

```bash
cd plan/checks
dotnet build
```

### 运行测试

```bash
dotnet test
```

### 运行分析

```bash
cd plan/checks/GraphProbe
dotnet run --project GraphProbe.csproj
```

## 相关文档

- [项目目标详细说明](./GOAL.md)
- [工作交接文档](./HANDOFF.md)
- [研究计划索引](./plan/README.md)

## 许可证

本项目为研究性质，代码遵循 MIT 许可证。