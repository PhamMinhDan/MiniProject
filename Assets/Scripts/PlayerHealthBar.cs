using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private Slider healthSlider; // Kéo HealthSlider vào đây

    private PlayerHealthUnityEvent playerHealth;

    private void Start()
    {
        playerHealth = GetComponentInParent<PlayerHealthUnityEvent>(); // Tìm ở parent (Player)
        if (playerHealth != null)
        {
            playerHealth.onHealthChanged.AddListener(UpdateHealthBar);
            UpdateHealthBar(playerHealth.CurrentHealth);
        }
    }

    private void UpdateHealthBar(float current)
    {
        if (healthSlider != null)
        {
            healthSlider.value = current / playerHealth.MaxHealth;
        }
    }
}