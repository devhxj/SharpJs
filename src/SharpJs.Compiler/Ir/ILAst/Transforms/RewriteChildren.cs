// Copyright (c) 2017 Daniel Grunwald
// Copyright (c) 2026 Siegfried Pammer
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


// Adapted from StatementTransform.RequestRerun and ExpandNestedConditionals.
// A successful rerun consumes a definition, so no fixed point limit is needed.
namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    /// <summary>只重写直接子区域，具体变换决定递归顺序和停止边界。</summary>
    /// <remarks>叶节点的操作数由指令变换处理。新增 Flow 时必须同步检查词法遍历和发射器。</remarks>
    internal static Flow RewriteChildren(Flow flow, Func<Flow, Flow> visit) => flow switch
    {
        Sequence s => new Sequence(visit(s.First), visit(s.Next)),
        Choice c => c with { Yes = c.Yes is null ? null : visit(c.Yes), No = c.No is null ? null : visit(c.No) },
        DoWhile l => l with { Body = visit(l.Body) },
        Forever l => new Forever(visit(l.Body)),
        While l => l with { Body = visit(l.Body) },
        For l => l with { Body = visit(l.Body) },
        ForEach l => l with { Body = visit(l.Body) },
        Label l => l with { Body = visit(l.Body) },
        Dispatch d => d with { Arms = [.. d.Arms.Select(visit)] },
        FilterResult or Exit or Resume => flow,
        Protected p => p with
        {
            Body = visit(p.Body),
            Handlers = [.. p.Handlers.Select(h => h with
            {
                Body = visit(h.Body), Filter = h.Filter == null ? null : visit(h.Filter)
            })],
            Cleanup = p.Cleanup == null ? null : visit(p.Cleanup)
        },
        Selection s => s with { Arms = [.. s.Arms.Select(a => a with { Body = visit(a.Body) })] },
        Operations or ReturnValue or AssignValue or LoopTransfer => flow,
        _ => throw new InvalidOperationException($"Missing flow traversal for {flow.GetType().Name}.")
    };
}
