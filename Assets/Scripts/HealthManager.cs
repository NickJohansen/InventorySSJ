using UnityEngine;
using TMPro;

public class HealthManager : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private RectTransform healthBar;
    [SerializeField] private TextMeshProUGUI healthText;
    
    private int currentHealth;
    private float maxBarWidth;

    void Start()
    {
        currentHealth = maxHealth;
        
        if (healthBar != null)
        {
            maxBarWidth = healthBar.rect.width;
        }
        
        UpdateHealthDisplay();
    }

    void Update()
    {
    }


    public void AddHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        UpdateHealthDisplay();
    }

    public void RemoveHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        UpdateHealthDisplay();
    }

    public void SetHealth(int amount)
    {
        currentHealth = Mathf.Clamp(amount, 0, maxHealth);
        UpdateHealthDisplay();
    }

    private void UpdateHealthDisplay()
    {
        // Update health bar width (moves from right to left)
        if (healthBar != null)
        {
            float healthPercentage = (float)currentHealth / maxHealth;
            healthBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxBarWidth * healthPercentage);
        }

        // Update health text
        if (healthText != null)
        {
            healthText.text = $"{currentHealth} / {maxHealth}";
        }
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth;
    }
}
