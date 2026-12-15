import Cleanup
import Filter

/- A slot key includes the call context. At one catch entry the original
   exception is saved independently of the local initialized by the filter. -/
namespace Rethrow
open HeapCut Cleanup

variable {V A K T H B P : Type}

inductive Slot (K : Type) where
  | original (key : K)
  | variable (key : K)
  | pending (frame : K)
  deriving DecidableEq

abbrev Store (K V : Type) := Slot K → Option V

variable [DecidableEq K]

def write (s : Store K V) (key : Slot K) (value : Option V) : Store K V :=
  fun x => if x = key then value else s x

-- A finite trace of local assignments, pending searches and nested handlers.
-- Re-entering the same catch starts a new trace, with a new saved value.
def applyWrites (s : Store K V) (edits : List (Slot K × Option V)) : Store K V :=
  edits.foldl (fun h e => write h e.1 e.2) s

theorem originalSurvives (s : Store K V) (k : K) (edits : List (Slot K × Option V))
    (separate : ∀ e ∈ edits, e.1 ≠ .original k) :
    applyWrites s edits (.original k) = s (.original k) := by
  induction edits generalizing s with
  | nil => rfl
  | cons e es ih =>
    have head := separate e (List.mem_cons_self ..)
    have tail := ih (write s e.1 e.2) (fun u h => separate u (List.mem_cons_of_mem e h))
    exact tail.trans (if_neg (Ne.symm head))

theorem localCanDiffer (s : Store K V) (k : K) (e d : V) (different : e ≠ d) :
    let t := write (write s (.original k) (some e)) (.variable k) (some d)
    t (.original k) ≠ t (.variable k) := by
  intro t eq
  have original : t (.original k) = some e := by
    exact (if_neg (by intro same; cases same)).trans (if_pos rfl)
  have rebound : t (.variable k) = some d := if_pos rfl
  exact different (Option.some.inj (original.symm.trans (eq.trans rebound)))

-- When the saved exception still feeds a rethrow, a valid abstract cut
-- cannot contain its node, including at intermediate cleanup entries.
theorem liveOriginal {use : P → Slot K → Prop} {pass : P → P → Slot K → Prop}
    {live : P → Slot K → Prop} {p : P} {k : K} {s : Store K V} {e : V}
    {classify : V → A} {arc : A → A → Prop} {root batch : A → Prop}
    (path : Needed use pass p (.original k)) (closed : Closed use pass live)
    (saved : s (.original k) = some e)
    (roots : ∀ x v, live p x → s x = some v → root (classify v))
    (cut : Cut arc root batch) : ¬batch (classify e) :=
  cut.1 _ (roots _ _ ((liveLeast use pass).2 live closed p _ path) saved)

-- Each possible exception is dispatched by its own dynamic type. Candidate
-- lists already include the suspended callers and exclude the current catch.
theorem dispatchCovered {classify : V → A} {actual : V → T} {tag : A → T}
    {objects : A → Prop} {e : V} (present : objects (classify e))
    (types : ∀ x, tag (classify x) = actual x)
    {clauses : T → List (Filter.Clause H)} {tests : T → List (Filter.Test B)}
    {rel : H → B → Prop} (ordered : ∀ t, Filter.Aligned rel (clauses t) (tests t))
    {h : H} {b : B} (before : rel h b) :
    ∃ a c, objects a ∧ a = classify e ∧
      rel (Filter.search h (clauses (actual e))).1 c ∧
      Filter.May b (tests (tag a)) c (Filter.search h (clauses (actual e))).2 := by
  obtain ⟨c, after, path⟩ := Filter.searchCovered (ordered (actual e)) before
  exact ⟨classify e, c, present, rfl, after, (types e).symm ▸ path⟩

-- A null throw has no points-to edge. It produces a runtime exception.
def covers (classify : V → A) (objects : A → Prop) (nonNull : Prop) : Option V → Prop
  | some v => objects (classify v)
  | none => ¬nonNull

-- Split on the value just read. The key names one location, and no
-- intervening write occurs before entering this branch of the search.
theorem narrowCovered {classify : V → A} {s : Store K V}
    {points : Slot K → A → Prop} {nonNull : Slot K → Prop}
    (before : ∀ x, covers classify (points x) (nonNull x) (s x))
    (source : Slot K) (x : Slot K) :
    covers classify
      (if x = source then (fun a => (s source).map classify = some a) else points x)
      (if x = source then s source ≠ none else nonNull x) (s x) := by
  by_cases same : x = source
  · subst x
    rw [if_pos rfl, if_pos rfl]
    cases s source with
    | none => exact fun impossible => impossible rfl
    | some _ => rfl
  · rw [if_neg same, if_neg same]
    exact before x

-- An 'as' conversion filters identities. It retains a non-null guarantee
-- only if the input had one and all its possible objects are compatible.
theorem asCovered {classify : V → A} {objects : A → Prop} {nonNull : Prop}
    {value : Option V} {accepts : V → Bool} {matchesType : A → Bool}
    (exactType : ∀ v, matchesType (classify v) = accepts v)
    (before : covers classify objects nonNull value) :
    covers classify (fun a => objects a ∧ matchesType a = true)
      (nonNull ∧ ∀ a, objects a → matchesType a = true)
      (value.bind fun v => if accepts v then some v else none) := by
  cases value with
  | none => exact fun h => before h.1
  | some v =>
    change objects (classify v) at before
    change covers _ _ _ (if accepts v then some v else none)
    cases test : accepts v with
    | true => exact ⟨before, (exactType v).trans test⟩
    | false =>
      intro h
      have contradiction := ((exactType v).trans test).symm.trans (h.2 _ before)
      cases contradiction

theorem nullableCovered {classify : V → A} {objects : A → Prop} {nonNull : Prop}
    {value : Option V} (runtime : V) (before : covers classify objects nonNull value) :
    let result := classify (value.getD runtime)
    objects result ∨ (¬nonNull ∧ result = classify runtime) := by
  cases value with
  | some _ => exact Or.inl before
  | none => exact Or.inr ⟨before, rfl⟩

theorem nonemptyInsufficient :
    ∃ objects : Bool → Prop, covers id objects False (some true) ∧
      covers id objects False none ∧ ¬objects (Option.getD none false) :=
  ⟨(fun x => x = true), rfl, fun h => h, by decide⟩

#print axioms originalSurvives
#print axioms localCanDiffer
#print axioms liveOriginal
#print axioms dispatchCovered
#print axioms narrowCovered
#print axioms asCovered
#print axioms nullableCovered
#print axioms nonemptyInsufficient
end Rethrow
