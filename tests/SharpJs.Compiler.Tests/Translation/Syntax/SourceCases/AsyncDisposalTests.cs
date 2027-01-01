using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class AsyncDisposalTests : SyntaxTest
{
    [Fact]
    public Task Nested() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                await using var a = new Lease(1);
                await using var b = new Lease(2);
                await Task.Yield();
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Lease {
          constructor(id) {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
            this.id = id | 0;
          }
          id = 0;
          Dispose() {
            trace = trace * 10 + EnsureNotNull(this).id | 0;
          }
          DisposeAsync() {
            return StartAsync(() => {
              if ((this.id | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              this.Dispose();
            });
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = x;
          try {
            const a = new Lease(1);
            try {
              const b = new Lease(2);
              try {
                await 0;
              } finally {
                if (b !== null) {
                  const awaiter2 = GetAwaiter(b.DisposeAsync());
                  if (!IsAwaiterCompleted(awaiter2)) {
                    try {
                      await awaiter2.$task;
                    } catch { }
                  }
                  GetAwaiterResult(awaiter2);
                }
              }
            } finally {
              if (a !== null) {
                const awaiter = GetAwaiter(a.DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              trace = trace + 100 | 0;
            } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              trace = trace + 200 | 0;
            } else
              throw $caught;
          }
          return trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Throw() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                await using var a = new Lease(1);
                if (x < 0)
                    throw new ArgumentException();
                await Task.Yield();
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Lease {
          constructor(id) {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
            this.id = id | 0;
          }
          id = 0;
          Dispose() {
            trace = trace * 10 + EnsureNotNull(this).id | 0;
          }
          DisposeAsync() {
            return StartAsync(() => {
              if ((this.id | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              this.Dispose();
            });
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = x;
          try {
            const a = new Lease(1);
            try {
              if (x < 0) {
                throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "Value does not fall within the expected range.", null, null);
              }
              await 0;
            } finally {
              if (a !== null) {
                const awaiter = GetAwaiter(a.DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              trace = trace + 100 | 0;
            } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              trace = trace + 200 | 0;
            } else
              throw $caught;
          }
          return trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Null() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                await using Lease a = x == 0 ? null : new Lease(1);
                await Task.Yield();
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Lease {
          constructor(id) {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
            this.id = id | 0;
          }
          id = 0;
          Dispose() {
            trace = trace * 10 + EnsureNotNull(this).id | 0;
          }
          DisposeAsync() {
            return StartAsync(() => {
              if ((this.id | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              this.Dispose();
            });
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = x;
          try {
            const a = x ? new Lease(1) : null;
            try {
              await 0;
            } finally {
              if (a !== null) {
                const awaiter = GetAwaiter(a.DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              trace = trace + 100 | 0;
            } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              trace = trace + 200 | 0;
            } else
              throw $caught;
          }
          return trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Loop() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                for (int i = 0; i < 3; i++)
                {
                    await using var a = new Lease(i + 1);
                    if (i == x)
                        break;
                }
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Lease {
          constructor(id) {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
            this.id = id | 0;
          }
          id = 0;
          Dispose() {
            trace = trace * 10 + EnsureNotNull(this).id | 0;
          }
          DisposeAsync() {
            return StartAsync(() => {
              if ((this.id | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              this.Dispose();
            });
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = x;
          try {
            for (let i = 0; i < 3; i++) {
              const lease = new Lease(i + 1 | 0);
              try {
                if (i !== x) {
                  continue;
                }
                break;
              } finally {
                if (lease !== null) {
                  const awaiter = GetAwaiter(lease.DisposeAsync());
                  if (!IsAwaiterCompleted(awaiter)) {
                    try {
                      await awaiter.$task;
                    } catch { }
                  }
                  GetAwaiterResult(awaiter);
                }
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              trace = trace + 100 | 0;
            } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              trace = trace + 200 | 0;
            } else
              throw $caught;
          }
          return trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Continue() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                for (int i = 0; i < 3; i++)
                {
                    await using var a = new Lease(i + 1);
                    if (i == x)
                        continue;
                    trace += 3;
                }
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Lease {
          constructor(id) {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
            this.id = id | 0;
          }
          id = 0;
          Dispose() {
            trace = trace * 10 + EnsureNotNull(this).id | 0;
          }
          DisposeAsync() {
            return StartAsync(() => {
              if ((this.id | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              this.Dispose();
            });
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = x;
          try {
            for (let i = 0; i < 3; i++) {
              const lease = new Lease(i + 1 | 0);
              try {
                if (i !== x) {
                  trace = trace + 3 | 0;
                }
              } finally {
                if (lease !== null) {
                  const awaiter = GetAwaiter(lease.DisposeAsync());
                  if (!IsAwaiterCompleted(awaiter)) {
                    try {
                      await awaiter.$task;
                    } catch { }
                  }
                  GetAwaiterResult(awaiter);
                }
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              trace = trace + 100 | 0;
            } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              trace = trace + 200 | 0;
            } else
              throw $caught;
          }
          return trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Mixed() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                using var a = new Lease(1);
                await using var b = new Lease(2);
                await Task.Yield();
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Lease {
          constructor(id) {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
            this.id = id | 0;
          }
          id = 0;
          Dispose() {
            trace = trace * 10 + EnsureNotNull(this).id | 0;
          }
          DisposeAsync() {
            return StartAsync(() => {
              if ((this.id | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              this.Dispose();
            });
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = x;
          try {
            const a = new Lease(1);
            try {
              const b = new Lease(2);
              try {
                await 0;
              } finally {
                if (b !== null) {
                  const awaiter = GetAwaiter(b.DisposeAsync());
                  if (!IsAwaiterCompleted(awaiter)) {
                    try {
                      await awaiter.$task;
                    } catch { }
                  }
                  GetAwaiterResult(awaiter);
                }
              }
            } finally {
              a.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              trace = trace + 100 | 0;
            } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              trace = trace + 200 | 0;
            } else
              throw $caught;
          }
          return trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CleanupThrows() => Check(
        """
        static int trace;

        sealed class Lease(int id) : IAsyncDisposable, IDisposable
        {
            public void Dispose() => trace = trace * 10 + id;
            public async ValueTask DisposeAsync()
            {
                await Task.Yield();
                if (id < 0)
                    throw new InvalidOperationException();
                Dispose();
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            try
            {
                await using var a = new Lease(1);
                await using var b = new Lease(-2);
                if (x < 0)
                    throw new ArgumentException();
            }
            catch (ArgumentException)
            {
                trace += 100;
            }
            catch (InvalidOperationException)
            {
                trace += 200;
            }

            return trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

        class Lease {
          constructor(id) {
            RegisterType(this, ["Probe/Lease", "System.IAsyncDisposable", "System.IDisposable", "System.Object"], Lease.prototype, null);
            this.id = id | 0;
          }
          id = 0;
          Dispose() {
            trace = trace * 10 + EnsureNotNull(this).id | 0;
          }
          DisposeAsync() {
            return StartAsync(() => {
              if ((this.id | 0) < 0) {
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
              this.Dispose();
            });
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = x;
          try {
            const a = new Lease(1);
            try {
              const lease = new Lease(-2);
              try {
                if (x < 0) {
                  throw CreateException(["System.ArgumentException", "System.SystemException", "System.Exception", "System.Object"], "Value does not fall within the expected range.", null, null);
                }
              } finally {
                if (lease !== null) {
                  const awaiter2 = GetAwaiter(lease.DisposeAsync());
                  if (!IsAwaiterCompleted(awaiter2)) {
                    try {
                      await awaiter2.$task;
                    } catch { }
                  }
                  GetAwaiterResult(awaiter2);
                }
              }
            } finally {
              if (a !== null) {
                const awaiter = GetAwaiter(a.DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.ArgumentException") !== null) {
              trace = trace + 100 | 0;
            } else if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              trace = trace + 200 | 0;
            } else
              throw $caught;
          }
          return trace;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
