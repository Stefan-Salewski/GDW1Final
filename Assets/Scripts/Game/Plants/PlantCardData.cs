using UnityEngine;

[CreateAssetMenu(menuName = "PvZ/Plant Card")]
public class PlantCardData : ScriptableObject
{
    public string displayName;
    public int sunCost;
    public float cooldown, initialCooldown;
    public Sprite icon;
    public GameObject prefab;
    public PlantLayer plantLayer;
    public Vector3 imageCardScale = new Vector3(1,1,1);
}
