using System.Collections.Immutable;
using System.Globalization;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static ILAstSession.MethodInput? ReadInput(ILAstSession session, LoadedAssembly ownerAssembly, MethodDefinitionHandle handle,
        MethodDefinition method, Instantiation inst, TypeNameFormatter formatter, string display, List<Diagnostic> diagnostics)
    {
        if (method.RelativeVirtualAddress != 0 && BindingScanner.TryReadInlineAttribute(ownerAssembly, handle, formatter, out _))
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidInlineTemplate, DiagnosticSeverity.Error,
                $"{display} 的 [Snippet] 只能标在 extern 成员上。"));
            return null;
        }

        if (method.RelativeVirtualAddress == 0)
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, $"{display} 没有可读取的 IL 方法体。"));
            return null;
        }

        try
        {
            return session.TakeInput(ownerAssembly, handle, inst);
        }
        catch (BadImageFormatException exception)
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display}：{exception.Message}"));
            return null;
        }
    }

    private static ImmutableArray<IrParameter> ReadParameters(AssemblySet set, LoadedAssembly ownerAssembly,
        ModuleRecord? ownerModule, MethodDefinition method, MethodSignature<TypeInfo> signature,
        Instantiation inst, TypeNameFormatter formatter, LoweringScope scope, StructProjection? structs)
    {
        var metadata = ownerAssembly.Metadata;
        var declaringTypeHandle = method.GetDeclaringType();
        var isInstance = signature.Header.IsInstance;
        var paramCount = ArgumentCount(signature);
        var parameters = ImmutableArray.CreateBuilder<IrParameter>(paramCount);
        var usedNames = new JsNameScope(scope.ModuleNames is { } names ? names.Contains : null);
        if (isInstance)
        {
            var thisTypeInfo = new TypeInfo(ownerAssembly.TypeName(declaringTypeHandle), TypeSource.Definition, declaringTypeHandle, ownerAssembly, inst.TypeArgs);
            var thisIsStruct = TypeFacts.IsStructType(set, thisTypeInfo, formatter);
            parameters.Add(new IrParameter(0, "this", thisTypeInfo, thisIsStruct ? StackType.ManagedRef : StackType.Object, MarshallingTable.For(thisTypeInfo), thisIsStruct, thisIsStruct, false));
            usedNames.Reserve("this");
        }
        var rawNames = ReadParameterNames(metadata, method, ownerModule, signature.ParameterTypes.Length);
        for (var i = 0; i < rawNames.Length; i++)
            if (string.IsNullOrEmpty(rawNames[i]))
                rawNames[i] = "arg" + (i + (isInstance ? 1 : 0)).ToString(CultureInfo.InvariantCulture);
        var paramNames = JsNaming.AllocateParameters(rawNames, usedNames);
        for (var i = 0; i < signature.ParameterTypes.Length; i++)
        {
            var paramJsName = paramNames[i];
            var pType = signature.ParameterTypes[i];
            var isByRef = TypeShapeInfo.HasByReferenceShape(pType);
            var isStruct = !isByRef && TypeFacts.NeedsValueCopy(set, pType, formatter);
            var isF32 = PrimitiveStorage.FromType(pType).IsFloat32;
            var st = StorageStack(formatter, pType, isStruct);
            var marshal = ownerModule == null ? MarshallingTable.For(pType) : MarshallingTable.Boundary(pType, formatter, structs);
            parameters.Add(new IrParameter(i + (isInstance ? 1 : 0), paramJsName, pType, st, marshal, isStruct, isByRef, isF32));
        }
        return parameters.MoveToImmutable();
    }

    private static ImmutableArray<IrLocal> ReadLocals(AssemblySet set, LoadedAssembly ownerAssembly,
        ImmutableArray<TypeInfo> localTypes, TypeNameFormatter formatter, LoweringScope scope)
    {
        if (localTypes.IsEmpty) return [];
        var locals = ImmutableArray.CreateBuilder<IrLocal>(localTypes.Length);
        for (var i = 0; i < localTypes.Length; i++)
        {
            var lt = localTypes[i];
            var isByRef = TypeShapeInfo.HasByReferenceShape(lt);
            var isStruct = !isByRef && TypeFacts.NeedsValueCopy(set, lt, formatter);
            var isF32 = PrimitiveStorage.FromType(lt).IsFloat32;
            string? initType = null;
            if (isStruct && !TypeFacts.IsInlineArray(set, lt, formatter) &&
                TypeFacts.TryResolve(set, ownerAssembly, lt, out var sAsm, out var sDef) &&
                (!FrameworkAssembly.IsFramework(sAsm) ||
                 scope.FrameworkBodies?.HasLayout(sAsm, sDef, new Instantiation(lt.Args, []).Key) == true))
                initType = TypePlan.InternalTypeKey(sAsm, sDef, lt.Args);
            var st = StorageStack(formatter, lt, isStruct);
            locals.Add(new IrLocal(i, lt, st, MarshallingTable.Storage(lt, formatter), isStruct, isByRef, isF32, initType));
        }
        return locals.MoveToImmutable();
    }

    private static string[] ReadParameterNames(MetadataReader metadata, MethodDefinition method, ModuleRecord? module, int count)
    {
        var names = new string[count];
        foreach (var handle in method.GetParameters())
        {
            var p = metadata.GetParameter(handle);
            if (p.SequenceNumber > 0 && p.SequenceNumber <= count)
            {
                var raw = metadata.GetString(p.Name);
                names[p.SequenceNumber - 1] = module?.NameOf(handle, raw) ?? raw;
            }
        }
        return names;
    }
}
