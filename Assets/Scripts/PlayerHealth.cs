using UnityEngine;
using System; 
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public static event Action<int> OnHealthChanged;

    public static event Action OnPlayerDeath;

    public UnityEvent OnDeath_UnityEvent;

    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"Player bị đánh! Máu còn: {currentHealth}");

        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnPlayerDeath?.Invoke(); 
            Debug.Log("GAME OVER");
            OnDeath_UnityEvent?.Invoke();
        }
    }
}