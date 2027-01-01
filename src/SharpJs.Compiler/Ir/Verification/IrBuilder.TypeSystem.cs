using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>反射绑定读取的共享元数据。最终树决定依赖，实际键由闭合元数据和 PE 的声明决定。</summary>
internal sealed record ReflectionInput(Bindings.ImportPayload Table);

/// <summary>ldtoken 的闭合类型身份。字段和方法句柄不携带类型分类。</summary>
internal sealed record VerifiedTypeToken(string Tag, bool ValueType, bool Primitive)
{
    internal static VerifiedTypeToken Resolve(AssemblySet set, TypeNameFormatter formatter, TypeInfo type)
        => new(TypeFacts.RuntimeTypeTag(type), TypeFacts.IsValueType(set, type, formatter), TypeFacts.IsPrimitiveValueType(type));
}

public static partial class IrBuilder
{
    /// <summary>非泛型 Current 必须使用声明的元素表示。引用保持身份，可空值和枚举遵循普通装箱规则。</summary>
    private static object? ElementBox(ref LowerContext ctx, TypeInfo element) =>
        ElementBox(ctx.Set, ctx.Formatter, ctx.Scope, element);

    private static object? ElementBox(AssemblySet set, TypeNameFormatter formatter, LoweringScope scope, TypeInfo element)
    {
        var box = ResolveBox(set, formatter, element, scope);
        return box.Enum is { } table ? table : box.IsValueType ? box.Tag : null;
    }

    /// <summary>CIL、恢复的表达式树和数组装箱共用闭合类型。Nullable 的无值分支保留 null，枚举携带名称表。</summary>
    internal readonly record struct BoxingPlan(string Tag, bool IsValueType, bool Nullable, EnumDescriptor? Enum);

    internal static BoxingPlan ResolveBox(AssemblySet set, TypeNameFormatter formatter, TypeInfo type, LoweringScope? scope = null)
    {
        var nullable = NullableTypeInfo.TryGetUnderlying(set, type, out var payload);
        var concrete = nullable ? payload : type;
        var tag = TypeFacts.RuntimeTypeTag(concrete);
        var isValue = nullable || TypeFacts.IsValueType(set, type, formatter);
        var table = isValue && formatter.EnumDefinition(concrete) is { } definition
            ? scope?.EnumTable(formatter, definition, concrete) ?? EnumMetadata(formatter, definition, tag)
            : null;
        return new(tag, isValue, nullable, table);
    }

    /// <summary>只登记闭包内可以观察到的数组转换。isinst、castclass 和协变存储由同一个类型测试集驱动。</summary>
    internal static System.Collections.Immutable.ImmutableArray<string> CovariantArrayTags(AssemblySet set,
        TypeNameFormatter formatter, ShapeProjection shapes, IReadOnlyDictionary<string, TypeInfo> tests, TypeInfo element)
    {
        if (tests.Count == 0) return [];
        var origin = element.Owner ?? set.Main;
        var source = formatter.GetSZArrayType(element);
        var identity = TypeFacts.RuntimeTypeTag(source);
        var tags = new List<string>();
        foreach (var (tag, type) in tests)
        {
            if (tag == identity) continue;
            if (TypeShapeInfo.IsSZArray(type, out var item))
            {
                // 引用数组统一处理 object[]。Shape 没有托管接口身份，不能由标记接口推断可写性。
                if (FrameworkTypeInfo.IsObject(set, origin, item)) continue;
                if (TypeFacts.TryResolve(set, origin, element, out var owner, out var definition) &&
                    shapes.Resolve(owner, definition, formatter) != null &&
                    TypeFacts.TryResolve(set, origin, item, out var image, out var target) &&
                    TypeFacts.IsInterfaceDefinition(image, target)) continue;
            }
            else if (!TypeVariance.IsVectorInterface(set, origin, type)) continue;
            if (TypeVariance.ReferenceConversion(set, formatter, origin, source, type))
                tags.Add(tag);
        }
        return [.. tags];
    }

    private static bool LoadToken(ref LowerContext ctx, IlInstruction instruction)
    {
        var handle = instruction.Entity;
        string tag;
        if (handle.Kind is HandleKind.TypeDefinition or HandleKind.TypeReference or HandleKind.TypeSpecification)
        {
            var type = TokenResolver.TypeOf(ctx.OwnerAssembly, handle, ctx.Formatter, ctx.Inst);
            var info = VerifiedTypeToken.Resolve(ctx.Set, ctx.Formatter, type);
            ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.ValueType), StackType.ValueType, info));
            return true;
        }
        else
        {
            // Retain the defining image, token and closed context. Equal names
            // on distinct overloads must never alias the same runtime handle.
            var image = ctx.OwnerAssembly.Metadata;
            tag = $"{image.GetGuid(image.GetModuleDefinition().Mvid):N}:{instruction.Token:X8}:" +
                TokenResolver.Describe(ctx.OwnerAssembly, instruction.Token, ctx.Formatter, ctx.Inst);
            if (handle.Kind == HandleKind.FieldDefinition ||
                handle.Kind == HandleKind.MemberReference && image.GetMemberReference((MemberReferenceHandle)handle).GetKind() == MemberReferenceKind.Field)
            {
                var field = ctx.Members.Field(handle);
                if (TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, field.Parent, out var assembly, out var owner) &&
                    field.Resolve(assembly, owner, ctx.Formatter) is { } definition &&
                    assembly.Metadata.GetFieldDefinition(definition).GetRelativeVirtualAddress() is > 0 and var rva)
                {
                    if (!ReadRva(ref ctx, assembly, rva, field.Type, out var bytes)) return false;
                    tag += "\0" + bytes;
                }
            }
        }
        ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.ValueType), StackType.ValueType, tag));
        return true;
    }

    private static bool LowerTypeOperation(ref LowerContext ctx, IlInstruction insn) =>
        LowerTypeOperation(ref ctx, insn, OperandType(ref ctx, insn));

    private static bool LowerTypeOperation(ref LowerContext ctx, IlInstruction insn, TypeInfo typeInfo)
    {
        var m = insn.OpCode;
        var src = ctx.Pop(out var input);
        if (m == ILOpCode.Box)
        {
            BoxOperand(ref ctx, src, input.Type, typeInfo, temporary: false);
            return true;
        }
        // Nullable<T> 装箱后要么为 null，要么是底层值的箱。类型测试必须查询同一个运行时标签。
        var nullable = NullableTypeInfo.TryGetUnderlying(ctx.Set, typeInfo, out var payload);
        var tag = TypeFacts.RuntimeTypeTag(nullable ? payload : typeInfo);
        if (m is ILOpCode.Isinst or ILOpCode.Castclass)
        {
            var slot = ctx.Push(StackType.Object, exactType: typeInfo);
            // 消除检查只能比较和 newobj 同源的闭合声明身份，不能把可空装箱、数组
            // 或另一程序集中的同名类型当作同一个构造。
            string? key = nullable ? null : TypePlan.ClosedTypeKey(ctx.Set, ctx.OwnerAssembly, typeInfo);
            ctx.Ops.Add(m == ILOpCode.Isinst ? new IrIsInst(slot, src, tag) { TargetTypeKey = key }
                : new IrCastClass(slot, src, tag) { TargetTypeKey = key });
            return true;
        }

        var isVt = nullable || TypeFacts.IsValueType(ctx.Set, typeInfo, ctx.Formatter);
        var isStruct = !nullable && isVt && !TypeFacts.IsPrimitiveValueType(typeInfo) &&
            ctx.Formatter.EnumStorage(typeInfo) == null;
        if (m == ILOpCode.Unbox)
        {
            if (!isVt || nullable)
                return ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法取得 {typeInfo.Display} 的装箱地址。");
            ctx.Ops.Add(new IrUnboxAny(ctx.Push(StackType.ManagedRef, exactType: typeInfo),
                StackType.ManagedRef, src, TypeFacts.RuntimeTypeTag(typeInfo), true));
            return true;
        }
        var st = isStruct ? StackType.ValueType : StorageStack(ctx.Formatter, typeInfo);
        ctx.Ops.Add(new IrUnboxAny(ctx.Push(st, TypeShapeInfo.IsPrimitive(typeInfo, PrimitiveTypeCode.Single),
            isStruct, exactType: typeInfo), st, src, tag, isVt) { Nullable = nullable });
        return true;
    }

    /// <summary>显式 box 与 constrained. 调用继承实现共享装箱规则。隐式接收者不能改变 CIL 栈高。</summary>
    private static int BoxOperand(ref LowerContext ctx, int source, StackType input, TypeInfo type, bool temporary)
    {
        // 一旦写入 object 局部或传入 Enum 形参，调用点就无法再还原具体枚举。
        // 在仍有类型令牌的装箱站点携带同一份格式化元数据，空 Nullable 仍装为 null。
        var plan = ResolveBox(ctx.Set, ctx.Formatter, type, ctx.Scope);
        if (plan.Enum is { } table)
        {
            var map = LiteralArgument(ref ctx, table);
            var box = temporary ? ctx.TemporarySlot : ctx.Push(StackType.Object, exactType: type);
            ctx.Ops.Add(new IrRuntimeCall(box, StackType.Object, RuntimeOp.BoxEnum, [source, map]));
            return box;
        }
        var result = temporary ? ctx.TemporarySlot : ctx.Push(StackType.Object, exactType: type);
        ctx.Ops.Add(new IrBox(result, source, plan.Tag, plan.IsValueType)
        {
            Nullable = plan.Nullable,
            ReferenceIdentity = input == StackType.Object && !plan.IsValueType && !type.IsGenericParameter &&
                !TypeFacts.IsOpenGeneric(type.Args) &&
                (FrameworkTypeInfo.IsString(ctx.Set, ctx.OwnerAssembly, type) ||
                 FrameworkTypeInfo.IsObject(ctx.Set, ctx.OwnerAssembly, type) ||
                 type.IsNamed && TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, type, out _, out _))
        });
        return result;
    }

    // Array pseudo-methods have no MethodDef. ILSpy turns Get and Set into
    // ldobj/stobj with a multidimensional ldelema, preserving operand order.
    private static bool? RectangularCall(ref LowerContext ctx, IlInstruction instruction, RawCall call, bool create)
    {
        if (call.IsSpecification || call.Member?.Parent.Kind != HandleKind.TypeSpecification) return null;
        var name = call.Name;
        if (name is not (".ctor" or "Set" or "Get" or "Address")) return null;
        var array = call.Parent;
        if (!TypeShapeInfo.TryGetArray(array, out var element, out var rank) || rank < 2) return null;
        var sig = call.Signature;
        if (create != (name == ".ctor") || !sig.Header.IsInstance || sig.GenericParameterCount != 0 ||
            sig.Header.CallingConvention != SignatureCallingConvention.Default || sig.Header.HasExplicitThis ||
            sig.ParameterTypes.Length != rank + (name == "Set" ? 1 : 0) ||
            sig.ParameterTypes.Take(rank).Any(t => !TypeShapeInfo.IsPrimitive(t, PrimitiveTypeCode.Int32)) ||
            (name == "Set" && !FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, sig.ParameterTypes[^1], element)) ||
            !MatchesRectangularReturn(ref ctx, name, sig.ReturnType, element))
            return ctx.Error(DiagnosticIds.UnsupportedIL,
                $"{ctx.Display} 在 IL_{instruction.Offset:X4} 遇到不支持的数组签名 {array.Display}::{name}。");
        var slots = ctx.PopArguments(sig.ParameterTypes.Length + (create ? 0 : 1));
        if (create) return AllocateArray(ref ctx, instruction, array, element, [.. slots]);
        var op = name switch
        {
            "Set" => RuntimeOp.RectangularSet,
            "Address" => RuntimeOp.RectangularAddress,
            _ => RuntimeOp.RectangularGet
        };
        var type = sig.ReturnType;
        bool isStruct = TypeFacts.NeedsValueCopy(ctx.Set, element, ctx.Formatter);
        StackType? result = name == "Set" ? null : name == "Address" ? StackType.ManagedRef :
            StorageStack(ctx.Formatter, type, isStruct);
        ctx.Ops.Add(new IrRuntimeCall(result.HasValue ?
            ctx.Push(result.Value, TypeShapeInfo.IsPrimitive(type, PrimitiveTypeCode.Single),
                name == "Get" && isStruct, exactType: type) : null, result, op, [.. slots],
                CloneReturn: op == RuntimeOp.RectangularGet && isStruct)
            { ValueStorage = op == RuntimeOp.RectangularAddress ? ValueStorage(ref ctx, element, isStruct) : null });
        return true;
    }

    private static bool MatchesRectangularReturn(ref LowerContext ctx, string name, TypeInfo returnType, TypeInfo element) =>
        name switch
        {
            "Get" => FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, returnType, element),
            "Address" => TypeShapeInfo.IsByReference(returnType, out var referenced) &&
                FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, referenced, element),
            _ => FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, returnType, TypeInfo.Void)
        };
}
