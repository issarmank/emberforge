using UnityEngine;

public class ArmorShopTrigger : MonoBehaviour
{
    public GameObject shopUIPanel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            shopUIPanel.SetActive(true); // Show "Open Shop" button
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            shopUIPanel.SetActive(false); // Hide "Open Shop" button
        }
    }
}
