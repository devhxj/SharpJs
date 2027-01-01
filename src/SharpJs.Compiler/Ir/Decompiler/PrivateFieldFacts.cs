using System.Reflection;
using System.Reflection.Metadata;
using ICSharpCode.Decompiler.IL;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>证明封闭托管类的私有引用字段在当前目标上保持初始 null。按声明一次检查所有可能写入。</summary>
/// <remarks>只检查该类及嵌套类型能直接访问的私有实例字段。取地址、暴露令牌、显式布局、
/// 宿主对象和无法检查的写入均不建立证明。写入方法只应用目标常量，避免用待证明字段推理自身。</remarks>
internal sealed class PrivateFieldFacts(ILAstSession session, AssemblySet set, BindingTable bindings)
{
    private readonly Dictionary<(LoadedAssembly, TypeDefinitionHandle), HashSet<FieldDefinitionHandle>> known = [];
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), bool> nullResults = [];

    internal bool IsNull(LoadedAssembly image, IField field)
    {
        if (field is not { IsStatic: false, Accessibility: Accessibility.Private, ReturnType.IsReferenceType: true,
                MetadataToken: { Kind: HandleKind.FieldDefinition } token } ||
            !ILSpyImageResolver.Matches(field.ParentModule?.MetadataFile, image) ||
            FrameworkAssembly.IsFramework(image) || bindings.IsProducer(image)) return false;
        var handle = (FieldDefinitionHandle)token;
        var owner = image.Metadata.GetFieldDefinition(handle).GetDeclaringType();
        if (!known.TryGetValue((image, owner), out var empty))
        {
            try { empty = Inspect(image, owner); }
            catch (BadImageFormatException) { empty = []; }
            known.Add((image, owner), empty);
        }
        return empty.Contains(handle);
    }

    private HashSet<FieldDefinitionHandle> Inspect(LoadedAssembly image, TypeDefinitionHandle owner)
    {
        var reader = image.Metadata;
        var type = reader.GetTypeDefinition(owner);
        var formatter = new TypeNameFormatter(set);
        if ((type.Attributes & TypeAttributes.Sealed) == 0 ||
            (type.Attributes & TypeAttributes.LayoutMask) != TypeAttributes.AutoLayout ||
            type.GetGenericParameters().Count != 0 || type.IsNested ||
            TypeFacts.IsValueTypeDefinition(set, image, owner, formatter) ||
            WebProjection.IsHost(image, owner) || ShapeProjection.DeclaresShape(image, owner, formatter)) return [];
        HashSet<FieldDefinitionHandle> empty = [];
        foreach (var handle in type.GetFields())
        {
            var field = reader.GetFieldDefinition(handle);
            if ((field.Attributes & (FieldAttributes.FieldAccessMask | FieldAttributes.Static)) == FieldAttributes.Private)
                empty.Add(handle);
        }
        var pending = new Stack<TypeDefinitionHandle>();
        pending.Push(owner);
        while (pending.TryPop(out var current))
        {
            var declaration = reader.GetTypeDefinition(current);
            foreach (var nested in declaration.GetNestedTypes()) pending.Push(nested);
            foreach (var method in declaration.GetMethods())
            {
                var definition = reader.GetMethodDefinition(method);
                if (!image.HasManagedBody(definition)) continue;
                var body = new IlMethodBody(image, method);
                Dictionary<int, StObj>? stores = null;
                HashSet<StObj>? retained = null;
                foreach (var site in body.ReferenceSites)
                {
                    if (site.OpCode is not (ILOpCode.Stfld or ILOpCode.Ldflda or ILOpCode.Ldtoken)) continue;
                    if (site.Reference.Kind == HandleKind.MemberReference)
                    {
                        var member = reader.GetMemberReference((MemberReferenceHandle)site.Reference);
                        if (member.GetKind() == MemberReferenceKind.Field && member.Parent == owner)
                            empty.RemoveWhere(h => reader.StringComparer.Equals(reader.GetFieldDefinition(h).Name, reader.GetString(member.Name)));
                        continue;
                    }
                    if (site.Reference.Kind != HandleKind.FieldDefinition ||
                        !empty.Contains((FieldDefinitionHandle)site.Reference)) continue;
                    var field = (FieldDefinitionHandle)site.Reference;
                    if (site.OpCode != ILOpCode.Stfld)
                    {
                        empty.Remove(field);
                        continue;
                    }
                    if (stores == null)
                    {
                        var function = session.Inspect().Read(image, method, raw: true).Function;
                        if (function == null || function.Descendants.Any(n => n is InvalidBranch or InvalidExpression)) return [];
                        stores = [];
                        foreach (var write in function.Descendants.OfType<StObj>())
                            if (!stores.TryAdd(write.EndILOffset, write)) return [];
                        new ClosedTypeBranches(new(set, Instantiation.Empty), image, bindings).Apply(function, null);
                        retained = [.. function.Descendants.OfType<StObj>()];
                    }
                    // ILReader 将 stfld 表示为 stobj(ldflda(...), value)。必须先匹配原写入，
                    // 才能区分目标条件排除的写入和没有找到对应节点的未知写入。
                    if (!stores.TryGetValue(site.NextOffset, out var store) ||
                        store.Target is not LdFlda address || address.Field.MetadataToken != field ||
                        retained!.Contains(store) && !StoresNull(image, ILAstSites.Producer(store.Value)))
                        empty.Remove(field);
                }
            }
        }
        return empty;
    }

    // 这里只证明写入值。静态工厂、它的参数、初始化器和所有异常仍由原调用点执行。
    // 不沿间接调用、虚分派、泛型或跨映像的调用传播，也不借用待证明的字段事实。
    private bool StoresNull(LoadedAssembly image, ILInstruction value)
    {
        if (value is LdNull) return true;
        if (value is not Call { Method: { IsStatic: true, IsVirtual: false, TypeArguments.Count: 0,
                ReturnType.IsReferenceType: true, MetadataToken: { Kind: HandleKind.MethodDefinition } token } } call ||
            call.Arguments.Count != call.Method.Parameters.Count ||
            !ILSpyImageResolver.Matches(call.Method.ParentModule?.MetadataFile, image)) return false;
        var handle = (MethodDefinitionHandle)token;
        if (nullResults.TryGetValue((image, handle), out var result)) return result;
        return nullResults[(image, handle)] = AlwaysReturnsNull(image, handle);
    }

    private bool AlwaysReturnsNull(LoadedAssembly image, MethodDefinitionHandle handle)
    {
        var definition = image.Metadata.GetMethodDefinition(handle);
        var owner = definition.GetDeclaringType();
        if (!image.HasManagedBody(definition) || definition.GetGenericParameters().Count != 0 ||
            image.Metadata.GetTypeDefinition(owner).GetGenericParameters().Count != 0 ||
            WebProjection.IsHost(image, owner)) return false;
        var function = session.Inspect().Read(image, handle, raw: true).Function;
        if (function == null || function.Descendants.Any(n => n is InvalidBranch or InvalidExpression)) return false;
        new ClosedTypeBranches(new(set, Instantiation.Empty), image, bindings).Apply(function, null);
        bool returned = false;
        foreach (var instruction in function.Descendants)
        {
            if (instruction is not Leave { IsLeavingFunction: true } exit) continue;
            if (ILAstSites.Producer(exit.Value) is not LdNull) return false;
            returned = true;
        }
        return returned;
    }
}
