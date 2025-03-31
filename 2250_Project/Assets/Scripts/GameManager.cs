using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalGems; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persist between scenes
        }
        else
        {
            Destroy(gameObject); // Avoid duplicates
        }
    }

    public void AddGems(int amount)
    {
        totalGems += amount;
        Debug.Log("🪙 GameManager totalGems: " + totalGems);
    }
}

