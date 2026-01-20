using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class PlayerHealthUnityEvent : MonoBehaviour
{
    [Header("Cài đặt máu")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    // UnityEvents - bind trong Inspector
    [SerializeField] public UnityEvent<float> onHealthChanged;
    [SerializeField] public UnityEvent onDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        onHealthChanged?.Invoke(currentHealth);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        Debug.Log($"Player bị bắn - máu còn: {currentHealth}/{maxHealth}");

        onHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0f && !isDead)
        {
            isDead = true;
            Debug.Log("<color=red>PLAYER ĐÃ CHẾT → GAME OVER!</color>");
            onDeath?.Invoke();
        }
    }

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;  // Thêm getter để Turret check
}