using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Modules;

/// <summary>为模块定义一次性分配唯一名称。声明、导出和引用通过同一映像内的成员句柄查表。</summary>
/// <remarks>公开成员优先于内部实现。每轮先保留不同的原名，再分配冲突名，避免新生成的后缀占用其他声明。
/// 决胜键由声明和开放签名构成，不能使用会随源码顺序或重编译改变的 token、MVID 或遍历序号。</remarks>
internal sealed class ModuleNamePlan
{
    private readonly Dictionary<EntityHandle, string> members = [];
    private readonly Dictionary<TypeDefinitionHandle, Dictionary<EntityHandle, ExportedMember>> exports = [];
    private readonly Dictionary<FieldDefinitionHandle, string> setters = [];
    private readonly Dictionary<MethodDefinitionHandle, JsSpecializations> genericMethods = [];
    private readonly Dictionary<MethodDefinitionHandle, string> managedEntries = [];
    private readonly JsNameScope scope = new();
    internal IEnumerable<KeyValuePair<EntityHandle, ExportedMember>> Overloads =>
        exports.Values.SelectMany(group => group).Where(static pair => pair.Value.SignatureHash != null);

    internal string Local(EntityHandle member) => members[member];
    internal string? ManagedEntry(MethodDefinitionHandle handle) => managedEntries.GetValueOrDefault(handle);

    /// <summary>为一次性结果保留托管入口，真实导出沿用用户名称。所有使用方在绑定调用前共享分配结果。</summary>
    internal void DeclareManagedEntries(IEnumerable<MethodDefinitionHandle> methods)
    {
        foreach (var handle in methods.OrderBy(h => Local(h), StringComparer.Ordinal))
            if (!managedEntries.ContainsKey(handle))
                managedEntries.Add(handle, scope.AllocateNumbered(Local(handle) + "$managed"));
    }

    internal string? Setter(FieldDefinitionHandle field) => setters.GetValueOrDefault(field);
    internal IReadOnlyDictionary<EntityHandle, ExportedMember> ExportsOf(TypeDefinitionHandle type) => exports[type].AsReadOnly();
    /// <summary>公开方法共用一个擦除入口。私有泛型实例由声明和有边界的实参序列确定，不能用拼接后的名称查找。</summary>
    internal string Method(MethodDefinitionHandle handle, ImmutableArray<TypeInfo> arguments)
    {
        return !arguments.IsDefaultOrEmpty && genericMethods.TryGetValue(handle, out var method)
            ? method.Resolve(Instantiation.ArgumentsKey(arguments)) : Local(handle);
    }

    /// <summary>模块之间可以相互调用，须在验证任一方法前按本轮可达集合分配全部新增实例。</summary>
    internal void DeclareInstances(IEnumerable<(MethodDefinitionHandle Handle, ImmutableArray<TypeInfo> Arguments)> methods)
    {
        JsSpecializations.Declare(methods.Where(m => genericMethods.ContainsKey(m.Handle))
            .Select(m => (genericMethods[m.Handle], Instantiation.ArgumentsKey(m.Arguments))));
    }

    internal static ModuleNamePlan Create(ModuleRecord[] file, TypeNameFormatter formatter)
    {
        var image = file[0].Assembly;
        var plan = new ModuleNamePlan();
        var metadata = image.Metadata;
        var exports = new List<JsDeclaration<EntityHandle>>();
        var locals = new List<JsDeclaration<EntityHandle>>();
        var writable = new List<(FieldDefinitionHandle Handle, string Identity)>();
        foreach (var module in file)
        {
            var definition = metadata.GetTypeDefinition(module.TypeHandle);
            plan.exports.Add(module.TypeHandle, []);
            foreach (var handle in definition.GetFields())
            {
                var field = metadata.GetFieldDefinition(handle);
                if (!field.Attributes.HasFlag(FieldAttributes.Static)) continue;
                var raw = metadata.GetString(field.Name);
                var name = module.NameOf(handle, GeneratedNames.Field(raw));
                var exported = (field.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Public;
                var identity = $"field|{module.TypeName}|{raw}|{field.DecodeSignature(formatter, Instantiation.Empty).SignatureIdentity}";
                (exported ? exports : locals).Add(new(handle, JsIdentifier.Escape(name), raw, identity));
                if ((field.Attributes & (FieldAttributes.InitOnly | FieldAttributes.Literal)) == 0)
                    writable.Add((handle, identity));
            }
            foreach (var handle in definition.GetMethods())
            {
                var method = metadata.GetMethodDefinition(handle);
                if (!method.Attributes.HasFlag(MethodAttributes.Static)) continue;
                var raw = metadata.GetString(method.Name);
                if (raw == ".cctor") continue;
                var exported = ModuleRecord.IsExport(method);
                var preferred = JsIdentifier.Escape(module.NameOf(handle, GeneratedNames.Method(raw)));
                var identity = Naming.MethodIdentity(image, method, formatter);
                (exported ? exports : locals).Add(new(handle, preferred, raw, identity, module.TypeName + "::" + raw));
            }
        }

        // 最终唯一名就是导出名。模块引用和声明文件复用它，不再维护第二套公开别名。
        (JsCallSignature Parameters, string Declaration) Signature(EntityHandle handle)
        {
            var method = metadata.GetMethodDefinition((MethodDefinitionHandle)handle);
            var signature = method.DecodeSignature(formatter, Instantiation.Empty);
            return (JsCallSignature.From(signature, formatter), Naming.MethodSignatureText(signature, metadata.GetString(method.Name)));
        }
        foreach (var item in plan.scope.DeclareMembers(exports, Signature))
        {
            plan.members.Add(item.Member, item.Name);
            var owner = item.Member.Kind == HandleKind.MethodDefinition
                ? metadata.GetMethodDefinition((MethodDefinitionHandle)item.Member).GetDeclaringType()
                : metadata.GetFieldDefinition((FieldDefinitionHandle)item.Member).GetDeclaringType();
            plan.exports[owner].Add(item.Member, new(item.Dispatcher ?? item.Name, item.Name, item.Selector)
                { CilSignature = item.CilSignature });
        }
        foreach (var item in plan.scope.DeclareMembers(locals)) plan.members.Add(item.Member, item.Name);
        foreach (var item in locals)
        {
            if (item.Member.Kind != HandleKind.MethodDefinition) continue;
            var handle = (MethodDefinitionHandle)item.Member;
            if (metadata.GetMethodDefinition(handle).GetGenericParameters().Count > 0)
                plan.genericMethods.Add(handle, new(plan.scope, plan.Local(handle), item.Identity));
        }
        // 写入和取址都通过字段身份查找 setter。业务声明可以使用任意合法的前缀，只有真实重名时辅助函数才避让。
        foreach (var (handle, name) in plan.scope.Declare(writable.Select(field =>
        {
            var preferred = "__set_" + plan.Local(field.Handle);
            return new JsDeclaration<FieldDefinitionHandle>(field.Handle, preferred, preferred, "setter|" + field.Identity);
        })))
            plan.setters.Add(handle, name);
        return plan;
    }
}
