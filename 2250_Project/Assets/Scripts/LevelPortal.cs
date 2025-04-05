using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    public string sceneToLoad;
    public GameObject promptPanel;
    private bool playerInZone = false;
    private PlayerController playerController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = true;
            promptPanel.SetActive(true);
            
            // Get reference to player controller if we don't have it yet
            if (playerController == null)
            {
                playerController = other.GetComponent<PlayerController>();
            }
            
            // Notify player controller to unlock cursor
            if (playerController != null)
            {
                playerController.OnEnterPortal();
            }
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            promptPanel.SetActive(false);
            
            // Notify player controller to lock cursor
            if (playerController != null)
            {
                playerController.OnExitPortal();
            }
        }
    }

    // These methods get called by the UI buttons
    public void ConfirmStartLevel()
    {
        SceneManager.LoadScene(sceneToLoad);
    }

    public void CancelStartLevel()
    {
        promptPanel.SetActive(false);
    }
}