using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PopulateButtons : MonoBehaviour
{
    public static PopulateButtons Instance { get; private set; }

    [SerializeField] private UIDocument UIdocument;
    private VisualElement UIContainer;
    private VisualElement optionsContainer;
    private Button finishButton;
    [SerializeField] private DrinkMaker DrinkMaker;
    private Action<Option> onOptionSelectedCallback;
    void Awake()
    {
        UIContainer = UIdocument.rootVisualElement.Q<VisualElement>("MainPanel");
        optionsContainer = UIdocument.rootVisualElement.Q<VisualElement>("OptionsContainer");
        //cancelButton = UIdocument.rootVisualElement.Q<Button>("CancelButton");
        //cancelButton.clicked += CancelButtonClicked;
        finishButton = UIdocument.rootVisualElement.Q<Button>("FinishButton");
        finishButton.clicked += FinishButtonClicked;
        HidePanel();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Store callback (onSelected) as onIngredientSelectedCallback 
    public void GiveOptions(List<Option> optionsList, Action<Option> onSelected)
    {
        onOptionSelectedCallback = onSelected;
        HidePanel();
        ShowPanel();
        PopulateButton(optionsList);
    }

    public void PopulateButton(List<Option> optionsList)
    {
        // Clear existing buttons
        optionsContainer.Clear();

        foreach (var option in optionsList)
        {
            // Create a button
            var ingredientButton = new Button(() => OnOptionSelected(option))
            {
                text = option.optionName
            };
            ingredientButton.AddToClassList("seed-button"); // used seed button's styling to test
            optionsContainer.Add(ingredientButton);
            if (!option.isOptionAvailable) 
            {
                ingredientButton.SetEnabled(false);
            }
        }
    }

    // Tell the button what to do if clicked
    private void OnOptionSelected(Option option)
    {
        HidePanel();
        onOptionSelectedCallback?.Invoke(option);
        onOptionSelectedCallback = null; // avoid a stale callback firing next time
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
        HidePanel();
        // finish drink logic
        DrinkMaker.Serve();
        onOptionSelectedCallback = null; // avoid a stale callback firing next time
    }
}
