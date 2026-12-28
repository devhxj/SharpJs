using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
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
                body = item.Assembly.ReadBody(item.Handle);
            }
            catch (Exception exception) when (exception is BadImageFormatException or IlFormatException)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)}：{exception.Message}"));
                return;
            }

            _instructions += body.Instructions.Length;
            if (!_hasExceptionFilters && !body.ExceptionRegions.IsDefaultOrEmpty)
                _hasExceptionFilters = body.ExceptionRegions.Any(r => r.Kind == ExceptionRegionKind.Filter);

            if (body.LocalSignatureToken != 0)
            {
                try
                {
                    var locals = metadata.GetStandaloneSignature((StandaloneSignatureHandle)MetadataTokens.EntityHandle(body.LocalSignatureToken)).DecodeLocalSignature(_formatter, item.Inst);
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
                if (instruction.OpCode.Mnemonic == "constrained." && instruction.Operand.Kind == OperandKind.Token)
                {
                    constrainedType = TokenResolver.TypeOf(item.Assembly, MetadataTokens.EntityHandle(instruction.Operand.Token), _formatter, item.Inst);
                    MarkTypeInfo(constrainedType, metadata, item.Module);
                    continue;
                }

                // constrained. 只修饰紧邻的指令。无 token、字符串和绑定截断也必须消耗前缀。
                if (instruction.Operand.Kind == OperandKind.Token)
                    ScanToken(item, instruction, constrainedType);
                constrainedType = null;
            }
        }

        private void ScanToken(MethodItem item, IlInstruction instruction, TypeInfo? constrainedType)
        {
            var token = instruction.Operand.Token;
            // #US 堆索引没有对应的元数据实体，须在转换 EntityHandle 前计数。
            if ((token & 0xFF000000) == 0x70000000)
            {
                _stringLiterals++;
                return;
            }

            var handle = MetadataTokens.EntityHandle(token);
            var opcode = instruction.OpCode.Mnemonic;
            if (bindings is not null && bindings.TryResolve(set, item.Assembly, handle, item.Inst, _formatter,
                opcode, out var binding, out _, out _))
            {
                RecordBindingHit(binding.FullSignature, binding, item.Module);
                return;
            }

            var metadata = item.Assembly.Metadata;
            switch (handle.Kind)
            {
                case HandleKind.MemberReference when
                    metadata.GetMemberReference((MemberReferenceHandle)handle).GetKind() == MemberReferenceKind.Field:
                    ResolveFieldReference(item, (MemberReferenceHandle)handle);
                    break;
                case HandleKind.MethodDefinition:
                case HandleKind.MemberReference:
                case HandleKind.MethodSpecification:
                    if (ResolveMethod(item, handle, constrainedType, opcode) is { } target)
                        ProcessMethodTarget(item, target, opcode, constrainedType);
                    break;
                case HandleKind.FieldDefinition:
                    ScanField(item, (FieldDefinitionHandle)handle, opcode);
                    break;
                case HandleKind.TypeDefinition:
                case HandleKind.TypeReference:
                case HandleKind.TypeSpecification:
                    ScanType(item, handle, opcode);
                    break;
                case HandleKind.StandaloneSignature:
                    try
                    {
                        var signature = metadata.GetStandaloneSignature((StandaloneSignatureHandle)handle).DecodeMethodSignature(_formatter, item.Inst);
                        MarkTypeInfo(signature.ReturnType, metadata, item.Module);
                        foreach (var parameter in signature.ParameterTypes) MarkTypeInfo(parameter, metadata, item.Module);
                    }
                    catch (BadImageFormatException exception)
                    {
                        diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)} 独立签名 IL_{instruction.Offset:X4} 解码失败：{exception.Message}"));
                    }
                    break;
            }
        }

        private void ScanField(MethodItem item, FieldDefinitionHandle handle, string opcode)
        {
            var metadata = item.Assembly.Metadata;
            var field = metadata.GetFieldDefinition(handle);
            // ldtoken 直接引用 RVA 数据。ldsflda 只有在布局大小已知时才能从 PE 还原字节，
            // 此时无需为编译器生成的布局类型保留 JS 存储和构造器。
            if (opcode == "ldtoken" && field.GetRelativeVirtualAddress() != 0) return;
            if (opcode == "ldsflda" && field.GetRelativeVirtualAddress() != 0 &&
                TypeFacts.TryResolve(set, item.Assembly, field.DecodeSignature(_formatter, item.Inst),
                    out var layout, out var definition) &&
                layout.Metadata.GetTypeDefinition(definition).GetLayout().Size > 0) return;
            var args = EnclosingTypeArgs(metadata, field.GetDeclaringType(), item.DeclaringType, item.Inst.TypeArgs);
            MarkField(item.Assembly, handle, new Instantiation(args, []), item.Module);
        }

        private void ScanType(MethodItem item, EntityHandle handle, string opcode)
        {
            var type = TokenResolver.TypeOf(item.Assembly, handle, _formatter, item.Inst);
            if (enableRta && opcode is "isinst" or "castclass" && !type.Args.IsEmpty)
                _testedTypes.TryAdd(TypeFacts.RuntimeTypeTag(type), type);
            if (opcode == "initobj" && RecordConstructedDefault(type, item.Module)) return;
            if (opcode == "newarr" && FrameworkTypeInfo.IsValueTuple(type))
                RecordConstructedDefault(type, item.Module);

            var metadata = item.Assembly.Metadata;
            MarkTypeInfo(type, metadata, item.Module);
            // newarr 在引用类型数组中只填 null，不分配元素，也不触发元素类型的初始化器。
            if (enableRta && opcode is "initobj" or "box" or "newarr" && DefinitionOf(type, metadata) is { } definition &&
                (opcode != "newarr" || TypeFacts.IsValueTypeDefinition(set, definition.Assembly, definition.Handle, _formatter)))
                AllocateType(definition.Assembly, definition.Handle, new Instantiation(type.Args, []), item.Module);
        }
    }
}
