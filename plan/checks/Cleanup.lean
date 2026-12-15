import HeapCut

/- P includes the pending continuation. Pass p q s means that a transition
   from p to q may deliver the entry value of slot s unchanged. This includes
   an exceptional edge before the assignment in x = F() completes. -/
namespace Cleanup
open HeapCut

variable {P S V A : Type} {use : P → S → Prop} {pass : P → P → S → Prop}

inductive Needed (use : P → S → Prop) (pass : P → P → S → Prop) : P → S → Prop where
  | read {p s} : use p s → Needed use pass p s
  | step {p q s} : pass p q s → Needed use pass q s → Needed use pass p s

def Closed (use : P → S → Prop) (pass : P → P → S → Prop) (live : P → S → Prop) :=
  (∀ p s, use p s → live p s) ∧
  (∀ p q s, pass p q s → live q s → live p s)

-- Any solution of the backward inclusions covers all finite paths to a read.
theorem liveLeast (use : P → S → Prop) (pass : P → P → S → Prop) :
    Closed use pass (Needed use pass) ∧
    ∀ live, Closed use pass live → ∀ p s, Needed use pass p s → live p s := by
  refine ⟨⟨fun _ _ h => .read h, fun _ _ _ edge h => .step edge h⟩, ?_⟩
  intro live closed p s h
  induction h with
  | read r => exact closed.1 _ _ r
  | step e _ ih => exact closed.2 _ _ _ e ih

-- An assignment kills the old value on its normal edge only. A solver
-- that kills it on both edges satisfies the wrong system of inclusions.
theorem missingFailure :
    ∃ (use : Bool → Unit → Prop) (live : Bool → Unit → Prop),
      Closed use (fun _ _ _ => False) live ∧
      Needed use (fun p q _ => p = false ∧ q = true) false () ∧ ¬live false () := by
  refine ⟨(fun p _ => p = true), (fun p _ => p = true),
    ⟨fun _ _ h => h, fun _ _ _ h _ => False.elim h⟩, ?_, by decide⟩
  exact .step (q := true) ⟨rfl, rfl⟩ (.read rfl)

-- Pinned roots include statics, the pending return or exception, and
-- external roots. They need no future local read to remain protected.
def Root (p : P) (use : P → S → Prop) (pass : P → P → S → Prop)
    (points : S → V → Prop) (pinned : V → Prop) (v : V) :=
  pinned v ∨ ∃ s, Needed use pass p s ∧ points s v

theorem cleanupCut {p : P} {live : P → S → Prop} {points : S → V → Prop}
    {pinned : V → Prop} {edge : V → V → Prop} {arc : A → A → Prop}
    {entry selected : A → Prop} (classify : V → A)
    (closed : Closed use pass live)
    (fixedRoots : ∀ x, pinned x → entry (classify x))
    (locals : ∀ s x, live p s → points s x → entry (classify x))
    (edges : ∀ x y, edge x y → arc (classify x) (classify y))
    (cut : Cut arc entry selected) :
    Cut edge (Root p use pass points pinned) (fun x => selected (classify x)) := by
  apply concreteCut classify _ edges cut
  intro x root
  rcases root with pinnedRoot | ⟨s, needed, pointsTo⟩
  · exact fixedRoots x pinnedRoot
  · exact locals s x ((liveLeast use pass).2 live closed p s needed) pointsTo

-- A return has saved false. The local now refers to true. There are no
-- heap edges and no later local reads. Forgetting the saved root is unsafe.
theorem lostReturn :
    ∃ (edge : Bool → Bool → Prop) (batch : Bool → Prop),
      Cut edge (fun v => v = true) batch ∧
      ¬Cut edge (fun v => v = true ∨ v = false) batch := by
  refine ⟨(fun _ _ => False), (fun v => v = false), ⟨?_, ?_⟩, ?_⟩
  · intro x eq
    subst x
    decide
  · exact fun _ _ impossible _ => False.elim impossible
  · exact fun cut => cut.1 false (Or.inr rfl) rfl

-- A trace lists completed cleanups from inner to outer. None means normal
-- completion, some e means the cleanup raised e. No filters or catches.
inductive Pending (V : Type) where
  | next
  | returning (value : V)
  | throwing (error : V)

def resume (p : Pending V) : Option V → Pending V
  | none => p
  | some error => .throwing error

theorem normalCleanup (p : Pending V) (count : Nat) :
    (List.replicate count none).foldl resume p = p := by
  induction count with
  | zero => rfl
  | succ _ ih => exact ih

theorem replacement (p : Pending V) (steps : List (Option V)) (e : V) :
    (steps ++ [some e]).foldl resume p = .throwing e := by
  induction steps generalizing p with
  | nil => rfl
  | cons first _ ih => exact ih (resume p first)

#print axioms liveLeast
#print axioms missingFailure
#print axioms cleanupCut
#print axioms lostReturn
#print axioms normalCleanup
#print axioms replacement
end Cleanup
