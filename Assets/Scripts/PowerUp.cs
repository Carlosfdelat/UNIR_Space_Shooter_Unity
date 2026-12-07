
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PowerUp : MonoBehaviour
{
    public enum PowerUpType
    {
        DoubleShot
    }

    [Header("Tipo de mejora")]
    [SerializeField]
    private PowerUpType powerUpType =
        PowerUpType.DoubleShot;

    [Header("Configuracion")]
    [SerializeField] private float duration = 10f;
    [SerializeField] private float speed = 2f;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private bool collected = false;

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

        Vector3 viewportPosition =
            mainCamera.WorldToViewportPoint(transform.position);

        if (viewportPosition.x < -0.1f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
            return;

        PlayerShooting player =
            other.GetComponentInParent<PlayerShooting>();

        if (player == null)
            return;

        collected = true;

        switch (powerUpType)
        {
            case PowerUpType.DoubleShot:
                player.ActivateDoubleShot(duration);
                break;
        }

        AudioManager.Instance?.PlayPowerUp();

        Destroy(gameObject);
    }
}

