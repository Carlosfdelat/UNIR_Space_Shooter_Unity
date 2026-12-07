
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public enum GameState
{
    Playing,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Puntuación")]
    [SerializeField] private int pointsPerEnemy = 100;

    [Header("Interfaz Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalKillsText;

    public int Score { get; private set; }
    public int Kills { get; private set; }

    public GameState State { get; private set; }

    public bool IsPlaying => State == GameState.Playing;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Score = 0;
        Kills = 0;

        State = GameState.Playing;
        Time.timeScale = 1f;

        gameOverPanel.SetActive(false);
    }
    public void ExitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    public void RegisterEnemyKill()
    {
        if (!IsPlaying)
            return;

        Kills++;
        Score += pointsPerEnemy;

        Debug.Log($"Score: {Score} | Kills: {Kills}");
    }

    public void EndGame()
    {
        if (!IsPlaying)
            return;

        State = GameState.GameOver;

        Time.timeScale = 0f;

        finalScoreText.text = Score.ToString("D6");

        finalKillsText.text =
            $"Enemigos eliminados: {Kills:D2}";

        gameOverPanel.SetActive(true);

        Debug.Log(
            $"GAME OVER | Score: {Score} | Kills: {Kills}"
        );
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}

