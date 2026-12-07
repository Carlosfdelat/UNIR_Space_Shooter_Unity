using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Efectos de sonido")]
    [SerializeField] private AudioClip playerShoot;
    [SerializeField] private AudioClip enemyShoot;
    [SerializeField] private AudioClip enemyExplosion;
    [SerializeField] private AudioClip playerExplosion;
    [SerializeField] private AudioClip powerUp;

    [Header("Volumen de efectos")]
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 0.7f;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip, volume * sfxVolume);
    }

    public void PlayPlayerShoot()
    {
        PlaySound(playerShoot, 0.25f);
    }

    public void PlayEnemyShoot()
    {
        PlaySound(enemyShoot, 0.10f);
    }

    public void PlayEnemyExplosion()
    {
        PlaySound(enemyExplosion, 0.7f);
    }

    public void PlayPlayerExplosion()
    {
        PlaySound(playerExplosion, 1f);
    }

    public void PlayPowerUp()
    {
        PlaySound(powerUp, 0.8f);
    }
}
