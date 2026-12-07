
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("Proyectil")]
    [SerializeField] private Projectile projectilePrefab;

    [Header("Puntos de disparo")]
    [SerializeField] private Transform spawnPointCenter;
    [SerializeField] private Transform spawnPoint1;
    [SerializeField] private Transform spawnPoint2;

    [Header("Configuracion de disparo")]
    [SerializeField] private float fireInterval = 0.2f;

    private float nextFireTime = 0f;
    private float doubleShotEndTime = 0f;

    public bool IsDoubleShotActive =>
        Time.time < doubleShotEndTime;

    public float DoubleShotRemainingTime =>
        Mathf.Max(0f, doubleShotEndTime - Time.time);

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
        if (IsDoubleShotActive)
        {
            CreateProjectile(spawnPoint1);
            CreateProjectile(spawnPoint2);
        }
        else
        {
            CreateProjectile(spawnPointCenter);
        }

        // Un sonido por cada rafaga.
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

    public void ActivateDoubleShot(float duration)
    {
        doubleShotEndTime = Time.time + duration;
    }
}
