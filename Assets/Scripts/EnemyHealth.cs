
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int maxHealth = 2;

    [Header("Efectos visuales")]
    [SerializeField] private GameObject explosionPrefab;

    [Header("Power-ups")]
    [SerializeField] private PowerUp[] powerUpPrefabs;

    [Range(0f, 1f)]
    [SerializeField] private float powerUpDropChance = 0.15f;

    private int currentHealth;
    private bool isDead;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage, bool awardPoints = true)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die(awardPoints);
        }
    }

    void Die(bool awardPoints)
    {
        isDead = true;

        if (awardPoints)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterEnemyKill();
            }

            TryDropPowerUp();
        }

        // Generar la explosion.
        if (explosionPrefab != null)
        {
            Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        // Reproducir el sonido de explosion.
        AudioManager.Instance?.PlayEnemyExplosion();

        Destroy(gameObject);
    }

    void TryDropPowerUp()
    {
        if (powerUpPrefabs == null ||
            powerUpPrefabs.Length == 0)
            return;

        if (powerUpDropChance <= 0f)
            return;

        if (Random.value > powerUpDropChance)
            return;

        int index = Random.Range(0, powerUpPrefabs.Length);

        PowerUp selectedPowerUp = powerUpPrefabs[index];

        if (selectedPowerUp != null)
        {
            Instantiate(
                selectedPowerUp,
                transform.position,
                Quaternion.identity
            );
        }
    }
}
