using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform spawnPoint1;
    [SerializeField] private Transform spawnPoint2;

    [SerializeField] private float fireInterval = 0.2f;

    private float nextFireTime = 0f;

    void Update()
    {
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.spaceKey.isPressed &&
            Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireInterval;
        }
    }

    void Shoot()
    {
        CreateProjectile(spawnPoint1);
        CreateProjectile(spawnPoint2);

        // Reproducir un sonido por cada ráfaga.
        AudioManager.Instance?.PlayPlayerShoot();
    }

    void CreateProjectile(Transform spawnPoint)
    {
        Projectile projectile = Instantiate(
            projectilePrefab,
            spawnPoint.position,
            projectilePrefab.transform.rotation
        );

        projectile.SetDirection(Vector2.right);
    }
}