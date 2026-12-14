using UnityEngine;
using UnityEngine.UIElements;

public class CheckGameOver : MonoBehaviour
{
    private UIDocument UIdocument;
    private VisualElement deathScreen;
    private Button quitButton;

    private void Start()
    {
        UIdocument = GetComponent<UIDocument>();
        deathScreen = UIdocument.rootVisualElement.Q<VisualElement>("DeathScreen");
        quitButton = deathScreen.Q<Button>("QuitButton");
        quitButton.clicked += () => UnityEngine.SceneManagement.SceneManager.LoadScene(0);

        TimeManager.OnNewDay += CheckMoney;
        deathScreen.style.display = DisplayStyle.None;

    }
    private void CheckMoney()
    {
        if (Coin.Instance.totalCoins < 0)
        {
            GameOverScene();
        }
    }

    private void GameOverScene()
    {
        deathScreen.style.display = DisplayStyle.Flex;
    }

}
