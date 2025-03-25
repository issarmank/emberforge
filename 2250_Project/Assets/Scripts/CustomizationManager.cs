using UnityEngine;
using UnityEngine.UI;

public class CustomizationManager : MonoBehaviour
{
    public GameObject customizationPanel;
    public Renderer playerRenderer;

    public void ToggleCustomizationPanel()
    {
        customizationPanel.SetActive(!customizationPanel.activeSelf);
    }

    // Base method that takes a Color
    public void SetSkinTone(Color tone)
    {
        if (playerRenderer != null)
        {
            playerRenderer.material.color = tone;
        }
    }

    // Wrapper for Skin Tone Option 1
    public void SetSkinToneOption1()
    {
        // Example color - adjust as needed
        SetSkinTone(new Color(1f, 0.8f, 0.6f));
    }

    // Wrapper for Skin Tone Option 2
    public void SetSkinToneOption2()
    {
        SetSkinTone(new Color(0.8f, 0.6f, 0.4f));
    }

    // Wrapper for Skin Tone Option 3
    public void SetSkinToneOption3()
    {
        SetSkinTone(new Color(0.6f, 0.4f, 0.2f));
    }
    
    public void SaveAndCloseCustomization()
    {
        // (Optional) Put any "save" logic here, like storing selected colors or player preferences
    
        // Then hide the panel
        customizationPanel.SetActive(false);
    }
}
