using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>在调用方解释 Web 和业务 extern 上的 ESInline。newobj 的第一个占位符属于显式实参。</summary>
    private static bool? TryLowerInlineMember(ref LowerContext ctx, IlInstruction insn, ResolvedMethod method, bool create)
    {
        if (!BindingScanner.TryReadInlineAttribute(method.Assembly, method.Handle, ctx.Formatter, out var template))
            return null;
        if (method.Declaration.Definition.RelativeVirtualAddress != 0)
            return ctx.Error(DiagnosticIds.InvalidInlineTemplate, $"{method.FullSignature} 的 [ESInline] 只能标在 extern 成员上。");
        var count = create ? method.Signature.ParameterTypes.Length : ArgumentCount(method.Signature);
        if (!TryPopArgs(ref ctx, insn, count, out var args)) return false;
        return LowerInline(ref ctx, insn, method.FullSignature, template, args,
            create ? method.OwnerType(closed: true) : method.Signature.ReturnType, create);
    }

    /// <summary>直接调用和方法指针共用宿主访问规则。newobj 的接收者由 JS 分配，实例访问的接收者来自栈。</summary>
    private static bool LowerWebMember(ref LowerContext ctx, IlInstruction insn, ResolvedMethod method, bool create)
    {
        var (assembly, handle, name, signature, _, _, fullSignature) = method;
        if (create != (name == ".ctor"))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"宿主构造函数必须通过 newobj 创建对象：{fullSignature}。");
        if (TryLowerInlineMember(ref ctx, insn, method, create) is bool inline) return inline;
        var count = create ? signature.ParameterTypes.Length : ArgumentCount(signature);
        var type = create ? method.OwnerType(closed: true) : signature.ReturnType;
        if (!TryPopArgs(ref ctx, insn, count, out var args)) return false;
        if (WebProjection.Resolve(assembly, handle, ctx.Formatter) is not { } member)
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 引用了缺少映射的宿主成员 {fullSignature}。");
        var conversions = new HostArgument[count];
        var offset = count - signature.ParameterTypes.Length;
        for (int i = offset; i < count; i++)
        {
            var typeInfo = signature.ParameterTypes[i - offset];
            conversions[i] = TypeShapeInfo.PrimitiveCode(typeInfo) switch
            {
                PrimitiveTypeCode.Boolean => HostArgument.Boolean,
                PrimitiveTypeCode.Object => HostArgument.Value,
                _ when member.SpreadLast && i == count - 1 && TypeShapeInfo.IsSZArray(typeInfo, out var element)
                    && TypeShapeInfo.IsPrimitive(element, PrimitiveTypeCode.Object) => HostArgument.SpreadValues,
                _ => HostArgument.Pass
            };
        }
        var target = new IrHostCallTarget(member, [.. conversions]);
        if (type.Display == "void")
            ctx.Ops.Add(new IrCall(null, null, target, [.. args]));
        else
        {
            var result = StackTypeOf(type);
            ctx.Ops.Add(new IrCall(ctx.Push(result, type.Display == "float32", exactType: type), result, target, [.. args]));
        }
        return true;
    }
}
