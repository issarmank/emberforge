using UnityEngine;

public class Lever : MonoBehaviour
{
    public GameObject gate; // Assign in Inspector
    public bool isPlayerNear = false;
    private bool isActivated = false;

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E) && !isActivated)
        {
            ActivateLever();
        }
    }

    private void ActivateLever()
    {
        isActivated = true;

        GetComponent<AudioSource>()?.Play();
        
        // Disable the gate
        gate.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
        }
    }
}

