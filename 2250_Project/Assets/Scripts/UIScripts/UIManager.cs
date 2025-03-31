using UnityEngine;
using UnityEngine.UI;  
using TMPro;      

public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Slider healthBar;
    public Slider staminaBar;
    public TextMeshProUGUI gemTextTMP; 

    void Start()
    {
        if (gemTextTMP != null && GameManager.Instance != null)
        {
            gemTextTMP.text = GameManager.Instance.totalGems.ToString();
        }
    }
    
    // Update the Health Bar
    public void UpdateHealth(int value)
    {
        // Ensure the slider is not null before updating
        if (healthBar != null)
        {
            healthBar.value = value;
        }
    }

    // Called to update the Stamina Bar
    public void UpdateStamina(int value)
    {
        if (staminaBar != null)
        {
            staminaBar.value = value;
        }
    }

    // Called to update the Gem Counter text
    public void UpdateGems(int value)
    {
        if (gemTextTMP != null)
        {
            gemTextTMP.text = value.ToString();
        }
    }
}
