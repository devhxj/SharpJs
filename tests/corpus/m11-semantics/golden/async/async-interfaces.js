import { GetNone } from "./bcl/CancellationTokenModule.js";
import { CreateException } from "./bcl/ExceptionModule.js";
import { RegisterType } from "./bcl/MetadataModule.js";
import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
import { CreateCompletedTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, StartAsync } from "./bcl/TaskModule.js";

class Cursor {
  constructor(limit) {
    RegisterType(this, ["AsyncInterfaces/Cursor", "System.Collections.Generic.IAsyncEnumerator<System.Int32>", "System.IAsyncDisposable", "System.Object"], Cursor.prototype, null);
    this.limit = limit | 0;
  }
  current = 0;
  limit = 0;
  System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2Eget_Current() {
    return this.current;
  }
  System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2EMoveNextAsync() {
    return StartAsync(() => {
      const value = this.current + 1 | 0;
      this.current = value;
      return value <= (this.limit | 0);
    });
  }
  System_2EIAsyncDisposable_2EDisposeAsync() {
    return StartAsync(() => {
      trace = trace * 10 + 9 | 0;
    });
  }
  DisposeAsync() {
    trace = trace * 10 + 8 | 0;
    return CreateCompletedTask();
  }
  $i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync() {
    return this.System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2EMoveNextAsync();
  }
  $i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current() {
    return this.System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2Eget_Current();
  }
  $i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync() {
    return this.System_2EIAsyncDisposable_2EDisposeAsync();
  }
}

class Source {
  constructor(limit) {
    RegisterType(this, ["AsyncInterfaces/Source", "System.Collections.Generic.IAsyncEnumerable<System.Int32>", "System.Object"], Source.prototype, null);
    this.limit = limit | 0;
  }
  limit = 0;
  System_2ECollections_2EGeneric_2EIAsyncEnumerable_3CSystem_2EInt32_3E_2EGetAsyncEnumerator(cancellationToken) {
    trace = 1;
    return new Cursor(this.limit);
  }
  $i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator($a0) {
    return this.System_2ECollections_2EGeneric_2EIAsyncEnumerable_3CSystem_2EInt32_3E_2EGetAsyncEnumerator($a0);
  }
}

let trace = 0;

export async function Enumerate(limit, stop) {
  limit |= 0;
  stop |= 0;
  let value;
  const source = new Source(limit);
  const value3 = GetNone();
  const value2 = source.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value3);
  try {
    do {
      const awaiter2 = GetAwaiter(EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
      if (!IsAwaiterCompleted(awaiter2)) {
        try {
          await awaiter2.$task;
        } catch { }
      }
      if (GetAwaiterResult(awaiter2)) {
        value = EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
        trace = trace * 10 + value | 0;
        continue;
      }
      break;
    } while ((value | 0) !== stop);
  } finally {
    if ((value2 ?? null) !== null) {
      const awaiter = GetAwaiter(value2.$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
      if (!IsAwaiterCompleted(awaiter)) {
        try {
          await awaiter.$task;
        } catch { }
      }
      GetAwaiterResult(awaiter);
    }
  }
  return trace;
}
export async function Use(fail) {
  trace = 1;
  const item = new Cursor(0);
  const awaiter2 = GetAwaiter(item.DisposeAsync());
  if (!IsAwaiterCompleted(awaiter2)) {
    try {
      await awaiter2.$task;
    } catch { }
  }
  GetAwaiterResult(awaiter2);
  try {
    try {
      trace = trace * 10 + 2 | 0;
      if (fail) {
        throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
      }
      await 0;
      trace = trace * 10 + 3 | 0;
    } finally {
      if (item !== null) {
        const awaiter = GetAwaiter(item.$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
        if (!IsAwaiterCompleted(awaiter)) {
          try {
            await awaiter.$task;
          } catch { }
        }
        GetAwaiterResult(awaiter);
      }
    }
  } catch ($caught) {
    if (IsInstance($caught, "System.InvalidOperationException") !== null) {
      trace = trace * 10 + 4 | 0;
    } else
      throw $caught;
  }
  return trace;
}
