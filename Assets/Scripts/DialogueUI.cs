using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [SerializeField] UIDocument uiDocument;
    [SerializeField] float charDelay = 0.03f;

    VisualElement panel;
    Label text;

    void Awake() => Instance = this;

    void OnEnable()
    {
        panel = uiDocument.rootVisualElement.Q<VisualElement>("DialoguePanel");
        text = uiDocument.rootVisualElement.Q<Label>("DialogueText");
        panel.pickingMode = PickingMode.Ignore;   // don't swallow clicks meant for the world
        Hide();
    }

    public void Show()
    {
        panel.style.display = DisplayStyle.Flex;
        //TimeManager.Instance.paused = true;
    }
    public void Hide()
    {
        panel.style.display = DisplayStyle.None;
        //TimeManager.Instance.paused = false;
    }

    public IEnumerator Type(string line)
    {
        text.text = "";
        var wait = new WaitForSeconds(charDelay);
        foreach (char c in line)
        {
            text.text += c;
            yield return wait;
        }
    }
}