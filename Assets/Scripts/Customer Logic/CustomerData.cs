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

    public Property preferredProperty; // preferences
    public int minBonus; // x times preffered properties appear
    public int maxBonus; // x times preffered properties appear
    public int minBaseReward; // get automatically if there exists preffered properties in the drink
    public int maxBaseReward; // get automatically if there exists preffered properties in the drink
}
