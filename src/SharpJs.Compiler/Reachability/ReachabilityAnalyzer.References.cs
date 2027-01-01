using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    internal sealed partial class State
    {
        /// <summary>按闭合实例展开 ILSpy 可达块内的引用。无法读取方法体时只跳过该实例。</summary>
        private void Process(MethodItem item)
        {
            // 虚槽只需要声明。直接调用通过表示检查后才扫描实际依赖。
            if (FrameworkAssembly.IsFramework(item.Assembly) &&
                !_frameworkBodies.Contains(item.Assembly, item.Handle, item.Inst)) return;
            var metadata = item.Assembly.Metadata;
            ILAstSession.MethodInput input;
            try
            {
                input = session.BorrowInput(item.Assembly, item.Handle, item.Inst);
            }
            catch (BadImageFormatException exception)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)}：{exception.Message}"));
                return;
            }

            var body = input.Body;
            _instructions += body.Instructions.Length;
            if (!_hasExceptionFilters && !body.ExceptionRegions.IsDefaultOrEmpty)
                _hasExceptionFilters = body.ExceptionRegions.Any(r => r.Kind == ExceptionRegionKind.Filter);

            var members = session.Members(item.Assembly, item.DeclaringType, item.Inst, _formatter);
            try
            {
                foreach (var local in members.Locals(body.LocalSignature))
                {
                    RecordConstructedDefault(local, item.Module);
                    MarkTypeInfo(local, metadata, item.Module);
                }
            }
            catch (BadImageFormatException exception)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)} 局部变量签名解码失败：{exception.Message}"));
            }

            foreach (var instruction in body.ReferenceSites)
            {
                try { FollowReference(item, members, input, instruction); }
                catch (BadImageFormatException exception)
                {
                    var kind = instruction.Reference.Kind == HandleKind.StandaloneSignature ? "独立签名" : "成员引用";
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error,
                        $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)} {kind} IL_{instruction.Offset:X4} 解码失败：{exception.Message}"));
                }
            }
            FollowTreeSites(item, input.Tree.Dependencies);
        }

        /// <summary>由工厂恢复的调用没有直接 call 指令。迭代器和普通方法都按闭合后的入口签名追踪它们。</summary>
        private void FollowTreeSites(MethodItem item, RecoveredDependencies dependencies)
        {
            if (dependencies.TreeSiteCount == 0) return;
            try
            {
                foreach (var operation in dependencies.TreeSites(new(set, item.Inst)))
                {
                    if (operation.Call is { } call)
                    {
                        var site = new CallSite(operation.Code, null, null);
                        if (ResolveMethod(item, call, site) is { } target)
                        {
                            RecordTaskCall(item, target, call, site);
                            ProcessMethodTarget(item, target, site);
                        }
                    }
                    else FollowType(item, operation.Type!, operation.Code);
                }
            }
            catch (StructuredMethodPipeline.TranslationFailure error)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)} — {error.Message}"));
            }
        }

        private void FollowReference(MethodItem item, MemberContext members, ILAstSession.MethodInput input, IlInstruction instruction)
        {
            if (instruction.Reference.Kind == HandleKind.UserString)
            {
                _stringLiterals++;
                return;
            }

            var handle = instruction.Entity;
            var opcode = instruction.OpCode;

            var metadata = item.Assembly.Metadata;
            switch (handle.Kind)
            {
                case HandleKind.FieldDefinition:
                case HandleKind.MemberReference when
                    metadata.GetMemberReference((MemberReferenceHandle)handle).GetKind() == MemberReferenceKind.Field:
                    var field = members.Field(handle);
                    if (bindings.TryResolve(set, field, opcode, out var binding, out _))
                        RecordBindingHit(binding.FullSignature, binding, item.Module);
                    else if (field.Definition.IsNil) ResolveFieldReference(item, field, opcode);
                    else FollowField(item.Assembly, field.Definition, field.Context, item.Module, opcode);
                    break;
                case HandleKind.MethodDefinition:
                case HandleKind.MemberReference:
                case HandleKind.MethodSpecification:
                    var constrainedType = members.TypeOperand(instruction.Constraint);
                    var call = members.Method(handle);
                    var receiver = input.ReceiverAt(instruction.NextOffset, members);
                    // 值对象没有托管原型。只检查这个调用点能证明的接收者，不能让不相关的
                    // object 调用改变整个闭包中的布局或阻止其他模块导出值对象。
                    if (receiver.Sources is { } sources)
                        foreach (var source in sources)
                            CheckShape(source.Assembly, source.Type, observation: call.FullSignature);
                    if (opcode is ILOpCode.Callvirt or ILOpCode.Ldvirtftn &&
                        MethodDispatch.ResolveKnownOverride(set, item.Assembly, call, receiver,
                            opcode, constrainedType, _formatter) is { } implementation)
                    {
                        if (bindings.Restriction(set, call) is { } denied)
                            RecordBindingHit(call.FullSignature, denied, item.Module);
                        else if (!WebProjection.IsNativeMember(implementation.Owner.Assembly, implementation.Owner.Type, implementation.Handle))
                            EnqueueMethod(ResolvedMethod.From(implementation), "override", item.Module);
                        break;
                    }
                    var site = new CallSite(opcode, constrainedType, receiver.Sources)
                    {
                        Offset = instruction.Offset,
                        Receiver = input.Sites.ReceiverSource(instruction.NextOffset)
                    };
                    if (ResolveMethod(item, call, site) is { } target)
                    {
                        RecordTaskCall(item, target, call, site);
                        if (opcode is ILOpCode.Call or ILOpCode.Callvirt or ILOpCode.Newobj)
                            RecordArgumentSources(item, target, call, input.Tree, instruction.NextOffset);
                        ProcessMethodTarget(item, target, site);
                    }
                    break;

                case HandleKind.TypeDefinition:
                case HandleKind.TypeReference:
                case HandleKind.TypeSpecification:
                    FollowType(item, TokenResolver.TypeOf(item.Assembly, handle, _formatter, item.Inst), opcode);
                    break;
                case HandleKind.StandaloneSignature:
                    var signature = members.IndirectCall((StandaloneSignatureHandle)handle);
                    MarkTypeInfo(signature.ReturnType, metadata, item.Module);
                    foreach (var parameter in signature.ParameterTypes) MarkTypeInfo(parameter, metadata, item.Module);
                    break;
            }
        }

        private void FollowField(LoadedAssembly assembly, FieldDefinitionHandle handle, Instantiation context,
            Modules.ModuleRecord module, ILOpCode opcode)
        {
            // RVA 数据由绑定器按托管布局读取。缺少布局时也不能替换成零初始化的 JS 字段。
            if (opcode is ILOpCode.Ldtoken or ILOpCode.Ldsflda &&
                assembly.Metadata.GetFieldDefinition(handle).GetRelativeVirtualAddress() != 0) return;
            MarkField(assembly, handle, context, module);
        }

        // 类型令牌可包含没有 TypeDef 的数组、指针和基元。只收集身份，不能使其方法或资源提前可达。
        private readonly HashSet<TypeInfo> _reflectionTypes = [];

        private void FollowType(MethodItem item, TypeInfo type, ILOpCode opcode)
        {
            if (opcode is ILOpCode.Ldtoken or ILOpCode.Mkrefany or ILOpCode.Box) _reflectionTypes.Add(type);
            if (opcode == ILOpCode.Newarr) _reflectionTypes.Add(_formatter.GetSZArrayType(type));
            if (opcode is ILOpCode.Isinst or ILOpCode.Castclass or ILOpCode.Unbox_any)
            {
                _testedTypes.TryAdd(TypeFacts.RuntimeTypeTag(type), type);
                // 数组自身仍有数组类型标签，只有直接检查实例才要求对象携带 CLR 身份。
                if (DefinitionOf(type, item.Assembly.Metadata) is { } tested)
                    CheckShape(tested.Assembly, tested.Handle, observation: opcode.ToString());
            }
            if (opcode == ILOpCode.Initobj && RecordConstructedDefault(type, item.Module)) return;
            if (opcode == ILOpCode.Newarr)
            {
                // stelem.ref 在运行时核对实际数组元素，源代码里未必另有 isinst。
                if (!TypeFacts.IsValueType(set, type, _formatter))
                    _testedTypes.TryAdd(TypeFacts.RuntimeTypeTag(type), type);
                RecordConstructedDefault(type, item.Module);
            }

            var metadata = item.Assembly.Metadata;
            MarkTypeInfo(type, metadata, item.Module);
            // box Nullable<T> 只有非空分支分配 T。装箱的分量值没有框架类布局，仍能接收对象虚调用。
            if (opcode == ILOpCode.Box && NullableTypeInfo.TryGetUnderlying(set, type, out var underlying)) type = underlying;
            // newarr 与 initobj 对引用类型都只写 null，不分配实例或触发其静态初始化器。
            if (opcode is ILOpCode.Initobj or ILOpCode.Box or ILOpCode.Newarr && DefinitionOf(type, metadata) is { } definition &&
                (opcode == ILOpCode.Box || TypeFacts.IsValueTypeDefinition(set, definition.Assembly, definition.Handle, _formatter)))
                AllocateType(definition.Assembly, definition.Handle, new Instantiation(type.Args, []), item.Module,
                    opcode == ILOpCode.Box && FrameworkTypeInfo.IsComponentValue(set, item.Assembly, type) ? type : null);
        }
    }
}
