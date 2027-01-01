using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using SharpJs.Tooling;

namespace Differential;

/// <summary>Canonical text for observed values; the same function will format the other legs' results so outputs diff directly.</summary>
public static class Canonical
{
    public static string Format(object? value)
    {
        if (value is null) return "null";
        var type = value.GetType();
        if (type.IsEnum) return "enum:" + type.FullName + ":" + Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
        if (type == typeof(nint)) return "nint:" + FormatFloat((long)(nint)value);
        if (type == typeof(nuint)) return "nuint:" + FormatFloat((ulong)(nuint)value);
        if (type == typeof(Int128)) return "int128:" + ((Int128)value).ToString(CultureInfo.InvariantCulture);
        if (type == typeof(UInt128)) return "uint128:" + ((UInt128)value).ToString(CultureInfo.InvariantCulture);
        return Type.GetTypeCode(type) switch
        {
            TypeCode.Empty => "void",
            TypeCode.Boolean => "bool:" + ((bool)value ? "true" : "false"),
            TypeCode.Char => "char:" + Quote(value.ToString()!),
            TypeCode.SByte => "int8:" + FormatInteger(value),
            TypeCode.Byte => "uint8:" + FormatInteger(value),
            TypeCode.Int16 => "int16:" + FormatInteger(value),
            TypeCode.UInt16 => "uint16:" + FormatInteger(value),
            TypeCode.Int32 => "int32:" + FormatInteger(value),
            TypeCode.UInt32 => "uint32:" + FormatInteger(value),
            TypeCode.Int64 => "int64:" + FormatInteger(value),
            TypeCode.UInt64 => "uint64:" + FormatInteger(value),
            TypeCode.Single => "float32:" + FormatFloat((float)value),
            TypeCode.Double => "float64:" + FormatFloat((double)value),
            TypeCode.Decimal => "decimal:" + string.Join(',', decimal.GetBits((decimal)value)),
            TypeCode.String => "string:" + Quote((string)value),
            _ => "unsupported:" + type.FullName,
        };
    }

    public static string FormatException(Exception exception) => "ex:" + exception.GetType().FullName;

    private static string FormatInteger(object value) => System.Convert.ToString(value, CultureInfo.InvariantCulture)!;

    internal static string FormatFloat(double value)
    {
        if (double.IsNaN(value)) return "NaN";
        if (double.IsPositiveInfinity(value)) return "Infinity";
        if (double.IsNegativeInfinity(value)) return "-Infinity";
        return value.ToString("R", CultureInfo.InvariantCulture);
    }

    public static string Quote(string text)
    {
        var builder = new StringBuilder(text.Length + 2).Append('"');
        foreach (var c in text)
        {
            switch (c)
            {
                case '\\': builder.Append("\\\\"); break;
                case '"': builder.Append("\\\""); break;
                case '\n': builder.Append("\\n"); break;
                case '\r': builder.Append("\\r"); break;
                case '\t': builder.Append("\\t"); break;
                default:
                    if (c < ' ') builder.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    else builder.Append(c);
                    break;
            }
        }
        return builder.Append('"').ToString();
    }
}

/// <summary>
/// The reference leg: runs each case on CoreCLR through reflection. Output is one canonical line per step.
/// </summary>
internal static class CoreClrLeg
{
    /// <summary>按自举模块所支持的中性资源和数字格式执行参考代码，保留返回文本的每个字符。</summary>
    /// <remarks>异常消息在调用期间就可能格式化负数。只在输出时指定文化会让负号取决于运行机器。
    /// 两个设置都随执行上下文流向异步调用，不改变其他并行测试的默认值。</remarks>
    internal static T ObserveInvariant<T>(Func<T> observe)
    {
        var culture = CultureInfo.CurrentCulture;
        var uiCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
            return observe();
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = uiCulture;
        }
    }

    public static (IReadOnlyList<string> Lines, IReadOnlyList<StepBinding> Bindings) Run(CaseFile file) =>
        ObserveInvariant(() => Execute(file));

    private static (IReadOnlyList<string> Lines, IReadOnlyList<StepBinding> Bindings) Execute(CaseFile file)
    {
        var path = LocateAssembly(file) ?? throw new FileNotFoundException($"{file.Name}: build the case first; no assembly under bin/Release.");
        var context = new AssemblyLoadContext(file.Name, isCollectible: true);
        ConcurrentExclusiveSchedulerPair? scheduler = null;
        try
        {
            var resolver = new AssemblyDependencyResolver(path);
            context.Resolving += (loading, name) =>
            {
                var resolved = resolver.ResolveAssemblyToPath(name);
                return resolved is null ? null : loading.LoadFromAssemblyPath(resolved);
            };
            var assembly = context.LoadFromAssemblyPath(path);

            var lines = new List<string>(file.Steps.Count);
            var bindings = new List<StepBinding>(file.Steps.Count);
            for (var sequence = 0; sequence < file.Steps.Count; sequence++)
            {
                var step = file.Steps[sequence];
                var type = FindType(assembly, step.Module, file);
                if (step.IsField)
                {
                    var field = type.GetField(step.Member, BindingFlags.Public | BindingFlags.Static)
                        ?? throw new MissingMemberException($"{step.Display}: no public static field.");
                    bindings.Add(StepBinding.From(field));
                    lines.Add(Line(sequence, step, Canonical.Format(field.GetValue(null))));
                    continue;
                }

                var (method, arguments) = Resolve(type, step);
                var binding = StepBinding.From(method);
                bindings.Add(binding);
                // 只在显式观察输出的步骤重定向。统一行终止符，正文中的 CR、LF 保持原样。
                using var output = step.ObserveOutput ? new StringWriter(CultureInfo.InvariantCulture) { NewLine = "\n" } : null;
                var original = output == null ? null : Console.Out;
                try
                {
                    if (output != null) Console.SetOut(output);
                    // Model JS run-to-completion on CoreCLR. A Task.Yield
                    // continuation must not race the synchronous caller on a
                    // second worker. Wait for the returned task outside the
                    // scheduler so it can run those queued continuations.
                    var result = binding.IsAsync
                        ? Task.Factory.StartNew(() => method.Invoke(null, arguments), CancellationToken.None,
                            TaskCreationOptions.None, (scheduler ??= new(TaskScheduler.Default)).ExclusiveScheduler)
                            .GetAwaiter().GetResult()
                        : method.Invoke(null, arguments);
                    if (step.Take is int count)
                    {
                        lines.Add(Line(sequence, step, ObserveSequence(result, count).GetAwaiter().GetResult()));
                    }
                    else if (result is Task task)
                    {
                        task.GetAwaiter().GetResult();
                        var rt = method.ReturnType;
                        if (rt.IsGenericType && rt.GetGenericTypeDefinition() == typeof(Task<>))
                        {
                            var value = rt.GetProperty("Result")!.GetValue(task);
                            lines.Add(Line(sequence, step, Canonical.Format(value)));
                        }
                        else
                        {
                            lines.Add(Line(sequence, step, "void"));
                        }
                    }
                    else if (result is ValueTask vt)
                    {
                        vt.GetAwaiter().GetResult();
                        lines.Add(Line(sequence, step, "void"));
                    }
                    else if (result is not null && method.ReturnType.IsGenericType && method.ReturnType.GetGenericTypeDefinition() == typeof(ValueTask<>))
                    {
                        var asTask = (Task)method.ReturnType.GetMethod("AsTask")!.Invoke(result, null)!;
                        asTask.GetAwaiter().GetResult();
                        var value = asTask.GetType().GetProperty("Result")!.GetValue(asTask);
                        lines.Add(Line(sequence, step, Canonical.Format(value)));
                    }
                    else
                    {
                        lines.Add(Line(sequence, step, method.ReturnType == typeof(void) ? "void" : Canonical.Format(result)));
                    }
                }
                catch (TargetInvocationException exception)
                {
                    lines.Add(Line(sequence, step, Canonical.FormatException(exception.InnerException ?? exception)));
                }
                catch (Exception exception) when (binding.IsAsync || step.Take.HasValue)
                {
                    lines.Add(Line(sequence, step, Canonical.FormatException(exception)));
                }
                finally
                {
                    if (original != null) Console.SetOut(original);
                }
                if (output != null) lines[^1] += "\tstdout:" + Canonical.Quote(output.ToString());
            }
            return (lines, bindings);
        }
        finally
        {
            scheduler?.Complete();
            context.Unload();
        }
    }

    private static async Task<string> ObserveSequence(object? result, int count)
    {
        var items = new List<string>();
        if (result is IAsyncEnumerable<int> or IAsyncEnumerator<int>)
        {
            await using var asyncCursor = result is IAsyncEnumerable<int> source
                ? source.GetAsyncEnumerator() : (IAsyncEnumerator<int>)result;
            while (items.Count < count && await asyncCursor.MoveNextAsync())
                items.Add(Canonical.Format(asyncCursor.Current));
        }
        else
        {
            using var cursor = result is IEnumerable<int> source ? source.GetEnumerator() :
                result as IEnumerator<int> ?? throw new InvalidOperationException("take requires an integer sequence");
            while (items.Count < count && cursor.MoveNext()) items.Add(Canonical.Format(cursor.Current));
        }
        return "[" + string.Join(",", items) + "]";
    }

    public static string? LocateAssembly(CaseFile file)
        => ToolingContract.Corpus.LocateAssembly(file.Directory, file.Assembly);

    private static string Line(int sequence, Step step, string value) => step.Prefix(sequence) + value;

    private static Type FindType(Assembly assembly, string name, CaseFile file)
        => assembly.GetTypes().SingleOrDefault(type => type.Name == name)
            ?? throw new MissingMemberException($"{file.Name}: type '{name}' not found in {assembly.GetName().Name}.");

    internal static (MethodInfo Method, object?[] Arguments) Resolve(Type type, Step step)
    {
        var candidates = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(method => method.Name == step.Member && method.GetParameters().Length == step.Arguments.Count)
            .ToList();
        if (candidates.Count == 0) throw new MissingMethodException($"{step.Display}: no public static overload with {step.Arguments.Count} argument(s).");
        List<string>? failures = null;
        (MethodInfo Method, object?[] Arguments)? best = null;
        var bestRank = (Conversions: int.MaxValue, Generic: true);
        var ambiguous = false;
        foreach (var definition in candidates)
        {
            try
            {
                var candidate = definition.IsGenericMethodDefinition ? Instantiate(definition, step) : definition;
                var parameters = candidate.GetParameters();
                var arguments = new object?[parameters.Length];
                var conversions = 0;
                for (var i = 0; i < parameters.Length; i++)
                {
                    var literal = step.Arguments[i];
                    var target = parameters[i].ParameterType;
                    arguments[i] = ParseArgument(literal, target);
                    if (candidates.Count > 1 && LiteralType(literal) != target) conversions++;
                }
                // The manifest supports literal matching, not the full C# overload binder.
                var rank = (conversions, definition.IsGenericMethodDefinition);
                if (rank.CompareTo(bestRank) < 0)
                {
                    best = (candidate, arguments);
                    bestRank = rank;
                    ambiguous = false;
                }
                else if (rank == bestRank) ambiguous = true;
            }
            catch (Exception exception) when (exception is FormatException or OverflowException)
            {
                (failures ??= []).Add(exception.Message);
            }
        }
        if (ambiguous) throw new AmbiguousMatchException($"{step.Display}: multiple matching overloads.");
        return best ?? throw new FormatException($"{step.Display}: arguments do not fit any overload. {string.Join(" ", failures ?? [])}".TrimEnd());
    }

    private static object? ParseArgument(string literal, Type parameterType)
    {
        var underlying = Nullable.GetUnderlyingType(parameterType);
        var target = underlying ?? parameterType;
        if (literal == "null")
        {
            if (parameterType.IsValueType && underlying is null) throw new FormatException($"'{literal}' does not fit {parameterType.Name}.");
            return null;
        }
        if (target == typeof(string)) return Unquote(literal, '"');
        if (target == typeof(char)) return Unquote(literal, '\'') is [var unit] ? unit : throw new FormatException($"'{literal}' is not one UTF-16 code unit.");
        if (target == typeof(bool)) return literal is "true" or "false" ? literal == "true" : throw new FormatException($"'{literal}' is not bool.");
        if (target == typeof(decimal)) return decimal.Parse(literal.TrimEnd('m', 'M'), NumberStyles.Number, CultureInfo.InvariantCulture);
        if (target == typeof(float) || target == typeof(double))
        {
            var number = literal.TrimEnd('f', 'F', 'd', 'D');
            double value = number switch
            {
                "NaN" => double.NaN,
                "Infinity" => double.PositiveInfinity,
                "-Infinity" => double.NegativeInfinity,
                _ => double.Parse(number, NumberStyles.Float, CultureInfo.InvariantCulture),
            };
            if (target == typeof(float)) return (float)value;
            return value;
        }

        if (target == typeof(Int128)) return Int128.Parse(literal, NumberStyles.Integer, CultureInfo.InvariantCulture);
        if (target == typeof(UInt128)) return UInt128.Parse(literal, NumberStyles.Integer, CultureInfo.InvariantCulture);

        TypeCode code;
        if (target.IsEnum) code = Type.GetTypeCode(Enum.GetUnderlyingType(target));
        else if (target == typeof(nint) || target == typeof(nuint)) code = target == typeof(nint) ? TypeCode.Int64 : TypeCode.UInt64;
        else if (target.IsPrimitive) code = Type.GetTypeCode(target);
        else throw new FormatException($"'{literal}' does not fit {parameterType.Name}.");
        var integral = literal.TrimEnd('L', 'l', 'U', 'u');
        object parsed = code is TypeCode.SByte or TypeCode.Int16 or TypeCode.Int32 or TypeCode.Int64
            ? long.Parse(integral, NumberStyles.Integer, CultureInfo.InvariantCulture)
            : ulong.Parse(integral, NumberStyles.Integer, CultureInfo.InvariantCulture);
        if (target == typeof(nint)) return (nint)(long)parsed;
        if (target == typeof(nuint)) return (nuint)(ulong)parsed;
        return target.IsEnum ? Enum.ToObject(target, parsed) : Convert.ChangeType(parsed, target, CultureInfo.InvariantCulture);
    }

    private static MethodInfo Instantiate(MethodInfo definition, Step step)
    {
        var arguments = new Type[definition.GetGenericArguments().Length];
        foreach (var parameter in definition.GetParameters())
        {
            if (!parameter.ParameterType.IsGenericMethodParameter) continue;
            if (LiteralType(step.Arguments[parameter.Position]) is not { } type) continue;
            var index = parameter.ParameterType.GenericParameterPosition;
            if (arguments[index] is { } previous && previous != type)
                throw new FormatException($"{step.Display}: conflicting literal types for {parameter.ParameterType.Name}.");
            arguments[index] = type;
        }
        if (arguments.Contains(null))
            throw new FormatException($"{step.Display}: cannot infer the type arguments of {definition.Name}.");
        try
        {
            return definition.MakeGenericMethod(arguments);
        }
        catch (ArgumentException exception)
        {
            throw new FormatException($"{step.Display}: {exception.Message}");
        }
    }

    private static Type? LiteralType(string literal)
    {
        if (literal == "null") return null;
        if (literal.Length >= 2 && literal[0] == '"' && literal[^1] == '"') return typeof(string);
        if (literal.Length >= 3 && literal[0] == '\'' && literal[^1] == '\'') return typeof(char);
        if (literal is "true" or "false") return typeof(bool);
        var suffix = literal[^1];
        if (suffix is 'f' or 'F') return typeof(float);
        if (suffix is 'm' or 'M') return typeof(decimal);
        if (suffix is 'd' or 'D') return typeof(double);
        if (literal.EndsWith("UL", StringComparison.OrdinalIgnoreCase) || literal.EndsWith("LU", StringComparison.OrdinalIgnoreCase)) return typeof(ulong);
        if (suffix is 'L' or 'l') return typeof(long);
        if (suffix is 'U' or 'u') return typeof(uint);
        if (literal is "NaN" or "Infinity" or "-Infinity" || literal.Contains('.') || literal.Contains('e', StringComparison.OrdinalIgnoreCase)) return typeof(double);
        if (int.TryParse(literal, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)) return typeof(int);
        if (uint.TryParse(literal, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)) return typeof(uint);
        return long.TryParse(literal, NumberStyles.Integer, CultureInfo.InvariantCulture, out _) ? typeof(long) : typeof(ulong);
    }

    private static string Unquote(string literal, char quote)
        => literal.Length >= 2 && literal[0] == quote && literal[^1] == quote
            ? CaseFile.UnescapeLiteral(literal[1..^1])
            : throw new FormatException($"'{literal}' is not a {quote}-quoted literal.");
}
