using UnityEngine;

[CreateAssetMenu(menuName = "Cafe/Customer Data")]
public class CustomerData : ScriptableObject
{
    public string displayName;
    // for normal customers, pick one at random
    [TextArea] public string[] orderLines;
    public bool isNamed;
    public string storyId;
    public Sprite NPCSprite;

    public Property preferredProperty; 
    public BaseDrink preferredBase;
    public int minBonus; // x times preffered properties appear
    public int maxBonus; 
    public int minBaseReward; // get automatically if the drinks base matches the preferredBase
    public int maxBaseReward;
}
