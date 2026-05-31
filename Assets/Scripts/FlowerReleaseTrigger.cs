using System.Collections;
using UnityEngine;

public class FlowerReleaseTrigger : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private FixedJoint flowerJoint;
    [SerializeField] private GameObject flowerPrefab;
    [SerializeField] private Transform respawnPoint;

    [Header("Déclenchement")]
    [SerializeField] private string pickerTag = "Picker";
    [SerializeField] private float respawnDelay = 5f;

    private bool hasReleased = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasReleased) return;
        if (!other.CompareTag(pickerTag)) return;

        ReleaseFlower();
        //StartCoroutine(RespawnFlowerRoutine());
    }

    private void ReleaseFlower()
    {
        hasReleased = true;

        if (flowerJoint != null)
            Destroy(flowerJoint);
    }

    private IEnumerator RespawnFlowerRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        if (flowerPrefab != null && respawnPoint != null)
        {
            GameObject newRose = Instantiate(flowerPrefab, respawnPoint.position, respawnPoint.rotation, respawnPoint);
            newRose.GetComponent<FixedJoint>().connectedBody = gameObject.GetComponent<Rigidbody>();
        }

        hasReleased = false;
    }
}

//using UnityEngine;

//public class FlowerReleaseTrigger : MonoBehaviour
//{
//    [Header("Déclenchement")]
//    [SerializeField] private string pickerTag = "Picker";

//    [Header("Références")]
//    [SerializeField] private FixedJoint flowerJoint;
//    [SerializeField] private FlowerRespawnManager respawnManager;

//    private bool hasReleased = false;

//    private void OnTriggerEnter(Collider other)
//    {
//        if (hasReleased) return;
//        if (!other.CompareTag(pickerTag)) return;

//        hasReleased = true;

//        if (flowerJoint != null)
//            Destroy(flowerJoint);

//        if (respawnManager != null)
//            respawnManager.NotifyFlowerPicked();
//    }
//}