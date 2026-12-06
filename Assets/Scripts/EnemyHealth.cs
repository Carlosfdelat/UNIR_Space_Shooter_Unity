using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 2;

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

        Destroy(gameObject);
    }
}
