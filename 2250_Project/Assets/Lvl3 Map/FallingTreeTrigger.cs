using UnityEngine;

public class FallingTreeTrigger : MonoBehaviour
{
    [Header("Tree Settings")]
    [Tooltip("The tree object that will be rotated to fall")]
    public GameObject treeToFall;
    [Tooltip("The rotation speed of the falling tree")]
    public float rotationSpeed = 30f;
    [Tooltip("The target rotation angle on X axis for the fallen tree")]
    public float targetRotationAngle = 90f;
    private bool isTreeFalling = false;
    private bool hasTriggered = false;

    [Header("Blocking Path")]
    [Tooltip("The collider that will block the player from going back")]
    public GameObject blockingCollider;
    
    [Header("Player Spawn")]
    [Tooltip("The new spawn point for the player")]
    public Transform newSpawnPoint;
    
    [Header("Optional")]
    [Tooltip("Sound to play when the tree falls")]
    public AudioClip fallingTreeSound;
    private AudioSource audioSource;

    private void Start()
    {
        // Setup initial state
        if (blockingCollider != null)
        {
            blockingCollider.SetActive(false);
        }
        
        // Get or add AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && fallingTreeSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Update()
    {
        // Handle tree rotation if it's falling
        if (isTreeFalling && treeToFall != null)
        {
            // Get current rotation
            Vector3 currentRotation = treeToFall.transform.eulerAngles;
            
            // Calculate target rotation
            float targetX = currentRotation.x > 180 ? targetRotationAngle : targetRotationAngle;
            
            // If the tree hasn't reached the target angle
            if (Mathf.Abs(currentRotation.x - targetX) > 1f)
            {
                // Calculate new rotation
                float newXRotation = Mathf.MoveTowards(currentRotation.x, targetX, rotationSpeed * Time.deltaTime);
                
                // Apply the rotation
                treeToFall.transform.eulerAngles = new Vector3(newXRotation, currentRotation.y, currentRotation.z);
            }
            else
            {
                // Tree has finished falling
                isTreeFalling = false;
                
                // Enable the blocking collider to prevent going back
                if (blockingCollider != null)
                {
                    blockingCollider.SetActive(true);
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the entering object is the player
        if (other.CompareTag("Player") && !hasTriggered)
        {
            // Set flag to prevent multiple triggering
            hasTriggered = true;
            
            // Start the tree falling animation
            if (treeToFall != null)
            {
                isTreeFalling = true;
                
                // Play the sound if available
                if (audioSource != null && fallingTreeSound != null)
                {
                    audioSource.PlayOneShot(fallingTreeSound);
                }
            }
            
            // Update the player's spawn point directly in their PlayerCharacter component
            PlayerCharacter playerCharacter = other.GetComponent<PlayerCharacter>();
            if (playerCharacter != null && newSpawnPoint != null)
            {
                playerCharacter.spawnPoint = newSpawnPoint;
                Debug.Log("Player spawn point updated to: " + newSpawnPoint.name);
            }
            else
            {
                Debug.LogWarning("Could not update player spawn point: PlayerCharacter component or newSpawnPoint not found");
            }
            
            // Disable the trigger to prevent re-triggering
            GetComponent<Collider>().enabled = false;
        }
    }
} 