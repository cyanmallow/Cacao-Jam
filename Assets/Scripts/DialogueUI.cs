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

    [Header("Typewriter sound")]
    [SerializeField] AudioClip typeSound;
    [SerializeField, Range(0f, 1f)] float typeVolume = 0.4f;
    [SerializeField] int soundEveryNChars = 2;
    [SerializeField] Vector2 pitchRange = new Vector2(0.9f, 1.1f);

    public IEnumerator Type(string line)
    {
        text.text = "";
        var wait = new WaitForSeconds(charDelay);
        int count = 0;

        foreach (char c in line)
        {
            text.text += c;

            if (!char.IsWhiteSpace(c) && !char.IsPunctuation(c))
            {
                if (count % soundEveryNChars == 0 && MusicManager.Instance != null)
                    MusicManager.Instance.PlaySFX(typeSound, typeVolume, Random.Range(pitchRange.x, pitchRange.y));
                count++;
            }

            yield return wait;
        }
    }
}