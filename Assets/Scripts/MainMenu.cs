using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using System.Collections;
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
        ScreenFader.Instance.FadeThrough(() => SceneManager.LoadScene(1), 0.8f, 0.5f);
        //SceneManager.LoadScene(1);
    }
    private void QuitGame()
    {
        Application.Quit();
    }
    //IEnumerator LoadGame()
    //{
    //    yield return ScreenFader.Instance.FadeToBlack(0.8f);
    //    SceneManager.LoadScene(1);
    //}
}
