using System;
using System.Collections.Generic;
using UnityEngine;

public class DrinkMaker : MonoBehaviour
{
    [SerializeField] private CustomerSpawner spawner;
    private BaseDrink selectedBase;

    readonly List<Ingredient> addedIngredients = new List<Ingredient>();
    const int maxIngredients = 3;
    public static DrinkMaker Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    // update the counter table to show the selected items in another script,
    // and then when the player clicks finish, check if the selected base and added ingredients match the customer's order
    public void SelectBase(BaseDrink baseDrink)
    {
        selectedBase = baseDrink;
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
        Refresh();
    }

    private void Refresh()
    {
        Debug.Log($"Current selection: Base - {selectedBase?.baseName ?? "None"}, Ingredients - {string.Join(", ", addedIngredients.ConvertAll(i => i.ingredientName))}");
        DrinkMakerMenu.Instance.DisplayBaseChosen(selectedBase);
        DrinkMakerMenu.Instance.DisplayIngredientsChosen(addedIngredients);
        DrinkMakerMenu.Instance.SetFinishEnabled(selectedBase != null);
    }

    public void Clear()
    {
        selectedBase = null;
        addedIngredients.Clear();
        Refresh();
    }
    public bool Serve()
    {
        if (selectedBase == null) return false;  // no base selected, cannot serve
        var drink = new Drink(selectedBase, new List<Ingredient>(addedIngredients));
        spawner.ServeCurrent(drink);
        // spend coins
        Coin.Instance.SpendCoins(drink.GetTotalCost());
        Clear();
        return true;
    }
    public List<Ingredient> GetIngredientsChosen()
    {
        return new List<Ingredient>(addedIngredients);
    }
}
