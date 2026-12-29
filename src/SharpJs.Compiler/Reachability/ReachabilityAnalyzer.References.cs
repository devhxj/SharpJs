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
                input = session.BorrowInput(item.Assembly, item.Handle);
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
                    if (receiver.Identity)
                    {
                        if (receiver.Sources == null) _unknownIdentity = true;
                        else foreach (var source in receiver.Sources) ObserveIdentity(source.Assembly, source.Type);
                    }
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
                    var site = new CallSite(opcode, constrainedType, receiver.Sources);
                    if (ResolveMethod(item, call, site) is { } target)
                        ProcessMethodTarget(item, target, site);
                    break;

                case HandleKind.TypeDefinition:
                case HandleKind.TypeReference:
                case HandleKind.TypeSpecification:
                    FollowType(item, handle, opcode);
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

        private void FollowType(MethodItem item, EntityHandle handle, ILOpCode opcode)
        {
            var type = TokenResolver.TypeOf(item.Assembly, handle, _formatter, item.Inst);
            if (opcode is ILOpCode.Isinst or ILOpCode.Castclass or ILOpCode.Unbox_any)
            {
                _testedTypes.TryAdd(TypeFacts.RuntimeTypeTag(type), type);
                // 字面量没有 CLR 类型标签。数组的元素类型和接口测试也会观察到这一差别。
                var target = type;
                while (TypeShapeInfo.IsSZArray(target, out var element)) target = element;
                if (DefinitionOf(target, item.Assembly.Metadata) is { } tested)
                    ObserveIdentity(tested.Assembly, tested.Handle);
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
