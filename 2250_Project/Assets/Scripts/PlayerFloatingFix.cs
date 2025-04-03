using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerFloatingFix : MonoBehaviour
{
    private CharacterController characterController;
    
    void Awake()
    {
        // Get the character controller
        characterController = GetComponent<CharacterController>();
        
        // Apply fixes immediately
        FixFloatingIssue();
    }
    
    void FixFloatingIssue()
    {
        Debug.Log("Applying player floating fix...");
        
        // Fix 1: Adjust the CharacterController settings
        if (characterController != null)
        {
            // Store original values for logging
            Vector3 originalCenter = characterController.center;
            float originalHeight = characterController.height;
            float originalRadius = characterController.radius;
            float originalSkinWidth = characterController.skinWidth;
            
            // Adjust the character controller to be properly grounded
            // Set the center to half the height to ensure the bottom is at the character's feet
            characterController.center = new Vector3(0, characterController.height / 2, 0);
            
            // Optionally adjust other parameters if needed
            characterController.skinWidth = 0.08f; // Default value
            
            Debug.Log($"Adjusted CharacterController: Center from {originalCenter} to {characterController.center}, " +
                      $"Height: {originalHeight}, Radius: {originalRadius}, SkinWidth from {originalSkinWidth} to {characterController.skinWidth}");
        }
        
        // Fix 2: Check for any CapsuleCollider components that might be causing the issue
        CapsuleCollider[] capsuleColliders = GetComponentsInChildren<CapsuleCollider>(true);
        foreach (CapsuleCollider capsule in capsuleColliders)
        {
            // If this is not the main character controller and it's positioned below the player
            if (capsule.center.y < 0 || capsule.transform.localPosition.y < 0)
            {
                Debug.Log($"Found potential floating cause: {capsule.gameObject.name} with capsule collider at position {capsule.transform.localPosition}");
                
                // Disable the collider
                capsule.enabled = false;
                Debug.Log($"Disabled capsule collider on {capsule.gameObject.name}");
            }
        }
        
        // Fix 3: Check for any child objects with "Capsule" in their name
        Transform[] allChildren = GetComponentsInChildren<Transform>(true);
        foreach (Transform child in allChildren)
        {
            if (child.name.Contains("Capsule") && child.gameObject != gameObject)
            {
                Debug.Log($"Found potential floating cause: {child.gameObject.name} at position {child.localPosition}");
                
                // Disable the GameObject
                child.gameObject.SetActive(false);
                Debug.Log($"Disabled GameObject {child.gameObject.name}");
            }
        }
        
        Debug.Log("Player floating fix applied");
    }
}