using UnityEngine;

public class ArmorShopTrigger : MonoBehaviour
{
    // Assign this in the Inspector to your ArmorShopPanel
    public GameObject armorShopPanel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (armorShopPanel != null)
            {
                armorShopPanel.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (armorShopPanel != null)
            {
                armorShopPanel.SetActive(false);
            }
        }
    }
}
