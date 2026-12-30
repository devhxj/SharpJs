using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>由验证后的调用和真实 MethodImpl 识别枚举器及释放协议。接收者占一个操作数。</summary>
internal static class CallTargetFacts
{
    /// <summary>ILSpy 可空区域与目标控制流共用可选链边界。按址操作、复制返回值和虚方法的基类调用必须保留原调用。</summary>
    internal static bool CanUseOptionalAccess(BoundOperation operation) => operation switch
    {
        BoundLoadField { ReceiverIsByRef: false, ReceiverIsValueType: false, NeedsClone: false } => true,
        BoundInvokeDelegate { CloneReturn: false, Boundary: null } => true,
        BoundCall { CloneReturn: false, DispatchSlot: null, SpreadLast: false, Target: IrInstanceCallTarget { ReceiverIsValueType: false,
            ReceiverIsByRef: false, ConstrainedNeedsBox: false, IsConstructorCall: false } method } =>
            method.RequiresNullCheck || !method.Assembly.Metadata.GetMethodDefinition(method.Handle)
                .Attributes.HasFlag(System.Reflection.MethodAttributes.Virtual),
        _ => false
    };

    internal static bool IsInstanceCall(BoundCall call, string name) =>
        call.Arity == 1 && (call.Target switch
        {
            IrInstanceCallTarget target => MemberName(target, allowExplicit: false) == name,
            IrBoundCallTarget bound => InstanceMember(bound)?.MethodName == name,
            _ => false
        });

    // 诊断允许记录显式实现。模式重写仍要求可直接调用的实例成员，不能擅自替换接口分派。
    internal static string? MemberName(IrInstanceCallTarget target, bool allowExplicit)
    {
        var reader = target.Assembly.Metadata;
        var method = reader.GetMethodDefinition(target.Handle);
        var blob = reader.GetBlobReader(method.Signature);
        var header = blob.ReadSignatureHeader();
        if (!header.IsInstance || header.IsGeneric) return null;
        int count = blob.ReadCompressedInteger();
        var name = reader.GetString(method.Name);
        if (allowExplicit && (method.Attributes & System.Reflection.MethodAttributes.Virtual) != 0)
        {
            foreach (var handle in reader.GetTypeDefinition(method.GetDeclaringType()).GetMethodImplementations())
            {
                var row = reader.GetMethodImplementation(handle);
                if (row.MethodBody != target.Handle) continue;
                if (row.MethodDeclaration.Kind == HandleKind.MemberReference)
                    name = reader.GetString(reader.GetMemberReference((MemberReferenceHandle)row.MethodDeclaration).Name);
                else if (row.MethodDeclaration.Kind == HandleKind.MethodDefinition)
                    name = reader.GetString(reader.GetMethodDefinition((MethodDefinitionHandle)row.MethodDeclaration).Name);
                break;
            }
        }
        // 事件追踪包括 GetEnumerator(mode) 等带参数工厂。结构重写只接受无参数调用。
        if (allowExplicit && name is nameof(IEnumerable<int>.GetEnumerator) or nameof(IAsyncEnumerable<int>.GetAsyncEnumerator))
            return name;
        return count == 0 ? name : null;
    }

    // 协议分析与结构恢复对实例调用使用同一签名约束，避免把 Dispose<T>() 记成释放事件。
    private static SignatureTemplate? InstanceMember(IrBoundCallTarget bound) =>
        bound.Binding.Status == BindingStatus.Bound &&
        SignatureTemplate.TryParse(bound.Binding.FullSignature, false, out var method) &&
        method.IsInstance && method.GenericArity == 0 && method.Parameters.IsEmpty ? method : null;

    internal static bool IsDisposeBinding(IrBoundCallTarget bound) =>
        InstanceMember(bound) is { MethodName: nameof(IDisposable.Dispose), ReturnType: { Base: "void", Suffix: "" },
            DeclaringType: { Args.IsEmpty: true, Suffix: "" } owner } && owner.Base == typeof(IDisposable).FullName;

    /// <summary>值类型和 byref 调用必须保留寻址和复制。</summary>
    internal static bool IsDisposeCall(BoundOperation operation, out BoundCall call)
    {
        call = null!;
        if (operation is not BoundCall { ResultType: null } candidate) return false;
        if (candidate.Target is IrInstanceCallTarget target &&
            (target.IsConstructorCall || target.ReceiverIsValueType || target.ReceiverIsByRef)) return false;
        if (!IsInstanceCall(candidate, nameof(IDisposable.Dispose))) return false;
        call = candidate;
        return true;
    }
}
