using UnityEngine;

[CreateAssetMenu(menuName = "PvZ/Zombie Data")]

public class ZombieData : ScriptableObject
{
    public string Name;
    public GameObject prefab;
    public int points, weight;
}
