using System.Collections;
using UnityEngine;

public class PlantWaterTrigger : MonoBehaviour
{
    [Header("Réglages")]
    [SerializeField] private string waterParticleTag = "Water";
    [SerializeField] private bool triggerOnlyOnce = true;
    [SerializeField] private float growthDelay = 0.5f;

    private bool hasTriggered = false;

    private void OnParticleCollision(GameObject other)
    {
        if (hasTriggered && triggerOnlyOnce) return;
        if (!other.CompareTag(waterParticleTag)) return;

        Debug.Log("Water Drop");

        hasTriggered = true;
        StartCoroutine(PlantGrowthRoutine());
    }

    private IEnumerator PlantGrowthRoutine()
    {
        yield return new WaitForSeconds(growthDelay);

        // Ici, déclenche ta logique de croissance :
        // - animation
        // - scale progressif
        // - changement de mesh
        // - appel à un autre script
        Debug.Log("La plante commence à pousser !");
        hasTriggered = false;
    }
}
