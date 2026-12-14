using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class DrinkMakerMenu : MonoBehaviour
{
    [SerializeField] private List<Ingredient> allIngredients = new();
    [SerializeField] private List<BaseDrink> allBases = new();
    public static DrinkMakerMenu Instance { get; private set; }

    // show ingredients as theyre chosen
    [SerializeField] private UIDocument UIdocument;
    private VisualElement spot1;
    private VisualElement spot2;
    private VisualElement spot3;
    private VisualElement spot4;



    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        spot1 = UIdocument.rootVisualElement.Q<VisualElement>("Spot1");
        spot2 = UIdocument.rootVisualElement.Q<VisualElement>("Spot2");
        spot3 = UIdocument.rootVisualElement.Q<VisualElement>("Spot3");
        spot4 = UIdocument.rootVisualElement.Q<VisualElement>("Spot4");

        spot1.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
        spot1.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
        spot1.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
        spot1.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);

        spot2.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
        spot2.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
        spot2.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
        spot2.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);

        spot3.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
        spot3.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
        spot3.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
        spot3.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);

        spot4.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
        spot4.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
        spot4.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
        spot4.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);

        // make it not click-through-able
        UIdocument.rootVisualElement.pickingMode = PickingMode.Position;
    }
    private DrinkMaker DrinkMaker => FindAnyObjectByType<DrinkMaker>();
    public void ShowDrinkMakerMenu()
    {
        ShowAllDrinkBases();
        ShowAllIngredients();
        SetFinishEnabled(false);
 
    }
    public void ShowAllDrinkBases()
    {
        var options = new List<Option>();
        foreach (var baseDrink in allBases)
        {
            options.Add(new Option
            {
                optionName = baseDrink.baseName,
                optionCost = baseDrink.baseCost,
                action = () => DrinkMaker.SelectBase(baseDrink),
                optionProperty = baseDrink.baseProperty,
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
                optionCost = ingredient.ingredientCost,
                // on click, add the ingredient to the list of ingredients in the DrinkMaker script
                action = () => DrinkMaker.AddIngredient(ingredient),
                optionProperty = ingredient.ingredientProperty,
            });
        }
        PopulateButtons.Instance.GiveIngredientsOptions(options, chosen => chosen.action?.Invoke());
    }
    public void FinishDrink()
    {
        DrinkMaker.Serve();
        MusicManager.Instance.PlaySFX(MusicManager.Instance.waterSound);

    }
    public void DisplayDrinkProperties(List<Property> properties)
    {
        PopulateButtons.Instance.DisplayProperties(properties);
    }
    public void DisplayBaseChosen(BaseDrink baseDrink)
    {
        spot1.style.backgroundImage = baseDrink != null ? new StyleBackground(baseDrink.baseSprite) : null;

    }
    public void DisplayIngredientsChosen(List<Ingredient> ingredients)
    {
        spot2.style.backgroundImage = ingredients.Count > 0 ? new StyleBackground(ingredients[0].ingredientSprite) : null;
        spot3.style.backgroundImage = ingredients.Count > 1 ? new StyleBackground(ingredients[1].ingredientSprite) : null;
        spot4.style.backgroundImage = ingredients.Count > 2 ? new StyleBackground(ingredients[2].ingredientSprite) : null;
    }
    public void SetFinishEnabled(bool enabled) => PopulateButtons.Instance.SetFinishEnabled(enabled);
    public void HideDrinkMakerMenu() => PopulateButtons.Instance.HidePanel();
}
