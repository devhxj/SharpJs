using System.Reflection;
using System.Reflection.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Metadata;

/// <summary>在闭合的类型和方法实参下验证 CLR 方法约束。动态调用在选出最佳成员后才报告约束失败。</summary>
internal static class MethodConstraints
{
    internal static bool Satisfied(AssemblySet set, TypeNameFormatter formatter, LoadedAssembly owner,
        MethodDefinition definition, Instantiation instance)
    {
        var reader = owner.Metadata;
        foreach (var handle in definition.GetGenericParameters())
        {
            var parameter = reader.GetGenericParameter(handle);
            var argument = instance.MethodArgs[parameter.Index];
            var value = TypeFacts.IsValueType(set, argument, formatter);
            var attributes = parameter.Attributes;
            if (attributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint) && value) return false;
            if (attributes.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint) &&
                (!value || NullableTypeInfo.IsNullable(set, argument))) return false;
            if (attributes.HasFlag(GenericParameterAttributes.DefaultConstructorConstraint) && !value &&
                !ParameterlessConstruction.Resolve(set, formatter, owner, argument).Available) return false;
            foreach (var constraint in parameter.GetConstraints())
            {
                var bound = TokenResolver.TypeOf(owner, reader.GetGenericParameterConstraint(constraint).Type, formatter, instance);
                if (!TypeVariance.Assignable(set, formatter, owner, argument, bound)) return false;
            }
        }
        return true;
    }
}
