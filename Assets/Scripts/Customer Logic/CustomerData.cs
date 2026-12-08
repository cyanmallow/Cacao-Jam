using UnityEngine;

[CreateAssetMenu(menuName = "Cafe/Customer Data")]
public class CustomerData : ScriptableObject
{
    public string displayName;
    public bool isNamed;
    // used to track unlocks
    public string storyId;
    // for normal customers, pick one at random
    [TextArea] public string[] orderLines;
    // or a prefab/sprite, whatever you use
    public Material material;

    public Property preferredProperty; // preferences
    public int preferredAmount; // x times preffered properties appear
    public int baseReward; // get automatically if there exists preffered properties in the drink
}
