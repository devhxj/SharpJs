using FieldAttributes = System.Reflection.FieldAttributes;
using System.Collections.Immutable;
using System.Globalization;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static IlMethodBody? ReadVerifiedBody(LoadedAssembly ownerAssembly, MethodDefinitionHandle handle,
        MethodDefinition method, TypeNameFormatter formatter, string display, List<Diagnostic> diagnostics)
    {
        if (method.RelativeVirtualAddress != 0 && BindingScanner.TryReadInlineAttribute(ownerAssembly, handle, formatter, out _))
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidInlineTemplate, DiagnosticSeverity.Error,
                $"{display} 的 [ESInline] 只能标在 extern 成员上。"));
            return null;
        }

        if (method.RelativeVirtualAddress == 0)
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, $"{display} 没有 IL 方法体且未命中绑定活表。"));
            return null;
        }

        try
        {
            return ownerAssembly.ReadBody(handle);
        }
        catch (Exception exception) when (exception is BadImageFormatException or IlFormatException)
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display}：{exception.Message}"));
            return null;
        }
    }

    private static ImmutableArray<IrParameter> ReadParameters(AssemblySet set, LoadedAssembly ownerAssembly,
        ModuleRecord? ownerModule, MethodDefinition method, MethodSignature<TypeInfo> signature,
        Instantiation inst, TypeNameFormatter formatter, LoweringScope scope)
    {
        var metadata = ownerAssembly.Metadata;
        var declaringTypeHandle = method.GetDeclaringType();
        var isInstance = signature.Header.IsInstance;
        var paramNames = ReadParameterNames(metadata, method, ownerModule);

        var paramCount = ArgumentCount(signature);
        var parameters = ImmutableArray.CreateBuilder<IrParameter>(paramCount);
        var usedNames = new HashSet<string>(StringComparer.Ordinal);
        if (isInstance)
        {
            var thisTypeInfo = new TypeInfo(ownerAssembly.TypeName(declaringTypeHandle), TypeSource.Definition, declaringTypeHandle, ownerAssembly, inst.TypeArgs);
            var thisIsStruct = TypeFacts.IsStructType(set, thisTypeInfo, formatter);
            parameters.Add(new IrParameter(0, "this", thisTypeInfo, thisIsStruct ? StackType.ManagedRef : StackType.Object, MarshallingTable.For(thisTypeInfo), thisIsStruct, thisIsStruct, false));
            usedNames.Add("this");
        }
        for (var i = 0; i < signature.ParameterTypes.Length; i++)
        {
            var rawName = i < paramNames.Length && !string.IsNullOrEmpty(paramNames[i]) ? paramNames[i] : "arg" + (i + (isInstance ? 1 : 0)).ToString(CultureInfo.InvariantCulture);
            var paramJsName = JsNaming.AllocateParameter(rawName, usedNames, scope.ModuleNames);
            var pType = signature.ParameterTypes[i];
            var isByRef = TypeShapeInfo.HasByReferenceShape(pType);
            var isStruct = !isByRef && TypeFacts.IsStructType(set, pType, formatter);
            var isF32 = pType.Display == "float32";
            var st = isStruct ? StackType.ValueType : StorageStack(set, formatter, pType);
            parameters.Add(new IrParameter(i + (isInstance ? 1 : 0), paramJsName, pType, st, MarshallingTable.For(pType), isStruct, isByRef, isF32));
        }
        return parameters.MoveToImmutable();
    }

    private static ImmutableArray<IrLocal> ReadLocals(AssemblySet set, LoadedAssembly ownerAssembly,
        IlMethodBody body, Instantiation inst, TypeNameFormatter formatter, string display, List<Diagnostic> diagnostics,
        LoweringScope scope)
    {
        var metadata = ownerAssembly.Metadata;
        var locals = ImmutableArray.CreateBuilder<IrLocal>();
        if (body.LocalSignatureToken != 0)
        {
            try
            {
                var localTypes = metadata.GetStandaloneSignature((StandaloneSignatureHandle)MetadataTokens.EntityHandle(body.LocalSignatureToken)).DecodeLocalSignature(formatter, inst);
                for (var i = 0; i < localTypes.Length; i++)
                {
                    var lt = localTypes[i];
                    var isByRef = TypeShapeInfo.HasByReferenceShape(lt);
                    var isStruct = !isByRef && TypeFacts.IsStructType(set, lt, formatter);
                    var isF32 = lt.Display == "float32";
                    string? initType = null;
                    var scalarClone = false;
                    if (isStruct && TypeFacts.TryResolve(set, ownerAssembly, lt, out var sAsm, out var sDef) &&
                        (!FrameworkAssembly.IsFramework(sAsm) ||
                         scope.FrameworkBodies?.HasLayout(sAsm, sDef, new Instantiation(lt.Args, []).Key) == true))
                    {
                        initType = TypePlan.InternalTypeJsName(sAsm, sDef, lt.Args);
                        var definition = sAsm.Metadata.GetTypeDefinition(sDef);
                        scalarClone = lt.Args.IsDefaultOrEmpty && definition.GetFields().All(field =>
                        {
                            var member = sAsm.Metadata.GetFieldDefinition(field);
                            return (member.Attributes & FieldAttributes.Static) != 0 ||
                                TypeFacts.IsPrimitiveValueType(member.DecodeSignature(formatter, Instantiation.Empty));
                        });
                    }
                    var st = isStruct ? StackType.ValueType : StorageStack(set, formatter, lt);
                    locals.Add(new IrLocal(i, lt, st, MarshallingTable.For(lt), isStruct, isByRef, isF32, initType) { HasScalarClone = scalarClone });
                }
            }
            catch (BadImageFormatException exception)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 局部变量签名解码失败：{exception.Message}"));
                return default;
            }
        }
        return locals.ToImmutable();
    }

    private static string[] ReadParameterNames(MetadataReader metadata, MethodDefinition method, ModuleRecord? module)
    {
        var list = new List<(int Sequence, string Name)>();
        foreach (var handle in method.GetParameters())
        {
            var p = metadata.GetParameter(handle);
            if (p.SequenceNumber > 0)
            {
                var raw = metadata.GetString(p.Name);
                list.Add((p.SequenceNumber, module?.NameOf(handle, raw) ?? raw));
            }
        }
        if (list.Count == 0) return [];
        var max = list.Max(static p => p.Sequence);
        var names = new string[max];
        foreach (var (seq, name) in list) names[seq - 1] = name;
        return names;
    }
}
