import { GetNone } from "./bcl/CancellationTokenModule.js";
import { CreateException } from "./bcl/ExceptionModule.js";
import { RegisterType } from "./bcl/MetadataModule.js";
import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
import { AwaitAsync, CompleteAsyncBuilder, CreateAsyncBuilder, CreateCompletedTask, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, Yield } from "./bcl/TaskModule.js";

class Cursor {
  constructor(limit) {
    RegisterType(this, ["AsyncInterfaces/Cursor", "System.Collections.Generic.IAsyncEnumerator<System.Int32>", "System.IAsyncDisposable", "System.Object"], Cursor.prototype, null);
    this._3Climit_3EP = limit | 0;
  }
  _3Climit_3EP = 0;
  current = 0;
  System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2Eget_Current() {
    return this.current;
  }
  System_2ECollections_2EGeneric_2EIAsyncEnumerator_3CSystem_2EInt32_3E_2EMoveNextAsync() {
    let value = new AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5;
    value.$builder = CreateAsyncBuilder();
    value.$receiver = this;
    value.$state = -1;
    StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
      value.$builder = $v;
    }), value, $sm => $sm.MoveNext());
    return GetAsyncTask(value.$builder);
  }
  System_2EIAsyncDisposable_2EDisposeAsync() {
    let value = new AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6;
    value.$builder = CreateAsyncBuilder();
    value.$state = -1;
    StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
      value.$builder = $v;
    }), value, $sm => $sm.MoveNext());
    return GetAsyncTask(value.$builder);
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

class AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5 {
  constructor() {
    RegisterType(this, ["AsyncInterfaces/Cursor/<System-Collections-Generic-IAsyncEnumerator<System-Int32>-MoveNextAsync>d__5", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5.prototype, AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5.$copy);
  }
  $awaiter1 = null;
  $builder = null;
  $receiver = null;
  $state = 0;
  static $copy($source, $c) {
    $c ??= new AsyncInterfaces_2FCursor$System_2DCollections_2DGeneric_2DIAsyncEnumerator_3CSystem_2DInt32_3E_2DMoveNextAsync$State5;
    $c.$awaiter1 = $source.$awaiter1;
    $c.$builder = $source.$builder;
    $c.$receiver = $source.$receiver;
    $c.$state = $source.$state;
    return $c;
  }
  MoveNext() {
    let flag;
    let result;
    const value = this.$state;
    const value2 = this.$receiver;
    try {
      if (value) {
        result = GetAwaiter(Yield());
        if (!IsAwaiterCompleted(result)) {
          this.$state = 0;
          this.$awaiter1 = result;
          AwaitAsync(CreateReference(() => this.$builder, $v => {
            this.$builder = $v;
          }), CreateReference(() => result, $v => {
            result = $v;
          }), this, $sm => $sm.MoveNext());
          return;
        }
      } else {
        result = this.$awaiter1;
        this.$awaiter1 = null;
        this.$state = -1;
      }
      GetAwaiterResult(result);
      const value4 = EnsureNotNull(value2).current + 1 | 0;
      EnsureNotNull(value2).current = value4;
      flag = value4 <= (EnsureNotNull(value2)._3Climit_3EP | 0) ? 1 : 0;
    } catch ($caught) {
      const value3 = $caught;
      this.$state = -2;
      SetAsyncException(this.$builder, value3);
      return;
    }
    this.$state = -2;
    SetAsyncResult(CreateReference(() => this.$builder, $v => {
      this.$builder = $v;
    }), Boolean(flag));
  }
}

class AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6 {
  constructor() {
    RegisterType(this, ["AsyncInterfaces/Cursor/<System-IAsyncDisposable-DisposeAsync>d__6", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6.prototype, AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6.$copy);
  }
  $awaiter1 = null;
  $builder = null;
  $state = 0;
  static $copy($source, $c) {
    $c ??= new AsyncInterfaces_2FCursor$System_2DIAsyncDisposable_2DDisposeAsync$State6;
    $c.$awaiter1 = $source.$awaiter1;
    $c.$builder = $source.$builder;
    $c.$state = $source.$state;
    return $c;
  }
  MoveNext() {
    let result;
    const value = this.$state;
    try {
      if (value) {
        result = GetAwaiter(Yield());
        if (!IsAwaiterCompleted(result)) {
          this.$state = 0;
          this.$awaiter1 = result;
          AwaitAsync(CreateReference(() => this.$builder, $v => {
            this.$builder = $v;
          }), CreateReference(() => result, $v => {
            result = $v;
          }), this, $sm => $sm.MoveNext());
          return;
        }
      } else {
        result = this.$awaiter1;
        this.$awaiter1 = null;
        this.$state = -1;
      }
      GetAwaiterResult(result);
      trace = trace * 10 + 9 | 0;
    } catch ($caught) {
      const value2 = $caught;
      this.$state = -2;
      SetAsyncException(this.$builder, value2);
      return;
    }
    this.$state = -2;
    CompleteAsyncBuilder(CreateReference(() => this.$builder, $v => {
      this.$builder = $v;
    }));
  }
}

class Source {
  constructor(limit) {
    RegisterType(this, ["AsyncInterfaces/Source", "System.Collections.Generic.IAsyncEnumerable<System.Int32>", "System.Object"], Source.prototype, null);
    this._3Climit_3EP = limit | 0;
  }
  _3Climit_3EP = 0;
  System_2ECollections_2EGeneric_2EIAsyncEnumerable_3CSystem_2EInt32_3E_2EGetAsyncEnumerator(cancellationToken) {
    trace = 1;
    return new Cursor(this._3Climit_3EP);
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
