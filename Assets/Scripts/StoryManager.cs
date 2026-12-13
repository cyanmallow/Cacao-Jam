using UnityEngine;
using UnityEngine.UIElements;
using Yarn.Unity;

public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance { get; private set; }
    UIDocument uiDocument;
    private VisualElement visualElement;
    [SerializeField] private DialogueRunner dialogueRunner;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        uiDocument = GetComponent<UIDocument>();
        visualElement = uiDocument.rootVisualElement;
        visualElement.style.display = DisplayStyle.None;
    }

    public async void StartConversation(string nodeName)
    {
        OnDialogueStart();
        await dialogueRunner.RunDialogue(nodeName);
        OnDialogueEnd();
    }

    public void OnDialogueStart()
    {
        visualElement.style.display = DisplayStyle.Flex;
        GameStateManager.Instance.CurrentState = GameStateManager.GameState.Dialogue;
        Debug.Log("GameState → Dialogue");
    }

    public void OnDialogueEnd()
    {
        visualElement.style.display = DisplayStyle.None;
        GameStateManager.Instance.CurrentState = GameStateManager.GameState.Cafe;
        Debug.Log("GameState → Cafe");
    }
}
