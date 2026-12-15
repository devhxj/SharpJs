import PointsTo

/- One normally completing, single-threaded segment. The classification and
   set of allocated objects are fixed for this segment. A read may copy a field
   to a temporary, a store may copy a temporary to a field. The concrete trace
   fixes the actual slot on each step, the analysis supplies its possible keys. -/
namespace CallSummary
open PointsTo

variable {L A V B : Type} {loc : L → A} {obj : V → B}
variable {c : L → V → Prop} {a : A → B → Prop}

inductive Target (A : Type) where
  | one (key : A)
  | many (keys : A → Prop)

def Valid (loc : L → A) (dst : L) : Target A → Prop
  | .one k => k = loc dst ∧ ∀ x, loc x = loc dst → x = dst
  | .many keys => keys (loc dst)

def Update (a : A → B → Prop) (rhs : B → Prop) : Target A → A → B → Prop
  | .one k => Strong a k rhs
  | .many keys => Weak a keys rhs

theorem updateCovers {dst : L} {target : Target A} {value : V → Prop} {rhs : B → Prop}
    (before : Covers loc obj c a) (valid : Valid loc dst target)
    (values : ∀ v, value v → rhs (obj v)) :
    Covers loc obj (Write c dst value) (Update a rhs target) := by
  cases target with
  | one k =>
    obtain ⟨eq, unique⟩ := valid
    subst k
    exact strongCovers before unique values
  | many keys => exact weakCovers before valid values

structure Copy (L A : Type) where
  src : L
  sources : A → Prop
  dst : L
  target : Target A

def Bound (loc : L → A) (op : Copy L A) :=
  op.sources (loc op.src) ∧ Valid loc op.dst op.target

def Run (c : L → V → Prop) (op : Copy L A) :=
  Write c op.dst (c op.src)

def Replay (a : A → B → Prop) (op : Copy L A) :=
  Update a (fun b => ∃ key, op.sources key ∧ a key b) op.target

-- Bindings may vary between steps. Each load sees all preceding writes.
theorem replayCovers (steps : List (Copy L A)) (before : Covers loc obj c a)
    (bindings : ∀ op, op ∈ steps → Bound loc op) :
    Covers loc obj (steps.foldl Run c) (steps.foldl Replay a) := by
  induction steps generalizing c a with
  | nil => exact before
  | cons op tail ih =>
    obtain ⟨reads, writes⟩ := bindings op (.head _)
    have step : Covers loc obj (Run c op) (Replay a op) :=
      updateCovers before writes (fun v h => ⟨loc op.src, reads, before op.src v h⟩)
    exact ih step (fun next h => bindings next (.tail _ h))

-- Two reads of the same caller variable in an unchanged environment.
theorem sameSource {P X O : Type} (binding : P → X) (env : X → O) (field : O → L)
    {p q : P} (same : binding p = binding q) :
    field (env (binding p)) = field (env (binding q)) :=
  congrArg (fun x => field (env x)) same

-- Both writes complete, no observation intervenes, and the last RHS is fixed.
-- Even a weak final update suffices. Edges in other slots are never dropped.
theorem overwriteCovers {first last : V → Prop} {x y : L}
    {target : Target A} {rhs : B → Prop}
    (before : Covers loc obj c a) (same : x = y) (valid : Valid loc y target)
    (values : ∀ v, last v → rhs (obj v)) :
    Covers loc obj (Write (Write c x first) y last) (Update a rhs target) := by
  subst x
  intro z v edge
  apply updateCovers before valid values z v
  rcases edge with newVal | ⟨different, old⟩
  · exact .inl newVal
  · rcases old with ⟨eq, _⟩ | ⟨_, kept⟩
    · exact False.elim (different eq)
    · exact .inr ⟨different, kept⟩

-- Two distinct receivers have exactly the same abstract key. Skipping
-- the first store loses a real edge even if the last update is weak.
theorem equalKeysInsufficient :
    ∃ (k : Bool → Unit) (x y : Bool) (empty : Bool → Unit → Prop) (a : Unit → Unit → Prop),
      k x = k y ∧ Covers k id empty a ∧
      ¬Covers k id (Write (Write empty x (fun _ => True)) y (fun _ => False))
        (Weak a (fun _ => True) (fun _ => False)) := by
  refine ⟨(fun _ => ()), false, true, (fun _ _ => False), (fun _ _ => False),
    rfl, (fun _ _ h => h), ?_⟩
  intro after
  have edge := after false () (.inr ⟨by decide, .inl ⟨rfl, True.intro⟩⟩)
  exact edge.elim id And.right

theorem orderMatters (c : L → V → Prop) (x : L) (v : V) :
    Write (Write c x (fun _ => False)) x (fun _ => True) x v ∧
    ¬Write (Write c x (fun _ => True)) x (fun _ => False) x v :=
  ⟨.inl ⟨rfl, True.intro⟩, fun h => h.elim And.right (fun prev => prev.left rfl)⟩

#print axioms updateCovers
#print axioms replayCovers
#print axioms sameSource
#print axioms overwriteCovers
#print axioms equalKeysInsufficient
#print axioms orderMatters

end CallSummary
