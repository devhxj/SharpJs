using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class ExceptionModule
{
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.OutOfMemoryException::.ctor()",
        DifferentialCase = "ExecutionEnvironment.Failure")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IO.EndOfStreamException::.ctor()",
        DifferentialCase = "ExecutionEnvironment.Failure")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IO.EndOfStreamException::.ctor(string)",
        DifferentialCase = "ExecutionEnvironment.Failure")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IO.FileNotFoundException::.ctor(string)",
        DifferentialCase = "ExecutionEnvironment.Failure")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IO.DirectoryNotFoundException::.ctor(string)",
        DifferentialCase = "FileOperations.Files")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.UnauthorizedAccessException::.ctor(string)",
        DifferentialCase = "FileOperations.Files")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.UnauthorizedAccessException::.ctor()",
        DifferentialCase = "FileOperations.Views")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IO.IOException::.ctor(string)",
        DifferentialCase = "StreamOperations.Memory")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IO.IOException::.ctor(string, System.Exception)",
        DifferentialCase = "ExecutionEnvironment.Failure")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InsufficientExecutionStackException::.ctor(string)",
        DifferentialCase = "ExecutionEnvironment.Failure")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Diagnostics.UnreachableException::.ctor()",
        DifferentialCase = "ExecutionEnvironment.Failure")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Text.EncoderFallbackException::.ctor()",
        DifferentialCase = "TextCodecs.Custom")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Text.DecoderFallbackException::.ctor()",
        DifferentialCase = "TextCodecs.Custom")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IO.InvalidDataException::.ctor(string)",
        DifferentialCase = "LibraryBuffers.InvalidData")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IO.InvalidDataException::.ctor(string, System.Exception)",
        DifferentialCase = "LibraryBuffers.InvalidData")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ApplicationException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ApplicationException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ApplicationException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentNullException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentNullException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentNullException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentOutOfRangeException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentOutOfRangeException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentOutOfRangeException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArithmeticException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArithmeticException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArithmeticException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.RankException::.ctor(string)",
        DifferentialCase = "ArrayStorage.Copy")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArrayTypeMismatchException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArrayTypeMismatchException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArrayTypeMismatchException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.DivideByZeroException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.DivideByZeroException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.DivideByZeroException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Exception::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Exception::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Exception::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.FormatException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateFormatException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.FormatException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateFormatException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.FormatException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateFormatException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IndexOutOfRangeException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IndexOutOfRangeException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IndexOutOfRangeException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidCastException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidCastException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidCastException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidOperationException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidOperationException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidOperationException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Collections.Generic.KeyNotFoundException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Collections.Generic.KeyNotFoundException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Collections.Generic.KeyNotFoundException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.MissingMethodException::.ctor()",
        DifferentialCase = "language:generics/Construction.cs")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Reflection.TargetInvocationException::.ctor(System.Exception)",
        DifferentialCase = "language:generics/Construction.cs")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.NullReferenceException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.NullReferenceException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.NullReferenceException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.OperationCanceledException::.ctor()",
        DifferentialCase = "language:async-iterators/CompletionSources.cs")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.OverflowException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.OverflowException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.OverflowException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.SystemException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.SystemException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.SystemException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Threading.SynchronizationLockException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateSynchronizationLockException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Threading.ThreadStateException::.ctor()",
        DifferentialCase = ThreadModule.Probe)]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentException::.ctor(string, string)",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentNullException::.ctor(string, string)",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentOutOfRangeException::.ctor(string, string)",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentException::.ctor(string, string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.ParameterAndCause")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.NotSupportedException::.ctor()",
        DifferentialCase = "language:collections/EnumeratorReset.cs")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.NotSupportedException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.UnsupportedOperation")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.PlatformNotSupportedException::.ctor()",
        DifferentialCase = "MathOps.UnsupportedPlatform")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.PlatformNotSupportedException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.PlatformMessage")]
    public static Error CreateException(Array<string> types, string? message, object? inner, string? parameter)
    {
        // 某些 CoreLib 重载（如 FileNotFoundException(string?)）确实返回 null 消息。
        // new Error(null) 会把它转成文本 "null"，因此需要显式保留空引用。
        var error = new Error(FormatExceptionMessage(message ?? "", parameter));
        if (message == null) JsRuntime.Set(error, "message", null);
        var layout = MetadataModule.Define(error);
        layout.TypeName = types[0];
        layout.Types = types;
        JsRuntime.Set(error, "name", types[0]);
        SetExceptionDetails(error, inner, parameter);
        return error;
    }

    /// <summary>用户异常已有 Error 身份和派生类型标签，基类只负责填充消息、参数名与 cause。</summary>
    /// <remarks>只有缺省消息中的基类名随实际类型变化，用户传入的文本必须逐字保留。</remarks>
    [Jazor(Op.Import, RuntimeOp.InitializeException)]
    public static void InitializeException(Error error, string? message, object? inner, string? parameter,
        string? defaultMessage, string baseType)
    {
        var name = MetadataModule.Read(error).TypeName;
        JsRuntime.Set(error, "name", name);
        if (message == null && defaultMessage != null) message = JsRuntime.ReplaceAll(defaultMessage, baseType, name);
        JsRuntime.Set(error, "message", message == null ? null : FormatExceptionMessage(message, parameter));
        SetExceptionDetails(error, inner, parameter);
    }

    private static string FormatExceptionMessage(string message, string? parameter)
    {
        if (parameter is not null && !JsRuntime.Equal(parameter, ""))
            message = JsRuntime.Concat2(message, JsRuntime.Concat2(" ", SRModule.Arg_ParamName_Name(parameter)));
        return message;
    }

    private static void SetExceptionDetails(Error error, object? inner, string? parameter)
    {
        if (inner is not null) Error.SetCause(error, inner);
        if (parameter is not null) JsRuntime.Set(error, "$paramName", parameter);
    }

    [Jazor(Op.Import, "instance string System.ArgumentException::get_ParamName()",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    public static string? GetExceptionParameterName(Error ex)
    {
        RuntimeModule.EnsureNotNull(ex);
        var parameter = JsRuntime.GetText(ex, "$paramName");
        return JsRuntime.IsNullish(parameter) ? null : parameter;
    }

    [Jazor(Op.Import, RuntimeOp.ExceptionMessage, "instance string System.Exception::get_Message()",
        DifferentialCase = "Exceptions.InnerExceptionMessage")]
    public static string? GetExceptionMessage(Error ex)
    {
        if (ex is null) throw new NullReferenceException();
        var message = ex.Message;
        if (JsRuntime.StrictEquals(message, null)) return null;
        message ??= "";
        var tag = MetadataModule.Read(ex).TypeName;
        if (JsRuntime.Equal(tag, "System.ArgumentOutOfRangeException") && ActualValue(ex) is { } actual)
            return message + "\n" + SRModule.ArgumentOutOfRange_ActualValue(actual.ToString() ?? "");
        if (MetadataModule.Read(ex).InnerExceptions is { } view)
        {
            // AggregateException 保存异常身份，不缓存它们的 Message。读取时子异常的状态可能已改变。
            var errors = CollectionModule.UnwrapCollectionView(view);
            for (int i = 0; i < JsRuntime.Length(errors); i++)
                message = message + " (" + JsRuntime.AsException(JsRuntime.GetIndex(errors, i)).Message + ")";
        }
        if (JsRuntime.Equal(tag, "System.ObjectDisposedException"))
        {
            var name = ObjectName(ex);
            if (JsRuntime.Truthy(name)) return message + "\nObject name: '" + name + "'.";
        }
        if (JsRuntime.Equal(tag, "System.Runtime.CompilerServices.SwitchExpressionException") &&
            UnmatchedValue(ex) is { } value)
            return message + "\nUnmatched value was " + RuntimeModule.ObjectString(value) + ".";
        return message;
    }

    [Jazor(Op.Import, "instance System.Exception System.Exception::get_InnerException()",
        DifferentialCase = "Exceptions.InnerExceptionMessage")]
    public static object? GetInnerException(Error ex)
    {
        if (ex is null) throw new NullReferenceException();
        var cause = ex.Cause;
        return JsRuntime.IsNullish(cause) ? null : cause;
    }

    /// <summary>任务和取消回调交付非空的异常快照。每次读取 Task.Exception 都创建新包装，
    /// 同一包装的 InnerExceptions 始终返回同一只读视图。嵌套的用户异常不自动展开。</summary>
    internal static System.Exception Aggregate(object? errors) => Aggregate(null, errors);

    [Jazor(Op.Import, "instance void System.AggregateException::.ctor(System.Exception[])",
        DifferentialCase = "FrameworkMessages.Group")]
    public static System.Exception CreateAggregateDefault(object? errors) => CreateAggregate(null, errors);

    [Jazor(Op.Import, "instance void System.AggregateException::.ctor(string, System.Exception[])",
        DifferentialCase = "FrameworkMessages.Group")]
    public static System.Exception CreateAggregate(string? message, object? errors)
    {
        if (errors == null) throw new ArgumentNullException("innerExceptions");
        var snapshot = JsRuntime.ArraySlice(errors, 0, JsRuntime.Length(errors));
        for (int i = 0; i < JsRuntime.Length(snapshot); i++)
            if (JsRuntime.IsNullish(JsRuntime.GetIndex(snapshot, i)))
                throw new ArgumentException(FrameworkResources.AggregateException_ctor_InnerExceptionNull);
        return Aggregate(message, snapshot);
    }

    private static System.Exception Aggregate(string? message, object? errors)
    {
        var types = new Array<string>();
        types.Push("System.AggregateException");
        types.Push("System.Exception");
        types.Push("System.Object");
        var aggregate = CreateException(types, message ?? FrameworkResources.AggregateException_ctor_DefaultMessage,
            JsRuntime.Length(errors) == 0 ? null : JsRuntime.GetIndex(errors, 0), null);
        MetadataModule.Define(aggregate).InnerExceptions = CollectionModule.CreateCollectionView(errors,
            "System.Collections.ObjectModel.ReadOnlyCollection`1<System.Exception>", null);
        return JsRuntime.AsException(aggregate);
    }

    [Jazor(Op.Import, "instance System.Collections.ObjectModel.ReadOnlyCollection<System.Exception> System.AggregateException::get_InnerExceptions()",
        DifferentialCase = TaskModule.FailureCase)]
    public static object? GetInnerExceptions(object? error) =>
        MetadataModule.Read(RuntimeModule.EnsureNotNull(error)).InnerExceptions;

    /// <summary>包装首次初始化失败的原因，包括来自原生 API、没有 CLR 类型标签的异常。</summary>
    [Jazor(Op.Import, RuntimeOp.TypeInitializationError)]
    public static Error CreateTypeInitializationError(string name, object? cause)
    {
        var types = new Array<string>();
        types.Push("System.TypeInitializationException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        var message = JsRuntime.Concat2(JsRuntime.Concat2("The type initializer for '", name), "' threw an exception.");
        return CreateException(types, message, cause, null);
    }

    internal static void ThrowFormat(string message) => throw new FormatException(message);
}
