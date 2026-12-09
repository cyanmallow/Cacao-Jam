using UnityEngine;
using Yarn.Unity;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;

    public static DialogueManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }

    public async YarnTask StartConversation(string conversationName)
    {
        await dialogueRunner.RunDialogue(conversationName);
    }
}
