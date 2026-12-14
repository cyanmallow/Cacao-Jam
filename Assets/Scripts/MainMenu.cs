using System;
using UnityEngine;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{
    private UIDocument uIdocument;
    private Button startButton;
    private Button quitButton;

    void Start()
    {
        uIdocument = GetComponent<UIDocument>();

        startButton = uIdocument.rootVisualElement.Q<Button>("StartButton");
        startButton.clicked += OnStartButtonClicked;

        quitButton = uIdocument.rootVisualElement.Q<Button>("QuitButton");
        quitButton.clicked += QuitGame;

    }

    private void OnStartButtonClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1); 
    }
    private void QuitGame()
    {
        Application.Quit();
    }
}
