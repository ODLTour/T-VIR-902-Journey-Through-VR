using System.Collections;
using UnityEngine;

public class FlowerRespawnManager : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject flowerPrefab;

    [Header("Point de respawn")]
    [SerializeField] private Transform respawnPoint;

    [Header("Joint cible")]
    [SerializeField] private Rigidbody sphereRigidbody;

    [Header("Timing")]
    [SerializeField] private float respawnDelay = 5f;

    [HideInInspector]
    public GameObject currentFlower;
    private bool isRespawning = false;

    private void Start()
    {
        SpawnFlower();
    }

    public void NotifyFlowerPicked()
    {
        if (isRespawning) return;
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        yield return new WaitForSeconds(respawnDelay);

        SpawnFlower();

        isRespawning = false;
    }

    private void SpawnFlower()
    {
        if (flowerPrefab == null || respawnPoint == null)
            return;

        if (currentFlower != null)
            Destroy(currentFlower);

        currentFlower = Instantiate(flowerPrefab, respawnPoint.position, respawnPoint.rotation);

        FixedJoint joint = currentFlower.GetComponent<FixedJoint>();
        if (joint != null && sphereRigidbody != null)
        {
            joint.connectedBody = sphereRigidbody;
        }
    }
}
