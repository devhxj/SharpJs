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

#nullable enable

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>根据目标指令的控制流、异常和存储依赖判断能否删除或交换求值。</summary>
internal static class SemanticHelper
{
    /// <summary>任一分支都可能产生副作用，只有两支均不返回时后继才不可达。</summary>
    internal static InstructionFlags CombineBranches(InstructionFlags trueFlags, InstructionFlags falseFlags)
    {
        const InstructionFlags both = InstructionFlags.EndPointUnreachable;
        return (trueFlags & falseFlags) | ((trueFlags | falseFlags) & ~both);
    }

    /// <summary>允许读取局部变量和内部短路，但抛出异常、写入或跳出表达式都可被观察。</summary>
    internal static bool IsPure(InstructionFlags inst)
    {
        const InstructionFlags pureFlags = InstructionFlags.MayReadLocals | InstructionFlags.ControlFlow;
        return (inst & ~pureFlags) == 0;
    }

    /// <summary>检查两个求值能否交换次序，包括调用经由别名写回局部变量的情形。</summary>
    internal static bool MayReorder(ILInstruction inst1, ILInstruction inst2)
    {
        // Flags 递归合并整个操作数树。内联会替换 Children，只在本次判断内复用结果。
        var first = inst1.Flags;
        var second = inst2.Flags;
        return (IsPure(first) || IsPure(second)) &&
            !MayOverwriteRead(inst1, first, inst2, second) &&
            !MayOverwriteRead(inst2, second, inst1, first);
    }

    private static bool MayOverwriteRead(ILInstruction reader, InstructionFlags reads,
        ILInstruction writer, InstructionFlags writes)
    {
        if ((reads & InstructionFlags.MayReadLocals) == 0) return false;
        if ((writes & InstructionFlags.MayWriteLocals) != 0 && WritesReadVariable(writer, reader)) return true;
        return (writes & InstructionFlags.SideEffect) != 0 && ReadsAddressTaken(reader);
    }

    // ContainerValue 的主体是独立的词法流，不在 Children 中。复用词法访问器枚举其中
    // 真正执行的读写，避免把同一块的出口和接管出口的结构化节点计算两次。
    private sealed class RegionQuery(Func<ILInstruction, bool> matches, ILInstruction? reader) : LexicalFlowVisitor
    {
        private bool found;

        internal bool Any(MethodStructurer.Flow body)
        {
            Visit(body, Root);
            return found;
        }

        protected override void Read(ILInstruction instruction, Scope scope) => found = found || matches(instruction);

        protected override void DefineIterationVariable(ILVariable item) =>
            found = found || reader?.Reads(item) == true;
    }

    internal static bool Reads(ContainerValue region, ILVariable variable) =>
        new RegionQuery(instruction => instruction.Reads(variable), null).Any(region.Body);

    /// <summary>使用最近一次变量分析的总读取次数，确认没有其他词法区域读到这份存储。</summary>
    internal static bool ContainsAllReads(MethodStructurer.Flow body, ILVariable variable)
    {
        int seen = 0;
        return variable.LoadCount == 0 || Any(body, node =>
            node is LdLoc load && load.Variable == variable && ++seen == variable.LoadCount);
    }

    /// <summary>检查词法流内真正执行的指令，包括嵌套的表达式区域。已经接管出口的分支只访问一次。</summary>
    internal static bool Any(MethodStructurer.Flow body, Func<ILInstruction, bool> matches)
    {
        return new RegionQuery(Check, null).Any(body);

        bool Check(ILInstruction node)
        {
            if (matches(node)) return true;
            if (node is ContainerValue region && new RegionQuery(Check, null).Any(region.Body)) return true;
            foreach (var child in node.Children)
                if (Check(child)) return true;
            return false;
        }
    }

    private static bool WritesReadVariable(ILInstruction node, ILInstruction reader)
    {
        if (node is ContainerValue region)
            return new RegionQuery(child => WritesReadVariable(child, reader), reader).Any(region.Body);
        if (node is StLoc { Variable: { } written } && reader.Reads(written)) return true;
        foreach (var child in node.Children)
            if (WritesReadVariable(child, reader)) return true;
        return false;
    }

    private static bool ReadsAddressTaken(ILInstruction inst) => inst is LdLoc { Variable.AddressCount: > 0 } ||
        (inst is ContainerValue region ? new RegionQuery(ReadsAddressTaken, null).Any(region.Body) :
            inst.Children.Any(ReadsAddressTaken));
}
