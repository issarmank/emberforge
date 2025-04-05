using UnityEngine;
using UnityEngine.UI;

public class CustomizationManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject customizationPanel;

    [Header("Player References")]
    public Renderer playerRenderer;        
    public Material[] skinToneMaterials;    

    private int currentSkinToneIndex = 0;    

    void Start()
    {
        int savedIndex = PlayerPrefs.GetInt("SkinToneIndex", 0);

        // Validate and apply the saved index
        if (skinToneMaterials != null && savedIndex >= 0 && savedIndex < skinToneMaterials.Length)
        {
            currentSkinToneIndex = savedIndex;
            playerRenderer.material = skinToneMaterials[savedIndex];
        }
        
        // Make sure the panel is hidden at start
        customizationPanel.SetActive(false);
    }
    
    void Update()
    {
        // Check for P key press to toggle customization panel
        if (Input.GetKeyDown(KeyCode.P))
        {
            ToggleCustomizationPanel();
        }
    }
    
    public void ToggleCustomizationPanel()
    {
        bool isActive = customizationPanel.activeSelf;
        customizationPanel.SetActive(!isActive);
    }
    
    public void SetSkinTone(int index)
    {
        if (skinToneMaterials != null && index >= 0 && index < skinToneMaterials.Length)
        {
            currentSkinToneIndex = index;
            playerRenderer.material = skinToneMaterials[index];
        }
    }
    
    public void SetSkinToneOption1()
    {
        SetSkinTone(0);
    }
    
    public void SetSkinToneOption2()
    {
        SetSkinTone(1);
    }
    
    public void SetSkinToneOption3()
    {
        SetSkinTone(2);
    }
    
    public void SaveAndCloseCustomization()
    {
        // Store the current skin tone index in PlayerPrefs
        PlayerPrefs.SetInt("SkinToneIndex", currentSkinToneIndex);
        PlayerPrefs.Save();

        // Hide the customization panel
        customizationPanel.SetActive(false);
    }
}
