using System;
using System.Collections.Generic;
using System.Linq;
using RecipeManagement.Core;
using Xunit;

namespace RecipeManagement.Tests;

/// <summary>
/// Part B tests covering the LINQ title search, ingredient search,
/// highest-protein report, saved-recipe collection and one integrated
/// Part A + Part B workflow.
/// </summary>
public sealed class RecipeManagerPartBTests
{
    // ------------------------------------------------------------------
    // Title search (B1)
    // ------------------------------------------------------------------

    [Fact]
    public void SearchByTitle_IsCaseInsensitive()
    {
        var manager = CreateManager();

        var results = manager.SearchByTitle("CHICKEN");

        Assert.Equal(new[] { 2, 3 }, results.Select(r => r.Id).ToArray());
    }

    [Fact]
    public void SearchByTitle_MatchesPartialTitleText()
    {
        var manager = CreateManager();

        var results = manager.SearchByTitle("cur");

        Assert.Equal(new[] { 3 }, results.Select(r => r.Id).ToArray());
    }

    [Fact]
    public void SearchByTitle_BlankOrNullSearchReturnsAllRecipes()
    {
        var manager = CreateManager();

        var blank = manager.SearchByTitle(string.Empty);
        var whitespace = manager.SearchByTitle("   ");
        var nullText = manager.SearchByTitle(null!);

        Assert.Equal(5, blank.Count);
        Assert.Equal(5, whitespace.Count);
        Assert.Equal(5, nullText.Count);
        Assert.Contains(blank, r => r.Id == 1);
        Assert.Contains(blank, r => r.Id == 5);
    }

    [Fact]
    public void SearchByTitle_NoMatchReturnsEmptyResult()
    {
        var manager = CreateManager();

        var results = manager.SearchByTitle("pancakes");

        Assert.Empty(results);
    }

    // ------------------------------------------------------------------
    // Ingredient search (B2)
    // ------------------------------------------------------------------

    [Fact]
    public void SearchByIngredient_IsCaseInsensitive()
    {
        var manager = CreateManager();

        var results = manager.SearchByIngredient("SALT");

        Assert.Equal(new[] { 1, 3 }, results.Select(r => r.Id).ToArray());
    }

    [Fact]
    public void SearchByIngredient_MatchesPartialIngredientText()
    {
        var manager = CreateManager();

        var results = manager.SearchByIngredient("chick");

        Assert.Equal(new[] { 2, 3 }, results.Select(r => r.Id).ToArray());
    }

    [Fact]
    public void SearchByIngredient_ReturnsEachMatchingRecipeOnce()
    {
        // Recipe 3 has two ingredients containing "salt", but must only be
        // returned once.
        var manager = CreateManager();

        var results = manager.SearchByIngredient("salt");

        Assert.Equal(2, results.Count);
        Assert.Equal(1, results.Count(r => r.Id == 3));
    }

    [Fact]
    public void SearchByIngredient_BlankOrNullSearchReturnsAllRecipes()
    {
        var manager = CreateManager();

        var blank = manager.SearchByIngredient(string.Empty);
        var nullText = manager.SearchByIngredient(null!);

        Assert.Equal(5, blank.Count);
        Assert.Equal(5, nullText.Count);
    }

    [Fact]
    public void SearchByIngredient_NoMatchReturnsEmptyResult()
    {
        var manager = CreateManager();

        var results = manager.SearchByIngredient("truffle");

        Assert.Empty(results);
    }

    // ------------------------------------------------------------------
    // Highest-protein report (B3)
    // ------------------------------------------------------------------

    [Fact]
    public void GetHighestProteinRecipes_ReturnsRequestedNumberInDescendingOrder()
    {
        var manager = CreateManager();

        var report = manager.GetHighestProteinRecipes(2);

        Assert.Equal(new[] { 3, 2 }, report.Select(r => r.Id).ToArray());
        Assert.True(report[0].Nutrition!.ProteinG! >= report[1].Nutrition!.ProteinG!);
    }

    [Fact]
    public void GetHighestProteinRecipes_ExcludesRecipesWithoutProteinValue()
    {
        // Recipe 4 has no nutrition object at all and recipe 5 has a
        // nutrition object without a protein value. Neither may appear,
        // and no crash may occur.
        var manager = CreateManager();

        var report = manager.GetHighestProteinRecipes(10);

        Assert.Equal(new[] { 3, 2, 1 }, report.Select(r => r.Id).ToArray());
        Assert.DoesNotContain(report, r => r.Id == 4);
        Assert.DoesNotContain(report, r => r.Id == 5);
    }

    [Fact]
    public void GetHighestProteinRecipes_CountBeyondCatalogueReturnsAllRecipesWithProtein()
    {
        var manager = CreateManager();

        var report = manager.GetHighestProteinRecipes(100);

        Assert.Equal(3, report.Count);
    }

    [Fact]
    public void GetHighestProteinRecipes_ZeroOrNegativeCountReturnsEmpty()
    {
        var manager = CreateManager();

        Assert.Empty(manager.GetHighestProteinRecipes(0));
        Assert.Empty(manager.GetHighestProteinRecipes(-3));
    }

    [Fact]
    public void GetHighestProteinRecipes_EqualProteinValuesAreOrderedByRecipeId()
    {
        var manager = new RecipeManager(new[]
        {
            Recipe(6, "Recipe Six", protein: 10),
            Recipe(5, "Recipe Five", protein: 10)
        });

        var report = manager.GetHighestProteinRecipes(2);

        Assert.Equal(new[] { 5, 6 }, report.Select(r => r.Id).ToArray());
    }

    // ------------------------------------------------------------------
    // Saved/favourite recipe collection (B4)
    // ------------------------------------------------------------------

    [Fact]
    public void AddSavedRecipe_AddsExistingRecipeAndShowsItAsSaved()
    {
        var manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(2));
        Assert.True(manager.IsRecipeSaved(2));
        Assert.Contains(2, manager.GetSavedRecipes());
    }

    [Fact]
    public void AddSavedRecipe_RejectsUnknownRecipeId()
    {
        var manager = CreateManager();

        Assert.False(manager.AddSavedRecipe(999));
        Assert.False(manager.IsRecipeSaved(999));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void AddSavedRecipe_PreventsDuplicates()
    {
        var manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(1));
        Assert.False(manager.AddSavedRecipe(1));

        var saved = manager.GetSavedRecipes();
        Assert.Single(saved);
        Assert.Equal(1, saved[0]);
    }

    [Fact]
    public void RemoveSavedRecipe_RemovesSavedRecipeAndReturnsFalseWhenNotSaved()
    {
        var manager = CreateManager();
        manager.AddSavedRecipe(3);

        Assert.True(manager.RemoveSavedRecipe(3));
        Assert.False(manager.IsRecipeSaved(3));
        Assert.False(manager.RemoveSavedRecipe(3));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void IsRecipeSaved_ReturnsFalseForRecipeThatWasNeverSaved()
    {
        var manager = CreateManager();

        Assert.False(manager.IsRecipeSaved(1));
    }

    [Fact]
    public void GetSavedRecipes_ReturnsEverySavedIdOnce()
    {
        var manager = CreateManager();
        manager.AddSavedRecipe(1);
        manager.AddSavedRecipe(2);
        manager.AddSavedRecipe(3);

        var saved = manager.GetSavedRecipes();

        Assert.Equal(3, saved.Count);
        Assert.Equal(3, saved.Distinct().Count());
        Assert.Contains(1, saved);
        Assert.Contains(2, saved);
        Assert.Contains(3, saved);
    }

    // ------------------------------------------------------------------
    // Integrated Part A + Part B workflow (B5)
    // ------------------------------------------------------------------

    [Fact]
    public void IntegratedWorkflow_PartBFeaturesWorkAlongsidePartAFeatures()
    {
        var manager = CreateManager();

        // Part A: add a recipe, plan it, cook it and shop for it.
        var newRecipe = Recipe(50, "Spicy Chicken Wraps", protein: 40,
            ingredients: new List<string> { "chicken", "lettuce", "salsa" },
            instructions: new List<string> { "Grill the chicken." });
        Assert.True(manager.AddRecipe(newRecipe));
        Assert.Equal(3, manager.AddIngredientsToShoppingList(50));
        Assert.Equal(3, manager.ShoppingItemCount);
        Assert.True(manager.AddRecipeToCookingPlan(50));
        Assert.True(manager.StartCooking(50));
        Assert.Equal("Grill the chicken.", manager.CompleteNextInstruction());

        // Part B: search, save and report on the same manager instance.
        var found = manager.SearchByTitle("chicken wraps");
        Assert.Single(found);
        Assert.Equal(50, found[0].Id);

        Assert.True(manager.AddSavedRecipe(50));
        Assert.True(manager.IsRecipeSaved(50));
        Assert.Contains(50, manager.GetSavedRecipes());

        var top = manager.GetHighestProteinRecipes(1);
        Assert.Single(top);
        Assert.Equal(50, top[0].Id);

        // Part A behaviour is still intact after the Part B calls.
        Assert.Equal("Spicy Chicken Wraps", manager.FindRecipe(50)?.Title);
        Assert.Equal(6, manager.RecipeCount);
        Assert.Equal(new[] { 50 }, manager.GetCookingPlan());
    }

    // ------------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------------

    private static RecipeManager CreateManager()
    {
        return new RecipeManager(new[]
        {
            Recipe(1, "Tomato Soup",
                ingredients: new List<string> { "tomatoes", "salt", "basil" },
                instructions: new List<string> { "Simmer the tomatoes." },
                protein: 5),
            Recipe(2, "Creamy Chicken Pasta",
                ingredients: new List<string> { "chicken breast", "cream" },
                instructions: new List<string> { "Boil the pasta." },
                protein: 25),
            Recipe(3, "Chicken Curry",
                ingredients: new List<string>
                {
                    "chicken thigh", "curry powder", "sea salt flakes", "fine salt"
                },
                instructions: new List<string> { "Fry the spices." },
                protein: 30),
            Recipe(4, "Fruit Salad",
                ingredients: new List<string> { "apple", "banana" },
                instructions: new List<string> { "Chop the fruit." },
                protein: null),
            Recipe(5, "Veggie Stir Fry",
                ingredients: new List<string> { "broccoli", "soy sauce" },
                instructions: new List<string> { "Stir fry the vegetables." },
                nutrition: new NutritionInfo { CaloriesKcal = 120, ProteinG = null })
        });
    }

    private static Recipe Recipe(
        int id,
        string title,
        IReadOnlyList<string>? ingredients = null,
        IReadOnlyList<string>? instructions = null,
        double? protein = null,
        NutritionInfo? nutrition = null)
    {
        return new Recipe
        {
            Id = id,
            Title = title,
            Ingredients = ingredients?.ToList() ?? new List<string>(),
            Instructions = instructions?.ToList() ?? new List<string>(),
            Nutrition = nutrition ?? (protein.HasValue
                ? new NutritionInfo { ProteinG = protein.Value }
                : null)
        };
    }
}
