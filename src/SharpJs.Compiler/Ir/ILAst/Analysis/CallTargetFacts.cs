using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>由验证后的调用和真实 MethodImpl 识别枚举器及释放协议。接收者占一个操作数。</summary>
internal static class CallTargetFacts
{
    internal static bool IsInstanceCall(BoundCall call, string name) =>
        call.Arity == 1 && (call.Target switch
        {
            IrInstanceCallTarget target => MemberName(target, allowExplicit: false) == name,
            IrBoundCallTarget bound => bound.Binding.Status == BindingStatus.Bound &&
                SignatureTemplate.TryParse(bound.Binding.FullSignature, false, out var method) &&
                method.IsInstance && method.GenericArity == 0 && method.Parameters.IsEmpty && method.MethodName == name,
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

    internal static string? BoundEvent(IrBoundCallTarget bound, bool cleanup)
    {
        if (bound.Binding.Status != BindingStatus.Bound ||
            !SignatureTemplate.TryParse(bound.Binding.FullSignature, false, out var method)) return null;
        if (method.DeclaringType.Base == typeof(IDisposable).FullName && cleanup && method.IsInstance &&
            method.MethodName == nameof(IDisposable.Dispose) && method.Parameters.IsEmpty && method.ReturnType.Base == "void")
            return "resource.dispose";
        if (method.DeclaringType.Base != typeof(Monitor).FullName || method.IsInstance) return null;
        return WhiteList.Runtime.CilCalls.GetValueOrDefault(bound.Binding.FullSignature).Operation switch
        {
            RuntimeOp.MonitorEnter or RuntimeOp.MonitorAcquire => "monitor.enter",
            RuntimeOp.MonitorExit when cleanup => "monitor.exit",
            _ => null
        };
    }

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
