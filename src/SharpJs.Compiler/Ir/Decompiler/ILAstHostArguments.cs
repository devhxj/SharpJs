using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private sealed partial class Expressions
    {
        /// <summary>在真实宿主调用边界恢复 JS 实参。普通托管调用仍保留数组身份与装箱。</summary>
        private ILInstruction HostInvocation(IL.CallInstruction call, BoundCall invocation, WebSignature host,
            IL.ILInstruction[] nodes, List<StLoc> prefix)
        {
            if (invocation.OperandCount != nodes.Length) throw new Rejected(call, "verified host arity mismatch");
            var fixedCount = nodes.Length;
            if (invocation.Target is IrHostCallTarget { Member.SpreadLast: true } target &&
                nodes.Length > 0 && ExpandedArguments(nodes[^1]) is { } items)
            {
                fixedCount--;
                nodes = [.. nodes.AsSpan(0, fixedCount), .. items];
                invocation = invocation with { Arity = nodes.Length, Target = target with { Member = target.Member with { SpreadLast = false } } };
            }
            var conversions = new List<(int Index, BoundOperation Conversion)>();
            MarshalSpec[]? actual = null;
            for (int i = 0; i < nodes.Length; i++)
            {
                var argument = i < fixedCount ? host.Arguments[i] : HostArgument.Value;
                if (argument == HostArgument.Pass) continue;
                // 现场的基元装箱直接消去。已有的 object 只能在运行时按真实装箱身份投影。
                if (argument == HostArgument.Value && nodes[i] is IL.Box box &&
                    owner.Site(box) is [BoundBox { IsValueType: true, Nullable: false } boxed] &&
                    box.Type.GetDefinition()?.KnownTypeCode is not (null or KnownTypeCode.None) &&
                    PrimitiveSignature.TagCode(boxed.TypeTag) is var code && PrimitiveSignature.IsValue(code))
                {
                    nodes[i] = box.Argument;
                    argument = code == System.Reflection.Metadata.PrimitiveTypeCode.Boolean ? HostArgument.Boolean : HostArgument.Pass;
                    // 消去现场装箱后，仍由真实的标量签名处理 UTF-16 和无符号出站值。
                    var scalar = MarshallingTable.For(PrimitiveSignature.Decode(code));
                    if (scalar.NeedsBoundaryWrapper)
                    {
                        actual ??= [.. host.Parameters.Take(fixedCount - host.Offset),
                            .. Enumerable.Repeat(MarshallingTable.For(PrimitiveSignature.Decode(System.Reflection.Metadata.PrimitiveTypeCode.Object)),
                                nodes.Length - fixedCount)];
                        actual[i - host.Offset] = scalar;
                    }
                }
                else if (argument == HostArgument.Value && nodes[i] is IL.LdNull or IL.LdStr or IL.NewObj ||
                    argument == HostArgument.Value && nodes[i] is IL.NewArr { Type.IsReferenceType: false }) continue;
                if (BoundOperation.HostConversion(argument) is { } conversion) conversions.Add((i, conversion));
            }
            if (actual != null)
                invocation = invocation with { Target = invocation.Target with { Web = host with { Parameters = [.. actual] } } };
            var values = Arguments(nodes, prefix, invocation);
            foreach (var (i, conversion) in conversions)
                values[i] = Operation(conversion, values[i].Origin, values[i]);
            return Operation(invocation, owner.Origin(call), values);
        }

        /// <summary>只展开 ILSpy 证明未逃逸且顺序写满的 object[]。共享数组或稀疏写入继续按 spread 传递。</summary>
        private IL.ILInstruction[]? ExpandedArguments(IL.ILInstruction node)
        {
            if (node is not IL.Block { Kind: IL.BlockKind.ArrayInitializer, FinalInstruction: IL.LdLoc read } block ||
                block.Instructions.FirstOrDefault() is not IL.StLoc { Variable: var array,
                    Value: IL.NewArr { Indices: [IL.LdcI4 size] } allocation } ||
                array != read.Variable || array.StoreCount != 1 || array.AddressCount != 0 ||
                array.LoadCount != block.Instructions.Count || size.Value != block.Instructions.Count - 1 ||
                !allocation.Type.IsKnownType(KnownTypeCode.Object) || owner.Site(allocation) is not [BoundNewArray]) return null;
            var items = new IL.ILInstruction[size.Value];
            for (int i = 0; i < items.Length; i++)
            {
                if (block.Instructions[i + 1] is not IL.StObj
                    { Target: IL.LdElema { Array: IL.LdLoc load, Indices: [IL.LdcI4 index] } } write ||
                    load.Variable != array || index.Value != i ||
                    owner.Site(write) is not [BoundStoreElem { CloneStruct: false }]) return null;
                items[i] = write.Value;
            }
            return items;
        }
    }
}
