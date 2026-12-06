using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 3f;

    private Rigidbody2D rb;
    private Camera mainCamera;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    void FixedUpdate()
    {
        rb.MovePosition(
            rb.position +
            Vector2.left * speed * Time.fixedDeltaTime
        );
    }

    void Update()
    {
        if (mainCamera == null)
            return;

        Vector3 viewport =
            mainCamera.WorldToViewportPoint(transform.position);

        if (viewport.x < -0.1f)
        {
            Destroy(gameObject);
        }
    }
}