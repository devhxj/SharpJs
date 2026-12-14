/- One snapshot. V ranges over allocated identities. The graph omits null slots. -/
namespace HeapCut

variable {V : Type} {edge : V → V → Prop} {root batch : V → Prop}

inductive Reach (edge : V → V → Prop) (root : V → Prop) : V → Prop where
  | start {x} : root x → Reach edge root x
  | step {x y} : Reach edge root x → edge x y → Reach edge root y

def Cut (edge : V → V → Prop) (root batch : V → Prop) : Prop :=
  (∀ x, root x → ¬batch x) ∧ (∀ x y, edge x y → batch y → batch x)

theorem cutSafe (h : Cut edge root batch) {v : V} (path : Reach edge root v) :
    ¬batch v := by
  induction path with
  | start r => exact h.1 _ r
  | step _ e ih => exact fun b => ih (h.2 _ _ e b)

def Dead (edge : V → V → Prop) (root : V → Prop) (v : V) :=
  ¬Reach edge root v

-- Dead is a fixed point of the predecessor condition.
theorem deadFixed (v : V) :
    Dead edge root v ↔ (¬root v ∧ ∀ u, edge u v → Dead edge root u) := by
  constructor
  · intro d
    exact ⟨fun r => d (.start r), fun _ e p => d (.step p e)⟩
  · intro h p
    cases p with
    | start r => exact h.1 r
    | step q e => exact h.2 _ e q

-- This fixed point contains every admissible batch, including cyclic ones.
theorem greatest (edge : V → V → Prop) (root : V → Prop) :
    Cut edge root (Dead edge root) ∧
    ∀ b, Cut edge root b → ∀ v, b v → Dead edge root v :=
  ⟨⟨fun _ r d => d (.start r), fun _ _ e d p => d (.step p e)⟩,
   fun _ h _ b p => cutSafe h p b⟩

-- Restrict both endpoints of every edge to retained objects.
def kept (edge : V → V → Prop) (batch : V → Prop) (x y : V) :=
  ¬batch x ∧ edge x y ∧ ¬batch y

-- Even an unreachable object that remains allocated keeps all its outgoing edges.
theorem retainedEdges (h : Cut edge root batch) {x y : V} (keep : ¬batch x) :
    kept edge batch x y ↔ edge x y :=
  ⟨fun e => e.2.1, fun e => ⟨keep, e, fun b => keep (h.2 _ _ e b)⟩⟩

theorem reachAfterDelete (h : Cut edge root batch) (v : V) :
    Reach (kept edge batch) root v ↔ Reach edge root v := by
  constructor
  · intro path
    induction path with
    | start r => exact .start r
    | step _ e ih => exact .step ih e.2.1
  · intro path
    induction path with
    | start r => exact .start r
    | step p e ih => exact .step ih ⟨cutSafe h p, e, cutSafe h (.step p e)⟩

-- An abstract node may represent many concrete objects. Release its full preimage.
theorem concreteCut {A : Type} (classify : V → A)
    {arc : A → A → Prop} {entry selected : A → Prop}
    (roots : ∀ x, root x → entry (classify x))
    (edges : ∀ x y, edge x y → arc (classify x) (classify y))
    (h : Cut arc entry selected) :
    Cut edge root (fun x => selected (classify x)) :=
  ⟨fun x r => h.1 _ (roots x r),
   fun x y e => h.2 _ _ (edges x y e)⟩

#print axioms cutSafe
#print axioms deadFixed
#print axioms greatest
#print axioms retainedEdges
#print axioms reachAfterDelete
#print axioms concreteCut

end HeapCut
