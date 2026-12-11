using System;
using UnityEngine;

[Serializable]
public class DrinkOrder
{
    [TextArea] public string[] lines;       // what the customer says for this order
    public BaseDrink requiredBase;          // leave empty = any base is fine
    public int minBaseReward, maxBaseReward; // get automatically if the drinks base matches the order
}