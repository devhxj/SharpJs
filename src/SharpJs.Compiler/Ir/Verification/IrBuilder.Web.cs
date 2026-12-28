using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static WebSignature ProjectSignature(ref LowerContext ctx, ResolvedMethod method, bool create,
        bool spreadLast = false)
    {
        var formatter = ctx.Formatter;
        var signature = method.Signature;
        var offset = !create && signature.Header.IsInstance ? 1 : 0;
        var conversions = new HostArgument[signature.ParameterTypes.Length + offset];
        // ldloca 传入的引用单元只在读取接收者时解引用一次，与其他参数一起进入同一个宿主调用。
        if (offset == 1 && ctx.Stack.Count >= conversions.Length &&
            ctx.Stack[^conversions.Length] is { Type: StackType.ManagedRef, IsDirectRef: false })
            conversions[0] = HostArgument.Dereference;
        for (int i = offset; i < conversions.Length; i++)
        {
            var type = signature.ParameterTypes[i - offset];
            conversions[i] = TypeShapeInfo.PrimitiveCode(type) switch
            {
                PrimitiveTypeCode.Boolean => HostArgument.Boolean,
                PrimitiveTypeCode.Object => HostArgument.Value,
                _ when spreadLast && i == conversions.Length - 1 && TypeShapeInfo.IsSZArray(type, out var element)
                    && TypeShapeInfo.IsPrimitive(element, PrimitiveTypeCode.Object) => HostArgument.SpreadValues,
                _ => HostArgument.Pass
            };
        }
        return new([.. signature.ParameterTypes.Select(type => MarshallingTable.Boundary(type, formatter))],
            MarshallingTable.Boundary(signature.ReturnType, formatter), offset, [.. conversions]);
    }

    /// <summary>在调用方解释 Web 和业务 extern 上的 ESInline。newobj 的第一个占位符属于显式实参。</summary>
    private static bool? TryLowerInlineMember(ref LowerContext ctx, IlInstruction insn, ResolvedMethod method, bool create)
    {
        if (!BindingScanner.TryReadInlineAttribute(method.Assembly, method.Handle, ctx.Formatter, out var template))
            return null;
        if (method.Declaration.Definition.RelativeVirtualAddress != 0)
            return ctx.Error(DiagnosticIds.InvalidInlineTemplate, $"{method.FullSignature} 的 [ESInline] 只能标在 extern 成员上。");
        var count = create ? method.Signature.ParameterTypes.Length : ArgumentCount(method.Signature);
        // 自举模块的原语会直接读取 CLR 装箱身份，不能再次套用对外边界。
        var web = ctx.Bindings.Sources.Contains(method.Assembly) ? null : ProjectSignature(ref ctx, method, create);
        if (!TryPopArgs(ref ctx, insn, count, out var args)) return false;
        return LowerInline(ref ctx, insn, method.FullSignature, template, args,
            create ? method.OwnerType(closed: true) : method.Signature.ReturnType, create, web: web);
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
        var projection = ctx.Session.Records.Resolve(assembly, method.DeclaringType, ctx.Formatter);
        if ((projection?.Members.GetValueOrDefault(handle) ?? WebProjection.Resolve(assembly, handle, ctx.Formatter, method.Inst)) is not { } member)
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 引用了缺少映射的宿主成员 {fullSignature}。");
        // record 的访问器和克隆仍是 CLR 实例调用。对象展开会忽略 null，JS 属性访问则抛 TypeError。
        var target = new IrHostCallTarget(member, RequiresNullCheck: projection != null && insn.OpCode == ILOpCode.Callvirt)
            { Web = ProjectSignature(ref ctx, method, create, member.SpreadLast) };
        if (!TryPopArgs(ref ctx, insn, count, out var args)) return false;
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
