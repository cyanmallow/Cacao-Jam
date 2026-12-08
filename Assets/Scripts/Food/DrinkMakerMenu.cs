using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DrinkMakerMenu : MonoBehaviour
{
    [SerializeField] private List<Ingredient> allIngredients = new();

    private DrinkMaker DrinkMaker => FindAnyObjectByType<DrinkMaker>();
    public void ShowAllIngredients()
    {
        foreach (var ingredient in allIngredients)
        {
            var options = new List<Option> {
                new Option {
                    optionName = ingredient.ingredientName,
                    // on click, add the ingredient to the list of ingredients in the DrinkMaker script
                    action = AddIngredient(ingredient), // this action points to the AddIngredient method
                    ingredientProperty = ingredient.ingredientProperty,
                    isOptionAvailable = ingredient.amountInStock > 0,
                },
        };
            PopulateButtons.Instance.GiveOptions(options, chosen => chosen.action?.Invoke());
        }
        
    }

    private Action AddIngredient(Ingredient ingredient)
    {
        return () => {
            DrinkMaker.AddIngredient(ingredient);
        };
    }

    //test by creating a menu
    private void Start()
    {
        ShowAllIngredients();
    }
}
