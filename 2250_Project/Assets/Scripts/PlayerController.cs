using UnityEngine;
using DialogueEditor;

public class PlayerController : MonoBehaviour
{
    public float mouseSensitivity = 2f;
    public Transform playerCamera;
    private float verticalRotation = 0f;
    private bool isCursorLocked = true;
    private bool isLevelComplete = false;
    private bool isInPortalZone = false;
    private bool isCustomizationOpen = false;

    // Reference to the customization panel
    private GameObject customizationPanel;

    void Start()
    {
        // Lock cursor at start
        LockCursor();
        
        // Find the customization panel in the scene
        CustomizationManager customizationManager = FindObjectOfType<CustomizationManager>();
        if (customizationManager != null)
        {
            customizationPanel = customizationManager.customizationPanel;
        }
    }

    void Update()
    {
        // Update customization panel status
        if (customizationPanel != null)
        {
            isCustomizationOpen = customizationPanel.activeSelf;
        }

        // Check if conversation manager exists and is active
        bool isInConversation = ConversationManager.Instance != null && ConversationManager.Instance.IsConversationActive;

        if (!isInConversation && !isLevelComplete && !isInPortalZone && !isCustomizationOpen)
        {
            // Only rotate if not in conversation or portal zone or customization
            HandleRotation();
            
            // Lock cursor if escaped from conversation or portal
            if (!isCursorLocked)
            {
                LockCursor();
            }
        }
        else
        {
            // Unlock cursor during conversation or in portal zone or customization
            if (isCursorLocked)
            {
                UnlockCursor();
            }
        }

        // Manual cursor lock toggle (for testing)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isCursorLocked)
                UnlockCursor();
            else
                LockCursor();
        }
    }

    void HandleRotation()
    {
        if (!isCursorLocked) return;

        // Get mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        

        // Rotate the camera up/down
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);
        playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);

        // Rotate the player left/right
        transform.Rotate(Vector3.up * mouseX);
        
        
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isCursorLocked = true;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isCursorLocked = false;
    }
    
    public void OnLevelComplete()
    {
        isLevelComplete = true;
        UnlockCursor(); // unlocks the cursor to allow UI interaction
    }
    

    public void OnEnterPortal()
    {
        isInPortalZone = true;
        UnlockCursor();
    }
    
    public void OnExitPortal()
    {
        isInPortalZone = false;
        LockCursor();
    }
} 