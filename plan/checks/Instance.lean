import Implicit
import CallSummary

/- Reference-free value writes, instance invocation evaluation order,
   partial constructor faults, and receiver-parameter alias overwrites. -/
namespace Instance
open HeapCut PointsTo Implicit

variable {L A V B H E : Type}

-- Writing a reference-free value introduces no concrete object reference,
-- so the existing abstract points-to relation remains a sound cover.
theorem scalarWritePreserves {loc : L → A} {obj : V → B}
    {c : L → V → Prop} {a : A → B → Prop} {dst : L}
    (before : Covers loc obj c a) :
    Covers loc obj (Write c dst (fun _ => False)) a := by
  intro x v h
  rcases h with ⟨_, impossible⟩ | ⟨_, oldVal⟩
  · exact False.elim impossible
  · exact before x v oldVal

-- Treating a struct that carries an object reference as reference-free
-- drops a live root and lets an unsafe deletion pass the cut check.
theorem carrierStructUnsafe :
    let edge := fun _ _ : Bool => False
    let classRoots := fun v : Bool => v = true
    let structRefs := fun v : Bool => v = false
    let batch := fun v : Bool => v = false
    Cut edge classRoots batch ∧
      ¬Cut edge (fun v => classRoots v ∨ structRefs v) batch := by
  refine ⟨⟨?_, fun _ _ h _ => False.elim h⟩, ?_⟩
  · intro x eq
    change x = true at eq
    subst x
    decide
  · exact fun cut => cut.1 false (Or.inr rfl) rfl

-- C# evaluates the receiver and arguments before checking for a null receiver.
def invoke (body : V → H → Outcome H E) (nullFault : E) (receiver : Option V) :
    Outcome H E → Outcome H E
  | .raised state err => .raised state err
  | .done state =>
    match receiver with
    | none => .raised state nullFault
    | some self => body self state

theorem argFaultWins (body : V → H → Outcome H E) (nullFault err : E)
    (receiver : Option V) (after : H) :
    invoke body nullFault receiver (.raised after err) = .raised after err := rfl

theorem nullReceiverKeepsArgEffects (body : V → H → Outcome H E) (nullFault : E)
    (before after : H) (changed : after ≠ before) :
    invoke body nullFault none (.done after) ≠ .raised before nullFault := by
  intro same
  exact changed (Outcome.raised.inj same).1

-- A constructor that throws after mutating fields of `this` never delivers `this`
-- to the caller; outgoing edges from `fresh` to escaping objects still allow `{fresh}`.
theorem abortedInstanceCut {edge : V → V → Prop} {root : V → Prop} (fresh : V)
    (unrooted : ¬root fresh) (noIncoming : ∀ u, edge u fresh → u = fresh) :
    Cut edge root (fun v => v = fresh) := by
  refine ⟨?_, ?_⟩
  · intro x isRoot eq
    rw [eq] at isRoot
    exact unrooted isRoot
  · intro x y e eq
    rw [eq] at e
    exact noIncoming x e

-- Passing the same caller variable as both `this` and an argument proves both
-- member writes hit the same concrete slot, justifying adjacent overwrite pruning.
theorem sameReceiverOverwrite {X : Type} {loc : L → A} {obj : V → B}
    {c : L → V → Prop} {a : A → B → Prop}
    {first last : V → Prop} {target : CallSummary.Target A} {rhs : B → Prop}
    (env : X → V) (member : V → L) {selfVar argVar : X}
    (before : Covers loc obj c a) (same : selfVar = argVar)
    (valid : CallSummary.Valid loc (member (env argVar)) target)
    (values : ∀ v, last v → rhs (obj v)) :
    Covers loc obj
      (Write (Write c (member (env selfVar)) first) (member (env argVar)) last)
      (CallSummary.Update a rhs target) :=
  CallSummary.overwriteCovers before (congrArg (fun x => member (env x)) same) valid values

#print axioms scalarWritePreserves
#print axioms carrierStructUnsafe
#print axioms argFaultWins
#print axioms nullReceiverKeepsArgEffects
#print axioms abortedInstanceCut
#print axioms sameReceiverOverwrite
end Instance
