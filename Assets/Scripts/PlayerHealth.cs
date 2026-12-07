using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida y dano")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int collisionDamage = 20;
    [SerializeField] private float invulnerabilityTime = 0.5f;

    [Header("Efectos visuales")]
    [SerializeField] private GameObject explosionPrefab;

    private int currentHealth;
    private bool isDead;
    private float nextDamageTime;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || Time.time < nextDamageTime)
            return;

        currentHealth = Mathf.Max(
            0, currentHealth - damage
        );

        nextDamageTime =
            Time.time + invulnerabilityTime;

        Debug.Log("Vida del jugador: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyHealth enemy =
            other.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            TakeDamage(collisionDamage);
            enemy.TakeDamage(int.MaxValue, false);
        }
    }

    void Die()
    {
        isDead = true;

        // Generar la explosion del jugador.
        if (explosionPrefab != null)
        {
            Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        // Reproducir el sonido de explosion.
        AudioManager.Instance?.PlayPlayerExplosion();

        gameObject.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.EndGame();
        }
    }
}