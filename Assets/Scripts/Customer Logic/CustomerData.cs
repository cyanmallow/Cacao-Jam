using UnityEngine;

[CreateAssetMenu(menuName = "Cafe/Customer Data")]
public class CustomerData : ScriptableObject
{
    public string displayName;
    // for normal customers, pick one at random
    public int storyLevel; // 1-3
    public int trust; // 0-10
    public Sprite NPCSprite;
    public Property preferredProperty;
    public int minBonus, maxBonus;          // coins per unit of wantedProperty
    public DrinkOrder[] possibleOrders;  // for random selection of orders, drag in 3-4
    public string wrongOrderDialogue;
    public string correctOrderDialogue;
    public bool isStoryCustomer; // if true, this customer will have a story and be unique
}
