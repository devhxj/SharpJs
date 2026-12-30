using System.Reflection.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>为 ILSpy 合成的节点还原与 CIL 操作数相同的闭合类型。调用方提供实际声明类型和方法实参。</summary>
/// <remarks>泛型参数按所有者和索引替换，数组保留元素节点。命名类型只接受同一映像的 TypeDef，
/// 不能把反编译显示名当作运行时标签，尤其是嵌套类型、可空类型和同名外部类型。</remarks>
internal readonly record struct ILSpySignature(AssemblySet Set, Instantiation Instance)
{
    internal TypeInfo Close(IType type) => Close(type, new TypeNameFormatter(Set));

    private TypeInfo Close(IType type, TypeNameFormatter formatter)
    {
        if (type is ITypeParameter parameter)
        {
            var args = parameter.OwnerType == SymbolKind.Method ? Instance.MethodArgs : Instance.TypeArgs;
            if ((uint)parameter.Index < (uint)args.AsSpan().Length) return args[parameter.Index];
            throw new StructuredMethodPipeline.TranslationFailure($"无法闭合类型参数 {parameter.Name}。");
        }
        if (type.Kind == TypeKind.Dynamic) return PrimitiveSignature.Decode(PrimitiveTypeCode.Object);
        if (type is ArrayType array)
        {
            var element = Close(array.ElementType, formatter);
            return array.Dimensions == 1 ? formatter.GetSZArrayType(element) :
                formatter.GetArrayType(element, new ArrayShape(array.Dimensions, [], []));
        }
        if (type is PointerType pointer) return formatter.GetPointerType(Close(pointer.ElementType, formatter));
        if (type is ByReferenceType reference) return formatter.GetByReferenceType(Close(reference.ElementType, formatter));
        return Named(type, formatter, asOwner: false);
    }

    private TypeInfo Named(IType type, TypeNameFormatter formatter, bool asOwner)
    {
        if (type.GetDefinition() is not { ParentModule: { } module,
                MetadataToken: { Kind: HandleKind.TypeDefinition } token } ||
            Set.ResolveImage(module.AssemblyName, null) is not { } image ||
            !ILSpyImageResolver.Matches(module.MetadataFile, image))
            throw new StructuredMethodPipeline.TranslationFailure($"没有与恢复类型 {type.ReflectionName} 对应的元数据定义。");
        var definition = image.DefinitionType((TypeDefinitionHandle)token);
        var code = TypeShapeInfo.PrimitiveCode(definition);
        if (!asOwner && code != default) return PrimitiveSignature.Decode(code);
        if (type.TypeArguments.Count == 0) return definition;
        var arguments = System.Collections.Immutable.ImmutableArray.CreateBuilder<TypeInfo>(type.TypeArguments.Count);
        foreach (var argument in type.TypeArguments) arguments.Add(Close(argument, formatter));
        return formatter.GetGenericInstantiation(definition, arguments.MoveToImmutable());
    }

    /// <summary>恢复树中的调用没有调用方 MemberRef。按声明映像验证 MethodDef，再代入两组实参。</summary>
    internal RawCall Method(IMethod method)
    {
        var formatter = new TypeNameFormatter(Set);
        var parent = Named(method.DeclaringType!, formatter, asOwner: true);
        if (parent.Owner is not { } image || method.MetadataToken is not { Kind: HandleKind.MethodDefinition } token ||
            image.Metadata.GetMethodDefinition((MethodDefinitionHandle)token).GetDeclaringType() != parent.Handle)
            throw new StructuredMethodPipeline.TranslationFailure($"无法确定表达式树方法 {method.FullName} 的声明身份。");
        var handle = (MethodDefinitionHandle)token;
        var definition = image.Metadata.GetMethodDefinition(handle);
        var inst = new Instantiation(parent.Args, [.. method.TypeArguments.Select(Close)]);
        return new(parent, image.Metadata.GetString(definition.Name), definition.DecodeSignature(formatter, inst),
            inst, handle, IsSpecification: !inst.MethodArgs.IsEmpty);
    }

    /// <summary>表达式树的字段读取没有原始 ldfld 站点，须从字段定义复用声明方分配的名称和存储布局。</summary>
    internal BoundLoadField LoadField(IField field, Emit.TypeMemberNames memberNames)
    {
        var formatter = new TypeNameFormatter(Set);
        var declaring = Close(field.DeclaringType, formatter);
        if (declaring.Owner is not { } image || field.MetadataToken is not { Kind: HandleKind.FieldDefinition } token ||
            image.Metadata.GetFieldDefinition((FieldDefinitionHandle)token).GetDeclaringType() != declaring.Handle)
            throw new StructuredMethodPipeline.TranslationFailure($"无法确定表达式树字段 {field.FullName} 的声明身份。");
        var handle = (FieldDefinitionHandle)token;
        var type = image.Metadata.GetFieldDefinition(handle).DecodeSignature(formatter, new Instantiation(declaring.Args, []));
        var copy = TypeFacts.NeedsValueCopy(Set, type, formatter);
        return new(IrBuilder.StorageStack(formatter, type, copy), memberNames.Field(image, handle, declaring.Args),
            false, false, copy);
    }

    internal string Tag(IType type) => TypeFacts.RuntimeTypeTag(Close(type));
}
