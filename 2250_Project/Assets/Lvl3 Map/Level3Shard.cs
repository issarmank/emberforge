using UnityEngine;
using System;

public class Level3Shard : MonoBehaviour
{
    public AudioClip pickupSound;
    public GameObject collectEffect;
    public float rotationSpeed = 50f;
    
    private void Update()
    {
        // Simple rotation for visual effect
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Play pickup sound if assigned
            if (pickupSound)
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            
            // Play collect effect if assigned
            if (collectEffect != null)
            {
                Instantiate(collectEffect, transform.position, Quaternion.identity);
            }
            
            try
            {
                // First try to use the Level3Manager
                Level3Manager level3Manager = FindObjectOfType<Level3Manager>();
                if (level3Manager != null)
                {
                    level3Manager.ShardCollected();
                    Debug.Log("Level3Manager found and shard collected!");
                }
                // Direct fallback if manager doesn't exist
                else
                {
                    Debug.LogWarning("Level3Manager not found! Triggering win screen directly.");
                    GameUIManager gameUIManager = FindObjectOfType<GameUIManager>();
                    if (gameUIManager != null)
                    {
                        gameUIManager.ShowWinText(3); // Default to 3 stars
                        Debug.Log("Showing win screen directly with 3 stars");
                    }
                    else
                    {
                        Debug.LogError("GameUIManager not found! Cannot show win screen.");
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Error when trying to complete level: " + e.Message);
                // Direct fallback on exception
                GameUIManager gameUIManager = FindObjectOfType<GameUIManager>();
                if (gameUIManager != null)
                {
                    gameUIManager.ShowWinText(3); // Default to 3 stars
                }
            }
            
            // Destroy the shard object
            Destroy(gameObject);
        }
    }
} 