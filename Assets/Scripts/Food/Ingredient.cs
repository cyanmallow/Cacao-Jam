using System.Collections.Generic;
using UnityEngine;

public enum Property { Sweet, Bitter, Fruity, Aromatic}
[CreateAssetMenu(menuName = "Cafe/Ingredient")]

public class Ingredient : ScriptableObject
{
    public string ingredientName;
    public List<Property> ingredientProperty;
    public int ingredientCost;
    public int ingredientSellPrice;
    public Sprite ingredientSprite;
}
