# Recipe Management System — Part B

Part B extends the Part A recipe manager with LINQ title and ingredient
searches, a highest-protein report and a saved/favourite recipe feature backed
by a `HashSet<int>`. All Part A data structures and behaviour remain working.

## Project structure

| Project | Contents |
| --- | --- |
| `RecipeManagement.Core` | Recipe models, JSON loader, `IRecipeManager` API and the `RecipeManager` implementation (Part A collections + Part B features). |
| `RecipeManagement.Application` | Supplied console menu (options 15-21 exercise the Part B features). |
| `RecipeManagement.Tests` | Part A tests (retained) and new Part B tests. |
| `data/recipes.json` | The recipe dataset loaded at startup. |
| `Design.md` | Part B design explanation (collection choice, integration, complexity). |

## Part B features

- **Title search** — case-insensitive partial title search using LINQ.
- **Ingredient search** — case-insensitive search over the original
  ingredient strings using LINQ; each matching recipe is returned once.
  A blank search returns all recipes.
- **Protein report** — returns the requested number of recipes with the
  highest available protein values, using LINQ to filter out recipes without
  a protein value, sort descending and select the top results. A zero or
  negative count returns an empty result.
- **Saved recipes** — add, remove, contains-check and list of saved recipe
  IDs, implemented with a `HashSet<int>` so duplicates are prevented and
  add/remove/membership checks are average O(1). Only existing recipe IDs can
  be saved.

## Build and run

Requires the .NET SDK (the projects target `net10.0`).

```bash
# Build the whole solution
dotnet build

# Run the tests (Part A + Part B)
dotnet test

# Run the console application
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

In the console menu, options **15-21** demonstrate the Part B features:

- 15: search recipes by title
- 16: search recipes by ingredient
- 17: display the highest-protein recipes
- 18: save a recipe
- 19: remove a saved recipe
- 20: display saved recipes
- 21: check whether a recipe is saved

## Git repository

Part B is developed in this Git repository. Commits are made progressively and
pushed to the remote repository as described in the assignment specification.

## AI acknowledgement

> AI acknowledgement: I used [name of AI tool] to help me understand
> [concept, error, or problem]. I did not copy or adapt AI-generated code or
> other material into my submission. I developed the submitted solution
> myself based on my understanding of the course material.

(If no generative AI tool was used, state:
"I did not use generative AI in the preparation of this assignment.")
