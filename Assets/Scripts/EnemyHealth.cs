using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int maxHealth = 2;

    [Header("Efectos visuales")]
    [SerializeField] private GameObject explosionPrefab;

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

        if (awardPoints && GameManager.Instance != null)
        {
            GameManager.Instance.RegisterEnemyKill();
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
}
