using UnityEngine;

public class FinalEmberforgeShard : MonoBehaviour
{
    public AudioClip pickupSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (pickupSound)
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            FinalLevelManager.Instance.ShardCollected();
            Destroy(gameObject);
        }
    }
}
