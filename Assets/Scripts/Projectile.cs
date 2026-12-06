using UnityEngine;

public enum ProjectileFaction
{
    Player,
    Enemy
}

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float maxLifetime = 5f;
    [SerializeField] private int damage = 1;

    [SerializeField]
    private ProjectileFaction faction = ProjectileFaction.Player;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private Vector2 direction = Vector2.right;
    private bool hasHit = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    void Start()
    {
        Destroy(gameObject, maxLifetime);
    }

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(
            rb.position +
            direction * speed * Time.fixedDeltaTime
        );
    }

    void Update()
    {
        if (mainCamera == null)
            return;

        Vector3 viewport =
            mainCamera.WorldToViewportPoint(transform.position);

        if (viewport.x < -0.1f ||
            viewport.x > 1.1f ||
            viewport.y < -0.1f ||
            viewport.y > 1.1f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        if (faction == ProjectileFaction.Player)
        {
            EnemyHealth enemy =
                other.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                hasHit = true;
                enemy.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
        else if (faction == ProjectileFaction.Enemy)
        {
            PlayerHealth player =
                other.GetComponentInParent<PlayerHealth>();

            if (player != null)
            {
                hasHit = true;
                player.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}