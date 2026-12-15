/- One first-pass search. The current exception is fixed, criteria are
   already type-matched, and evaluating a filter yields a new heap plus
   an outcome. A handler index identifies the clause selected for unwind. -/
namespace Filter

inductive Answer where
  | yes
  | no
  | raised

variable {H : Type}
abbrev Clause (H : Type) := Nat × (H → H × Answer)

def search (state : H) : List (Clause H) → H × Option Nat
  | [] => (state, none)
  | (label, predicate) :: rest =>
    let result := predicate state
    match result.2 with
    | .yes => (result.1, some label)
    | .no | .raised => search result.1 rest

theorem firstAccepted (h h' : H) (i : Nat) (f : H → H × Answer)
    (rest : List (Clause H)) (p : f h = (h', .yes)) :
    search h ((i, f) :: rest) = (h', some i) := by
  rw [search, p]

theorem thrownKeepsEffects (h h' : H) (i : Nat) (f : H → H × Answer)
    (rest : List (Clause H)) (p : f h = (h', .raised)) :
    search h ((i, f) :: rest) = search h' rest := by
  rw [search, p]

-- A conservative search can branch on unknown predicates. Both the answer
-- and the output state have to be represented by the transfer relation.
variable {A : Type}
abbrev Test (A : Type) := Nat × (A → A → Answer → Prop)

inductive May : A → List (Test A) → A → Option Nat → Prop where
  | done (a) : May a [] a none
  | hit {a b i f fs} : f a b Answer.yes → May a ((i, f) :: fs) b (some i)
  | skip {a b c i f fs j answer} : f a b answer → answer ≠ Answer.yes →
      May b fs c j → May a ((i, f) :: fs) c j

def Covers (rel : H → A → Prop) (f : Clause H) (g : Test A) :=
  f.1 = g.1 ∧ ∀ h a, rel h a → ∃ b, rel (f.2 h).1 b ∧ g.2 a b (f.2 h).2

inductive Aligned (rel : H → A → Prop) : List (Clause H) → List (Test A) → Prop where
  | nil : Aligned rel [] []
  | cons {f g fs gs} : Covers rel f g → Aligned rel fs gs → Aligned rel (f :: fs) (g :: gs)

theorem searchCovered {rel : H → A → Prop} {fs : List (Clause H)} {gs : List (Test A)}
    (casesMatch : Aligned rel fs gs) {h : H} {a : A} (before : rel h a) :
    ∃ b, rel (search h fs).1 b ∧ May a gs b (search h fs).2 := by
  induction casesMatch generalizing h a with
  | nil => exact ⟨a, before, .done a⟩
  | @cons f g fs gs cover _ ih =>
    obtain ⟨i, f⟩ := f
    obtain ⟨j, g⟩ := g
    obtain ⟨eq, step⟩ := cover
    change i = j at eq
    subst j
    obtain ⟨b, relation, possible⟩ := step h a before
    change rel (f h).1 b at relation
    change g a b (f h).2 at possible
    cases eval : f h with
    | mk h' answer =>
      rw [eval] at relation possible
      rw [search, eval]
      cases answer with
      | yes => exact ⟨b, relation, .hit possible⟩
      | no =>
        obtain ⟨c, after, path⟩ := ih relation
        exact ⟨c, after, .skip possible (by intro x; cases x) path⟩
      | raised =>
        obtain ⟨c, after, path⟩ := ih relation
        exact ⟨c, after, .skip possible (by intro x; cases x) path⟩

-- The sentinel changes in finally. Searching after cleanup chooses a
-- different handler even though both executions end with the same heap.
def sentinel : Clause Bool := (1, fun s => (s, if s then .no else .yes))

theorem earlyUnwindChangesHandler :
    (search false [sentinel]).2 ≠ (search true [sentinel]).2 := by
  intro eq
  cases eq

#print axioms firstAccepted
#print axioms thrownKeepsEffects
#print axioms searchCovered
#print axioms earlyUnwindChangesHandler
end Filter
