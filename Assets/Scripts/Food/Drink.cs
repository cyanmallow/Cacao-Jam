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

    public int CalculateReward(CustomerData order)
    {
        int amount = properties.ContainsKey(order.preferredProperty)
        ? properties[order.preferredProperty]
        : 0;

        int difference = Mathf.Abs(amount - Random.Range(order.minBonus, order.maxBonus + 1));

        int reward = Random.Range(order.minBaseReward, order.maxBaseReward + 1) - difference * 3;

        return Mathf.Max(0, reward);
    }
}
