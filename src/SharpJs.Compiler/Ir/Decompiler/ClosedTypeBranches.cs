using System.Reflection.Metadata;
using ICSharpCode.Decompiler.IL;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using OperatorType = ICSharpCode.Decompiler.CSharp.Syntax.OperatorType;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Ir;

/// <summary>根据目标平台常量和闭合的类型恒等关系确定后继。依赖扫描和绑定读取同一组可达基本块。</summary>
/// <remarks>只接受参数全为常量且基础适配为单个布尔字面量的核心库静态调用。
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
            if (Condition(test.Condition) is not { } taken) continue;
            // 原始块的条件跳转以无条件跳转或 leave 收尾。原位置上的其他 stloc 仍需正常求值。
            sites?.RecordJump(block.EndILOffset, (taken ? branch : fallthrough).TargetBlock.StartILOffset);
            if (taken) instructions[^1] = branch.Clone();
            instructions.RemoveAt(instructions.Count - 2);
            changed = true;
        }
        if (changed) root.SortBlocks(deleteUnreachableBlocks: true);
    }

    private bool? Condition(ILInstruction input)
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
            var value = Condition(compare.Left);
            return compare.Kind == ComparisonKind.Equality ? !value : value;
        }
        try
        {
            // 平台版本判断也可有整数实参。保留可能带有副作用或异常的计算及其原始执行顺序。
            if (Bindings != null && condition is Call { Method.IsStatic: true } query &&
                query.Arguments.All(argument => ILAstSites.Producer(argument) is LdcI4))
            {
                var member = Signature.Method(query.Method);
                if (!member.Context.IsEmpty || member.Parent.Owner is not { } image ||
                    !FrameworkAssembly.IsCoreDefinition(image) ||
                    !TypeShapeInfo.IsPrimitive(member.Signature.ReturnType, PrimitiveTypeCode.Boolean) ||
                    !Bindings.TryGet(Signature.Set, member.Parent, member.FullSignature, out var binding) ||
                    binding is not { Kind: BindingKind.Inline, InlineTemplate: { } template }) return null;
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
