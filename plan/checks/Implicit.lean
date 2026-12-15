import Rethrow

/- References use a may-set of non-null identities and a must fact.
   These lemmas concern one value or one completed expression prefix. -/
namespace Implicit
open HeapCut Rethrow

variable {V A H E F S : Type}

theorem joinCovered {classify : V → A} {p q : A → Prop} {n m : Prop} {x : Option V}
    (h : covers classify p n x ∨ covers classify q m x) :
    covers classify (fun a => p a ∨ q a) (n ∧ m) x := by
  cases x with
  | some _ => exact h
  | none =>
    intro both
    exact h.elim (fun left => left both.1) (fun right => right both.2)

-- Null succeeds with no target. A failed checked cast retains the source
-- identity only on the incompatible branch, before exception dispatch.
inductive Conversion (V : Type) where
  | ok (value : Option V)
  | failed (source : V)

def convert (accepts : V → Bool) : Option V → Conversion V
  | none => .ok none
  | some v => if accepts v then .ok (some v) else .failed v

def represented (classify : V → A) (p : A → Prop) (n : Prop)
    (test : A → Bool) : Conversion V → Prop
  | .ok v => covers classify (fun a => p a ∧ test a = true) n v
  | .failed v => p (classify v) ∧ test (classify v) = false

theorem castCovered {classify : V → A} {p : A → Prop} {n : Prop}
    {test : A → Bool} {accepts : V → Bool} {x : Option V}
    (types : ∀ v, test (classify v) = accepts v) (h : covers classify p n x) :
    represented classify p n test (convert accepts x) := by
  cases x with
  | none => exact h
  | some v =>
    change represented _ _ _ _ (if accepts v then .ok (some v) else .failed v)
    cases accepted : accepts v with
    | true => exact ⟨h, (types v).trans accepted⟩
    | false => exact ⟨h, (types v).trans accepted⟩

-- H records the effects completed when the RHS returns or throws.
-- The receiver is already saved. The write function is called only on
-- normal completion with a non-null receiver.
inductive Outcome (H E : Type) where
  | done (state : H)
  | raised (state : H) (error : E)

def store (write : V → H → H) (nullFault : E) (receiver : Option V) :
    Outcome H E → Outcome H E
  | .raised state e => .raised state e
  | .done state =>
    match receiver with
    | none => .raised state nullFault
    | some v => .done (write v state)

def compound (write : V → H → H) (nullFault : E) (receiver : Option V)
    (before : H) (rhs : H → Outcome H E) : Outcome H E :=
  match receiver with
  | none => .raised before nullFault
  | some v => store write nullFault (some v) (rhs before)

theorem receiverCovered {classify : V → A} {p : A → Prop} {n : Prop} {x : Option V}
    (write : V → H → H) (fault : E) (after : H) (h : covers classify p n x) :
    let result := store write fault x (.done after)
    (¬n ∧ result = .raised after fault) ∨
      ∃ v, p (classify v) ∧ result = .done (write v after) := by
  cases x with
  | none => exact Or.inl ⟨h, rfl⟩
  | some v => exact Or.inr ⟨v, h, rfl⟩

theorem rhsFailure (write : V → H → H) (fault e : E) (x : Option V) (after : H) :
    store write fault x (.raised after e) = .raised after e := rfl

theorem orderMatters (write : V → H → H) (fault : E) (before after : H)
    (changed : after ≠ before) :
    store write fault none (.done after) ≠
      compound write fault none before (fun _ => .done after) := by
  intro same
  exact changed (Outcome.raised.inj same).1

-- Each paused frame can retain locals, operands, saved returns, pending
-- exceptions and originals for rethrow. The current roots are independent.
def roots (current : V → Prop) (paused : F → Prop) (needed : F → S → Prop)
    (points : F → S → V → Prop) (v : V) : Prop :=
  current v ∨ ∃ f s, paused f ∧ needed f s ∧ points f s v

theorem stackCut {classify : V → A} {current : V → Prop} {paused : F → Prop}
    {needed keptSlots : F → S → Prop} {points : F → S → V → Prop}
    {edge : V → V → Prop} {arc : A → A → Prop} {entry selected : A → Prop}
    (active : ∀ v, current v → entry (classify v))
    (kept : ∀ f s, paused f → needed f s → keptSlots f s)
    (saved : ∀ f s v, paused f → keptSlots f s → points f s v → entry (classify v))
    (edges : ∀ v w, edge v w → arc (classify v) (classify w))
    (cut : Cut arc entry selected) :
    Cut edge (roots current paused needed points) (fun v => selected (classify v)) := by
  apply concreteCut classify _ edges cut
  intro v h
  rcases h with here | ⟨f, s, frame, later, value⟩
  · exact active v here
  · exact saved f s v frame (kept f s frame later) value

-- false is a caller's self-cycle, true is the callee's sole root.
theorem lostCaller :
    let edge := fun x y : Bool => x = false ∧ y = false
    let current := fun x : Bool => x = true
    let batch := fun x : Bool => x = false
    Cut edge current batch ∧
      ¬Cut edge (roots current (fun _ : Unit => True) (fun _ _ => True)
        (fun _ (_ : Unit) v => v = false)) batch := by
  refine ⟨⟨?_, fun _ _ e _ => e.1⟩, ?_⟩
  · intro x eq
    change x = true at eq
    subst x
    decide
  · intro cut
    exact cut.1 false (Or.inr ⟨(), (), True.intro, True.intro, rfl⟩) rfl

#print axioms joinCovered
#print axioms castCovered
#print axioms receiverCovered
#print axioms rhsFailure
#print axioms orderMatters
#print axioms stackCut
#print axioms lostCaller
end Implicit
