using UnityEngine;

public class Coin : MonoBehaviour
{
    public static Coin Instance { get; private set; }
    public int totalCoins = 0;
    [SerializeField] private TMPro.TextMeshProUGUI moneyUI;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        UpdateCoinUI();
    }
    public void AddCoins(int amount)
    {
        totalCoins += amount;
        Debug.Log("Total Coins: " + totalCoins);
        UpdateCoinUI();
    }
    public void SpendCoins(int amount)
    {
        if (totalCoins >= amount)
        {
            totalCoins -= amount;
            Debug.Log("Total Coins: " + totalCoins);
            UpdateCoinUI();
        }
        else
        {
            Debug.Log("Not enough coins!");
        }
    }
    public void UpdateCoinUI()
    {
        // Update the coin UI here
        moneyUI.text = totalCoins.ToString();
    }
    public int GetCurrentCoin()
    {
        return totalCoins;
    }
}
