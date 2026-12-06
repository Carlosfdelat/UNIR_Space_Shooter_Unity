
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float maxLifetime = 5f;

    private Rigidbody2D rb;
    private Camera mainCamera;

    private Vector2 direction = Vector2.right;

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
}
