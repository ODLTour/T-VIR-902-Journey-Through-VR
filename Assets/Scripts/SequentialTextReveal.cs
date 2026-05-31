using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SequentialTextReveal : MonoBehaviour
{
    [Header("Texts à révéler")]
    [SerializeField] private List<TextMeshProUGUI> texts = new List<TextMeshProUGUI>();

    [Header("Réglages")]
    [SerializeField] private float delayBetweenTexts = 3f;
    [SerializeField] private string playerTag = "Player";

    private Coroutine revealCoroutine;
    private bool hasStarted = false;

    private void Start()
    {
        // On cache tous les textes au départ
        foreach (var text in texts)
        {
            if (text != null)
                text.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasStarted) return;
        if (!other.CompareTag(playerTag)) return;

        hasStarted = true;

        if (revealCoroutine != null)
            StopCoroutine(revealCoroutine);

        revealCoroutine = StartCoroutine(RevealTextsSequentially());
    }

    private IEnumerator RevealTextsSequentially()
    {
        foreach (var text in texts)
        {
            if (text == null) continue;

            text.gameObject.SetActive(true);
            yield return new WaitForSeconds(delayBetweenTexts);
        }
    }
}
