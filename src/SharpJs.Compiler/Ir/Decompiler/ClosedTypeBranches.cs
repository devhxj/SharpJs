using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using ICSharpCode.Decompiler.IL;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using OperatorType = ICSharpCode.Decompiler.CSharp.Syntax.OperatorType;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Ir;

/// <summary>根据目标平台常量和闭合的类型恒等关系确定后继。依赖扫描和绑定读取同一组可达基本块。</summary>
/// <remarks>平台分支只接受已验证的常量平台查询、闭合引用布局查询，或参数全是常量且基础适配为布尔字面量的核心库静态调用。
/// 类型判断只识别核心库的令牌转换与相等运算。此处不读取优化索引，未知条件保留原有分支。</remarks>
internal readonly record struct ClosedTypeBranches(ILSpySignature Signature, LoadedAssembly Owner, BindingTable? Bindings,
    PrivateFieldFacts? Fields = null)
{
    internal void Apply(ILFunction function, ILAstSites? sites)
    {
        if (function.Body is not BlockContainer root || root.Blocks.Count < 2) return;
        bool changed = false;
        foreach (var block in root.Blocks)
        {
            var instructions = block.Instructions;
            if (instructions.Count < 2 || instructions[^2] is not IfInstruction
                { TrueInst: Branch branch, FalseInst: Nop } test || instructions[^1] is not Branch fallthrough) continue;
            if (Condition(test.Condition, sites) is not { } taken) continue;
            // 原始块的条件跳转以无条件跳转或 leave 收尾。原位置上的其他 stloc 仍需正常求值。
            sites?.RecordJump(block.EndILOffset, (taken ? branch : fallthrough).TargetBlock.StartILOffset);
            if (taken) instructions[^1] = branch.Clone();
            instructions.RemoveAt(instructions.Count - 2);
            changed = true;
        }
        if (changed) root.SortBlocks(deleteUnreachableBlocks: true);
    }

    private bool? Condition(ILInstruction input, ILAstSites? sites)
    {
        var condition = ILAstSites.Producer(input);
        // 限定为当前接收者，保留可能抛出空引用异常的其他字段读取及带副作用的调用。
        if (Fields != null && condition is Comp { IsLifted: false, Right: LdNull,
                Kind: ComparisonKind.Equality or ComparisonKind.Inequality } check &&
            ILAstSites.Producer(check.Left) is LdObj { Target: LdFlda address } &&
            ILAstSites.Producer(address.Target) is LdLoc { Variable: { Kind: VariableKind.Parameter, Index: -1,
                Type.IsReferenceType: true, AddressCount: 0, StoreInstructions.Count: 0 } } &&
            Fields.IsNull(Owner, address.Field)) return check.Kind == ComparisonKind.Equality;
        if (condition is Comp { IsLifted: false, Right: LdcI4 { Value: 0 },
            Kind: ComparisonKind.Equality or ComparisonKind.Inequality } compare)
        {
            var value = Condition(compare.Left, sites);
            return compare.Kind == ComparisonKind.Equality ? !value : value;
        }
        try
        {
            if (Bindings != null && condition is Call { Method: { IsStatic: true, Name: nameof(OperatingSystem.IsOSPlatform) },
                    Arguments: [var platform] } queryPlatform && PlatformQuery(queryPlatform, platform) is { } selected)
                return selected;
            // 平台版本判断也可有整数实参。保留可能带有副作用或异常的计算及其原始执行顺序。
            if (Bindings != null && condition is Call { Method.IsStatic: true } query &&
                query.Arguments.All(argument => ILAstSites.Producer(argument) is LdcI4))
            {
                // MethodSpec 可直接引用方法类型参数，无需 ldtoken。开放树无法解析时仍须为每个
                // 实例重新读取，以免依赖扫描和发射复用带有其他分支的基本块。
                if (query.Method.TypeArguments.Count != 0) sites?.RecordGenericCondition();
                var member = Signature.Method(query.Method);
                // 核心库的静态查询也可对已闭合的方法类型参数给出同一个目标常量。
                // 泛型声明类型可能带有独立初始化器，未知或未闭合的实参留给普通验证。
                if (!member.Context.TypeArgs.IsEmpty ||
                    member.Context.MethodArgs.Length != member.Signature.GenericParameterCount ||
                    !member.Context.MethodArgs.All(Resolved) || member.Parent.Owner is not { } image ||
                    !FrameworkAssembly.IsCoreDefinition(image) ||
                    !TypeShapeInfo.IsPrimitive(member.Signature.ReturnType, PrimitiveTypeCode.Boolean) ||
                    !Bindings.TryGet(Signature.Set, member.Parent, member.FullSignature, out var binding)) return null;
                if (binding.RuntimeOperation == RuntimeOp.ContainsManagedReferences && member.Context.MethodArgs is [var element])
                    return MemoryLayout.ContainsManagedReferences(Signature.Set, Owner, element, new(Signature.Set));
                if (binding is not { Kind: BindingKind.Inline, InlineTemplate: { } template }) return null;
                return InlineTemplate.Required(template, query.Arguments.Count).BooleanConstant;
            }
            if (condition is not Call { Arguments: [var a, var b], Method.IsStatic: true } call) return null;
            // ILSpy 识别运算符种类。只有下方验证过的核心库 Type 比较才能裁掉分支。
            var comparison = HighLevelStatements.Operator(call.Method);
            if (comparison is not (OperatorType.Equality or OperatorType.Inequality) ||
                Token(a) is not { } left || Token(b) is not { } right) return null;
            var op = Signature.Method(call.Method);
            if (!CoreType(op.Parent) || op.Signature.GenericParameterCount != 0 ||
                !TypeShapeInfo.IsPrimitive(op.Signature.ReturnType, PrimitiveTypeCode.Boolean) ||
                op.Signature.ParameterTypes is not [var x, var y] || !CoreType(x) || !CoreType(y) ||
                !Resolved(left) || !Resolved(right))
                return null;
            var equal = FrameworkTypeInfo.SameType(Signature.Set, Owner, left, right);
            return comparison == OperatorType.Equality ? equal : !equal;
        }
        catch (StructuredMethodPipeline.TranslationFailure)
        {
            // 缺失的类型交给原有站点验证，不能将解析失败解释成两个类型不相等。
            return null;
        }
    }

    // RuntimeInformation.IsOSPlatform 把 OSPlatform.Name 交给 OperatingSystem.IsOSPlatform。
    // 只取核心库常量属性和已知不会抛异常的 Create 输入。default、空串和动态输入须保留原验证与求值。
    private bool? PlatformQuery(Call query, ILInstruction argument)
    {
        var member = Signature.Method(query.Method);
        if (!member.Context.IsEmpty || !TypeShapeInfo.IsPrimitive(member.Signature.ReturnType, PrimitiveTypeCode.Boolean) ||
            member.Signature.ParameterTypes is not [var parameter]) return null;
        var value = ILAstSites.Producer(argument);
        if (FrameworkTypeInfo.IsCoreIdentity(Signature.Set, Owner, member.Parent, typeof(OperatingSystem).FullName!) &&
            FrameworkTypeInfo.IsString(Signature.Set, Owner, parameter) && value is LdStr text &&
            Bindings!.TryGet(Signature.Set, member.Parent, member.FullSignature, out var binding) &&
            binding is { SelfHosted.IsBuiltIn: true, Status: BindingStatus.Bound })
            return IsTarget(text.Value);
        if (!FrameworkTypeInfo.IsCoreIdentity(Signature.Set, Owner, member.Parent, typeof(RuntimeInformation).FullName!) ||
            !PlatformType(parameter) || value is not Call { Method.IsStatic: true } source) return null;
        var factory = Signature.Method(source.Method);
        if (!factory.Context.IsEmpty || !PlatformType(factory.Parent) || !PlatformType(factory.Signature.ReturnType))
            return null;
        if (factory.Name == nameof(OSPlatform.Create) && factory.Signature.ParameterTypes is [var name] &&
            FrameworkTypeInfo.IsString(Signature.Set, Owner, name) && source.Arguments is [var input] &&
            ILAstSites.Producer(input) is LdStr { Value.Length: > 0 } literal)
            return IsTarget(literal.Value);
        if (!factory.Signature.ParameterTypes.IsEmpty) return null;
        return factory.Name switch
        {
            "get_" + nameof(OSPlatform.Windows) or "get_" + nameof(OSPlatform.OSX) or
            "get_" + nameof(OSPlatform.Linux) or "get_" + nameof(OSPlatform.FreeBSD) => false,
            _ => null
        };

        static bool IsTarget(string text) =>
            string.Equals(text, BCL.OperatingSystemModule.PlatformName, StringComparison.OrdinalIgnoreCase);
    }

    private bool PlatformType(TypeInfo type) =>
        FrameworkTypeInfo.IsCoreIdentity(Signature.Set, Owner, type, typeof(OSPlatform).FullName!);

    private bool CoreType(TypeInfo type) => FrameworkTypeInfo.IsCoreIdentity(Signature.Set, Owner, type, typeof(Type).FullName!);

    private TypeInfo? Token(ILInstruction input)
    {
        if (ILAstSites.Producer(input) is not Call { Method: { IsStatic: true, Name: nameof(Type.GetTypeFromHandle) },
            Arguments: [var token] } call || ILAstSites.Producer(token) is not LdTypeToken type) return null;
        var get = Signature.Method(call.Method);
        if (!CoreType(get.Parent) || get.Signature.GenericParameterCount != 0 || !CoreType(get.Signature.ReturnType) ||
            get.Signature.ParameterTypes is not [var handle] ||
            !FrameworkTypeInfo.IsCoreIdentity(Signature.Set, Owner, handle, typeof(RuntimeTypeHandle).FullName!)) return null;
        return Signature.Close(type.Type);
    }

    private bool Resolved(TypeInfo type)
    {
        if (TypeShapeInfo.PrimitiveCode(type) != default) return true;
        if (TypeShapeInfo.TryGetArray(type, out var element, out _)) return Resolved(element);
        if (!type.IsNamed || !TypeFacts.TryResolve(Signature.Set, Owner, type, out var image, out var definition) ||
            image.Metadata.GetTypeDefinition(definition).GetGenericParameters().Count != type.Args.Length) return false;
        foreach (var argument in type.Args)
            if (!Resolved(argument)) return false;
        return true;
    }
}
