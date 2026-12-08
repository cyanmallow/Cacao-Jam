using System;
using System.Collections.Generic;
using UnityEngine;

public class DrinkMaker : MonoBehaviour
{
    [SerializeField] private CustomerSpawner spawner;
    private BaseDrink selectedBase;

    readonly List<Ingredient> addedIngredients = new List<Ingredient>();
    const int maxIngredients = 3;

    // update the counter table to show the selected items in another script,
    // and then when the player clicks finish, check if the selected base and added ingredients match the customer's order
    public void SelectBase(BaseDrink baseDrink)
    {
        selectedBase = baseDrink;
        Debug.Log($"Selected base: {baseDrink.baseName}");
        Refresh();
    }

    public void AddIngredient(Ingredient ingredient)
    {
        if (addedIngredients.Count >= maxIngredients)
        {
            Debug.Log("Cannot add more ingredients. Maximum reached.");
            return;
        }
        addedIngredients.Add(ingredient);
        Debug.Log($"Added ingredient: {ingredient.ingredientName}");
        Refresh();
    }

    private void Refresh()
    {
        // add a label to the counter table to show the selected base and ingredients
        // update buttons too
        // TODO later when i finalized the buttons design
        Debug.Log($"Current selection: Base - {selectedBase?.baseName ?? "None"}, Ingredients - {string.Join(", ", addedIngredients.ConvertAll(i => i.ingredientName))}");
    }

    public void Clear()
    {
        selectedBase = null;
        addedIngredients.Clear();
        Refresh();
    }
    public void Serve()
    {
        if (selectedBase == null) return;  // no base selected, cannot serve
        var drink = new Drink(selectedBase, new List<Ingredient>(addedIngredients));
        spawner.ServeCurrent(drink);
        Clear();
    }
}
