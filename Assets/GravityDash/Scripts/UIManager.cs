using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text scoreText;
    public Text bestText;
    public GameObject tapToStartPanel;
    public GameObject gameOverPanel;
    public Text gameOverScoreText;
    public Text gameOverBestText;
    public Button playAgainButton;

    void Start()
    {
        GameManager.Instance.OnStateChanged += HandleStateChanged;
        GameManager.Instance.OnScoreChanged += UpdateScore;
        UpdateBest();
        UpdateScore(0);
        HandleStateChanged(GameManager.Instance.CurrentState);
        playAgainButton.onClick.AddListener(GameManager.Instance.RestartGame);
    }

    void HandleStateChanged(GameManager.GameState state)
    {
        tapToStartPanel.SetActive(state == GameManager.GameState.WaitingToStart);
        gameOverPanel.SetActive(state == GameManager.GameState.GameOver);
        if (state == GameManager.GameState.GameOver)
        {
            UpdateBest();
            gameOverScoreText.text = "Score: " + GameManager.Instance.Score;
            gameOverBestText.text  = "Best: "  + GameManager.Instance.BestScore;
        }
    }

    void UpdateScore(int score) { scoreText.text = "Score: " + score; }
    void UpdateBest()           { bestText.text  = "Best: "  + GameManager.Instance.BestScore; }

    void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnStateChanged -= HandleStateChanged;
        GameManager.Instance.OnScoreChanged -= UpdateScore;
    }
}
