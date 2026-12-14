using UnityEngine;
using UnityEngine.UIElements;

public class InstructionsUI : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;
    [SerializeField] bool alwaysShow;             // tick this while testing
    [TextArea(5, 12)]
    [SerializeField]
    string instructions =
        "1. Click a customer at the counter to hear their order.\n" +
        "2. Pick a base and up to 3 ingredients, then press Finish.\n" +
        "3. Match the order to earn more coins.\n" +
        "4. Right-click and drag to rotate the camera.\n" +
        "5. Press Esc for settings.";

    const string SeenKey = "instructionsSeen";

    VisualElement overlay;

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;
        overlay = root.Q<VisualElement>("InstructionsOverlay");
        root.Q<Label>("InstructionsText").text = instructions;

        root.Q<Button>("InstructionsClose").clicked += Close;

        bool seen = PlayerPrefs.GetInt(SeenKey, 0) == 1;
        if (alwaysShow || !seen) Open();
        else overlay.style.display = DisplayStyle.None;
    }

    void Open()
    {
        overlay.style.display = DisplayStyle.Flex;
        Time.timeScale = 0f;                       // pause customers and the day clock while reading
    }

    void Close()
    {
        overlay.style.display = DisplayStyle.None;
        Time.timeScale = 1f;
        PlayerPrefs.SetInt(SeenKey, 1);
        PlayerPrefs.Save();
        // after instructions, play the beginning dialogue 'MovingIn'
        StoryManager.Instance?.StartConversation("MovingIn");
    }

    [ContextMenu("Reset first-time flag")]
    void ResetFlag() => PlayerPrefs.DeleteKey(SeenKey);
}