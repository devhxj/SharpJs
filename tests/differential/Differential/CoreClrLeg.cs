using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;

namespace Differential;

/// <summary>Canonical text for observed values; the same function will format the other legs' results so outputs diff directly.</summary>
public static class Canonical
{
    public static string Format(object? value)
    {
        if (value is null) return "null";
        var type = value.GetType();
        if (type.IsEnum) return "enum:" + type.FullName + ":" + Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
        if (type == typeof(nint)) return "int64:" + ((long)(nint)value).ToString(CultureInfo.InvariantCulture);
        if (type == typeof(nuint)) return "uint64:" + ((ulong)(nuint)value).ToString(CultureInfo.InvariantCulture);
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
            TypeCode.Decimal => "decimal:" + ((decimal)value).ToString(CultureInfo.InvariantCulture),
            TypeCode.String => "string:" + Quote((string)value),
            _ => "unsupported:" + type.FullName,
        };
    }

    public static string FormatException(Exception exception) => "ex:" + exception.GetType().FullName;

    private static string FormatInteger(object value) => System.Convert.ToString(value, CultureInfo.InvariantCulture)!;

    private static string FormatFloat(double value)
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
    public static IReadOnlyList<string> Run(CaseFile file)
    {
        var path = LocateAssembly(file) ?? throw new FileNotFoundException($"{file.Name}: build the case first; no assembly under bin/Release.");
        var context = new AssemblyLoadContext(file.Name, isCollectible: true);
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
            for (var sequence = 0; sequence < file.Steps.Count; sequence++)
            {
                var step = file.Steps[sequence];
                var type = FindType(assembly, step.Module, file);
                if (step.IsField)
                {
                    var field = type.GetField(step.Member, BindingFlags.Public | BindingFlags.Static)
                        ?? throw new MissingMemberException($"{step.Display}: no public static field.");
                    lines.Add(Line(sequence, step, Canonical.Format(field.GetValue(null))));
                    continue;
                }

                var (method, arguments) = Resolve(type, step);
                try
                {
                    var result = method.Invoke(null, arguments);
                    if (result is Task task)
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
                catch (Exception exception) when (IsAsyncReturn(method.ReturnType))
                {
                    lines.Add(Line(sequence, step, Canonical.FormatException(exception)));
                }
            }
            return lines;
        }
        finally
        {
            context.Unload();
        }
    }

    public static string? LocateAssembly(CaseFile file)
    {
        var assemblyName = file.Assembly ?? file.Name + ".dll";
        var release = Path.Combine(file.Directory, "bin", "Release");
        if (!Directory.Exists(release)) return null;
        var preferred = Path.Combine(release, "net11.0", assemblyName);
        if (File.Exists(preferred)) return preferred;
        return Directory.GetDirectories(release).OrderBy(static d => d, StringComparer.Ordinal).Select(directory => Path.Combine(directory, assemblyName)).FirstOrDefault(File.Exists);
    }

    private static bool IsAsyncReturn(Type rt)
        => rt == typeof(Task) || rt == typeof(ValueTask) ||
           (rt.IsGenericType && (rt.GetGenericTypeDefinition() == typeof(Task<>) || rt.GetGenericTypeDefinition() == typeof(ValueTask<>)));

    private static string Line(int sequence, Step step, string value) => $"{sequence}\t{step.Display} => {value}";

    private static Type FindType(Assembly assembly, string name, CaseFile file)
        => assembly.GetTypes().SingleOrDefault(type => type.Name == name)
            ?? throw new MissingMemberException($"{file.Name}: type '{name}' not found in {assembly.GetName().Name}.");

    private static (MethodInfo Method, object?[] Arguments) Resolve(Type type, Step step)
    {
        var candidates = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(method => method.Name == step.Member && method.GetParameters().Length == step.Arguments.Count)
            .ToList();
        if (candidates.Count == 0) throw new MissingMethodException($"{step.Display}: no public static overload with {step.Arguments.Count} argument(s).");
        List<string>? failures = null;
        foreach (var definition in candidates)
        {
            // Generic methods are instantiated from the literal kinds, the way C# infers types for the same arguments.
            var candidate = definition.IsGenericMethodDefinition ? Instantiate(definition, step) : definition;
            var parameters = candidate.GetParameters();
            var arguments = new object?[parameters.Length];
            var ok = true;
            for (var i = 0; i < parameters.Length && ok; i++)
            {
                try
                {
                    arguments[i] = ParseArgument(step.Arguments[i], parameters[i].ParameterType);
                }
                catch (FormatException exception)
                {
                    ok = false;
                    (failures ??= []).Add(exception.Message);
                }
            }
            if (ok) return (candidate, arguments);
        }
        throw new FormatException($"{step.Display}: arguments do not fit any overload. {string.Join(" ", failures ?? [])}".TrimEnd());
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
        if (target == typeof(char)) return Unquote(literal, '\'')[0];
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
        if (definition.GetGenericArguments().Length != step.Arguments.Count)
            throw new FormatException($"{step.Display}: cannot infer the type arguments of {definition.Name}.");
        var arguments = step.Arguments.Select(literal => LiteralType(literal)).ToArray();
        try
        {
            return definition.MakeGenericMethod(arguments);
        }
        catch (ArgumentException exception)
        {
            throw new FormatException($"{step.Display}: {exception.Message}");
        }
    }

    private static Type LiteralType(string literal)
    {
        if (literal.Length >= 2 && literal[0] == '"' && literal[^1] == '"') return typeof(string);
        if (literal.Length >= 3 && literal[0] == '\'' && literal[^1] == '\'') return typeof(char);
        if (literal is "true" or "false") return typeof(bool);
        var suffix = literal[^1];
        if (suffix is 'f' or 'F') return typeof(float);
        if (suffix is 'm' or 'M') return typeof(decimal);
        if (suffix is 'd' or 'D') return typeof(double);
        if (suffix is 'L' or 'l' || literal.EndsWith("UL", StringComparison.OrdinalIgnoreCase) || literal.EndsWith("Ul", StringComparison.OrdinalIgnoreCase) || literal.EndsWith("uL", StringComparison.OrdinalIgnoreCase) || literal.EndsWith("ul", StringComparison.OrdinalIgnoreCase)) return typeof(long);
        if (suffix is 'U' or 'u') return typeof(uint);
        return double.TryParse(literal, NumberStyles.Float, CultureInfo.InvariantCulture, out _) ? (literal.Contains('.') || literal.Contains('e', StringComparison.OrdinalIgnoreCase) || literal.Contains('E') ? typeof(double) : typeof(int)) : typeof(string);
    }

    private static string Unquote(string literal, char quote)
        => literal.Length >= 2 && literal[0] == quote && literal[^1] == quote
            ? CaseFile.UnescapeLiteral(literal[1..^1])
            : throw new FormatException($"'{literal}' is not a {quote}-quoted literal.");
}
