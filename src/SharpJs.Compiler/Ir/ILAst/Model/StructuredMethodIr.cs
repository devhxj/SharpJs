#nullable enable
// Copyright (c) 2014 Daniel Grunwald
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this
// software and associated documentation files (the "Software"), to deal in the Software
// without restriction, including without limitation the rights to use, copy, modify, merge,
// publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons
// to whom the Software is furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or
// substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED,
// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR
// PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE
// FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
// OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.

// SharpJs adaptation of ILVariable, ILInstruction and Block. See LICENSE and README.md.
using System.Diagnostics;
using System.Diagnostics.Metrics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>按求值顺序保存写入和出口。出口的操作数可以与外层控制结构共享。</summary>
internal sealed class ILBlock(List<StLoc> statements, Transfer exit)
{
    public List<StLoc> Statements { get; } = statements;
    public Transfer Exit { get; set; } = exit;
    public bool Terminates => Statements.LastOrDefault()?.Value is Instruction { Operation: BoundThrow or BoundRethrow or BoundEndFilter or BoundEndFinally };
}

/// <summary>保存一个方法从 ILSpy 翻译到 JS 发射之间的目标指令、变量和词法区域。</summary>
/// <remarks>
/// Blocks 支持局部改写，Body 决定最终执行位置。结构恢复后不能把两者当作独立的求值根遍历。
/// Stages 和 Decisions 按产生顺序进入翻译报告，计时只用于可选的进程指标。
/// </remarks>
internal sealed class StructuredMethodIr(MethodSignature method, CancellationToken cancellation = default)
{
    public CancellationToken Cancellation => cancellation;
    public int Revisited, Rewrites;
    public List<string> Decisions { get; } = [];
    public BindingFacts? Bindings { get; init; }
    public MethodSignature Method { get; } = method;
    internal StateMachineKind? Suspension { get; set; }
    /// <summary>调用方可以查询任务状态，或需要恢复逻辑上下文。由运行时持有独立的完成记录。</summary>
    internal bool ManagedAsync { get; init; }
    /// <summary>局部复制分析遇到按值返回的托管调用。跨方法证明收敛后只需复查这些调用方。</summary>
    internal bool HasValueCalls { get; set; }
    /// <summary>唯一的挂起发生在首条指令。StartAsync 负责投递剩余正文，词法回调则在这里恢复原生等待。</summary>
    internal Instruction? InitialYield { get; set; }
    internal string[] TranslatedNodes { get; set; } = [];
    public ILVariable[] Parameters { get; } = method.Parameters.Select(p =>
        new ILVariable(VariableKind.Parameter, p.StackType, p.Index) { Name = p.Name }).ToArray();
    // The prefix preserves metadata indexing for address targets. Split ranges
    // are appended, and cannot be the target of an address operation.
    public List<ILVariable> Locals { get; } = [.. method.Locals.Select(l => new ILVariable(VariableKind.Local, l.StackType, l.Index))];
    public List<ILVariable> Merges { get; } = [];
    public List<ILBlock> Blocks { get; } = [];
    public List<ILVariable> Temporaries { get; } = [];

    /// <summary>ldloca 和 ldarga 只选中存储，取址本身不会判空或访问外部对象。</summary>
    internal ILVariable? LocalStorage(BoundMakeRef reference) => reference.Target switch
    {
        IrLocalReferenceTarget local => Locals[local.Index],
        IrParameterReferenceTarget parameter => Parameters[parameter.Index],
        _ => null
    };
    public int? CapturedLocal;
    /// <summary>结构恢复阶段实际消去的帧所引入的词法名称。与改写后的调用一起跨模块规划轮次保留。</summary>
    internal string[]? CapturedNames;
    /// <summary>由原帧字段恢复的局部声明。读写均用 BoundCapture，命名时与其他局部共用作用域。</summary>
    internal List<ILVariable>? LambdaLocals;
    public MethodStructurer.Flow? Body;
    public string? Fallback;
    public int? FallbackOffset;
    public List<string> Stages { get; } = [];
    // Opt-in measurements never enter MethodTranslation or printed output.
    private static readonly Meter Meter = new("SharpJs.Compiler.ILAst");
    private static readonly Histogram<double> Duration = Meter.CreateHistogram<double>("sharpjs.stage.duration", "ms");
    internal static long StartMeasurement() => Duration.Enabled ? Stopwatch.GetTimestamp() : 0;
    internal static void RecordMeasurement(string stage, long start)
    {
        if (start != 0) Duration.Record(Stopwatch.GetElapsedTime(start).TotalMilliseconds,
            new KeyValuePair<string, object?>("stage", stage));
    }
    private long _start = StartMeasurement();
    public void Complete(string stage)
    {
        Stages.Add(stage);
        if (_start == 0) return;
        RecordMeasurement(stage, _start);
        _start = Stopwatch.GetTimestamp();
    }

    public string Describe() => $"{Method.DisplayName} @IL_0000 " +
        $"{Fallback ?? Body?.GetType().Name ?? "protected"} blocks={Blocks.Count} merges={Merges.Count} spills={Temporaries.Count}";
}
