using UnityEngine;

public class LavaDamage : MonoBehaviour
{
    public float damagePerSecond = 10f;
    public bool onlyAffectsPlayer = true;

    private void OnTriggerStay(Collider other)
    {
        if (onlyAffectsPlayer && !other.CompareTag("Player"))
            return;

        PlayerCharacter player = other.GetComponent<PlayerCharacter>();
        if (player != null)
        {
            int damageAmount = Mathf.RoundToInt(damagePerSecond * Time.deltaTime);
            player.takeDamage(damageAmount);
        }
    }
    
}
