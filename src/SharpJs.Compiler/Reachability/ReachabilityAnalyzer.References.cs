using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        /// <summary>按闭合实例展开 ILSpy 可达块内的引用。无法读取方法体时只跳过该实例。</summary>
        private void Process(MethodItem item)
        {
            // 虚槽只需要声明。直接调用通过表示检查后才扫描实际依赖。
            if (FrameworkAssembly.IsFramework(item.Assembly) &&
                !_frameworkBodies.Contains(item.Assembly, item.Handle, item.Inst)) return;
            var metadata = item.Assembly.Metadata;
            IlMethodBody body;
            try
            {
                body = session.BorrowInput(item.Assembly, item.Handle).Body;
            }
            catch (BadImageFormatException exception)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)}：{exception.Message}"));
                return;
            }

            _instructions += body.Instructions.Length;
            if (!_hasExceptionFilters && !body.ExceptionRegions.IsDefaultOrEmpty)
                _hasExceptionFilters = body.ExceptionRegions.Any(r => r.Kind == ExceptionRegionKind.Filter);

            if (!body.LocalSignature.IsNil)
            {
                try
                {
                    var locals = metadata.GetStandaloneSignature(body.LocalSignature).DecodeLocalSignature(_formatter, item.Inst);
                    foreach (var local in locals)
                    {
                        RecordDefaultFactory(local, item.Module);
                        MarkTypeInfo(local, metadata, item.Module);
                    }
                }
                catch (BadImageFormatException exception)
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)} 局部变量签名解码失败：{exception.Message}"));
                }
            }

            var members = new MemberContext(item.Assembly, item.DeclaringType, item.Inst, _formatter);
            foreach (var instruction in body.ReferenceSites)
            {
                try { FollowReference(item, members, instruction); }
                catch (BadImageFormatException exception)
                {
                    var kind = instruction.Reference.Kind == HandleKind.StandaloneSignature ? "独立签名" : "成员引用";
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error,
                        $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)} {kind} IL_{instruction.Offset:X4} 解码失败：{exception.Message}"));
                }
            }
        }

        private void FollowReference(MethodItem item, MemberContext members, IlInstruction instruction)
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
                    else if (field.Definition.IsNil) ResolveFieldReference(item, field);
                    else FollowField(item, field, opcode);
                    break;
                case HandleKind.MethodDefinition:
                case HandleKind.MemberReference:
                case HandleKind.MethodSpecification:
                    var constrainedType = members.Constraint(instruction.Constraint);
                    if (ResolveMethod(item, members.Method(handle), constrainedType, opcode) is { } target)
                        ProcessMethodTarget(item, target, opcode, constrainedType);
                    break;

                case HandleKind.TypeDefinition:
                case HandleKind.TypeReference:
                case HandleKind.TypeSpecification:
                    FollowType(item, handle, opcode);
                    break;
                case HandleKind.StandaloneSignature:
                    var signature = metadata.GetStandaloneSignature((StandaloneSignatureHandle)handle).DecodeMethodSignature(_formatter, item.Inst);
                    MarkTypeInfo(signature.ReturnType, metadata, item.Module);
                    foreach (var parameter in signature.ParameterTypes) MarkTypeInfo(parameter, metadata, item.Module);
                    break;
            }
        }

        private void FollowField(MethodItem item, FieldSite site, ILOpCode opcode)
        {
            var metadata = item.Assembly.Metadata;
            var field = metadata.GetFieldDefinition(site.Definition);
            // ldtoken 直接引用 RVA 数据。ldsflda 只有在布局大小已知时才能从 PE 还原字节，
            // 此时无需为编译器生成的布局类型保留 JS 存储和构造器。
            if (opcode == ILOpCode.Ldtoken && field.GetRelativeVirtualAddress() != 0) return;
            if (opcode == ILOpCode.Ldsflda && field.GetRelativeVirtualAddress() != 0 &&
                TypeFacts.TryResolve(set, item.Assembly, site.Type,
                    out var layout, out var definition) &&
                layout.Metadata.GetTypeDefinition(definition).GetLayout().Size > 0) return;
            MarkField(item.Assembly, site.Definition, site.Context, item.Module);
        }

        private void FollowType(MethodItem item, EntityHandle handle, ILOpCode opcode)
        {
            var type = TokenResolver.TypeOf(item.Assembly, handle, _formatter, item.Inst);
            if (opcode is ILOpCode.Isinst or ILOpCode.Castclass && !type.Args.IsEmpty)
                _testedTypes.TryAdd(TypeFacts.RuntimeTypeTag(type), type);
            if (opcode == ILOpCode.Initobj && RecordConstructedDefault(type, item.Module)) return;
            if (opcode == ILOpCode.Newarr && FrameworkTypeInfo.IsValueTuple(type))
                RecordConstructedDefault(type, item.Module);

            var metadata = item.Assembly.Metadata;
            MarkTypeInfo(type, metadata, item.Module);
            // newarr 在引用类型数组中只填 null，不分配元素，也不触发元素类型的初始化器。
            if (opcode is ILOpCode.Initobj or ILOpCode.Box or ILOpCode.Newarr && DefinitionOf(type, metadata) is { } definition &&
                (opcode != ILOpCode.Newarr || TypeFacts.IsValueTypeDefinition(set, definition.Assembly, definition.Handle, _formatter)))
                AllocateType(definition.Assembly, definition.Handle, new Instantiation(type.Args, []), item.Module);
        }
    }
}
