using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class TaskOrderTests : SyntaxTest
{
    [Fact]
    public Task All() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            var t = Task.WhenAll(a.Task, b.Task);
            complete();
            var pair = await t;
            return pair[0] * 10 + pair[1];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { CreateInlineArray, GetInlineArrayElementReference, InlineArrayAsReadOnlySpan } from "./bcl/SpanModule.js";
        import { AwaitAsync, CreateAsyncBuilder, CreateTypedCompletionSource, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, SetResult, SourceTask, StartAsyncBuilder, TagTask, WhenAllSpanResults } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          a = null;
          b = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.a = $source.a;
            $c.b = $source.b;
            $c.x = $source.x;
            return $c;
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3 = new Probe$Closure0_0;
            let copy = CreateInlineArray(2, null, false);
            let result;
            const value = this.$state;
            try {
              if (value) {
                value3.x = this.x | 0;
                value3.a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                value3.b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                copy = Clone(CreateInlineArray(2, null, false), copy);
                const reference2 = GetInlineArrayElementReference(copy, 0);
                const value7 = TagTask(SourceTask(value3.a), "System.Threading.Tasks.Task<System.Int32>");
                reference2.set(value7);
                const reference = GetInlineArrayElementReference(copy, 1);
                const value6 = TagTask(SourceTask(value3.b), "System.Threading.Tasks.Task<System.Int32>");
                reference.set(value6);
                const value5 = TagTask(WhenAllSpanResults(InlineArrayAsReadOnlySpan(copy, 2), "System.Int32[]", $array$int32), "System.Threading.Tasks.Task<System.Int32[]>");
                $local$Run$complete$0_0(CreateReference(() => value3, $v => {
                  value3 = Clone($v, value3);
                }));
                result = GetAwaiter(value5);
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
                this.$state = -1 | 0;
              }
              const array = GetAwaiterResult(result);
              value2 = Math.imul(GetArrayElement(array, 0, false) | 0, 10) + (GetArrayElement(array, 1, false) | 0) | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value2);
          }
        }

        function $local$Run$complete$0_0(arg0) {
          if ((arg0.get().x | 0) >= 0) {
            SetResult(arg0.get().a, arg0.get().x);
            SetResult(arg0.get().b, 2);
          } else {
            SetResult(arg0.get().b, 2);
            SetResult(arg0.get().a, arg0.get().x);
          }
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State0;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Any() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            var t = Task.WhenAny(a.Task, b.Task);
            complete();
            var winner = await t;
            return winner == a.Task ? 1 : 2;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, CreateTypedCompletionSource, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, SetResult, SourceTask, StartAsyncBuilder, TagTask, WhenAnyPair } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          a = null;
          b = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.a = $source.a;
            $c.b = $source.b;
            $c.x = $source.x;
            return $c;
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E8__1 = new Probe$Closure0_0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let result;
            const value = this.$state;
            try {
              if (value) {
                this._3C_3E8__1.x = this.x | 0;
                this._3C_3E8__1.a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                this._3C_3E8__1.b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                const value4 = TagTask(WhenAnyPair(TagTask(SourceTask(this._3C_3E8__1.a), "System.Threading.Tasks.Task<System.Int32>"), TagTask(SourceTask(this._3C_3E8__1.b), "System.Threading.Tasks.Task<System.Int32>")), "System.Threading.Tasks.Task<System.Threading.Tasks.Task<System.Int32>>");
                $local$Run$complete$0_0(CreateReference(() => this._3C_3E8__1, $v => {
                  this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
                }));
                result = GetAwaiter(value4);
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
                this.$state = -1 | 0;
              }
              value2 = TagTask(GetAwaiterResult(result), "System.Threading.Tasks.Task<System.Int32>") !== TagTask(SourceTask(this._3C_3E8__1.a), "System.Threading.Tasks.Task<System.Int32>") ? 2 : 1;
            } catch ($caught) {
              const value3 = $caught;
              this.$state = -2 | 0;
              Clone(new Probe$Closure0_0, this._3C_3E8__1);
              SetAsyncException(this.$builder, value3);
              return;
            }
            this.$state = -2 | 0;
            Clone(new Probe$Closure0_0, this._3C_3E8__1);
            SetAsyncResult(this.$builder, value2);
          }
        }

        function $local$Run$complete$0_0(arg0) {
          if ((arg0.get().x | 0) >= 0) {
            SetResult(arg0.get().a, arg0.get().x);
            SetResult(arg0.get().b, 2);
          } else {
            SetResult(arg0.get().b, 2);
            SetResult(arg0.get().a, arg0.get().x);
          }
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State0;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CompletedAny() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            complete();
            var winner = await Task.WhenAny(a.Task, b.Task);
            return await winner;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, CreateTypedCompletionSource, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, SetResult, SourceTask, StartAsyncBuilder, TagTask, WhenAnyPair } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          a = null;
          b = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.a = $source.a;
            $c.b = $source.b;
            $c.x = $source.x;
            return $c;
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $awaiter2 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$awaiter2 = $source.$awaiter2;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3 = new Probe$Closure0_0;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  if ((value | 0) === 1) {
                    result2 = this.$awaiter2;
                    this.$awaiter2 = null;
                    this.$state = -1 | 0;
                    break $join0;
                  }
                  value3.x = this.x | 0;
                  value3.a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                  value3.b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                  $local$Run$complete$0_0(CreateReference(() => value3, $v => {
                    value3 = Clone($v, value3);
                  }));
                  result = GetAwaiter(TagTask(WhenAnyPair(TagTask(SourceTask(value3.a), "System.Threading.Tasks.Task<System.Int32>"), TagTask(SourceTask(value3.b), "System.Threading.Tasks.Task<System.Int32>")), "System.Threading.Tasks.Task<System.Threading.Tasks.Task<System.Int32>>"));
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
                  this.$state = -1 | 0;
                }
                result2 = GetAwaiter(TagTask(GetAwaiterResult(result), "System.Threading.Tasks.Task<System.Int32>"));
                if (!IsAwaiterCompleted(result2)) {
                  this.$state = 1;
                  this.$awaiter2 = result2;
                  AwaitAsync(CreateReference(() => this.$builder, $v => {
                    this.$builder = $v;
                  }), CreateReference(() => result2, $v => {
                    result2 = $v;
                  }), this, $sm => $sm.MoveNext());
                  return;
                }
              }
              value2 = GetAwaiterResult(result2);
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value2);
          }
        }

        function $local$Run$complete$0_0(arg0) {
          if ((arg0.get().x | 0) >= 0) {
            SetResult(arg0.get().a, arg0.get().x);
            SetResult(arg0.get().b, 2);
          } else {
            SetResult(arg0.get().b, 2);
            SetResult(arg0.get().a, arg0.get().x);
          }
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State0;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Reverse() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            var t = Task.WhenAll(b.Task, a.Task);
            complete();
            var pair = await t;
            return pair[0] * 10 + pair[1];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { CreateInlineArray, GetInlineArrayElementReference, InlineArrayAsReadOnlySpan } from "./bcl/SpanModule.js";
        import { AwaitAsync, CreateAsyncBuilder, CreateTypedCompletionSource, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, SetResult, SourceTask, StartAsyncBuilder, TagTask, WhenAllSpanResults } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          a = null;
          b = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.a = $source.a;
            $c.b = $source.b;
            $c.x = $source.x;
            return $c;
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3 = new Probe$Closure0_0;
            let copy = CreateInlineArray(2, null, false);
            let result;
            const value = this.$state;
            try {
              if (value) {
                value3.x = this.x | 0;
                value3.a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                value3.b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                copy = Clone(CreateInlineArray(2, null, false), copy);
                const reference2 = GetInlineArrayElementReference(copy, 0);
                const value7 = TagTask(SourceTask(value3.b), "System.Threading.Tasks.Task<System.Int32>");
                reference2.set(value7);
                const reference = GetInlineArrayElementReference(copy, 1);
                const value6 = TagTask(SourceTask(value3.a), "System.Threading.Tasks.Task<System.Int32>");
                reference.set(value6);
                const value5 = TagTask(WhenAllSpanResults(InlineArrayAsReadOnlySpan(copy, 2), "System.Int32[]", $array$int32), "System.Threading.Tasks.Task<System.Int32[]>");
                $local$Run$complete$0_0(CreateReference(() => value3, $v => {
                  value3 = Clone($v, value3);
                }));
                result = GetAwaiter(value5);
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
                this.$state = -1 | 0;
              }
              const array = GetAwaiterResult(result);
              value2 = Math.imul(GetArrayElement(array, 0, false) | 0, 10) + (GetArrayElement(array, 1, false) | 0) | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value2);
          }
        }

        function $local$Run$complete$0_0(arg0) {
          if ((arg0.get().x | 0) >= 0) {
            SetResult(arg0.get().a, arg0.get().x);
            SetResult(arg0.get().b, 2);
          } else {
            SetResult(arg0.get().b, 2);
            SetResult(arg0.get().a, arg0.get().x);
          }
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State0;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AwaitTwice() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            complete();
            return await a.Task + await a.Task + await b.Task;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, CreateTypedCompletionSource, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, SetResult, SourceTask, StartAsyncBuilder, TagTask } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          a = null;
          b = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.a = $source.a;
            $c.b = $source.b;
            $c.x = $source.x;
            return $c;
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = 0;
          _3C_3E7__wrap2 = 0;
          _3C_3E8__1 = new Probe$Closure0_0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E8__1 = Clone($source._3C_3E8__1, $c._3C_3E8__1);
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let total;
            let result;
            let value5;
            let reference;
            let value6;
            let reference2;
            const value = this.$state;
            try {
              switch (value | 0) {
                case 0:
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1 | 0;
                  this._3C_3E7__wrap1 = GetAwaiterResult(result) | 0;
                  result = GetAwaiter(TagTask(SourceTask(this._3C_3E8__1.a), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result)) {
                    reference2 = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    value6 = 1;
                    reference2.get().$state = value6 | 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                  total = GetAwaiterResult(result);
                  this._3C_3E7__wrap2 = this._3C_3E7__wrap1 + total | 0;
                  result = GetAwaiter(TagTask(SourceTask(this._3C_3E8__1.b), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result)) {
                    reference = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    value5 = 2;
                    reference.get().$state = value5 | 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                  break;
                case 1:
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1 | 0;
                  total = GetAwaiterResult(result);
                  this._3C_3E7__wrap2 = this._3C_3E7__wrap1 + total | 0;
                  result = GetAwaiter(TagTask(SourceTask(this._3C_3E8__1.b), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result)) {
                    reference = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    value5 = 2;
                    reference.get().$state = value5 | 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                  break;
                case 2:
                  result = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1 | 0;
                  break;
                default:
                  this._3C_3E8__1.x = this.x | 0;
                  this._3C_3E8__1.a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                  this._3C_3E8__1.b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                  $local$Run$complete$0_0(CreateReference(() => this._3C_3E8__1, $v => {
                    this._3C_3E8__1 = Clone($v, this._3C_3E8__1);
                  }));
                  result = GetAwaiter(TagTask(SourceTask(this._3C_3E8__1.a), "System.Threading.Tasks.Task<System.Int32>"));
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
                  this._3C_3E7__wrap1 = GetAwaiterResult(result) | 0;
                  result = GetAwaiter(TagTask(SourceTask(this._3C_3E8__1.a), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result)) {
                    reference2 = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    value6 = 1;
                    reference2.get().$state = value6 | 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                  total = GetAwaiterResult(result);
                  this._3C_3E7__wrap2 = this._3C_3E7__wrap1 + total | 0;
                  result = GetAwaiter(TagTask(SourceTask(this._3C_3E8__1.b), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result)) {
                    reference = CreateReference(() => this, $v => {
                      Clone($v, this);
                    });
                    value5 = 2;
                    reference.get().$state = value5 | 0;
                    this.$awaiter1 = result;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result, $v => {
                      result = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                  break;
              }
              const value3 = GetAwaiterResult(result);
              value2 = this._3C_3E7__wrap2 + value3 | 0;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              Clone(new Probe$Closure0_0, this._3C_3E8__1);
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            Clone(new Probe$Closure0_0, this._3C_3E8__1);
            SetAsyncResult(this.$builder, value2);
          }
        }

        function $local$Run$complete$0_0(arg0) {
          if ((arg0.get().x | 0) >= 0) {
            SetResult(arg0.get().a, arg0.get().x);
            SetResult(arg0.get().b, 2);
          } else {
            SetResult(arg0.get().b, 2);
            SetResult(arg0.get().a, arg0.get().x);
          }
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State0;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FirstWins() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            complete();
            bool second = a.TrySetResult(11);
            return second ? 11 : await a.Task;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, CreateTypedCompletionSource, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, SetResult, SourceTask, StartAsyncBuilder, TagTask, TrySetResult } from "./bcl/TaskModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          a = null;
          b = null;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.a = $source.a;
            $c.b = $source.b;
            $c.x = $source.x;
            return $c;
          }
        }

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $state = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let value2;
            let value3 = new Probe$Closure0_0;
            let result;
            let result2;
            const value = this.$state;
            try {
              $join0: {
                if (value) {
                  value3.x = this.x | 0;
                  value3.a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                  value3.b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
                  $local$Run$complete$0_0(CreateReference(() => value3, $v => {
                    value3 = Clone($v, value3);
                  }));
                  if (TrySetResult(value3.a, 11)) {
                    result = 11;
                    break $join0;
                  }
                  result2 = GetAwaiter(TagTask(SourceTask(value3.a), "System.Threading.Tasks.Task<System.Int32>"));
                  if (!IsAwaiterCompleted(result2)) {
                    this.$state = 0;
                    this.$awaiter1 = result2;
                    AwaitAsync(CreateReference(() => this.$builder, $v => {
                      this.$builder = $v;
                    }), CreateReference(() => result2, $v => {
                      result2 = $v;
                    }), this, $sm => $sm.MoveNext());
                    return;
                  }
                } else {
                  result2 = this.$awaiter1;
                  this.$awaiter1 = null;
                  this.$state = -1 | 0;
                }
                result = GetAwaiterResult(result2);
              }
              value2 = result;
            } catch ($caught) {
              const value4 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value4);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, value2);
          }
        }

        function $local$Run$complete$0_0(arg0) {
          if ((arg0.get().x | 0) >= 0) {
            SetResult(arg0.get().a, arg0.get().x);
            SetResult(arg0.get().b, 2);
          } else {
            SetResult(arg0.get().b, 2);
            SetResult(arg0.get().a, arg0.get().x);
          }
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State0;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
