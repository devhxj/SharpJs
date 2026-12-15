import Implicit

/- Flow points include the continuation. A slot includes its frame.
   Concrete and abstract points can differ, e.g. when loop visits are joined. -/
namespace Resume
open HeapCut Cleanup

variable {C P F S V A : Type}

theorem readsCovered {read : C → S → Prop} {pass : C → C → S → Prop}
    {use live : P → S → Prop} {keep : P → P → S → Prop} {c : C} {s : S}
    (point : C → P)
    (reads : ∀ x t, read x t → use (point x) t)
    (edges : ∀ x y t, pass x y t → keep (point x) (point y) t)
    (closed : Closed use keep live) (path : Needed read pass c s) : live (point c) s := by
  induction path with
  | read h => exact closed.1 _ _ (reads _ _ h)
  | step e _ ih => exact closed.2 _ _ _ (edges _ _ _ e) ih

-- Only writes complete on both paths kill the incoming value at a join.
theorem intersectWrites {normal failure : S → Prop} (s : S)
    (preserved : ¬normal s ∨ ¬failure s) : ¬(normal s ∧ failure s) :=
  fun h => preserved.elim (fun n => n h.1) (fun f => f h.2)

-- A load can occur in a different frame, on a later iteration or in a filter.
-- Pinned slots (pending results, exceptions) need no load to justify retention.
theorem resumeCut {read : C → F × S → Prop} {pass : C → C → F × S → Prop}
    {use live : P → F × S → Prop} {keep : P → P → F × S → Prop}
    {current : V → Prop} {paused : F → Prop} {pinned registered : F → S → Prop}
    {points : F → S → V → Prop} {edge : V → V → Prop} {arc : A → A → Prop}
    {entry selected : A → Prop} (classify : V → A) (point : C → P) (c : C)
    (reads : ∀ x t, read x t → use (point x) t)
    (steps : ∀ x y t, pass x y t → keep (point x) (point y) t)
    (closed : Closed use keep live)
    (active : ∀ v, current v → entry (classify v))
    (recorded : ∀ f s v, paused f → points f s v → registered f s)
    (saved : ∀ f s v, paused f →
      (pinned f s ∨ registered f s ∧ live (point c) (f,s)) →
      points f s v → entry (classify v))
    (edges : ∀ v w, edge v w → arc (classify v) (classify w))
    (cut : Cut arc entry selected) :
    Cut edge (Implicit.roots current paused
      (fun f s => pinned f s ∨ Needed read pass c (f,s)) points)
      (fun v => selected (classify v)) := by
  apply Implicit.stackCut (keptSlots := fun f s => pinned f s ∨ live (point c) (f,s))
    active _ _ edges cut
  · intro f s _ h
    exact h.elim Or.inl (fun path => Or.inr (readsCovered point reads steps closed path))
  · intro f s v frame h value
    apply saved f s v frame _ value
    exact h.elim Or.inl (fun l => Or.inr ⟨recorded f s v frame value, l⟩)

-- false = loop header (reads counter), true = cleanup just before back edge.
theorem missingBackEdge :
    let read := fun p (_ : Unit) => p = false
    let edges := fun p q (_ : Unit) => p = false ∧ q = true
    Closed read edges read ∧
      Needed read (fun p q s => edges p q s ∨ (p = true ∧ q = false)) true () ∧
      ¬read true () := by
  refine ⟨⟨fun _ _ h => h, fun _ _ _ h _ => h.1⟩, ?_, by decide⟩
  exact .step (q := false) (.inr ⟨rfl, rfl⟩) (.read rfl)

-- A rebound local points to true. Only the saved receiver points to false.
theorem missingReceiver :
    let points := fun s v : Bool => s = v
    let roots := fun v => ∃ s, s = true ∧ points s v
    let batch := fun v => v = false
    Cut (fun _ _ => False) roots batch ∧
      ¬Cut (fun _ _ => False) (fun v => roots v ∨ points false v) batch := by
  refine ⟨⟨?_, fun _ _ h _ => False.elim h⟩, ?_⟩
  · rintro v ⟨s, rfl, eq⟩
    change true = v at eq
    subst v
    decide
  · exact fun cut => cut.1 false (Or.inr rfl) rfl

-- Each round allocates one self-cycle. Age 0 is newest. Aside from the
-- separately retained seed objects, only ages below width can be read.
theorem windowCut (width : Nat) {edge root : Nat → Prop} (bounded : ∀ n, root n → n < width) :
    Cut (fun x y => edge x ∧ x = y) root (fun n => width ≤ n) :=
  ⟨fun x r => Nat.not_le_of_gt (bounded x r), fun _ _ e old => e.2.symm ▸ old⟩

-- Newest first, one concrete ID per allocation. At cleanup retain exactly
-- the prefix of the most recent width IDs. Older IDs must be freed together.
def retained (width : Nat) : Nat → List Nat
  | 0 => []
  | n+1 => List.take width ((n+1) :: retained width n)

theorem prefixBound (width : Nat) (xs : List Nat) : (xs.take width).length ≤ width := by
  induction width generalizing xs with
  | zero => exact Nat.le_refl 0
  | succ k ih =>
    cases xs with
    | nil => exact Nat.zero_le _
    | cons _ tail => exact Nat.succ_le_succ (ih tail)

theorem peakBound (width seeds rounds bytes : Nat) :
    bytes * (seeds + (retained width rounds).length + 1) ≤ bytes * (seeds + width + 1) := by
  apply Nat.mul_le_mul_left
  apply Nat.succ_le_succ
  apply Nat.add_le_add_left
  cases rounds with
  | zero => exact Nat.zero_le _
  | succ n => exact prefixBound width ((n+1) :: retained width n)

-- A window of two keeps precisely the current and preceding round once
-- both exist. The next allocation can then retire the earlier of the two.
theorem pairWindow (n : Nat) : retained 2 (n+2) = [n+2, n+1] := by
  cases n <;> rfl

-- During the (n+3)-rd cleanup exactly one outstanding ID is at least two
-- rounds old. This identifies the complete batch, even after many rotations.
theorem pairBatch (n id : Nat) (present : id ∈ (n+3) :: retained 2 (n+2)) :
    id + 2 ≤ n + 3 ↔ id = n + 1 := by
  constructor
  · intro old
    rw [pairWindow] at present
    cases present with
    | head => exact False.elim (Nat.not_succ_le_self _ (Nat.le_trans (Nat.le_succ _) old))
    | tail _ rest =>
      cases rest with
      | head => exact False.elim (Nat.not_succ_le_self _ old)
      | tail _ last =>
        cases last with
        | head => rfl
        | tail _ impossible => cases impossible
  · intro eq
    subst id
    exact Nat.le_refl _

-- The static head has index n, each successive edge decrements the index.
-- No valid cut can remove any of the n+1 distinct reachable objects.
def chain (x y : Nat) := x = y+1

theorem chainReach {i n : Nat} (member : i ≤ n) :
    Reach chain (fun x => x = n) i := by
  obtain ⟨distance, eq⟩ := Nat.le.dest member
  subst n
  clear member
  induction distance generalizing i with
  | zero => exact .start rfl
  | succ d ih =>
    have parent := ih (i := i+1)
    change Reach chain (fun x => x = i.succ + d) i.succ at parent
    rw [Nat.succ_add] at parent
    exact .step parent rfl

theorem noChainCut {n i : Nat} {batch : Nat → Prop}
    (cut : Cut chain (fun x => x = n) batch) (member : i ≤ n) : ¬batch i :=
  cutSafe cut (chainReach member)

-- A loop iteration either skips allocation, commits a new allocation to the
-- rotating window, or throws after allocating before updating the caller slot.
inductive Action where
  | skip
  | commit (id : Nat)
  | abort (id : Nat)

def step (width : Nat) (window : List Nat) : Action → List Nat
  | .skip => window
  | .commit id => List.take width (id :: window)
  | .abort _ => List.take (width - 1) window

def runSteps (width : Nat) (window : List Nat) : List Action → List Nat
  | [] => window
  | action :: rest => runSteps width (step width window action) rest

def compact : List Action → List Action
  | [] => []
  | .skip :: rest => compact rest
  | .commit id :: rest => .commit id :: compact rest
  | .abort id :: rest => .abort id :: compact rest

theorem skipPreserves (width : Nat) (window : List Nat) (count : Nat) :
    runSteps width window (List.replicate count Action.skip) = window := by
  induction count with
  | zero => rfl
  | succ _ ih => exact ih

theorem sparseEquiv (width : Nat) (events : List Action) (window : List Nat) :
    runSteps width window (compact events) = runSteps width window events := by
  induction events generalizing window with
  | nil => rfl
  | cons action rest ih =>
    cases action with
    | skip => exact ih window
    | commit id => exact ih (step width window (.commit id))
    | abort id => exact ih (step width window (.abort id))

theorem stepBound (width : Nat) (window : List Nat) (action : Action)
    (bound : window.length ≤ width) :
    (step width window action).length ≤ width := by
  cases action with
  | skip => exact bound
  | commit id => exact prefixBound width (id :: window)
  | abort _ =>
    cases width with
    | zero => exact prefixBound 0 window
    | succ k => exact Nat.le_trans (prefixBound k window) (Nat.le_succ k)

theorem scheduleBound (width : Nat) (events : List Action) :
    (runSteps width [] events).length ≤ width := by
  have go : ∀ window, window.length ≤ width → (runSteps width window events).length ≤ width := by
    induction events with
    | nil => exact fun _ h => h
    | cons action rest ih =>
      exact fun window h => ih (step width window action) (stepBound width window action h)
  exact go [] (Nat.zero_le width)

def bogusStep (width : Nat) (window : List Nat) : Action → List Nat
  | .skip => List.take width (0 :: window)
  | action => step width window action

def runBogus (width : Nat) (window : List Nat) : List Action → List Nat
  | [] => window
  | action :: rest => runBogus width (bogusStep width window action) rest

def inWindow : List Nat → Nat → Bool
  | [], _ => false
  | y :: ys, x => Nat.beq x y || inWindow ys x

-- Advancing slots on a skipped round evicts 1 before round 3 reads it.
theorem bogusSkipEvicts :
    let trace := [Action.commit 1, Action.skip, Action.commit 2]
    inWindow (runSteps 2 [] trace) 1 = true ∧
    ¬Cut (fun x y : Nat => x = y) (fun x => x = 1)
      (fun x => inWindow (runBogus 2 [] trace) x = false) :=
  ⟨rfl, fun cut => cut.1 1 rfl rfl⟩

-- An allocation that throws before returning is unrooted, so freeing it
-- together with all self-cycles outside the caller's kept window is a valid cut.
theorem abortCut {edge : V → Prop} {root kept : V → Prop} (fresh : V)
    (unrooted : ¬root fresh) (retainedRoots : ∀ v, root v → kept v) :
    Cut (fun x y => edge x ∧ x = y) root (fun v => v = fresh ∨ ¬kept v) := by
  refine ⟨?_, fun _ _ e batch => e.2.symm ▸ batch⟩
  intro v isRoot batch
  rcases batch with eq | expired
  · rw [eq] at isRoot
    exact unrooted isRoot
  · exact expired (retainedRoots v isRoot)

#print axioms readsCovered
#print axioms intersectWrites
#print axioms resumeCut
#print axioms missingBackEdge
#print axioms missingReceiver
#print axioms windowCut
#print axioms prefixBound
#print axioms peakBound
#print axioms pairWindow
#print axioms pairBatch
#print axioms chainReach
#print axioms noChainCut
#print axioms skipPreserves
#print axioms sparseEquiv
#print axioms stepBound
#print axioms scheduleBound
#print axioms bogusSkipEvicts
#print axioms abortCut
end Resume
