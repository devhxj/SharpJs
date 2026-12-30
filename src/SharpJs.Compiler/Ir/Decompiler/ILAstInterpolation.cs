using System.Runtime.CompilerServices;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private sealed partial class Expressions
    {
        /// <summary>ILSpy 已证明处理器未逃逸。这里只核对实际绑定和 JS 字符串转换的等价范围。</summary>
        /// <remarks>先检查整个块再读实参，否则回到处理器路径时可能重复执行前缀。格式、对齐和自定义转换保留原调用。</remarks>
        private ILInstruction? Interpolate(IL.Block block, List<StLoc> prefix)
        {
            static bool BuiltIn(BoundOperation op) => op is BoundCall
                { Target: IrBoundCallTarget { Binding.Scope: BindingScope.Framework, Binding.SelfHosted.IsBuiltIn: true } };
            if (block.Instructions.FirstOrDefault() is not IL.StLoc { Value: IL.NewObj ctor } store ||
                owner.Site(ctor.ILRangeIsEmpty ? store : ctor) is not [var create, ..] || !BuiltIn(create) ||
                owner.Site(block.FinalInstruction) is not [var finish] || !BuiltIn(finish)) return null;

            List<string> literals = [""];
            List<IL.ILInstruction> values = [];
            List<int> strings = [];
            for (var i = 1; i < block.Instructions.Count; i++)
            {
                if (block.Instructions[i] is not IL.Call { Arguments: [_, var value] } append) return null;
                // AppendFormatted<T> 在绑定时为格式化器补入装箱。这里只折叠已证明与
                // 模板字符串等价的 int/string，不能丢弃调用点上的其他操作。
                var site = owner.Site(append);
                var type = append.Method.Parameters[0].Type;
                if (site is [BoundBox { IsValueType: true, Nullable: false } box, BoundCall
                    { Target: IrBoundCallTarget { Binding.ExtraArguments.Payload: ImportPayload.FormatValue } } call])
                {
                    // 只有第二个操作数被装箱且箱子只取代原值时，才能直接插入原始表达式。
                    var inputs = owner.Projection(append).Arguments;
                    if (box.TypeTag != owner.Types.Tag(type) || !inputs.TryGetValue(box, out var source) ||
                        source is not [1] || !inputs.TryGetValue(call, out var arguments) ||
                        arguments is not [0, -1]) return null;
                }
                else if (site is not [BoundCall]) return null;
                if (!BuiltIn(site[^1])) return null;
                if (append.Method.Name == nameof(DefaultInterpolatedStringHandler.AppendLiteral) && value is IL.LdStr literal)
                {
                    literals[^1] += literal.Value;
                    continue;
                }
                if (type.IsKnownType(KnownTypeCode.String)) strings.Add(values.Count);
                else if (!type.IsKnownType(KnownTypeCode.Int32)) return null;
                values.Add(value);
                literals.Add("");
            }
            var children = Arguments([.. values], prefix);
            foreach (var index in strings)
            {
                var value = children[index];
                children[index] = new NullCoalescingValue(value, Constant("", StackType.Object, value.Origin), value.Origin);
            }
            owner.target.Decisions.Add("ILSpy block: " + block.Kind);
            owner.target.Rewrites++;
            return new InterpolatedStringValue([.. literals], children, owner.Origin(block.FinalInstruction));
        }
    }
}
