using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using SharpJs.Compiler.Metadata;
using Binder = Microsoft.CSharp.RuntimeBinder.Binder;

namespace SharpJs.BCL.Generator;

/// <summary>从当前框架元数据读取 ILSpy 能恢复的工厂协议。生成开放签名，避免在调用点按名称猜测重载。</summary>
internal static class FactoryDeclarations
{
    internal static IEnumerable<string> Expressions(AssemblySet set) =>
        Read(set, typeof(Expression), false, nameof(Expression.Parameter), nameof(Expression.Constant),
            nameof(Expression.Convert), nameof(Expression.ConvertChecked), nameof(Expression.Lambda), nameof(Expression.Field),
            nameof(Expression.Add), nameof(Expression.AddChecked), nameof(Expression.Subtract), nameof(Expression.SubtractChecked),
            nameof(Expression.Multiply), nameof(Expression.MultiplyChecked), nameof(Expression.Divide), nameof(Expression.Modulo),
            nameof(Expression.And), nameof(Expression.Or), nameof(Expression.ExclusiveOr),
            nameof(Expression.LeftShift), nameof(Expression.RightShift),
            nameof(Expression.GreaterThan), nameof(Expression.GreaterThanOrEqual), nameof(Expression.LessThan),
            nameof(Expression.LessThanOrEqual), nameof(Expression.Equal), nameof(Expression.NotEqual),
            nameof(Expression.Condition), nameof(Expression.AndAlso), nameof(Expression.OrElse), nameof(Expression.Coalesce),
            nameof(Expression.Negate), nameof(Expression.NegateChecked), nameof(Expression.TypeIs),
            nameof(Expression.NewArrayInit), nameof(Expression.ArrayIndex), nameof(Expression.New),
            nameof(Expression.Property), nameof(Expression.MemberInit), nameof(Expression.Bind),
            nameof(Expression.Call), nameof(Expression.Invoke))
        .Concat(Read(set, typeof(Expression<>), true, nameof(LambdaExpression.Compile)));

    internal static IEnumerable<string> Fields(AssemblySet set) =>
        Read(set, typeof(FieldInfo), false, nameof(FieldInfo.GetFieldFromHandle))
        .Concat(Read(set, typeof(MethodBase), false, nameof(MethodBase.GetMethodFromHandle)));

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
            if (signature.Header.IsInstance != instance) continue;
            // Compile(bool) 的解释偏好不改变委托语义，但必须求值。调试信息生成器需要额外协议。
            if (instance && !signature.ParameterTypes.IsEmpty &&
                !(signature.ParameterTypes is [var preference] &&
                    preference == PrimitiveSignature.Decode(System.Reflection.Metadata.PrimitiveTypeCode.Boolean))) continue;
            remaining.Remove(name);
            yield return Naming.MethodSignatureText(signature, owner.FullName + "::" + name);
        }
        if (remaining.Count > 0) throw new InvalidDataException($"Missing factory on {owner}: {string.Join(", ", remaining)}");
    }
}
