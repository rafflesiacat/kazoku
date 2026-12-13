using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("Health Bar")]
    [SerializeField] private Image healthBarFill;

    [Header("Health Text")]
    [SerializeField] private TMP_Text healthText;

    private const int BASE_HEALTH = 10000;

    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        float healthPercentage = Mathf.Clamp01(
            (float)currentHealth / BASE_HEALTH
        );

        healthBarFill.fillAmount = healthPercentage;

        healthText.text = currentHealth + " / " + maxHealth;
    }
}

