#!/usr/bin/env dotnet
#:property LangVersion=15.0
#:property PublishAot=false
#:include GraphCases/CycleCases.cs
#:include GraphCases/GraphCases.cs
#:include GraphCases/SummaryCases.cs
#:include GraphCases/CleanupCases.cs
#:include GraphCases/FilterCases.cs
#:include GraphCases/RethrowCases.cs
#:include GraphCases/ImplicitCases.cs
#:include GraphCases/ResumeCases.cs
#:include GraphCases/InstanceCases.cs
#nullable enable
using System;

const int iterations = 10_000;
for (int i = 0; i < iterations; i++)
{
    if (CycleCase.Run() != 42)
    {
        throw new InvalidOperationException($"Run failed at iteration {i}");
    }
}

Func<Node> read = EscapeCase.Save();
EscapeCase.ChangeAndClear(read);
if (read().Value != 42 || !ReferenceEquals(read(), read().Next))
{
    throw new InvalidOperationException("The captured alias lost the updated node");
}

Node first = new() { Value = 41 };
ref int field = ref first.Value;
first = new();
field++;
if (field != 42 || first.Value != 0 || GraphCases.PendingReturn().Value != 1)
{
    throw new InvalidOperationException("Interior reference or pending return failed");
}
Console.WriteLine($"C# PASS: Run=42 x {iterations}, static, closure, ref, finally");

Node viaReader = GraphCases.ReturnReader()();
if (!ReferenceEquals(viaReader, viaReader.Next) || viaReader.Value != 42 ||
    GraphCases.ReplaceCapture()().Value != 2 || GraphCases.ClearAlias().Next != null ||
    GraphCases.ClearChosen(true).Next != null || GraphCases.ClearChosen(false).Next == null ||
    GraphCases.CrossedPaths(true).Next != null || GraphCases.CrossedPaths(false).Next != null ||
    GraphCases.TwoCalls().Next != null)
{
    throw new InvalidOperationException("Reference path mismatch");
}
foreach (int count in new[] { 1, 2, 3, 1000 })
{
    if (GraphCases.DetachChain(count).Next != null ||
        (GraphCases.KeepFirst(count)?.Next != null) != (count > 1))
    {
        throw new InvalidOperationException($"Loop mismatch for count={count}");
    }
}
Node destination = new();
GraphCases.WriteInputs(destination, new Node());
if (destination.Next == null || GraphCases.SameInput().Next != null)
{
    throw new InvalidOperationException("Caller alias mismatch");
}
Console.WriteLine("C# PASS: call context, captured variable, branches, loops, input aliases");

if (SummaryCases.MixedAliases().Next == null ||
    SummaryCases.Ambiguous(true).Next != null || SummaryCases.Ambiguous(false).Next == null ||
    SummaryCases.ReadBeforeClear()?.Value != 42 || SummaryCases.ReadAfterClear()?.Value != 42 ||
    SummaryCases.NamedArguments().Value != 42 || SummaryCases.Exchange(null)?.Value != 21 ||
    SummaryCases.ExchangeTwice()?.Value != 42 || SummaryCases.Exchange(null) != null ||
    SummaryCases.ConditionalClear(true).Next != null || SummaryCases.ConditionalClear(false).Next == null)
{
    throw new InvalidOperationException("Call effect mismatch");
}
foreach (int count in new[] { 1, 2, 3, 1000 })
{
    if (SummaryCases.LoopCalls(count).Next != null)
    {
        throw new InvalidOperationException($"Loop call mismatch for count={count}");
    }
}
Console.WriteLine("C# PASS: ordered calls, named arguments, static exchange, loop calls");

Node left = new();
Node right = new();
SummaryCases.SeparateInputs(left, right);
if (left.Next == null || right.Next != null ||
    SummaryCases.SameChoice(true).Next != null || SummaryCases.SameChoice(false).Next != null ||
    SummaryCases.ReassignedArgument().Next == null)
{
    throw new InvalidOperationException("Argument alias mismatch");
}
SummaryCases.SameExternal(left);
if (left.Next != null || SummaryCases.ObserveBeforeClear(left) == null || left.Next != null)
{
    throw new InvalidOperationException("An intermediate value was lost");
}
SummaryCases.PreserveOther(left, right);
if (left.Next == null || right.Next != null || SummaryCases.ReboundReceiver().Next?.Next == null ||
    SummaryCases.PairReaders() is not { Value: 21, Next.Value: 42 } ||
    ReferenceEquals(SummaryCases.RepeatReader(2)(), SummaryCases.RepeatReader(2)()))
{
    throw new InvalidOperationException("Receiver or captured slot mismatch");
}
Console.WriteLine("C# PASS: same and distinct arguments, intermediate read, receiver, captured slots");

var rebound = CleanupCases.RebindReturn();
if (rebound.Value != 42 || CleanupCases.Saved?.Value != 0 ||
    ReferenceEquals(CleanupCases.Saved, rebound) || CleanupCases.ReturnBeforeClear().Value != 42 ||
    CleanupCases.SplitReturn(true).Next != null || CleanupCases.SplitReturn(false).Next != null ||
    CleanupCases.FallThrough().Next == null || CleanupCases.Nested().Next != null ||
    CleanupCases.Saved?.Value != 42 || CleanupCases.CalleeFinally().Next != null ||
    CleanupCases.FilterCase()?.Value != 42)
{
    throw new InvalidOperationException("Pending return or cleanup order mismatch");
}
foreach (var run in new Func<bool, Node>[] { CleanupCases.Interrupted, CleanupCases.CallInAssignment })
{
    CleanupCases.Saved = new();
    if (run(false).Next != null || CleanupCases.Saved != null)
    {
        throw new InvalidOperationException("Unexpected edge after normal completion");
    }
    ExpectFailure<InvalidOperationException>(() => run(true));
}
if (!ReferenceEquals(CleanupCases.LiveOnFailure(false), CleanupCases.Saved))
{
    throw new InvalidOperationException("Normal assignment did not replace item");
}
ExpectFailure<InvalidOperationException>(() => CleanupCases.LiveOnFailure(true));
foreach (bool fail in new[] { false, true })
{
    ExpectFailure<Exception>(() => CleanupCases.AlwaysThrows(fail));
}
foreach (int count in new[] { 1, 2, 3, 1000 })
{
    if (CleanupCases.Loop(count).Next != null)
    {
        throw new InvalidOperationException("Loop skipped cleanup");
    }
}
Console.WriteLine("C# PASS: saved return, cleanup order, interrupted assignment, replacement exception");

foreach (var run in new Func<Node?>[] { FilterCases.Accepted, FilterCases.Rejected,
    FilterCases.FilterThrew, FilterCases.SameFrame })
{
    FilterCases.Handled = FilterCases.Observed = null;
    Node? result = run();
    if (FilterCases.Observed is not { Value: 0 } || result?.Value != 42 ||
        !ReferenceEquals(result, FilterCases.Handled) || !ReferenceEquals(result, CleanupCases.Saved))
    {
        throw new InvalidOperationException($"Search or unwind mismatch in {run.Method.Name}");
    }
}
if (FilterCases.Replaced()?.Value != 42 || FilterCases.Unknown(true) == null ||
    FilterCases.Bound() is not InvalidOperationException || CleanupCases.CatchCase() == null)
{
    throw new InvalidOperationException("Wrong handler selected");
}
FilterCases.Observed = null;
VerifyThrows(typeof(Exception), FilterCases.NoMatch);
VerifyThrows(typeof(InvalidOperationException), () => FilterCases.Unknown(false));
if (FilterCases.Observed != null)
{
    throw new InvalidOperationException("A non-matching filter ran");
}
Console.WriteLine("C# PASS: filters before cleanup, original exception, fallback, restart");

Catch<InvalidOperationException>(FilterCases.Rethrow);
foreach (bool bare in new[] { true, false })
{
    RethrowCases.First = RethrowCases.Second = null;
    var thrown = Catch<InvalidOperationException>(() => RethrowCases.Rebind(bare));
    if (RethrowCases.First is not InvalidOperationException || RethrowCases.Second is not InvalidOperationException ||
        ReferenceEquals(RethrowCases.First, RethrowCases.Second) ||
        !ReferenceEquals(thrown, bare ? RethrowCases.First : RethrowCases.Second))
    {
        throw new InvalidOperationException($"Wrong object thrown for bare={bare}");
    }
}
foreach (var run in new Func<Exception?>[] { RethrowCases.AcrossFrames, RethrowCases.Nested, RethrowCases.Fallback })
{
    RethrowCases.First = RethrowCases.Second = null;
    var received = run();
    if (received is not InvalidOperationException || !ReferenceEquals(received, RethrowCases.First) ||
        RethrowCases.Second == null || ReferenceEquals(received, RethrowCases.Second))
    {
        throw new InvalidOperationException($"Lost outer exception in {run.Method.Name}");
    }
}
RethrowCases.First = null;
RethrowCases.Second = new Exception();
var escaped = Catch<InvalidOperationException>(RethrowCases.ThroughFinally);
if (RethrowCases.First is not InvalidOperationException || ReferenceEquals(escaped, RethrowCases.First) ||
    RethrowCases.Second != null || RethrowCases.FilterBinding(false).GetType() != typeof(Exception) ||
    RethrowCases.First != null || RethrowCases.Mixed(true) is not InvalidOperationException)
{
    throw new InvalidOperationException("Lost exception identity during cleanup, filter or type dispatch");
}
Catch<InvalidOperationException>(() => RethrowCases.FilterBinding(true));
Catch<Exception>(() => RethrowCases.Mixed(false));
Catch<InvalidOperationException>(() => RethrowCases.Uncertain(false));
Catch<NullReferenceException>(() => RethrowCases.Uncertain(true));
Catch<NullReferenceException>(RethrowCases.FailedCast);
Catch<InvalidOperationException>(RethrowCases.SuccessfulCast);
Catch<InvalidCastException>(RethrowCases.CheckedCast);
if (RethrowCases.LocalFilter(true) is not InvalidOperationException)
{
    throw new InvalidOperationException("Filter missed the thrown local");
}
Catch<Exception>(() => RethrowCases.LocalFilter(false));
if (!ReferenceEquals(Catch<NullReferenceException>(RethrowCases.NullOnly), RethrowCases.First))
{
    throw new InvalidOperationException("Runtime exception changed during rethrow");
}
foreach (int count in new[] { 1, 2, 3, 1000 })
{
    var latest = Catch<InvalidOperationException>(() => RethrowCases.Repeat(count));
    if (!ReferenceEquals(latest, RethrowCases.First) || ReferenceEquals(latest, RethrowCases.Second) ||
        (count == 1 ? RethrowCases.Second != null : RethrowCases.Second is not InvalidOperationException))
    {
        throw new InvalidOperationException($"Wrong rethrow after {count} catches");
    }
}
var reader = RethrowCases.Capture();
if (reader() is not InvalidOperationException || !ReferenceEquals(reader(), reader()))
{
    throw new InvalidOperationException("Captured exception lost its identity");
}
Console.WriteLine("C# PASS: bound exception, rebind, rethrow, nested catch, filter, cleanup, capture");

CheckImplicit();
Console.WriteLine("C# PASS: null access order, cast identity, filter faults, summary effects, suspended frames");
CheckResume();
Console.WriteLine("C# PASS: resume paths, filters, saved operand, back edge, temporary cycles, window, growth, sparse/early/fault");
CheckInstances();
Console.WriteLine("C# PASS: reference-free values, user constructors, ctor faults, properties, receiver order, instance aliases");

// Each row is a bit set of outgoing targets. Include loops and empty sets.
const int size = 4;
const int all = (1 << size) - 1;
const int graphs = 1 << (size * size);
int[] rows = new int[size];
int[] targets = new int[all + 1];
int cuts = 0, conservative = 0, retained = 0;
for (int graph = 0; graph < graphs; graph++)
{
    Array.Clear(targets);
    for (int u = 0; u < size; u++)
    {
        rows[u] = (graph >> (size * u)) & all;
        for (int set = 1; set <= all; set++)
        {
            if ((set & (1 << u)) != 0)
            {
                targets[set] |= rows[u];
            }
        }
    }

    for (int roots = 0; roots <= all; roots++)
    {
        int live = Reach(rows, roots, all);
        int union = 0;
        for (int batch = 0; batch <= all; batch++)
        {
            int keep = all ^ batch;
            if (((roots | targets[keep]) & batch) != 0)
            {
                if ((live & batch) == 0)
                {
                    conservative++;
                }
                continue;
            }
            if ((batch & live) != 0 || Reach(rows, roots, keep) != live)
            {
                throw new InvalidOperationException($"Unsafe cut {graph}/{roots}/{batch}");
            }
            union |= batch;
            cuts++;
        }
        if (union != (all ^ live))
        {
            throw new InvalidOperationException($"Wrong greatest set {graph}/{roots}");
        }

        // Repeatedly remove nodes without roots or incoming edges (ordinary counting).
        int remaining = all;
        while (remaining != (roots | targets[remaining]))
        {
            remaining = roots | targets[remaining];
        }
        if ((live & ~remaining) != 0)
        {
            throw new InvalidOperationException($"Counting removed a live node {graph}/{roots}");
        }
        if (remaining != live)
        {
            retained++;
        }
    }
}
Console.WriteLine($"Graphs={graphs}, triples={graphs * (all + 1) * (all + 1)}, cuts={cuts}");
Console.WriteLine($"Conservative rejections={conservative}, counting retentions={retained}");

static int Reach(int[] rows, int roots, int keep)
{
    int seen = 0;
    int pending = roots & keep;
    while (pending != 0)
    {
        int u = int.TrailingZeroCount(pending);
        seen |= 1 << u;
        pending = (pending | rows[u]) & keep & ~seen;
    }
    return seen;
}

static void ExpectFailure<T>(Func<Node> run) where T : Exception
{
    CleanupCases.Saved = null;
    try
    {
        run();
    }
    catch (Exception error)
    {
        if (error.GetType() != typeof(T) || CleanupCases.Saved is not { Value: 42, Next: null })
        {
            throw new InvalidOperationException("A throw lost the old item or a completed write", error);
        }
        return;
    }
    throw new InvalidOperationException($"Expected {typeof(T).Name}");
}

static void VerifyThrows(Type expected, Func<Node?> run)
{
    try
    {
        run();
    }
    catch (Exception error)
    {
        if (error.GetType() == expected)
        {
            return;
        }
        throw;
    }
    throw new InvalidOperationException($"Expected {expected.Name}");
}

static T Catch<T>(Action run) where T : Exception
{
    try
    {
        run();
    }
    catch (T error) when (error.GetType() == typeof(T))
    {
        return error;
    }
    throw new InvalidOperationException($"Expected {typeof(T).Name}");
}

static void CheckResume()
{
    ResumeCases.Ticks = 0;
    if (ResumeCases.Consecutive() is not { Value: 42, Next: null } || ResumeCases.Ticks != 2 ||
        ResumeCases.Operand() || ResumeCases.Ticks != 3)
    {
        throw new InvalidOperationException("An intermediate read or saved operand was lost");
    }
    foreach (bool flag in new[] { false, true })
    {
        ResumeCases.Ticks = 0;
        ResumeCases.Error = null;
        var item = ResumeCases.Replace(flag);
        if (item.Value != (flag ? 21 : 42) || ResumeCases.Ticks != 1 ||
            (flag ? ResumeCases.Error?.GetType() != typeof(InvalidOperationException) : ResumeCases.Error != null) ||
            ResumeCases.FilterRoute(flag).Value != (flag ? 21 : 42) || ResumeCases.Ticks != 2)
        {
            throw new InvalidOperationException($"Unexpected continuation for flag={flag}");
        }
    }
    ResumeCases.Seen = null;
    ResumeCases.Error = null;
    ResumeCases.Ticks = 0;
    if (ResumeCases.FilterOnly() != 1 || ResumeCases.Seen?.Value != 42 || ResumeCases.Ticks != 1 ||
        ResumeCases.Error?.GetType() != typeof(InvalidOperationException))
    {
        throw new InvalidOperationException("Filter lost the caller's token or exception");
    }

    foreach (int count in new[] { 0, 1, 2, 3, 10, 100, 1000 })
    {
        ResumeCases.Ticks = 0;
        int sum = count * (count + 1) / 2;
        if (ResumeCases.BackEdge(count) != sum || ResumeCases.Ticks != count ||
            ResumeCases.Temporary(count) != sum || ResumeCases.Ticks != 2 * count ||
            ResumeCases.Window(count) != sum - count || ResumeCases.Ticks != 3 * count)
        {
            throw new InvalidOperationException($"Wrong loop value or cleanup count for rounds={count}");
        }
        ResumeCases.Growth(count);
        var seen = new System.Collections.Generic.HashSet<Node>(System.Collections.Generic.ReferenceEqualityComparer.Instance);
        var node = ResumeCases.Seen;
        for (int value = count; value > 0; value--)
        {
            if (node == null || !seen.Add(node) || node.Value != value)
            {
                throw new InvalidOperationException($"Broken chain at round {value} of {count}");
            }
            node = node.Next;
        }
        if (node != null || ResumeCases.Ticks != 4 * count)
        {
            throw new InvalidOperationException($"Unexpected chain tail or cleanup count for rounds={count}");
        }
        ResumeCases.Seen = null;

        ResumeCases.Ticks = 0;
        int expectedSparse = 0;
        for (int i = 1; i < count; i++)
        {
            expectedSparse += i % 2 == 1 ? i : i - 1;
        }
        if (ResumeCases.SparseWindow(count) != expectedSparse || ResumeCases.Ticks != (count + 1) / 2)
        {
            throw new InvalidOperationException($"Sparse window mismatch for rounds={count}");
        }
        foreach (int stop in new[] { 0, 1, 2, 3, 5 })
        {
            ResumeCases.Ticks = 0;
            bool stopped = stop >= 1 && stop <= count;
            int executed = stopped ? stop : count;
            int expectedEarly = executed == 0 ? 0 : (executed - 1) * executed / 2;
            if (ResumeCases.EarlyWindow(count, stop) != expectedEarly || ResumeCases.Ticks != executed)
            {
                throw new InvalidOperationException($"Early window mismatch for rounds={count}, stop={stop}");
            }

            ResumeCases.Ticks = 0;
            int expectedFault = stopped
                ? -1 - ((stop - 1) * stop / 2)
                : (count == 0 ? 0 : (count - 1) * count / 2);
            if (ResumeCases.FaultWindow(count, stop) != expectedFault || ResumeCases.Ticks != executed)
            {
                throw new InvalidOperationException($"Fault window mismatch for rounds={count}, failAt={stop}");
            }
        }
    }

    foreach (var (rounds, failAt, expectedValue, sameAsSeen, seenValue) in new[]
    {
        (1, 1, 0, true, 0),
        (2, 2, 1, true, 1),
        (3, 2, 4, false, 1),
        (4, 3, 7, false, 3)
    })
    {
        ResumeCases.Ticks = 0;
        ResumeCases.Seen = null;
        ResumeCases.Error = null;
        Node recovered = ResumeCases.RecoverWindow(rounds, failAt);
        if (ResumeCases.Ticks != rounds || ResumeCases.Error is not InvalidOperationException ||
            ResumeCases.Seen == null || ResumeCases.Seen.Value != seenValue ||
            (failAt == 1 ? ResumeCases.Seen.Next != null : !ReferenceEquals(ResumeCases.Seen.Next, ResumeCases.Seen)) ||
            recovered.Value != expectedValue ||
            (rounds == 1 && failAt == 1 ? recovered.Next != null : !ReferenceEquals(recovered.Next, recovered)) ||
            ReferenceEquals(recovered, ResumeCases.Seen) != sameAsSeen)
        {
            throw new InvalidOperationException($"Recovered window lost last committed allocation for ({rounds}, {failAt})");
        }
    }
    ResumeCases.Seen = null;
    ResumeCases.Error = null;
}

static void CheckInstances()
{
    static void Reset()
    {
        Parcel.Observed = Parcel.LastAttempt = null;
        Parcel.Cleanups = 0;
    }

    Reset();
    if (InstanceCases.ConstructAndRead() is not { Value: 42, Next: null })
    {
        throw new InvalidOperationException("User constructor or property unwrap failed");
    }

    Reset();
    var built = InstanceCases.ConstructorFault(false);
    if (built.Meta.Kind != Stamp.Ready || built.Payload?.Value != 99 ||
        !ReferenceEquals(built.Payload, Parcel.Observed) || !ReferenceEquals(built.Payload, Parcel.LastAttempt))
    {
        throw new InvalidOperationException("Successful constructor replacement mismatch");
    }
    Reset();
    Catch<InvalidOperationException>(() => InstanceCases.ConstructorFault(true));
    if (Parcel.Observed?.Value != 21 || Parcel.LastAttempt?.Value != 99 ||
        ReferenceEquals(Parcel.Observed, Parcel.LastAttempt))
    {
        throw new InvalidOperationException("Failed constructor overwrote target or lost partial prefix");
    }

    Reset();
    Catch<InvalidOperationException>(() => InstanceCases.InstanceOrder(true, true));
    if (Parcel.Observed?.Value != 42)
    {
        throw new InvalidOperationException("Null receiver check ran before evaluating instance call arguments");
    }
    Reset();
    Catch<NullReferenceException>(() => InstanceCases.InstanceOrder(true, false));
    if (Parcel.Observed?.Value != 42)
    {
        throw new InvalidOperationException("Argument side effect lost before null receiver fault");
    }
    Reset();
    var attached = InstanceCases.InstanceOrder(false, false);
    if (!ReferenceEquals(attached.Payload, Parcel.Observed) || attached.Payload?.Value != 42)
    {
        throw new InvalidOperationException("Instance call failed to attach payload");
    }

    Reset();
    var payload = InstanceCases.SuspendedReceiver();
    if (payload?.Value != 42 || Parcel.Cleanups != 1)
    {
        throw new InvalidOperationException("Rebound receiver local corrupted saved instance call target");
    }
    if (InstanceCases.SameReceiverAndArgument(true).Payload != null ||
        InstanceCases.SameReceiverAndArgument(false).Payload != null ||
        InstanceCases.ScalarDomain(10L, 4U, 2.0, Stamp.Ready) != 46 ||
        InstanceCases.RejectCarrier(new Carrier { Tag = 42 }) != 42)
    {
        throw new InvalidOperationException("Instance alias overwrite or reference-free value evaluation mismatch");
    }
    Reset();
}

static void CheckImplicit()
{
    static void Reset()
    {
        ImplicitCases.Seen = ImplicitCases.Saved = null;
        ImplicitCases.Error = null;
        ImplicitCases.Reader = null;
    }

    foreach (var run in new Action[] { ImplicitCases.Compound, ImplicitCases.NestedRead, ImplicitCases.SummaryScalar })
    {
        Reset();
        Catch<NullReferenceException>(run);
        if (ImplicitCases.Seen != null || ImplicitCases.Saved != null)
        {
            throw new InvalidOperationException($"An operation ran past the null check in {run.Method.Name}");
        }
    }
    foreach (var run in new Action[] { ImplicitCases.Store, ImplicitCases.SummaryFault })
    {
        Reset();
        Catch<NullReferenceException>(run);
        if (ImplicitCases.Seen == null || ImplicitCases.Saved != null ||
            ImplicitCases.Seen.Value != (run == ImplicitCases.Store ? 42 : 0))
        {
            throw new InvalidOperationException($"Wrong effects before failure in {run.Method.Name}");
        }
    }
    Reset();
    Catch<NullReferenceException>(() => ImplicitCases.NestedSites(null));
    if (ImplicitCases.Seen != null || ImplicitCases.Saved != null)
    {
        throw new InvalidOperationException("First dereference must precede the RHS");
    }
    Catch<NullReferenceException>(() => ImplicitCases.NestedSites(new()));
    if (ImplicitCases.Seen == null || ImplicitCases.Saved != null)
    {
        throw new InvalidOperationException("Second dereference must follow the RHS");
    }
    Reset();
    Node chain = new() { Next = new() };
    ImplicitCases.NestedSites(chain);
    if (ImplicitCases.Seen == null || !ReferenceEquals(chain.Next.Next, ImplicitCases.Seen) ||
        !ReferenceEquals(chain, ImplicitCases.Saved))
    {
        throw new InvalidOperationException("Chained store did not reach the inner receiver");
    }
    Reset();
    Catch<InvalidOperationException>(ImplicitCases.Interrupted);
    if (ImplicitCases.Seen is not { Value: 0 })
    {
        throw new InvalidOperationException("Lost a write before an interrupted store");
    }
    Reset();
    Catch<NullReferenceException>(ImplicitCases.CapturedReceiver);
    if (ImplicitCases.Saved is not { Next: null })
    {
        throw new InvalidOperationException("Initializer did not rebind the target before the fault");
    }
    Reset();
    Catch<NullReferenceException>(() => ImplicitCases.MaybeRead(null));
    Node payload = new();
    if (ImplicitCases.Saved?.Value != 42 || !ReferenceEquals(ImplicitCases.MaybeRead(new() { Next = payload }), payload) ||
        !ReferenceEquals(ImplicitCases.Saved, payload) || ImplicitCases.MaybeRead(new()) != null || ImplicitCases.Saved != null)
    {
        throw new InvalidOperationException("Wrong local value at cleanup after field access");
    }

    Catch<NullReferenceException>(() => ImplicitCases.WeakRead(true));
    if (ImplicitCases.WeakRead(false).Next?.Value != 43)
    {
        throw new InvalidOperationException("Clearing a distinct receiver changed the first node");
    }
    foreach (bool missing in new[] { true, false })
    {
        Reset();
        var result = ImplicitCases.CaughtStore(missing);
        if (ImplicitCases.Seen?.Value != 42 || !ReferenceEquals(missing ? result : result?.Next, ImplicitCases.Seen) ||
            (missing ? ImplicitCases.Error is not NullReferenceException || !ReferenceEquals(result, ImplicitCases.Saved)
                     : ImplicitCases.Error != null || ImplicitCases.Saved != null))
        {
            throw new InvalidOperationException($"Filter observed wrong store prefix for missing={missing}");
        }
    }
    Reset();
    var observed = ImplicitCases.FilterRead();
    if (observed == null || !ReferenceEquals(observed, ImplicitCases.Seen) ||
        ImplicitCases.Error is not InvalidOperationException)
    {
        throw new InvalidOperationException("A failing filter lost its write or replaced the original exception");
    }
    Reset();
    var original = ImplicitCases.FilterCast();
    if (original.GetType() != typeof(Exception) || !ReferenceEquals(original, ImplicitCases.Error))
    {
        throw new InvalidOperationException("A failed filter cast lost the original exception");
    }
    Reset();
    var good = ImplicitCases.Cast(true);
    if (good is not InvalidOperationException || !ReferenceEquals(good, ImplicitCases.Error) ||
        ImplicitCases.CastNull() != null || ImplicitCases.NullableCast(true) != null || ImplicitCases.UnknownCast(null) != null)
    {
        throw new InvalidOperationException("A successful cast lost the object or null");
    }
    Reset();
    Catch<InvalidCastException>(() => ImplicitCases.Cast(false));
    if (ImplicitCases.Error?.GetType() != typeof(Exception))
    {
        throw new InvalidOperationException("The failed cast overwrote the old value");
    }
    Catch<InvalidCastException>(() => ImplicitCases.NullableCast(false));
    Catch<InvalidCastException>(() => ImplicitCases.UnknownCast(new()));

    Reset();
    ImplicitCases.SummarySuccess();
    if (ImplicitCases.Seen == null || !ReferenceEquals(ImplicitCases.Saved?.Next, ImplicitCases.Seen))
    {
        throw new InvalidOperationException("Missing summary store");
    }
    Reset();
    Catch<NullReferenceException>(() => ImplicitCases.SummaryRead(true));
    if (ImplicitCases.Saved != null || ImplicitCases.SummaryRead(false) is not { } loaded ||
        !ReferenceEquals(ImplicitCases.Saved, loaded) || ImplicitCases.LocalCatch() == null ||
        ImplicitCases.Error is not NullReferenceException)
    {
        throw new InvalidOperationException("Wrong summary load or local handler");
    }
    Reset();
    Catch<NullReferenceException>(ImplicitCases.SummaryCapture);
    if (ImplicitCases.Seen == null || !ReferenceEquals(ImplicitCases.Reader?.Invoke(), ImplicitCases.Seen))
    {
        throw new InvalidOperationException("Captured local did not reflect the last completed write");
    }

    Reset();
    var old = ImplicitCases.Suspended();
    if (old.Value != 42 || !ReferenceEquals(old.Next, old) || ImplicitCases.Saved?.Value != 21 ||
        ImplicitCases.Seen == null || ImplicitCases.Error is not NullReferenceException)
    {
        throw new InvalidOperationException("Lost a root in a suspended caller");
    }
    if (ImplicitCases.PendingStore().Next?.Value != 43 || ImplicitCases.PendingArgument().Next?.Value != 42 ||
        ImplicitCases.ReassignedStore().Next?.Value != 42)
    {
        throw new InvalidOperationException("Lost a pending receiver, value or argument");
    }
    foreach (bool fail in new[] { true, false })
    {
        Reset();
        if (fail)
        {
            Catch<InvalidOperationException>(() => ImplicitCases.PendingExit(true));
        }
        else
        {
            var result = ImplicitCases.PendingExit(false);
            if (result == null || ReferenceEquals(result, ImplicitCases.Saved) || ReferenceEquals(result, ImplicitCases.Seen))
            {
                throw new InvalidOperationException("A nested return replaced the pending result");
            }
        }
        if (ImplicitCases.Saved == null || ImplicitCases.Seen == null || ReferenceEquals(ImplicitCases.Saved, ImplicitCases.Seen))
        {
            throw new InvalidOperationException($"Missing nested cleanup for fail={fail}");
        }
    }
    Reset();
    Catch<InvalidOperationException>(ImplicitCases.PendingRethrow);
    if (ImplicitCases.Error?.GetType() != typeof(Exception) || ImplicitCases.Saved == null || ImplicitCases.Seen == null)
    {
        throw new InvalidOperationException("A helper changed the pending rethrow");
    }
    Reset();
    var filtered = ImplicitCases.SuspendedFilter();
    if (filtered == null || !ReferenceEquals(filtered, ImplicitCases.Saved) ||
        ImplicitCases.Error is not InvalidOperationException || ImplicitCases.Seen == null ||
        ReferenceEquals(ImplicitCases.Seen, filtered))
    {
        throw new InvalidOperationException("Lost the throwing frame while a filter executed a cleanup");
    }
    Reset();
    var recovered = ImplicitCases.SummaryFilter();
    if (recovered == null || !ReferenceEquals(recovered, ImplicitCases.Seen) ||
        ImplicitCases.Error is not NullReferenceException)
    {
        throw new InvalidOperationException("Filter failed to run before handling an implicit callee fault");
    }
}
