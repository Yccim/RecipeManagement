using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace RecipeManagement.Core;

/// <summary>
/// Implements the recipe manager using the five Part A collections as private
/// fields (Dictionary, List, LinkedList, Stack and Queue), plus the Part B
/// LINQ searches, the highest-protein report and the saved-recipe feature
/// (backed by a HashSet).
/// </summary>
public sealed class RecipeManager : IRecipeManager
{
    // Part A required private collections.
    private readonly Dictionary<int, Recipe> _recipeCatalogue;
    private readonly List<string> _shoppingList;
    private readonly LinkedList<int> _cookingPlan;
    private readonly Stack<int> _removedRecipeStack;
    private readonly Queue<string> _instructionQueue;

    // Part B: saved/favourite recipe IDs. HashSet gives duplicate prevention
    // and average O(1) add, remove and membership checks.
    private readonly HashSet<int> _savedRecipes;

    public RecipeManager(IEnumerable<Recipe> recipes)
    {
        if (recipes == null)
            throw new ArgumentNullException(nameof(recipes));

        _recipeCatalogue = new Dictionary<int, Recipe>();
        _shoppingList = new List<string>();
        _cookingPlan = new LinkedList<int>();
        _removedRecipeStack = new Stack<int>();
        _instructionQueue = new Queue<string>();
        _savedRecipes = new HashSet<int>();

        foreach (var recipe in recipes)
        {
            if (recipe is null) continue;

            if (recipe.Id <= 0)
                throw new ArgumentException($"Recipe id {recipe.Id} is non-positive");
            if (string.IsNullOrWhiteSpace(recipe.Title))
                throw new ArgumentException("Recipe title cannot be blank");
            if (_recipeCatalogue.ContainsKey(recipe.Id))
                throw new ArgumentException($"Duplicate recipe id {recipe.Id}");

            _recipeCatalogue.Add(recipe.Id, recipe);
        }
    }

    public int RecipeCount => _recipeCatalogue.Count;
    public int ShoppingItemCount => _shoppingList.Count;
    public int CookingPlanCount => _cookingPlan.Count;
    public int PendingInstructionCount => _instructionQueue.Count;
    public int RemovedRecipeCount => _removedRecipeStack.Count;

    public bool AddRecipe(Recipe recipe)
    {
        if (recipe == null)
            throw new ArgumentNullException(nameof(recipe));

        if (recipe.Id <= 0) return false;
        if (string.IsNullOrWhiteSpace(recipe.Title)) return false;
        if (_recipeCatalogue.ContainsKey(recipe.Id)) return false;

        _recipeCatalogue.Add(recipe.Id, recipe);
        return true;
    }

    public Recipe? FindRecipe(int recipeId)
    {
        _recipeCatalogue.TryGetValue(recipeId, out var found);
        return found;
    }

    public bool RemoveRecipe(int recipeId)
    {
        if (!_recipeCatalogue.ContainsKey(recipeId))
            return false;

        // Recipes that are still in the cooking plan cannot be removed.
        if (_cookingPlan.Contains(recipeId))
            return false;

        _recipeCatalogue.Remove(recipeId);
        return true;
    }

    public int AddIngredientsToShoppingList(int recipeId)
    {
        var recipe = FindRecipe(recipeId);
        if (recipe is null) return 0;

        foreach (var ingredient in recipe.Ingredients)
        {
            _shoppingList.Add(ingredient);
        }

        return recipe.Ingredients.Count;
    }

    public IReadOnlyList<string> GetShoppingList()
    {
        return new ReadOnlyCollection<string>(_shoppingList);
    }

    public void ClearShoppingList()
    {
        _shoppingList.Clear();
    }

    public bool AddRecipeToCookingPlan(int recipeId)
    {
        if (!_recipeCatalogue.ContainsKey(recipeId)) return false;
        if (_cookingPlan.Contains(recipeId)) return false;

        _cookingPlan.AddLast(recipeId);
        return true;
    }

    public bool RemoveRecipeFromCookingPlan(int recipeId)
    {
        var node = _cookingPlan.Find(recipeId);
        if (node is null) return false;

        _cookingPlan.Remove(node);
        _removedRecipeStack.Push(recipeId);
        return true;
    }

    public int? PeekLastRemovedRecipe()
    {
        if (_removedRecipeStack.Count == 0) return null;
        return _removedRecipeStack.Peek();
    }

    public bool RestoreLastRemovedRecipe()
    {
        if (_removedRecipeStack.Count == 0)
            return false;

        var id = _removedRecipeStack.Pop();
        if (_recipeCatalogue.ContainsKey(id) && !_cookingPlan.Contains(id))
        {
            _cookingPlan.AddLast(id);
            return true;
        }

        return false;
    }

    public IReadOnlyList<int> GetCookingPlan()
    {
        var copy = new List<int>(_cookingPlan);
        return new ReadOnlyCollection<int>(copy);
    }

    public bool StartCooking(int recipeId)
    {
        var recipe = FindRecipe(recipeId);
        if (recipe is null) return false;
        if (recipe.Instructions.Count == 0) return false;

        _instructionQueue.Clear();
        foreach (var instruction in recipe.Instructions)
        {
            _instructionQueue.Enqueue(instruction);
        }

        return true;
    }

    public string? PeekNextInstruction()
    {
        if (_instructionQueue.Count == 0) return null;
        return _instructionQueue.Peek();
    }

    public string? CompleteNextInstruction()
    {
        if (_instructionQueue.Count == 0) return null;
        return _instructionQueue.Dequeue();
    }

    // ---------------------------------------------------------------------
    // Part B features
    // ---------------------------------------------------------------------

    /// <summary>
    /// Case-insensitive partial title search using LINQ. A blank or null
    /// search text returns every recipe in the catalogue.
    /// </summary>
    public IReadOnlyList<Recipe> SearchByTitle(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return _recipeCatalogue.Values.ToList().AsReadOnly();
        }

        var matches = _recipeCatalogue.Values
            .Where(recipe => recipe.Title.Contains(
                searchText, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return matches.AsReadOnly();
    }

    /// <summary>
    /// Case-insensitive ingredient search using LINQ over the original
    /// ingredient strings. A recipe is returned once even when several of
    /// its ingredients match. A blank or null search text returns every
    /// recipe in the catalogue.
    /// </summary>
    public IReadOnlyList<Recipe> SearchByIngredient(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return _recipeCatalogue.Values.ToList().AsReadOnly();
        }

        var matches = _recipeCatalogue.Values
            .Where(recipe => recipe.Ingredients.Any(ingredient =>
                ingredient.Contains(searchText, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        return matches.AsReadOnly();
    }

    /// <summary>
    /// Returns up to <paramref name="count"/> recipes with the highest
    /// available protein values, in descending order. Recipes without a
    /// protein value are excluded. A zero or negative count returns an
    /// empty result.
    /// </summary>
    public IReadOnlyList<Recipe> GetHighestProteinRecipes(int count)
    {
        if (count <= 0)
        {
            return Array.Empty<Recipe>();
        }

        var report = _recipeCatalogue.Values
            .Where(recipe => recipe.Nutrition?.ProteinG is double protein
                             && !double.IsNaN(protein))
            .OrderByDescending(recipe => recipe.Nutrition!.ProteinG!.Value)
            .ThenBy(recipe => recipe.Id)
            .Take(count)
            .ToList();
        return report.AsReadOnly();
    }

    /// <summary>
    /// Saves an existing recipe by ID. Unknown IDs are rejected and the
    /// HashSet guarantees that a recipe is never saved twice.
    /// </summary>
    public bool AddSavedRecipe(int recipeId)
    {
        return _recipeCatalogue.ContainsKey(recipeId) && _savedRecipes.Add(recipeId);
    }

    public bool RemoveSavedRecipe(int recipeId)
    {
        return _savedRecipes.Remove(recipeId);
    }

    public bool IsRecipeSaved(int recipeId)
    {
        return _savedRecipes.Contains(recipeId);
    }

    public IReadOnlyList<int> GetSavedRecipes()
    {
        return _savedRecipes.ToList().AsReadOnly();
    }
}
