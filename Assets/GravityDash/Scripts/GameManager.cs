using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { WaitingToStart, Playing, GameOver }
    public GameState CurrentState { get; private set; } = GameState.WaitingToStart;

    public int Score { get; private set; }
    public int BestScore { get; private set; }

    private float scoreTimer;

    public event System.Action<GameState> OnStateChanged;
    public event System.Action<int> OnScoreChanged;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        BestScore = PlayerPrefs.GetInt("BestScore", 0);
    }

    void Update()
    {
        if (CurrentState == GameState.Playing)
        {
            scoreTimer += Time.deltaTime;
            if (scoreTimer >= 1f)
            {
                scoreTimer = 0f;
                Score++;
                OnScoreChanged?.Invoke(Score);
            }
        }

        if (CurrentState == GameState.WaitingToStart)
        {
            bool pressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
            bool tapped  = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            if (pressed || tapped) StartGame();
        }
    }

    public void StartGame()
    {
        Score = 0;
        scoreTimer = 0f;
        SetState(GameState.Playing);
    }

    public void TriggerGameOver()
    {
        if (CurrentState != GameState.Playing) return;
        if (Score > BestScore)
        {
            BestScore = Score;
            PlayerPrefs.SetInt("BestScore", BestScore);
            PlayerPrefs.Save();
        }
        SetState(GameState.GameOver);
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    void SetState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
    }
}