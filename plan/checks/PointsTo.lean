/- A single successful write in a single-threaded state, with a fixed abstraction.
   Locations can be locals, static fields or pairs (instance, field).
   A null reference contributes no pair to the concrete relation. -/
namespace PointsTo

variable {L A V B : Type}
variable {loc : L → A} {obj : V → B}
variable {concrete : L → V → Prop} {abstractHeap : A → B → Prop}

def Covers (loc : L → A) (obj : V → B) (c : L → V → Prop) (a : A → B → Prop) :=
  ∀ x v, c x v → a (loc x) (obj v)

def Write (c : L → V → Prop) (atLoc : L) (value : V → Prop) (x : L) (v : V) :=
  (x = atLoc ∧ value v) ∨ (x ≠ atLoc ∧ c x v)

def Weak (a : A → B → Prop) (targets : A → Prop) (rhs : B → Prop) (x : A) (v : B) :=
  a x v ∨ (targets x ∧ rhs v)

def Strong (a : A → B → Prop) (atLoc : A) (rhs : B → Prop) (x : A) (v : B) :=
  (x = atLoc ∧ rhs v) ∨ (x ≠ atLoc ∧ a x v)

variable {atLoc : L} {value : V → Prop} {rhs : B → Prop}

theorem weakCovers (before : Covers loc obj concrete abstractHeap)
    {targets : A → Prop} (hit : targets (loc atLoc))
    (values : ∀ v, value v → rhs (obj v)) :
    Covers loc obj (Write concrete atLoc value) (Weak abstractHeap targets rhs) := by
  intro x v h
  rcases h with ⟨rfl, newVal⟩ | ⟨_, oldVal⟩
  · exact .inr ⟨hit, values v newVal⟩
  · exact .inl (before x v oldVal)

theorem strongCovers (before : Covers loc obj concrete abstractHeap)
    (singleton : ∀ x, loc x = loc atLoc → x = atLoc)
    (values : ∀ v, value v → rhs (obj v)) :
    Covers loc obj (Write concrete atLoc value) (Strong abstractHeap (loc atLoc) rhs) := by
  intro x v h
  rcases h with ⟨rfl, newVal⟩ | ⟨different, oldVal⟩
  · exact .inl ⟨rfl, values v newVal⟩
  · exact .inr ⟨fun same => different (singleton x same), before x v oldVal⟩

-- Two concrete slots share one abstract key. Clearing the first leaves
-- the second intact, so strong update can lose an actually present edge.
theorem summaryCounterexample :
    ∃ (c : Bool → Unit → Prop) (a : Unit → Unit → Prop),
      Covers (fun _ => ()) id c a ∧
      ¬Covers (fun _ => ()) id (Write c false (fun _ => False))
        (Strong a () (fun _ => False)) := by
  refine ⟨(fun x _ => x = true), (fun _ _ => True), (fun _ _ _ => True.intro), ?_⟩
  intro after
  have edge := after true () (.inr ⟨by decide, rfl⟩)
  rcases edge with ⟨_, impossible⟩ | ⟨different, _⟩
  · exact impossible
  · exact different rfl

theorem joinCovers {other : A → B → Prop} (before : Covers loc obj concrete abstractHeap) :
    Covers loc obj concrete (fun x v => abstractHeap x v ∨ other x v) :=
  fun x v h => Or.inl (before x v h)

-- A renaming must be applied to keys and values, including summary collisions.
theorem renameCovers {A' B' : Type} (keys : A → A') (vals : B → B')
    (before : Covers loc obj concrete abstractHeap) :
    Covers (fun x => keys (loc x)) (fun v => vals (obj v)) concrete
      (fun x v => ∃ a b, keys a = x ∧ vals b = v ∧ abstractHeap a b) :=
  fun x v h => ⟨loc x, obj v, rfl, rfl, before x v h⟩

#print axioms weakCovers
#print axioms strongCovers
#print axioms summaryCounterexample
#print axioms joinCovers
#print axioms renameCovers

end PointsTo
