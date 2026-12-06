using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int pointsPerEnemy = 100;

    public int Score { get; private set; }
    public int Kills { get; private set; }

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
    }

    public void RegisterEnemyKill()
    {
        Kills++;
        Score += pointsPerEnemy;

        Debug.Log($"Score: {Score} | Kills: {Kills}");
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
