using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using SharpJs.Compiler.Metadata;
using Binder = Microsoft.CSharp.RuntimeBinder.Binder;

namespace SharpJs.Bindings.Generator;

/// <summary>从当前框架元数据读取 ILSpy 能恢复的工厂协议。生成开放签名，避免在调用点按名称猜测重载。</summary>
internal static class FactoryDeclarations
{
    internal static IEnumerable<string> Expressions(AssemblySet set) =>
        Read(set, typeof(Expression), false, nameof(Expression.Parameter), nameof(Expression.Constant),
            nameof(Expression.Convert), nameof(Expression.ConvertChecked), nameof(Expression.Lambda), nameof(Expression.Field),
            nameof(Expression.Add), nameof(Expression.AddChecked), nameof(Expression.Subtract), nameof(Expression.SubtractChecked),
            nameof(Expression.Multiply), nameof(Expression.MultiplyChecked), nameof(Expression.Divide), nameof(Expression.Modulo),
            nameof(Expression.And), nameof(Expression.Or), nameof(Expression.ExclusiveOr))
        .Concat(Read(set, typeof(Expression<>), true, nameof(LambdaExpression.Compile)));

    internal static IEnumerable<string> Fields(AssemblySet set) =>
        Read(set, typeof(FieldInfo), false, nameof(FieldInfo.GetFieldFromHandle));

    internal static IEnumerable<string> Sites(AssemblySet set) =>
        Read(set, typeof(CallSite<>), false, nameof(CallSite<Action>.Create));

    internal static IEnumerable<string> Binders(AssemblySet set) =>
        Read(set, typeof(CSharpArgumentInfo), false, nameof(CSharpArgumentInfo.Create))
        .Concat(Read(set, typeof(Binder), false, nameof(Binder.BinaryOperation), nameof(Binder.Convert), nameof(Binder.GetIndex),
            nameof(Binder.GetMember), nameof(Binder.Invoke), nameof(Binder.InvokeConstructor), nameof(Binder.InvokeMember),
            nameof(Binder.IsEvent), nameof(Binder.SetIndex), nameof(Binder.SetMember), nameof(Binder.UnaryOperation)));

    private static IEnumerable<string> Read(AssemblySet set, Type owner, bool instance, params string[] members)
    {
        var assembly = set.LoadFile(owner.Assembly.Location);
        var formatter = new TypeNameFormatter(set);
        if (!assembly.TryFindType(owner.FullName!, out var type)) throw new InvalidDataException(owner.FullName);
        var remaining = members.ToHashSet(StringComparer.Ordinal);
        var metadata = assembly.Metadata;
        foreach (var handle in metadata.GetTypeDefinition(type).GetMethods())
        {
            var method = metadata.GetMethodDefinition(handle);
            if ((method.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public) continue;
            var name = metadata.GetString(method.Name);
            if (!members.Contains(name)) continue;
            var signature = method.DecodeSignature(formatter, Instantiation.Empty);
            // 只有无参 Compile 能以直接委托消费。带解释器参数的重载必须保留原调用或明确失败。
            if (signature.Header.IsInstance != instance || instance && !signature.ParameterTypes.IsEmpty) continue;
            remaining.Remove(name);
            yield return Naming.MethodSignatureText(signature, owner.FullName + "::" + name);
        }
        if (remaining.Count > 0) throw new InvalidDataException($"Missing factory on {owner}: {string.Join(", ", remaining)}");
    }
}
