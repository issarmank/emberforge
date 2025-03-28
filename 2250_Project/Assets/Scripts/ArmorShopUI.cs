using UnityEngine;
using UnityEngine.UI;

public class ArmorShopUI : MonoBehaviour
{
    // Reference to the XPManager (drag the GameObject with XPManager into this field)
    public XPManager xpManager;

    // Reference to the new armor button in your Armor Shop UI
    public Button newArmorButton;

    void Start()
    {
        // Update the button's interactability when the shop is first opened
        UpdateArmorButton();
    }

    // This method checks the flag and updates the button state accordingly.
    public void UpdateArmorButton()
    {
        if (xpManager != null && newArmorButton != null)
        {
            // Enable the button if armor is unlocked, otherwise disable it.
            newArmorButton.interactable = xpManager.isArmorUnlocked;
        }
    }
}