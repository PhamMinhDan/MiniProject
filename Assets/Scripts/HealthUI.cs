using UnityEngine;
using TMPro;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText;
    private PlayerHealthUnityEvent playerHealth;

    private void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealthUnityEvent>();
        if (playerHealth != null)
        {
            playerHealth.onHealthChanged.AddListener(UpdateHealth);
            UpdateHealth(playerHealth.CurrentHealth);
        }
    }

    private void UpdateHealth(float current)
    {
        if (healthText != null)
        {
            healthText.text = $"HP: {current:F0}/{playerHealth.MaxHealth:F0}";
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.onHealthChanged.RemoveListener(UpdateHealth);
    }
}