using UnityEngine;

public class AutoFixApplier : MonoBehaviour
{
    // This script will automatically find the player and apply the floating fix
    
    void Start()
    {
        // Find the player by tag
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        
        if (player != null)
        {
            Debug.Log("Found player: " + player.name);
            
            // Apply the wolf health bar fix
            FixWolfHealthBar();
            
            // Apply the player floating fix
            if (player.GetComponent<PlayerFloatingFix>() == null)
            {
                player.AddComponent<PlayerFloatingFix>();
                Debug.Log("Applied PlayerFloatingFix to player");
            }
            else
            {
                Debug.Log("PlayerFloatingFix already applied to player");
            }
        }
        else
        {
            Debug.LogError("Player not found! Make sure the player has the 'Player' tag.");
        }
    }
    
    void FixWolfHealthBar()
    {
        // Find all wolves in the scene
        Wolf[] wolves = FindObjectsOfType<Wolf>();
        
        if (wolves.Length > 0)
        {
            Debug.Log($"Found {wolves.Length} wolves in the scene");
            
            // The Wolf.cs script has already been updated, but we can force a refresh
            foreach (Wolf wolf in wolves)
            {
                // Force the wolf to update its health bar
                wolf.TakeDamage(0); // Take 0 damage to trigger health bar update
                Debug.Log($"Refreshed health bar for wolf: {wolf.name}");
            }
        }
        else
        {
            Debug.Log("No wolves found in the scene");
        }
    }
}