using System.Collections.Immutable;
using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        private ModuleDocument? EmitInternalTypes()
        {
            var ordered = OrderInternalTypes();
            if (ordered.Count == 0) return null;

            var moduleImports = CreateModuleScope(catalog.Outputs.Types, reachability.UncheckedReceivers);
            var scope = new IrBuilder.LoweringScope(emittingInternalTypes: true, symbols: symbols);
            // Internal methods are printed as they are lowered. Reserve parameter names
            // across classes first so later methods cannot shadow an earlier import.
            foreach (var (type, _) in ordered)
            {
                var metadata = type.Assembly.Metadata;
                foreach (var method in metadata.GetTypeDefinition(type.Handle).GetMethods())
                    foreach (var handle in metadata.GetMethodDefinition(method).GetParameters())
                        moduleImports.Reserve(JsNaming.EscapeIdentifier(metadata.GetString(metadata.GetParameter(handle).Name)));
            }
            var typeStatements = new List<Statement>();
            var interfaceMap = reachability.InterfaceBridges.ToLookup(static bridge => bridge.Class, StringComparer.Ordinal);
            var initializerReads = new HashSet<string>(StringComparer.Ordinal);
            var failed = false;

            foreach (var (type, baseName) in ordered)
            {
                var asm = type.Assembly;
                var metadata = asm.Metadata;
                var def = metadata.GetTypeDefinition(type.Handle);
                var typeArgs = type.TypeArgs.IsDefault ? ImmutableArray<TypeInfo>.Empty : type.TypeArgs;
                var typeInst = typeArgs.IsEmpty ? Instantiation.Empty : new Instantiation(typeArgs, ImmutableArray<TypeInfo>.Empty);
                var jsClass = TypePlan.InternalTypeJsName(asm, type.Handle, typeArgs);
                var isStruct = TypeFacts.IsValueTypeDefinition(set, asm, type.Handle, formatter);
                var typeTags = TypeFacts.CollectAssignableTypeTags(set, asm, type.Handle, formatter, typeArgs);
                var (instanceFields, staticFields) = PlanInternalFields(type, typeInst, moduleImports);

                var displayTag = typeTags[0];
                var preciseInitialization = TypeFacts.HasPreciseInitializer(metadata, def);
                var members = new List<Node>
                {
                    FieldOf("$type", Literal(displayTag), isStatic: false),
                    FieldOf("$types", new ArrayExpression(NodeList.From<Expression?>(typeTags.Select(static t => (Expression?)Literal(t)).ToArray())), isStatic: false),
                };
                foreach (var sf in staticFields)
                {
                    if (preciseInitialization) AddInitializedField(members, jsClass, sf);
                    else members.Add(FieldOf(sf.JsName, sf.InitExpression, isStatic: true));
                }
                foreach (var inf in instanceFields)
                    members.Add(FieldOf(inf.JsName, inf.InitExpression, isStatic: false));

                if (isStruct)
                    AddStructMethods(members, jsClass, instanceFields, moduleImports);

                var typeInstKey = typeInst.Key;
                var emittedMethodKeys = new HashSet<(MethodDefinitionHandle, string)>();
                foreach (var mh in def.GetMethods())
                {
                    var mDef = metadata.GetMethodDefinition(mh);
                    if (mDef.RelativeVirtualAddress == 0) continue;
                    var rawName = metadata.GetString(mDef.Name);
                    var isCtor = rawName == ".ctor";
                    var isCctor = rawName == ".cctor";

                    // 构造器随类实例化。普通方法仅保留可达且声明类型实参匹配的实例。
                    IEnumerable<Instantiation> instantiations = isCtor || isCctor
                        ? [typeInst]
                        : reachedPrivateMethods[(asm, mh)]
                            .Where(rm => TypeArgumentKey(rm.Inst.TypeArgs) == typeInstKey)
                            .Select(static rm => rm.Inst);
                    foreach (var mInst in instantiations)
                    {
                        if (!emittedMethodKeys.Add((mh, mInst.Key))) continue;
                        var ir = Lower(scope, null, asm, mh, mInst);
                        if (ir is null)
                        {
                            failed = true;
                            continue;
                        }

                        // 延迟初始化的 .cctor 在首次访问时运行。只有立即执行的 static 块
                        // 才能在 ES 模块求值期间读到循环依赖上的未初始化字段。
                        moduleImports.CollectImports(ir, isCctor && !preciseInitialization ? initializerReads : null);

                        if (isCctor)
                        {
                            var initializer = RenderIrBody(ir, moduleImports, isExport: false);
                            if (preciseInitialization)
                                AddLazyInitializer(members, jsClass, displayTag, staticFields, initializer, moduleImports);
                            else
                                members.Add(EagerInitializer(initializer));
                            continue;
                        }

                        var jsParamNames = ir.Parameters.Skip(ir.IsInstance ? 1 : 0).Select(static p => p.Name).ToList();
                        var sig = mDef.DecodeSignature(formatter, mInst);
                        if (isCtor)
                            members.Add(ConstructorFactory(jsClass, TypePlan.MangledFactoryName(sig), ir.JsName, jsParamNames));

                        var methodBody = RenderIrBody(ir, moduleImports, isExport: false);
                        if (preciseInitialization && (!ir.IsInstance || isCtor || isStruct))
                            methodBody = BodyOf([InitializeType(jsClass), .. methodBody.Body]);
                        members.Add(MethodOf(ir.JsName, jsParamNames, methodBody, isStatic: !ir.IsInstance));

                        // The async builder invokes MoveNext through a fixed runtime protocol.
                        if (rawName == "System.Runtime.CompilerServices.IAsyncStateMachine.MoveNext" && ir.IsInstance)
                        {
                            members.Add(MethodOf("MoveNext__", [], BodyOf([new ReturnStatement(
                                Invoke(Member(new ThisExpression(), ir.JsName)))]), isStatic: false));
                        }
                    }
                }

                AddBridges(members, jsClass, interfaceMap[jsClass]);
                typeStatements.Add(ExportDeclaration(ClassOf(jsClass, baseName, members)));
                if (reachability.DynamicTypes?.Contains(type.DisplayName) == true)
                {
                    moduleImports.UseHelper(RuntimeOp.DynamicRegisterType);
                    typeStatements.Add(new NonSpecialExpressionStatement(moduleImports.RuntimeCall(
                        RuntimeOp.DynamicRegisterType, Literal(typeTags[0]), new Identifier(jsClass))));
                }
            }

            if (failed) return null;

            var output = new ModuleDocument.Builder();
            moduleImports.CollectRequiredExports(internalExportsByModule);
            var separate = moduleImports.WriteImports(output, includeTypes: false);
            foreach (var statement in typeStatements)
            {
                if (separate) output.BlankLine();
                output.Add(statement);
                separate = true;
            }
            return output.Build(catalog.Outputs.Types, initializerReads);
        }
    }
}
