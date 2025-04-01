using UnityEngine;

public class EmberforgeShard : MonoBehaviour
{
    public AudioClip pickupSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (pickupSound)
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            LevelManager.Instance.ShardCollected();
            Destroy(gameObject);
        }
    }
}

