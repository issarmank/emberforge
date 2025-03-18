using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    public string sceneToLoad;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Make sure Player has the "Player" tag
        {
            SceneManager.LoadScene(sceneToLoad); // Load the next level
        }
    }
}