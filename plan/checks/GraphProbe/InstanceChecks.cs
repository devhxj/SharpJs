namespace GraphProbe;

internal static partial class Checks
{
    private static void CheckInstances(Func<string, bool, Report> probe)
    {
        static void Check(bool valid, string name)
        {
            if (!valid)
            {
                throw new InvalidOperationException("Instance or value regression in " + name);
            }
        }
        static string Via(Snapshot graph, string via) => graph.Roots.Single(r => r.Via == via).To;

        foreach (bool recent in new[] { true, false })
        {
            Report Run(string name) => probe("InstanceCases." + name, recent);

            var unwrap = Run("ConstructAndRead");
            var unwrapExit = unwrap.Normal();
            string payload = Via(unwrapExit, "return");
            string parcel = unwrapExit.Nodes.Single(n => n.StartsWith("Parcel@", StringComparison.Ordinal));
            Check(unwrap.Throws.Length == 0 && unwrapExit.Nodes.Length == 2 &&
                unwrapExit.Edges.Length == 0 && unwrapExit.Roots.Length == 1 &&
                payload.StartsWith("Node@", StringComparison.Ordinal) &&
                unwrapExit.Candidates.SequenceEqual([parcel]), "ConstructAndRead");

            var ctorFault = Run("ConstructorFault");
            var normalCtor = ctorFault.Normal();
            var failedCtor = ctorFault.Throws.Single().Graph;
            var returnCleanup = ctorFault.Cleanups.Single(c => c.Reason == "Return").Graph;
            var throwCleanup = ctorFault.Cleanups.Single(c => c.Reason == "Throw").Graph;
            string keptParcel = Via(normalCtor, "return");
            string keptPayload = Via(normalCtor, "static Parcel.Observed");
            string oldPayload = Via(failedCtor, "static Parcel.Observed");
            string attemptedPayload = Via(failedCtor, "static Parcel.LastAttempt");
            Check(keptPayload == Via(normalCtor, "static Parcel.LastAttempt") &&
                normalCtor.Edges.Contains(new Fact(keptParcel, "Parcel.Payload", keptPayload)) &&
                normalCtor.Candidates.Length == 2 &&
                oldPayload != attemptedPayload &&
                failedCtor.Roots.Any(r => r.Via == "exception" && r.To.StartsWith("InvalidOperationException@", StringComparison.Ordinal)) &&
                failedCtor.Candidates.Count(c => c.StartsWith("Parcel@", StringComparison.Ordinal)) == 2 &&
                !failedCtor.Candidates.Contains(oldPayload) && !failedCtor.Candidates.Contains(attemptedPayload) &&
                returnCleanup.Candidates.Length == 2 &&
                throwCleanup.Candidates.Single().StartsWith("Parcel@", StringComparison.Ordinal) &&
                Via(returnCleanup, "pending return") == keptParcel, "ConstructorFault");

            var order = Run("InstanceOrder");
            var argFault = order.Throws.Single(t => !t.Site.EndsWith("#null", StringComparison.Ordinal)).Graph;
            var nullFault = order.Throws.Single(t => t.Site.EndsWith("#null", StringComparison.Ordinal)).Graph;
            var attached = order.Normal();
            Check(order.Throws.Length == 2 &&
                Via(argFault, "exception").StartsWith("InvalidOperationException@", StringComparison.Ordinal) &&
                Via(argFault, "static Parcel.Observed").StartsWith("Node@", StringComparison.Ordinal) &&
                argFault.Edges.Length == 0 &&
                Via(nullFault, "exception") == "NullReferenceException@runtime" &&
                Via(nullFault, "static Parcel.Observed") == Via(attached, "static Parcel.Observed") &&
                nullFault.Edges.Length == 0 &&
                attached.Edges.SequenceEqual([new Fact(Via(attached, "return"), "Parcel.Payload", Via(attached, "static Parcel.Observed"))]),
                "InstanceOrder");

            var suspended = Run("SuspendedReceiver");
            var during = suspended.ResumeCleanups.Single().Cleanup.Graph;
            var after = suspended.Normal();
            string savedReceiver = during.Roots.Single(r => r.Via.StartsWith("suspended receiver ", StringComparison.Ordinal)).To;
            string savedArgument = during.Roots.Single(r => r.Via.StartsWith("suspended argument ", StringComparison.Ordinal)).To;
            Check(suspended.CalleeCleanups.Single().Cleanup.Graph.Roots.Length == 4 &&
                during.Roots.Length == 3 && savedReceiver != savedArgument && during.Candidates.Length == 0 &&
                Via(during, "pending return") == Via(after, "return") &&
                after.Edges.SequenceEqual([new Fact(savedReceiver, "Parcel.Payload", Via(after, "return"))]) &&
                after.Candidates.ToHashSet().SetEquals([savedReceiver, savedArgument]), "SuspendedReceiver");

            var same = Run("SameReceiverAndArgument");
            var sameExit = same.Normal();
            Check(same.Calls == new CallStats(2, 3, 0) && sameExit.Nodes.Length == 3 &&
                sameExit.Roots.Length == 2 && sameExit.Edges.Length == 0 &&
                sameExit.Candidates.Single().Contains(">InstanceCases.cs:", StringComparison.Ordinal),
                "SameReceiverAndArgument");

            var scalar = Run("ScalarDomain");
            var scalarExit = scalar.Normal();
            Check(scalar.Throws.Length == 0 && scalarExit.Roots.Length == 0 &&
                scalarExit.Nodes.Length == 1 && scalarExit.Candidates.SequenceEqual(scalarExit.Nodes),
                "ScalarDomain");
        }
        Console.WriteLine("Instance PASS: reference-free structs, constructors, partial ctor faults, properties, receiver order and alias refinement");
    }
}
