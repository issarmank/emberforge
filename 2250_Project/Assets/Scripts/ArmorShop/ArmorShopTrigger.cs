using UnityEngine;

public class ArmorShopTrigger : MonoBehaviour
{
    public GameObject shopUIPanel;
    private PlayerController playerController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            shopUIPanel.SetActive(true); // Show "Open Shop" button
            
            // Get reference to player controller if we don't have it yet
            if (playerController == null)
            {
                playerController = other.GetComponent<PlayerController>();
            }
            
            // Notify player controller to unlock cursor
            if (playerController != null)
            {
                playerController.OnEnterPortal(); // Reusing the portal enter method for cursor unlocking
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            shopUIPanel.SetActive(false); // Hide "Open Shop" button
            
            // Notify player controller to lock cursor
            if (playerController != null)
            {
                playerController.OnExitPortal(); // Reusing the portal exit method for cursor locking
            }
        }
    }
}
