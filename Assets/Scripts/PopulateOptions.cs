using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PopulateButtons : MonoBehaviour
{
    public static PopulateButtons Instance { get; private set; }

    [SerializeField] private UIDocument UIdocument;
    private VisualElement UIContainer;
    private VisualElement optionsContainerForBases;
    private VisualElement optionsContainerForIngredients;
    private Button finishButton;
    private Button clearButton;
    [SerializeField] private DrinkMaker DrinkMaker;
    void Awake()
    {
        Instance = this;

        UIContainer = UIdocument.rootVisualElement.Q<VisualElement>("WholePanel");
        optionsContainerForBases = UIdocument.rootVisualElement.Q<VisualElement>("OptionsContainerForBases");
        optionsContainerForIngredients = UIdocument.rootVisualElement.Q<VisualElement>("OptionsContainerForIngredients");

        // base

        clearButton = UIdocument.rootVisualElement.Q<Button>("ClearButton");
        clearButton.clicked += () => DrinkMaker.Clear();

        finishButton = UIdocument.rootVisualElement.Q<Button>("FinishButton");
        finishButton.clicked += FinishButtonClicked;
        HidePanel();
    }

    // Store callback (onSelected) as onIngredientSelectedCallback 
    public void GiveBasesOptions(List<Option> optionsList, Action<Option> onSelected)
    {
        ShowPanel();
        PopulateButton(optionsContainerForBases, optionsList);
    }
    public void GiveIngredientsOptions(List<Option> optionsList, Action<Option> onSelected)
    {
        ShowPanel();
        PopulateButton(optionsContainerForIngredients, optionsList);
    }

    public void PopulateButton(VisualElement container, List<Option> optionsList)
    {
        // Clear existing buttons
        container.Clear();

        foreach (var option in optionsList)
        {
            var button = new Button(() => option.action?.Invoke());
            button.AddToClassList("seed-button");
            button.AddToClassList("option-button");

            string allProps = option.optionProperty != null && option.optionProperty.Count > 0
                ? string.Join(", ", option.optionProperty)
                : "-";

            // left: name
            var nameLabel = new Label(option.optionName) { pickingMode = PickingMode.Ignore };
            nameLabel.AddToClassList("option-name");

            // right: column with property on top, cost below
            var rightColumn = new VisualElement { pickingMode = PickingMode.Ignore };
            rightColumn.AddToClassList("option-right");

            var propLabel = new Label(allProps) { pickingMode = PickingMode.Ignore };
            propLabel.AddToClassList("option-props");

            var costLabel = new Label($"Cost: {option.optionCost}") { pickingMode = PickingMode.Ignore };
            costLabel.AddToClassList("option-cost");

            rightColumn.Add(propLabel);
            rightColumn.Add(costLabel);

            button.Add(nameLabel);
            button.Add(rightColumn);
            container.Add(button);
        }
    }
    public void ShowPanel()
    {
        UIContainer.style.display = DisplayStyle.Flex;
    }
    public void HidePanel()
    {
        UIContainer.style.display = DisplayStyle.None;
    }
    public void FinishButtonClicked()
    {
        // if the player has not selected a base, do not allow them to finish the drink
        if (!DrinkMaker.Serve())
        {
            Debug.Log("Cannot finish drink without selecting a base.");
            return;
        }

        HidePanel();
        // finish drink logic
        DrinkMaker.Serve();
    }
    public void DisplayProperties(List<Property> properties)
    {
        var propertiesContainer = UIdocument.rootVisualElement.Q<VisualElement>("PropertiesContainer");
        propertiesContainer.Clear();
        foreach (var property in properties)
        {
            var label = new Label(property.ToString());
            propertiesContainer.Add(label);
        }
    }
    public void SetFinishEnabled(bool enabled) => finishButton.SetEnabled(enabled);
}
