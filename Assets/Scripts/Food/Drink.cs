using System.Collections.Generic;
using UnityEngine;

public class Drink 
{
    public BaseDrink baseDrink;
    public List<Ingredient> ingredients;
    public bool baseMatchesOrder;  // whether this drink matches the customer's order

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

    //public int CalculateReward(DrinkOrder order, CustomerData customer, int bonus, int baseReward)
    //{
    //    // changed this to add ingredients' selling price to the base cost, and then apply the bonus for preferred properties
    //    properties.TryGetValue(customer.preferredProperty, out int amount);
    //    bool baseMatches = order.requiredBase == null || baseDrink == order.requiredBase;
        
    //    // no preferred property, no bonus 
    //    if (amount == 0) { 
    //        bonus = 0;
    //    }

    //    if (!baseMatches)
    //    {
    //        baseReward = 0;  // no base reward if the base doesn't match the order
    //        bonus = 1;  // but still give a bonus for the preferred property if it exists
    //    }
    //    Debug.Log($"Preferred property: {customer.preferredProperty}, Amount in drink: {amount}, Bonus: {bonus}, Base reward: {baseReward}");

    //    return Mathf.Max(1, baseReward + bonus*amount);  // price = base + bonus * amount of preferred properties
    //}

    public int CalculateReward(DrinkOrder order, CustomerData customer, int bonus, int baseReward)
    {
        properties.TryGetValue(customer.preferredProperty, out int amount);
        baseMatchesOrder = order.requiredBase == null || baseDrink == order.requiredBase;

        int ingredientValue = 0;
        foreach (var ing in ingredients)
        {
            if (ing.ingredientProperty.Contains(customer.preferredProperty))
                ingredientValue += ing.ingredientSellPrice;
        }

        int paidBase = baseMatchesOrder ? (baseDrink.baseSellPrice + baseReward) : 0;
        int paidBonus = baseMatchesOrder ? bonus : 1;     // wrong base: flat 1 per matching property
        int total = paidBase + ingredientValue + paidBonus * amount;

        Debug.Log($"Property: {customer.preferredProperty}, amount: {amount}, base ok: {baseMatchesOrder}, " +
                  $"base: {paidBase}, ingredients: {ingredientValue}, bonus: {paidBonus}, total: {total}");

        return Mathf.Max(1, total);
    }
    public int GetTotalCost()
    {
        int totalCost = baseDrink.baseCost;
        foreach (var ingredient in ingredients)
        {
            totalCost += ingredient.ingredientCost;
        }
        return totalCost;
    }
}
