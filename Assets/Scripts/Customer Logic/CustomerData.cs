using UnityEngine;

[CreateAssetMenu(menuName = "Cafe/Customer Data")]
public class CustomerData : ScriptableObject
{
    public string displayName;
    // for normal customers, pick one at random
    public bool isNamed;
    public string storyId;
    public Sprite NPCSprite;

    public Property preferredProperty;
    public int minBonus, maxBonus;          // coins per unit of wantedProperty
    public DrinkOrder[] possibleOrders;  // for random selection of orders, drag in 3-4
    public string wrongOrderDialogue;
    public string correctOrderDialogue;

}
