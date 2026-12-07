using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform spawnPoint;

    [SerializeField] private float minFireInterval = 1.5f;
    [SerializeField] private float maxFireInterval = 3f;

    private Camera mainCamera;
    private float timer;

    void Start()
    {
        mainCamera = Camera.main;
        ResetTimer();
    }

    void Update()
    {
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
            return;

        if (mainCamera == null)
            return;

        Vector3 viewport =
            mainCamera.WorldToViewportPoint(transform.position);

        // Disparar solamente dentro de la pantalla.
        if (viewport.x < 0.05f || viewport.x > 0.95f)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            Shoot();
            ResetTimer();
        }
    }

    void ResetTimer()
    {
        timer = Random.Range(
            minFireInterval,
            maxFireInterval
        );
    }

    void Shoot()
    {
        Projectile projectile = Instantiate(
            projectilePrefab,
            spawnPoint.position,
            projectilePrefab.transform.rotation
        );

        projectile.SetDirection(Vector2.left);

        // Reproducir sonido del disparo enemigo.
        AudioManager.Instance?.PlayEnemyShoot();
    }
}