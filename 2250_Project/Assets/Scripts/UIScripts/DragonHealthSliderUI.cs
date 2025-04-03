using UnityEngine;
using UnityEngine.UI;

public class DragonHealthSliderUI : MonoBehaviour
{
    // Reference to the Slider component used as the health bar.
    public Slider healthSlider;

    // Reference to the DragonBoss in the scene.
    private DragonBoss dragon;

    // Store the dragon's maximum health at start.
    private float maxHealth;

    void Start()
    {
        // Locate the DragonBoss in the scene.
        dragon = FindObjectOfType<DragonBoss>();

        if (dragon != null)
        {
            // Assume the initial health is the maximum health.
            maxHealth = dragon.health;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }
        else
        {
            Debug.LogWarning("DragonBoss not found. Please ensure the boss is active in the scene.");
        }
    }

    void Update()
    {
        // If the dragon is null or its health reaches 0, hide the health bar.
        if (dragon == null || dragon.health <= 0)
        {
            if (gameObject.activeSelf)
                gameObject.SetActive(false);
            return;
        }

        // Update the slider's value to reflect the dragon's current health.
        healthSlider.value = dragon.health;
    }
}
