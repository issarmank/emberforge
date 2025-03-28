using UnityEngine;
using UnityEngine.UI;

public class ArmorShopUI : MonoBehaviour
{
    public GameObject armorShopPanel;
    public Button armor1Button;
    public Button armor2Button;
    public Button armor3Button;
    public Button saveExitButton;

    public int gemsRequiredForArmor1 = 10;
    public int gemsRequiredForArmor2 = 25;
    public int gemsRequiredForArmor3 = 50;

    private PlayerCharacter player;
    public GameObject customizeButton;
    
    private void Start()
    {
        player = FindObjectOfType<PlayerCharacter>();
    }

    private void OnEnable()
    {
        UpdateButtonStates();
    }

    public void OpenShop()
    {
        armorShopPanel.SetActive(true);
        if (customizeButton != null) customizeButton.SetActive(false);
        UpdateButtonStates();
    }

    public void CloseShop()
    {
        armorShopPanel.SetActive(false);
        if (customizeButton != null) customizeButton.SetActive(true);
        PlayerPrefs.Save();
    }

    public void SelectArmor(string armorID)
    {
        if (player != null)
        {
            player.EquipArmor(armorID);
        }
    }

    private void UpdateButtonStates()
    {
        int gems = player != null ? player.gemCount : 0;

        armor1Button.interactable = gems >= gemsRequiredForArmor1;
        armor2Button.interactable = gems >= gemsRequiredForArmor2;
        armor3Button.interactable = gems >= gemsRequiredForArmor3;
    }
}


