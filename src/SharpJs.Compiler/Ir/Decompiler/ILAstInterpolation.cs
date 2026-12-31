using System.Runtime.CompilerServices;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private sealed partial class Expressions
    {
        /// <summary>ILSpy 已证明处理器未逃逸。这里只核对实际绑定和 JS 字符串转换的等价范围。</summary>
        /// <remarks>先检查整个块再读实参，否则回到处理器路径时可能重复执行前缀。只消费常量格式和对齐参数。</remarks>
        private ILInstruction? Interpolate(IL.Block block, List<StLoc> prefix)
        {
            static bool BuiltIn(BoundOperation op) => op is BoundCall
                { Target: IrBoundCallTarget { Binding.Scope: BindingScope.Framework, Binding.SelfHosted.IsBuiltIn: true } };
            if (block.Instructions.FirstOrDefault() is not IL.StLoc { Value: IL.NewObj ctor } store ||
                owner.Site(ctor.ILRangeIsEmpty ? store : ctor) is not [var create, ..] || !BuiltIn(create) ||
                owner.Site(block.FinalInstruction) is not [var finish] || !BuiltIn(finish)) return null;

            List<string> literals = [""];
            List<IL.ILInstruction> values = [];
            List<InterpolationFormat> formats = [];
            for (var i = 1; i < block.Instructions.Count; i++)
            {
                if (block.Instructions[i] is not IL.Call { Arguments: [_, var value, ..] } append) return null;
                // AppendFormatted<T> 会在绑定时为格式化器补入装箱。对齐和格式仍须来自原位置。
                var site = owner.Site(append);
                var type = append.Method.Parameters[0].Type;
                if (site is [BoundBox { IsValueType: true, Nullable: false } box, BoundCall
                    { Target: IrBoundCallTarget { Binding.ExtraArguments.Payload: ImportPayload.FormatValue } } call])
                {
                    // 只有第二个操作数被装箱且箱子只取代原值时，才能直接插入原始表达式。
                    var inputs = owner.Projection(append).Arguments;
                    if (box.TypeTag != owner.Types.Tag(type) || !inputs.TryGetValue(box, out var source) ||
                        source is not [1] || !inputs.TryGetValue(call, out var arguments) ||
                        arguments is not [0, -1, ..] || arguments.Length != append.Arguments.Count) return null;
                    for (int slot = 2; slot < arguments.Length; slot++)
                        if (arguments[slot] != slot) return null;
                }
                else if (site is not [BoundCall]) return null;
                if (!BuiltIn(site[^1])) return null;
                if (append.Method.Name == nameof(DefaultInterpolatedStringHandler.AppendLiteral) && value is IL.LdStr literal)
                {
                    literals[^1] += literal.Value;
                    continue;
                }
                if (Format(append, type) is not { } format) return null;
                formats.Add(format);
                values.Add(value);
                literals.Add("");
            }
            var children = Arguments([.. values], prefix);
            owner.target.Decisions.Add("ILSpy block: " + block.Kind);
            owner.target.Rewrites++;
            return new InterpolatedStringValue([.. literals], [.. formats], children, owner.Origin(block.FinalInstruction));
        }

        /// <summary>只接受原生转换能完整表示的标准格式，枚举、自定义格式和区域性格式交回处理器。</summary>
        private static InterpolationFormat? Format(IL.Call append, IType type)
        {
            var kind = type.GetDefinition()?.KnownTypeCode switch
            {
                KnownTypeCode.String => ValueKind.String,
                KnownTypeCode.Int32 => ValueKind.Int32,
                KnownTypeCode.UInt32 => ValueKind.UInt32,
                KnownTypeCode.Char => ValueKind.Char,
                KnownTypeCode.Boolean => ValueKind.Boolean,
                _ => ValueKind.Other
            };
            if (kind == ValueKind.Other) return null;
            int alignment = 0, position = 2;
            var args = append.Arguments;
            if (position < args.Count && args[position] is IL.LdcI4 align)
            {
                if (align.Value == int.MinValue) return null;
                alignment = align.Value;
                position++;
            }
            if (position == args.Count) return new(kind, alignment, 0, 0, false);
            if (position + 1 != args.Count || args[position] is not IL.LdStr { Value: [var code, ..] text } ||
                kind is not (ValueKind.Int32 or ValueKind.UInt32)) return null;
            // X 和 B 对负数指定 32 位补码。十进制的符号、精度和补零次序不同，不能走这条路径。
            int radix = code switch { 'x' or 'X' => 16, 'b' or 'B' => 2, _ => 0 };
            if (radix == 0) return null;
            int digits = 0;
            foreach (var c in text.AsSpan(1))
            {
                if (!char.IsAsciiDigit(c) || digits > 99_999_999) return null;
                digits = digits * 10 + (c - '0');
            }
            return new(kind, alignment, radix, digits, code == 'X');
        }
    }
}
