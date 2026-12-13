using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    public enum GameState
    {
        Dialogue,
        Cafe,
        Menu
    }
    public GameState CurrentState = GameState.Cafe;

}
