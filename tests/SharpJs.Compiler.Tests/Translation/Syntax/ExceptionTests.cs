using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ExceptionTests : SyntaxTest
{
    [Fact]
    public Task TypedCatch() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                if (x < 0)
                    throw new InvalidOperationException();
                return x;
            }
            catch (InvalidOperationException)
            {
                return 7;
            }
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          try {
            if (x < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            } else {
              return x;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              return 7;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CatchAll() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                return 12 / x;
            }
            catch
            {
                return 8;
            }
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          try {
            return DivideInt32(12, x);
          } catch ($caught) {
            return 8;
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task OrderedCatch() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                if (x < 0)
                    throw new ArgumentException();
                if (x == 0)
                    throw new InvalidOperationException();
                return x;
            }
            catch (ArgumentException)
            {
                return 1;
            }
            catch (Exception)
            {
                return 2;
            }
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          try {
            if (x < 0) {
              throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "Value does not fall within the expected range.", null, null);
            }
            if (x) {
              return x;
            } else {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              return 1;
            } else {
              return 2;
            }
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ExceptionLocal() => Check(
        """
        public static string Run(int x)
        {
            try
            {
                throw new InvalidOperationException(x == 0 ? "empty" : "value");
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        """,
        """
        import { CreateException, GetExceptionMessage } from "./bcl/ExceptionModule.js";

        export function Run(x) {
          x = x | 0;
          try {
            const result = x ? "value" : "empty";
            throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], result ?? "Operation is not valid due to the current state of the object.", null, null);
          } catch ($caught) {
            return GetExceptionMessage($caught);
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task Filter() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                throw new Exception();
            }
            catch (Exception)when (x < 0)
            {
                return 1;
            }
            catch
            {
                return 2;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  const result = IsInstance($caught, "System.Exception") !== null && x < 0 ? 1 : 0;
                  return result;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return 1;
              } else if ($match === 1) {
                return 2;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task FilterSideEffect() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            try
            {
                throw new Exception();
            }
            catch (Exception)when (++n == x)
            {
                return 10 + n;
            }
            catch
            {
                return n;
            }
        }
        """,
        """
        import { CreateException, EnterHandler, LeaveHandler, MatchHandler } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          {
            const $frame = EnterHandler($caught => {
              try {
                if ((() => {
                  if (IsInstance($caught, "System.Exception") === null) {
                    merged = 0;
                  } else {
                    const value = total + 1 | 0;
                    total = value;
                    merged = value === x ? 1 : 0;
                  }
                  return merged;
                })()) {
                  return 0;
                }
              } catch { }
              return 1;
              return -1;
            });
            try {
              try {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              } finally {
                LeaveHandler($frame);
              }
            } catch ($caught) {
              const $match = MatchHandler($frame, $caught);
              if ($match === 0) {
                return 10 + total | 0;
              } else if ($match === 1) {
                return total;
              } else
                throw $caught;
            }
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task FinallyOnSuccessAndFailure() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            try
            {
                n = 12 / x;
            }
            catch (DivideByZeroException)
            {
                n = 5;
            }
            finally
            {
                n += 2;
            }

            return n;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let result = 0;
          try {
            result = DivideInt32(12, x);
          } catch ($caught) {
            if (IsInstance($caught, "System.DivideByZeroException") !== null) {
              result = 5;
            } else
              throw $caught;
          } finally {
            value = result + 2 | 0;
          }
          return value;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ReturnBeforeFinally() => Check(
        """
        static int n;

        static int Read(int x)
        {
            try
            {
                return n = x;
            }
            finally
            {
                n++;
            }
        }

        public static int Run(int x) => Read(x) * 10 + n;
        """,
        """
        let n = 0;

        function Read(x) {
          try {
            n = x | 0;
            return x;
          } finally {
            n = n + 1 | 0;
          }
        }
        export function Run(x) {
          x = x | 0;
          return Math.imul(Read(x), 10) + n | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ContinueAndBreak() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    if (i == 0)
                        continue;
                    if (i == 2)
                        break;
                    n++;
                }
                finally
                {
                    n += 10;
                }
            }

            return n;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          $exit0: for (let i = 0; i < x; i++) {
            try {
              switch (i) {
                case 0:
                  continue;
                case 2:
                  break $exit0;
                default:
                  break;
              }
              total = total + 1 | 0;
            } finally {
              total = total + 10 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RethrowIdentity() => Check(
        """
        public static int Run(int x)
        {
            var e = new Exception();
            try
            {
                try
                {
                    throw e;
                }
                catch
                {
                    x++;
                    throw;
                }
            }
            catch (Exception actual)
            {
                return actual == e ? x : 0;
            }
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
          try {
            try {
              throw EnsureNotNull(value);
            } catch ($caught) {
              x = x + 1 | 0;
              throw $caught;
            }
          } catch ($caught) {
            return $caught !== value ? 0 : x;
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ThrowExpression() => Check(
        """
        static int Read(int? n) => n ?? throw new ArgumentException();

        public static int Run(int x)
        {
            try
            {
                return Read(x < 0 ? null : x);
            }
            catch (ArgumentException)
            {
                return 7;
            }
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        function Read(n) {
          return n ?? (() => {
            throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "Value does not fall within the expected range.", null, null);
          })();
        }
        export function Run(x) {
          x = x | 0;
          try {
            return Read(x >= 0 ? x : null);
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              return 7;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedFinally() => Check(
        """
        public static int Run(int x)
        {
            int n = x;
            try
            {
                try
                {
                    n++;
                }
                finally
                {
                    n = n * 10 + 2;
                }
            }
            finally
            {
                n = n * 10 + 3;
            }

            return n;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value;
          let total = x;
          try {
            try {
              total = total + 1 | 0;
            } finally {
              total = Math.imul(total, 10) + 2 | 0;
            }
          } finally {
            value = Math.imul(total, 10) + 3 | 0;
          }
          return value;
        }

        """u8,
        [-3, 0, 1, 4]);
}
