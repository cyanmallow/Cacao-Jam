using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName ="Cafe/Base Drink")]
public class BaseDrink : ScriptableObject
{
    public string baseName;
    public List<Property> baseProperty;
    public int baseCost;
    public int baseSellPrice;
    public Sprite baseSprite;
}
