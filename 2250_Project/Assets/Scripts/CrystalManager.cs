using UnityEngine;

public class CrystalManager : MonoBehaviour
{
    [Header("References to the two crystals")]
    public GameObject oldCrystal;      
    public GameObject finalCrystal;  

    private void Start()
    {
        // Check the global flag when the scene loads
        if (GameManager.Instance != null && FinalShardManager.Instance.finalShardCollected)
        {
            ActivateFinalCrystal();
        }
    }

    public void ActivateFinalCrystal()
    {
        if (oldCrystal != null)
            oldCrystal.SetActive(false);
        if (finalCrystal != null)
            finalCrystal.SetActive(true);
    }
}
