using UnityEngine;
using UnityEngine.UIElements;

public class Coin : MonoBehaviour
{
    public static Coin Instance { get; private set; }
    public int totalCoins = 0;
    [SerializeField] UIDocument uiDocument;
    Label coinText;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        coinText = uiDocument.rootVisualElement.Q<Label>("MoneyLabel");
        if (coinText == null) Debug.LogError("MoneyLabel not found in the UIDocument");
        UpdateCoinUI();
    }
    public void AddCoins(int amount)
    {
        totalCoins += amount;
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlaySFX(MusicManager.Instance.coinSound);
        UpdateCoinUI();
    }
    public void SpendCoins(int amount)
    {
        totalCoins -= amount;
        Debug.Log("Total Coins: " + totalCoins);
        UpdateCoinUI();
    }
    public void UpdateCoinUI()
    {
        // Update the coin UI here
        if (coinText != null) 
            coinText.text = "Money: " + totalCoins.ToString();
    }
}
