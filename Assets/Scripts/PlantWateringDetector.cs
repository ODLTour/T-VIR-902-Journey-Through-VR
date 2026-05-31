using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantWateringDetector : MonoBehaviour
{
    [Header("Seuil d'arrosage")]
    [SerializeField] private int dropsRequired = 20;
    [SerializeField] private float minimumCollisionSpeed = 0.5f;
    [SerializeField] private string waterParticleTag = "Water";

    [Header("Croissance")]
    [SerializeField] private Transform plant;
    [SerializeField] private float growthDuration = 2f;
    [SerializeField] private Vector3 grownScale = Vector3.one;

    [Header("Protection")]
    [SerializeField] private float resetDelayAfterGrowth = 1f;

    private int dropCount = 0;
    private bool isGrowing = false;
    private bool hasGrown = false;

    private readonly List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();

    private void Start()
    {
        if (plant != null)
            plant.localScale = Vector3.zero;
    }

    private void OnParticleCollision(GameObject other)
    {
        if (!other.CompareTag(waterParticleTag)) return;
        if (isGrowing || hasGrown) return;

        var ps = other.GetComponent<ParticleSystem>();
        if (ps == null) return;

        collisionEvents.Clear();
        int count = ParticlePhysicsExtensions.GetCollisionEvents(ps, gameObject, collisionEvents);

        int validHits = 0;
        for (int i = 0; i < count; i++)
        {
            if (collisionEvents[i].velocity.magnitude >= minimumCollisionSpeed)
                validHits++;
        }

        if (validHits <= 0) return;

        dropCount += validHits;

        if (dropCount >= dropsRequired)
        {
            hasGrown = true;
            isGrowing = true;
            StartCoroutine(GrowPlantRoutine());
        }
    }

    private IEnumerator GrowPlantRoutine()
    {
        if (plant == null) yield break;

        Vector3 startScale = plant.localScale;
        float elapsed = 0f;

        while (elapsed < growthDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / growthDuration);
            plant.localScale = Vector3.Lerp(startScale, grownScale, t);
            yield return null;
        }

        plant.localScale = grownScale;
        yield return new WaitForSeconds(resetDelayAfterGrowth);
        isGrowing = false;
    }

    public void ResetWatering()
    {
        dropCount = 0;
        isGrowing = false;
        hasGrown = false;

        if (plant != null)
            plant.localScale = Vector3.zero;
    }
}