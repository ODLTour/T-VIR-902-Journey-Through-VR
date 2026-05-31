using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlantInfoTrigger : MonoBehaviour
{
    [SerializeField] private List<TextMeshProUGUI> plantInfoTexts = new List<TextMeshProUGUI>();

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            foreach(TextMeshProUGUI text in plantInfoTexts)
            {
                text.gameObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (TextMeshProUGUI text in plantInfoTexts)
            {
                text.gameObject.SetActive(false);
            }
        }
    }
}
