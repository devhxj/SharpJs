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
                host.Parameters is [.., { NeedsBoundaryWrapper: false }] &&
                ExpandedArguments(nodes[^1]) is { } items)
            {
                fixedCount--;
                nodes = [.. nodes.AsSpan(0, fixedCount), .. items];
                invocation = invocation with { Arity = nodes.Length, Target = target with { Member = target.Member with { SpreadLast = false } } };
            }
            var conversions = new List<(int Index, BoundOperation Conversion)>();
            MarshalSpec[]? actual = null;
            for (int i = 0; i < nodes.Length; i++)
            {
                // params object[] 中的箱必须逐项投影。已经按元素类型验证的普通引用按原值传递。
                var argument = i < fixedCount ? host.Arguments[i] :
                    host.Arguments[^1] == HostArgument.SpreadValues ? HostArgument.Value : HostArgument.Pass;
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

        /// <summary>只展开 ILSpy 证明未逃逸且按序写满、无协变检查和存储转换的引用向量。</summary>
        /// <remarks>共享数组保留 spread，TypedArray 写入承担收窄或舍入，不能将原始右值直接交给宿主。</remarks>
        private IL.ILInstruction[]? ExpandedArguments(IL.ILInstruction node)
        {
            if (node is not IL.Block { Kind: IL.BlockKind.ArrayInitializer, FinalInstruction: IL.LdLoc read } block ||
                block.Instructions.FirstOrDefault() is not IL.StLoc { Variable: var array,
                    Value: IL.NewArr { Indices: [IL.LdcI4 size] } allocation } ||
                array != read.Variable || array.StoreCount != 1 || array.AddressCount != 0 ||
                array.LoadCount != block.Instructions.Count || size.Value != block.Instructions.Count - 1 ||
                size.Value > VectorInitializer.MaxElements ||
                owner.Site(allocation) is not [BoundNewArray { Rank: 1, Layout: { HasReferenceElements: true } layout }]) return null;
            var items = new IL.ILInstruction[size.Value];
            for (int i = 0; i < items.Length; i++)
            {
                if (block.Instructions[i + 1] is not IL.StObj
                    { Target: IL.LdElema { Array: IL.LdLoc load, Indices: [IL.LdcI4 index] } } write ||
                    load.Variable != array || index.Value != i ||
                    owner.Site(write) is not [BoundStoreElem { CloneStruct: false } store] ||
                    write.Value is not IL.LdNull && !ReferenceFacts.AcceptsDeclaredElement(owner.target, layout, store)) return null;
                items[i] = write.Value;
            }
            return items;
        }
    }
}
