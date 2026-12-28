using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Reachability;

public static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        /// <summary>按 IL 顺序扫描一个已入队的方法实例。无法读取方法体时只跳过该实例。</summary>
        private void Process(MethodItem item)
        {
            // 虚槽只需要声明。直接调用通过表示检查后才扫描实际依赖。
            if (enableRta && FrameworkAssembly.IsFramework(item.Assembly) &&
                !_frameworkBodies.Contains(item.Assembly, item.Handle, item.Inst)) return;
            var metadata = item.Assembly.Metadata;
            IlMethodBody body;
            try
            {
                body = session.Input(item.Assembly, item.Handle).Body;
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

            TypeInfo? constrainedType = null;
            foreach (var instruction in body.Instructions)
            {
                if (instruction.OpCode == ILOpCode.Constrained)
                {
                    constrainedType = TokenResolver.TypeOf(item.Assembly, instruction.Entity, _formatter, item.Inst);
                    MarkTypeInfo(constrainedType, metadata, item.Module);
                    continue;
                }

                // constrained. 只修饰紧邻的指令。无 token、字符串和绑定截断也必须消耗前缀。
                if (instruction.HasToken)
                {
                    try { ScanToken(item, instruction, constrainedType); }
                    catch (BadImageFormatException exception)
                    {
                        var kind = instruction.Reference.Kind == HandleKind.StandaloneSignature ? "独立签名" : "成员引用";
                        diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error,
                            $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)} {kind} IL_{instruction.Offset:X4} 解码失败：{exception.Message}"));
                    }
                }
                constrainedType = null;
            }
        }

        private void ScanToken(MethodItem item, IlInstruction instruction, TypeInfo? constrainedType)
        {
            if (instruction.Reference.Kind == HandleKind.UserString)
            {
                _stringLiterals++;
                return;
            }

            var handle = instruction.Entity;
            var opcode = instruction.OpCode;
            var members = new MemberContext(item.Assembly, item.DeclaringType, item.Inst, _formatter);

            var metadata = item.Assembly.Metadata;
            switch (handle.Kind)
            {
                case HandleKind.FieldDefinition:
                case HandleKind.MemberReference when
                    metadata.GetMemberReference((MemberReferenceHandle)handle).GetKind() == MemberReferenceKind.Field:
                    var field = members.Field(handle);
                    if (bindings is not null && bindings.TryResolve(set, field, opcode, out var binding, out _))
                        RecordBindingHit(binding.FullSignature, binding, item.Module);
                    else if (field.Definition.IsNil) ResolveFieldReference(item, field);
                    else ScanField(item, field, opcode);
                    break;
                case HandleKind.MethodDefinition:
                case HandleKind.MemberReference:
                case HandleKind.MethodSpecification:
                    if (ResolveMethod(item, members.Method(handle), constrainedType, opcode) is { } target)
                        ProcessMethodTarget(item, target, opcode, constrainedType);
                    break;

                case HandleKind.TypeDefinition:
                case HandleKind.TypeReference:
                case HandleKind.TypeSpecification:
                    ScanType(item, handle, opcode);
                    break;
                case HandleKind.StandaloneSignature:
                    var signature = metadata.GetStandaloneSignature((StandaloneSignatureHandle)handle).DecodeMethodSignature(_formatter, item.Inst);
                    MarkTypeInfo(signature.ReturnType, metadata, item.Module);
                    foreach (var parameter in signature.ParameterTypes) MarkTypeInfo(parameter, metadata, item.Module);
                    break;
            }
        }

        private void ScanField(MethodItem item, FieldSite site, ILOpCode opcode)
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

        private void ScanType(MethodItem item, EntityHandle handle, ILOpCode opcode)
        {
            var type = TokenResolver.TypeOf(item.Assembly, handle, _formatter, item.Inst);
            if (enableRta && opcode is ILOpCode.Isinst or ILOpCode.Castclass && !type.Args.IsEmpty)
                _testedTypes.TryAdd(TypeFacts.RuntimeTypeTag(type), type);
            if (opcode == ILOpCode.Initobj && RecordConstructedDefault(type, item.Module)) return;
            if (opcode == ILOpCode.Newarr && FrameworkTypeInfo.IsValueTuple(type))
                RecordConstructedDefault(type, item.Module);

            var metadata = item.Assembly.Metadata;
            MarkTypeInfo(type, metadata, item.Module);
            // newarr 在引用类型数组中只填 null，不分配元素，也不触发元素类型的初始化器。
            if (enableRta && opcode is ILOpCode.Initobj or ILOpCode.Box or ILOpCode.Newarr && DefinitionOf(type, metadata) is { } definition &&
                (opcode != ILOpCode.Newarr || TypeFacts.IsValueTypeDefinition(set, definition.Assembly, definition.Handle, _formatter)))
                AllocateType(definition.Assembly, definition.Handle, new Instantiation(type.Args, []), item.Module);
        }
    }
}
