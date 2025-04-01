using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    public string sceneToLoad;
    public GameObject promptPanel;
    private bool playerInZone = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = true;
            promptPanel.SetActive(true);
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            promptPanel.SetActive(false);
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