using UnityEngine;

[CreateAssetMenu(fileName = "NouvellePlante", menuName = "Botanique/Plante Data")]
public class PlantData : ScriptableObject
{
    public string plantName;
    public Sprite discoveredIcon;
    public bool isDiscovered = false;

    private void OnDisable() { isDiscovered = false; }
}