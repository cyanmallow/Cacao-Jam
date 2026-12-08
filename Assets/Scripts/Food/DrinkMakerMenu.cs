using System.Collections.Generic;
using UnityEngine;

public class DrinkMakerMenu : MonoBehaviour
{
    [SerializeField] private List<Ingredient> allIngredients = new();
    [SerializeField] private List<BaseDrink> allBases = new();
    public static DrinkMakerMenu Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    private DrinkMaker DrinkMaker => FindAnyObjectByType<DrinkMaker>();
    public void ShowDrinkMakerMenu()
    {
        ShowAllDrinkBases();
        ShowAllIngredients();
    }
    public void ShowAllDrinkBases()
    {
        var options = new List<Option>();
        foreach (var baseDrink in allBases)
        {
            options.Add(new Option
            {
                optionName = baseDrink.baseName,
                action = () => DrinkMaker.SelectBase(baseDrink),
                optionProperty = baseDrink.baseProperty,
                isOptionAvailable = baseDrink.baseAmount > 0,
            });
        }
        PopulateButtons.Instance.GiveBasesOptions(options, chosen => chosen.action?.Invoke());
    }
    public void ShowAllIngredients()
    {
        var options = new List<Option>();
        foreach (var ingredient in allIngredients)
        {
            options.Add(new Option
            {
                optionName = ingredient.ingredientName,
                // on click, add the ingredient to the list of ingredients in the DrinkMaker script
                action = () => DrinkMaker.AddIngredient(ingredient),
                optionProperty = ingredient.ingredientProperty,
                isOptionAvailable = ingredient.ingredientAmount > 0,
            });
        }
        PopulateButtons.Instance.GiveIngredientsOptions(options, chosen => chosen.action?.Invoke());
    }
    public void FinishDrink()
    {
        DrinkMaker.Serve();
    }
}
