using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>每个恢复节点都从独立的空栈开始，使用所属方法的泛型环境和模块作用域。</summary>
    private static ImmutableArray<IrOp>[]? BindTreeSites(RecoveredDependencies dependencies, AssemblySet set,
        Modules.ModuleRecord? owner, MemberContext members, LoweringScope scope, ILAstSession session,
        string display, SourceSymbols.MethodPoints? points)
    {
        if (dependencies.TreeSiteCount == 0) return [];
        var operations = new ImmutableArray<IrOp>[dependencies.TreeSiteCount];
        foreach (var site in dependencies.TreeSites(new(set, members.Context)))
        {
            var ctx = new LowerContext(set, owner, members, scope, display, false, [], [], [],
                ImmutableArray.CreateBuilder<IrOp>(), [], 0) { Session = session, Origin = points?.At(site.Offset) };
            if (!LowerTreeSite(ref ctx, site)) return null;
            operations[site.Index] = ctx.Ops.DrainToImmutable();
        }
        return operations;
    }

    /// <summary>ILSpy 用表达式节点替代工厂。按闭合的源签名构造独立操作数栈，复用普通 CIL 的绑定规则。</summary>
    /// <remarks>外层 CIL 只构造树，不能在它的栈上执行委托正文。节点的参数求值和条件分支由 ILAst 访问器保留。</remarks>
    private static bool LowerTreeSite(ref LowerContext ctx, RecoveredDependencies.TreeSite site)
    {
        var instruction = new IlInstruction(site.Offset, site.Code, site.Offset);
        if (site.Call is { } call)
        {
            if (site.Code != ILOpCode.Newobj && call.Signature.Header.IsInstance)
                ctx.Push(StackType.Object, exactType: call.Parent);
            foreach (var parameter in call.Signature.ParameterTypes)
                PushTreeOperand(ref ctx, parameter);
            if (!LowerInvocation(ref ctx, instruction, call, site.Code == ILOpCode.Callvirt)) return false;
            // 工厂协议只能由另一棵完整恢复树消费，不能将其栈占位符冒充可执行调用。
            if (ctx.Ops.Count == 0)
                return ctx.CallError(instruction, call.FullSignature, DiagnosticIds.UnmappedApi, "表达式树没有可执行的调用体");
            return true;
        }

        var type = site.Type!;
        switch (site.Code)
        {
            case ILOpCode.Newobj:
                // 方法体由恢复树持有。复用委托构造的 Invoke 身份、参数投影和返回值转换。
                ctx.Push(StackType.Object);
                ctx.Push(StackType.NativeInt);
                return LowerDelegateConstructor(ref ctx, instruction, type);
            case ILOpCode.Newarr:
                ctx.Push(StackType.Int32);
                return LowerNewArr(ref ctx, instruction, type);
            case ILOpCode.Ldelem:
            case ILOpCode.Stelem:
                ctx.Push(StackType.Object, exactType: ctx.Formatter.GetSZArrayType(type));
                ctx.Push(StackType.Int32);
                if (site.Code == ILOpCode.Ldelem) return LowerArrayLoad(ref ctx, instruction, type);
                PushTreeOperand(ref ctx, type);
                return LowerArrayStore(ref ctx, instruction, type);
            case ILOpCode.Isinst:
            case ILOpCode.Box:
                if (site.Code == ILOpCode.Box) PushTreeOperand(ref ctx, type);
                else ctx.Push(StackType.Object);
                return LowerTypeOperation(ref ctx, instruction, type);
            default:
                throw new InvalidOperationException(site.Code.ToString());
        }
    }

    private static void PushTreeOperand(ref LowerContext ctx, TypeInfo type)
    {
        var copy = TypeFacts.NeedsValueCopy(ctx.Set, type, ctx.Formatter);
        ctx.Push(StorageStack(ctx.Formatter, type, copy), isStruct: copy, exactType: type);
    }
}
