using UnityEngine;

public class LavaDamage : MonoBehaviour
{
    public float damagePerSecond = 50f;
    public bool onlyAffectsPlayer = true;

    private void OnTriggerStay(Collider other)
    {
        // Check if it's the player
        PlayerCharacter player = other.GetComponent<PlayerCharacter>();
        if (player != null)
        {
            int damageAmount = Mathf.RoundToInt(damagePerSecond * Time.deltaTime);
            player.takeDamage(damageAmount);
        }
    }
    
}
