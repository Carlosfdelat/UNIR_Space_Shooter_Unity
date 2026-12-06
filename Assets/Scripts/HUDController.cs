using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Jugador")]
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Interfaz")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text killsText;

    void Start()
    {
        healthSlider.minValue = 0;
        healthSlider.maxValue = playerHealth.MaxHealth;

        UpdateHUD();
    }

    void Update()
    {
        UpdateHUD();
    }

    void UpdateHUD()
    {
        // Actualizar la vida del jugador.
        healthSlider.value = playerHealth.CurrentHealth;

        healthText.text =
            $"{playerHealth.CurrentHealth} / {playerHealth.MaxHealth}";

        // Actualizar puntuacion y enemigos eliminados.
        if (GameManager.Instance != null)
        {
            scoreText.text =
                GameManager.Instance.Score.ToString("D6");

            killsText.text =
                GameManager.Instance.Kills.ToString("D2");
        }
    }
}

