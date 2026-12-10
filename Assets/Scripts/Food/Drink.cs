using System.Collections.Generic;
using UnityEngine;

public class Drink 
{
    public BaseDrink baseDrink;
    public List<Ingredient> ingredients;

    public Dictionary<Property, int> properties = new Dictionary<Property, int>();

    public Drink(BaseDrink baseDrink, List<Ingredient> ingredients)
    {
        this.baseDrink = baseDrink;
        this.ingredients = ingredients;
        CalculateProperties();
    }

    private void CalculateProperties()
    {
        foreach (Property property in baseDrink.baseProperty)
        {
            AddProperty(property);
        }
        foreach (Ingredient ingredient in ingredients)
        {
            foreach (Property property in ingredient.ingredientProperty)
            {
                AddProperty(property);
            }
        }
    }

    private void AddProperty(Property property)
    {
        if (!properties.ContainsKey(property))
        {
            properties[property] = 0;
        }
        properties[property]++;
    }

    public int CalculateReward(CustomerData customer, int bonus, int baseReward)
    {
        properties.TryGetValue(customer.preferredProperty, out int amount);

        //if (amount == 0) return 0;   // no preferred property, no bonus 
        // no bonus, not end right there
        if (amount == 0) { 
            bonus = 0;
        }
        if (baseDrink != customer.preferredBase)
            baseReward = 0;  // no base reward if the base doesn't match the preferred base
        Debug.Log($"Preferred property: {customer.preferredProperty}, Amount in drink: {amount}, Bonus: {bonus}, Base reward: {baseReward}");

        return Mathf.Max(1, baseReward + bonus*amount);  // price = base + bonus * amount of preferred properties
    }
}
