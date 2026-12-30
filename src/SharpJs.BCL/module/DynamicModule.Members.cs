using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>编译器按实际可达的闭合声明登记。方法和字段均使用编译器分配的键，不逆向解析 JS 名称。</summary>
internal sealed class DynamicCandidate : IShapeObject
{
    public int Operation { get; set; }
    public string Name { get; set; } = null!;
    public string? Slot { get; set; }
    public int Kind { get; set; }
    public Array<string>? Generic { get; set; }
    public Array<string>? Parameters { get; set; }
    public Array<int>? Storage { get; set; }
    public Array<Array<string>?>? Sources { get; set; }
    public Array<string?>? Inference { get; set; }
    public string? Result { get; set; }
    public string? CallingContext { get; set; }
    public object? StaticOwner { get; set; }
    public string? Names { get; set; }
    public object? Adapt { get; set; }
    public bool Omitted { get; set; }
    public object? RestFactory { get; set; }
    public int RestCount { get; set; }
}

internal static partial class DynamicModule
{
    private static WeakMap<object, Array<DynamicCandidate>>? _members;

    [Jazor(Op.Import, RuntimeOp.DynamicRegisterType)]
    public static void DynamicRegisterType(string name, object? type) =>
        MetadataModule.Define(RuntimeModule.TypeHandle(name)).DynamicClass = type;

    /// <summary>静态成员以类为键，实例成员以声明原型为键。两个命名空间独立，查询不枚举用户属性。</summary>
    [Jazor(Op.Import, RuntimeOp.DynamicRegisterMember)]
    public static void DynamicRegisterMember(object owner, int operation, string name, string? slot, int kind,
        Array<string>? generic, Array<string>? parameters, Array<int>? storage, string? result, Array<Array<string>?>? sources,
        Array<string?>? inference, string? callingContext, bool isStatic, string? names = null, object? adapt = null,
        bool omitted = false, object? restFactory = null, int restCount = -1)
    {
        var members = _members ??= new WeakMap<object, Array<DynamicCandidate>>();
        var entries = JsRuntime.GetIdentity(members, owner);
        if (entries == null)
        {
            entries = new Array<DynamicCandidate>();
            JsRuntime.SetIdentity(members, owner, entries);
        }
        entries.Push(new DynamicCandidate
        {
            Operation = operation, Name = name, Slot = slot, Kind = kind, Generic = generic,
            Parameters = parameters, Storage = storage, Result = result, Sources = sources, Inference = inference,
            CallingContext = callingContext, StaticOwner = isStatic ? owner : null, Names = names ?? null,
            Adapt = adapt, Omitted = omitted, RestFactory = restFactory, RestCount = restCount
        });
    }

    private static bool SameArguments(Array<string>? expected, Array<string>? actual)
    {
        if (expected == null || actual == null) return JsRuntime.StrictEquals(expected, actual);
        if (expected.Length != actual.Length) return false;
        for (int i = 0; i < expected.Length; i++)
            if (!JsRuntime.Equal(expected[i], actual[i])) return false;
        return true;
    }

    // 直接实参带有调用点的静态签名。动态实参优先使用 CLR 装箱身份，
    // 只有动态运算产生的未装箱 JS 基元才需要按载体恢复类型。
    private static string ArgumentType(object? value, string? declared)
    {
        if (JsRuntime.IsNotNullish(declared)) return declared!;
        var tag = MetadataModule.Read(value).TypeName;
        if (JsRuntime.IsNotNullish(tag)) return tag;
        var kind = JsRuntime.TypeOf(value);
        if (JsRuntime.Equal(kind, "string")) return "System.String";
        if (JsRuntime.Equal(kind, "boolean")) return "System.Boolean";
        if (JsRuntime.Equal(kind, "bigint")) return "System.Int64";
        if (JsRuntime.Equal(kind, "number")) return JsRuntime.IsInteger(JsRuntime.ToNumber(value)) ? "System.Int32" : "System.Double";
        return "System.Object";
    }

    /// <summary>只沿已登记的声明原型查找。派生层找到适用成员后停止，构造器不继承。</summary>
    private static DynamicCandidate? FindMember(object? owner, int operation, string name,
        Array<string>? generic, object? args, Array<string?>? declared, string? callingContext = null, string? names = null)
    {
        if (_members == null) return null;
        while (JsRuntime.IsNotNullish(owner))
        {
            var entries = JsRuntime.GetIdentity(_members, owner);
            if (entries != null)
            {
                DynamicCandidate? first = null;
                Array<DynamicCandidate>? applicable = null;
                for (int i = 0; i < entries.Length; i++)
                {
                    var entry = entries[i];
                    if (entry.Operation != operation || !JsRuntime.Equal(entry.Name, name) ||
                        entry.CallingContext != null && !JsRuntime.StrictEquals(entry.CallingContext, callingContext) ||
                        !JsRuntime.StrictEquals(entry.Names, names ?? null) || !SameArguments(entry.Generic, generic)) continue;
                    if (operation == (int)RuntimeOp.DynamicIsEvent) return entry;
                    if (!Matches(entry, args, declared)) continue;
                    if (first == null) first = entry;
                    else
                    {
                        if (applicable == null)
                        {
                            applicable = new Array<DynamicCandidate>();
                            applicable.Push(first);
                        }
                        applicable.Push(entry);
                    }
                }
                if (applicable != null) return SelectOverload(applicable, name);
                if (first != null) return first;
            }
            if (operation == (int)RuntimeOp.DynamicInvokeConstructor) break;
            owner = JsRuntime.Prototype(owner);
        }
        return null;
    }

    private static object? DynamicArguments(object? args, DynamicCandidate? candidate, Array<string?>? declared)
    {
        var values = JsRuntime.NewArray();
        for (int i = 0; i < JsRuntime.Length(args); i++)
        {
            var value = JsRuntime.GetIndex(args, i);
            JsRuntime.SetIndex(values, i, candidate == null ? RuntimeModule.Payload(value) :
                Argument(value, declared == null ? null : declared[i], candidate.Parameters![i], candidate.Storage![i]));
        }
        if (candidate == null || JsRuntime.IsNullish(candidate.Adapt)) return values;
        // 匹配时按源顺序看展开的元素。只有选中的方法需要为最后一项分配真正的托管向量。
        object? rest = null;
        if (JsRuntime.IsNotNullish(candidate.RestFactory))
        {
            int count = candidate.RestCount;
            rest = JsRuntime.AllocateVector(candidate.RestFactory!, count);
            int start = JsRuntime.Length(values) - count;
            for (int i = 0; i < count; i++)
                JsRuntime.SetIndex(rest, i, JsRuntime.GetIndex(values, start + i));
        }
        return JsRuntime.Invoke2(candidate.Adapt, values, rest);
    }

    private static object? CallMember(object? receiver, object? owner, int operation, string name,
        Array<string>? generic, object? args, Array<string?>? declared, string? callingContext = null, string? names = null)
    {
        var entry = FindMember(owner, operation, name, generic, args, declared, callingContext, names);
        if (entry == null) throw BinderError(JsRuntime.Concat2("Missing dynamic member ", name));
        if (entry.Slot == null) throw BinderError(JsRuntime.Concat2("Unsatisfied generic constraints for ", name));
        var values = DynamicArguments(args, entry, declared);
        object? result;
        if (entry.Kind == (int)DynamicMemberKind.Field)
        {
            if (operation == (int)RuntimeOp.DynamicSetMember)
            {
                JsRuntime.IndexWrite(receiver, entry.Slot, JsRuntime.GetIndex(values, 0));
                return null;
            }
            result = JsRuntime.IndexRead(receiver, entry.Slot);
        }
        // 选中基类静态重载后，派生类仍可能有同名的另一重载。静态调用绑定声明类，
        // 实例调用则从实际原型取虚槽，保留派生重写和原始 this。
        else result = JsRuntime.ApplyMember(JsRuntime.Get(entry.StaticOwner ?? owner, entry.Slot),
            entry.StaticOwner ?? receiver, values);
        // 动态结果在 CIL 中为 object。保留值类型标签，下一次调用能区分 bool、char 与 int。
        if (entry.Result == null || JsRuntime.IsNullish(result)) return result;
        return RuntimeModule.Box(entry.Result, result, true);
    }
}
