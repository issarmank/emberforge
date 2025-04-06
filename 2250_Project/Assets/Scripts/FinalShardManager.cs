using UnityEngine;

public class FinalShardManager : MonoBehaviour
{
    public static FinalShardManager Instance;
    
    // Flag that will be true if the final shard has been collected
    public bool finalShardCollected = false;

    private void Awake()
    {
       
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persist between scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
