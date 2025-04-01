using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameUIManager : MonoBehaviour
{
    public GameObject deathText;
    public GameObject winText;
    public TextMeshProUGUI starsEarnedText;
    public GameObject winScreenPanel;

    public float deathTextDuration = 2.5f;

    public void ShowDeathText()
    {
        if (deathText != null)
        {
            deathText.SetActive(true);
            StartCoroutine(HideDeathTextAfterDelay());
        }
    }

    private IEnumerator HideDeathTextAfterDelay()
    {
        yield return new WaitForSeconds(deathTextDuration);
        if (deathText != null)
            deathText.SetActive(false);
    }

    public void ShowWinText(int stars)
    {
        if (winScreenPanel != null)
            winScreenPanel.SetActive(true);

        if (winText != null)
            winText.SetActive(true);

        if (starsEarnedText != null)
        {
            starsEarnedText.gameObject.SetActive(true);
            starsEarnedText.text = $"You earned {stars} star{(stars == 1 ? "" : "s")}!";
        }
    }

    // 🕹️ Button Actions
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToHub()
    {
        SceneManager.LoadScene("CentralHub"); 
    }
}

