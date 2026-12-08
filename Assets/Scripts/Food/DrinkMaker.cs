using System.Collections.Generic;
using UnityEngine;

public class DrinkMaker : MonoBehaviour
{
    [SerializeField] private CustomerSpawner spawner;
    [SerializeField] private TMPro.TMP_Text finishText;

    private BaseDrink selectedBase;

    readonly List<Ingredient> addedIngredients = new List<Ingredient>();

    // update the counter table to show the selected items in another script,
    // and then when the player clicks finish, check if the selected base and added ingredients match the customer's order
    public void SelectBase(BaseDrink baseDrink)
    {
        selectedBase = baseDrink;
    }

    public void AddIngredient(Ingredient ingredient)
    {
        addedIngredients.Add(ingredient);
        
    }
    public void Clear()
    {
        selectedBase = null;
        addedIngredients.Clear();
    }
    public void Serve()
    {
        if (selectedBase == null) return;  // no base selected, cannot serve
        var drink = new Drink(selectedBase, new List<Ingredient>(addedIngredients));
        spawner.ServeCurrent(drink);
        Clear();
    }
}
