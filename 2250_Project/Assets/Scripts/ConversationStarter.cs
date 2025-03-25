using UnityEngine;
using DialogueEditor;

public class ConversationStarter : MonoBehaviour
{
    [SerializeField] private NPCConversation myConversation;
    public MeshRenderer text;
    private bool isPlayerInside;

    void Start()
    {
        text.enabled = false;
        isPlayerInside = false;
    }

    void Update()
    {
        if (isPlayerInside && Input.GetKeyDown(KeyCode.E)) {
            ConversationManager.Instance.StartConversation(myConversation);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) {
            text.enabled = true;
            isPlayerInside = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) {
            text.enabled = false;
            isPlayerInside = false;
            ConversationManager.Instance.EndConversation();
        }
    }
}
