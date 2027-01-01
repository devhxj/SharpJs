using System.Diagnostics;
using System.Runtime.InteropServices;
using SharpJs.Web;

[Chunk("environment.js")]
public static class ExecutionEnvironment
{
    public static string Platform(string? name)
    {
        try { return OSPlatform.Create(name!).ToString(); }
        catch (ArgumentException error) { return error.ParamName + "/" + error.Message; }
    }

    public static string? MissingMessage(string? message) => new FileNotFoundException(message).Message;

    public static string Failure(int kind)
    {
        Exception error = kind switch
        {
            0 => new OutOfMemoryException(),
            1 => new EndOfStreamException(),
            2 => new EndOfStreamException("short"),
            3 => new FileNotFoundException("missing"),
            4 => new IOException("read", new InvalidOperationException("cause")),
            5 => new InsufficientExecutionStackException("stack"),
            _ => new UnreachableException()
        };
        return (error is IOException ? "io/" : "other/") + error.Message + "/" + error.InnerException?.Message;
    }

    public static string Variables(string? name, string? value)
    {
        var previous = Environment.GetEnvironmentVariable(name!);
        try
        {
            Environment.SetEnvironmentVariable(name!, value);
            var found = Environment.GetEnvironmentVariable(name!) ?? "<absent>";
            return found + "/" + Environment.ExpandEnvironmentVariables("v=%" + name + "%#%_SHARPJS_ABSENT_%" + name + "%");
        }
        finally
        {
            if (name == "_SHARPJS_PROBE_") Environment.SetEnvironmentVariable(name, previous);
        }
    }

    public static string Folder(int id) => Environment.GetFolderPath((Environment.SpecialFolder)id);

    public static bool Clock()
    {
        long before = Environment.TickCount64;
        long start = Stopwatch.GetTimestamp();
        long end = Stopwatch.GetTimestamp();
        return end >= start && Stopwatch.Frequency > 0 && Environment.TickCount64 >= before &&
            Stopwatch.GetElapsedTime(start, start + Stopwatch.Frequency).Ticks == TimeSpan.TicksPerSecond;
    }
}
