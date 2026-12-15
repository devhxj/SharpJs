# Disguiser

Disguiser is a research project concerning C# object graph semantics and compile-time memory release. This project explores how to determine the reachability of object graphs through static analysis techniques at compile time, thereby achieving safe and automatic memory management.

## Project Goals

This project aims to solve the core problem of object lifecycle management in C#:

1. **Object Graph Analysis**: Derive reference relationships between objects from C# source code
2. **Compile-time Release**: Determine when objects can be safely released at compile time
3. **Cycle Detection**: Verify whether cycles within the object graph are bounded
4. **Exception Handling**: Correctly handle cleanup logic under exceptional conditions

## Core Features

- **Roslyn-based Static Analysis**: Leverage Microsoft Roslyn Compiler API for deep code analysis
- **Formal Verification**: Utilize Lean theorem prover for mathematical verification
- **Complete Syntax Coverage**: Support comprehensive analysis of the C# 15 language specification
- **Multiple Analysis Modes**:
  - Call Summary Analysis
  - Cleanup Path Analysis
  - Exception Filter Analysis
  - Resume Path Analysis

## Project Structure

```
disguiser/
├── plan/                    # Research Plan Documents
│   ├── 00-memory-model.md   # C# Object Graphs and Compile-time Release
│   ├── 01-dotnet-ecosystem.md
│   ├── 02-validation.md
│   ├── 03-points-to.md      # Deriving Object Graphs from C#
│   ├── 04-call-summaries.md # Call Summaries
│   ├── 05-cleanup.md        # Object Graphs During Cleanup
│   ├── 06-exception-search.md
│   ├── 07-csharp15.md       # C# 15 Verification Baseline
│   ├── 08-native-traces.md
│   ├── 09-rethrow.md        # Rethrowing Exceptions
│   ├── 10-implicit-exceptions.md
│   ├── 11-resume.md         # Suspended Frame Resume
│   └── checks/              # Verification Code
│       ├── GraphCases/      # Test Cases
│       ├── GraphProbe/      # Analysis Engine
│       └── *.lean           # Lean Formal Proofs
└── AGENTS.md                # Project Guidelines
├── GOAL.md                  # Project Goals
└── HANDOFF.md               # Handoff Documentation
```

## Main Components

### GraphProbe Analysis Engine

Located in `plan/checks/GraphProbe/`, this is the project's core static analysis engine:

- **Analysis.cs**: Main analysis class, responsible for coordinating modules
- **Heap.cs**: Heap memory model, managing object vertices
- **ControlFlow.cs**: Control flow analysis, handling exception propagation
- **CallSummary.cs**: Call summary construction and replay
- **ExceptionSearch.cs**: Exception search algorithm
- **Liveness.java**: Liveness analysis

### Test Cases

`plan/checks/GraphCases/` contains rich test scenarios:

- **GraphCases.cs**: Basic object graph tests
- **CycleCases.cs**: Circular reference detection
- **FilterCases.cs**: Exception filter tests
- **CleanupCases.cs**: Cleanup path tests
- **RethrowCases.cs**: Exception re-throw tests
- **ImplicitCases.cs**: Implicit exception tests
- **ResumeCases.cs**: Resume path tests
- **SummaryCases.cs**: Call summary tests

## Technical Principles

### Object Graph Semantics

The project establishes a complete theory of object graphs:

1. **Vertex**: Represents object instances on the heap
2. **Slot**: Represents locations for local variable or field references
3. **References**: Mappings from slots to vertices
4. **Snapshot**: State of the object graph at a specific point in the program

### Safety Invariants

- Compile-time analysis must prove: All reachable objects are no longer accessed after release
- Cycles must have a clear upper bound to prevent infinite growth
- Exception paths must correctly clean up resources

## Usage Instructions

### Environment Requirements

- .NET 8.0 SDK or higher
- Visual Studio 2022 or VS Code (with C# extension)
- Lean 4 (for formal proof verification)

### Build Project

```bash
cd plan/checks
dotnet build
```

### Run Tests

```bash
dotnet test
```

### Run Analysis

```bash
cd plan/checks/GraphProbe
dotnet run --project GraphProbe.csproj
```

## Related Documents

- [Detailed Project Goals](./GOAL.md)
- [Handoff Documentation](./HANDOFF.md)
- [Research Plan Index](./plan/README.md)

## License

This project is of a research nature, and the code follows the MIT License.