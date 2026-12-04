using UnityEngine;

public enum PowerUpType
{
    AttackSpeed,
    Damage,
    Regen,
    CooldownReduction,
    Splash
}

[CreateAssetMenu(fileName = "NewPowerUp", menuName = "PvZ/PowerUp")]
public class PowerUpData : ScriptableObject
{
    public string powerUpName;
    [TextArea] public string description;
    public PowerUpType type;
    public float value;
    public Color color;
    public int pickWeight;
}