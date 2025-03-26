using UnityEngine;
using UnityEngine.UI;

public class CharacterCustomization : MonoBehaviour
{
    // Reference to the Renderer component of the character
    public Renderer characterRenderer;
    
    // Array of materials representing different outfits or colors
    public Material[] outfitMaterials;
    
    // UI Dropdown to select an outfit
    public Dropdown outfitDropdown;

    void Start()
    {
        // Ensure that a dropdown is assigned before adding a listener
        if (outfitDropdown != null)
        {
            // Populate the dropdown options based on the number of materials (optional)
            outfitDropdown.ClearOptions();
            for (int i = 0; i < outfitMaterials.Length; i++)
            {
                outfitDropdown.options.Add(new Dropdown.OptionData("Outfit " + (i + 1)));
            }

            // Set up the listener to respond to value changes
            outfitDropdown.onValueChanged.AddListener(OnOutfitChanged);
        }
    }

    // Called when the dropdown value changes
    public void OnOutfitChanged(int index)
    {
        if (characterRenderer != null && outfitMaterials != null && index < outfitMaterials.Length)
        {
            // Change the material of the character's renderer
            characterRenderer.material = outfitMaterials[index];
        }
    }
}

