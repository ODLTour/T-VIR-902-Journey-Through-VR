using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class InventoryManager : MonoBehaviour
{
    [Header("Les cases vides de l'UI")]
    public Image[] uiSlots; 
    private int currentSlotIndex = 0;

    public void OnPlantGrabbed(SelectEnterEventArgs args)
    {

        PlantInteractable plant = args.interactableObject.transform.GetComponent<PlantInteractable>();

        if (plant != null && !plant.data.isDiscovered)
        {
            plant.data.isDiscovered = true;
            
            if (currentSlotIndex < uiSlots.Length)
            {
                uiSlots[currentSlotIndex].sprite = plant.data.discoveredIcon;
                uiSlots[currentSlotIndex].color = Color.white;
                currentSlotIndex++;
            }
        }
    }
}