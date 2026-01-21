using UnityEngine;
using TMPro; 

public class HealthUI : MonoBehaviour
{
    public TextMeshPro hpText; 
    void OnEnable()
    {
        PlayerHealth.OnHealthChanged += UpdateHealthUI;
        PlayerHealth.OnPlayerDeath += ShowGameOver;
    }

    void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= UpdateHealthUI;
        PlayerHealth.OnPlayerDeath -= ShowGameOver;
    }

    void UpdateHealthUI(int currentHealth)
    {
        if (hpText != null)
        {
            hpText.text = $"HP: {currentHealth}";
            hpText.color = currentHealth < 30 ? Color.red : Color.green;
        }
    }

    void ShowGameOver()
    {
        if (hpText != null)
            hpText.text = "YOU DIED";
    }
}