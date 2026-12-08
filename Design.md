# Design

Part B design explanation for the Recipe Management System.

## 1. Saved recipe collection

The saved/favourite recipe feature uses a **`HashSet<int>`** to store the IDs of
saved recipes.

A `HashSet<int>` suits this feature because:

- **Add.** `Add` stores an ID and reports whether it was newly added, in
  average O(1) time. The method only returns `true` when the ID was not
  already present, so the set itself provides the duplicate-prevention rule
  for free instead of requiring a separate "check then insert" step.
- **Remove.** `Remove` deletes an ID in average O(1) time and reports whether
  the ID was actually removed, which lets the caller distinguish "was saved
  and is now removed" from "was never saved".
- **Duplicate prevention.** A set is designed to hold each element exactly
  once. Adding an ID that is already saved simply returns `false` and does not
  change the set, so no extra validation code is needed.
- **Membership checks.** `Contains` performs an average O(1) hash lookup,
  which is exactly what `IsRecipeSaved` needs.

The saved feature only ever needs the recipe IDs (the full recipes are still
available through the Part A dictionary catalogue), it never needs a
meaningful ordering, and the assignment states that the order of saved IDs is
not assessed. For this small, order-independent, uniqueness-driven feature a
`HashSet<int>` is therefore the simplest standard collection that meets every
requirement, and it is more efficient than a `List<int>` whose `Contains`,
`Add`-with-check and `Remove` operations are all O(n).

## 2. Integration

The Part B features are implemented as additional methods on the same
`RecipeManager` class and read directly from the private
`Dictionary<int, Recipe>` catalogue that Part A builds and maintains. The
LINQ title search, ingredient search and highest-protein report each enumerate
the dictionary's values with LINQ `Where`/`OrderByDescending`/`Take` queries
and return plain read-only copies, so they see exactly the recipes that the
Part A operations (add, remove, find) have produced and never mutate the
catalogue. The saved-recipe feature validates every ID against that same
dictionary before storing it in the new `HashSet<int>`, guaranteeing that only
recipes that exist in the Part A catalogue can be saved. No Part A data
structure, model class, loader or menu option was replaced: the supplied
console menu already wires the new methods to options 15-21, so the Part B
features operate through `IRecipeManager` in exactly the same way as the
Part A features, and all Part A behaviour remains working.

## 3. Basic complexity

| Operation | Structure | Expected complexity | Reason |
| --- | --- | --- | --- |
| Lookup recipe by ID | Dictionary | Average O(1) | Hash-based key lookup. |
| Traverse cooking plan | LinkedList | O(n) | Each planned recipe may need to be visited. |
| Complete next instruction | Queue | O(1) | The item at the front is removed. |
| LINQ title/ingredient search | Recipe collection | O(n) | Each recipe may need to be inspected. |
| Check whether a recipe is saved | HashSet | Average O(1) | `HashSet<int>.Contains` performs a hash lookup of the recipe ID. |

The saved-recipe `Add` and `Remove` operations are also average O(1) for the
same reason: the set is a hash table keyed by the recipe ID.
