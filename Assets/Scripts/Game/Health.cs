using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField]
    private float health;
    public UnityEvent onDeath;
    private Armor armor;
    
    private void Awake()
    {
        if (armor == null)
        {
            armor = GetComponentInChildren<Armor>();
        }
    }
    
    public void TakeDamage(float amount)
    {
        //redirect the damage to the armor
        if (armor != null)
        {
            amount = armor.TakeDamage(amount);
        }

        //if the armor returns 0, then it didnt break and the health shouldnt be reduced
        if (amount <= 0f) return;

        health -= amount;
        if (health <= 0f)
        {
            onDeath?.Invoke();
            Destroy(gameObject);
        }
    }

    public void Heal(float amount)
    {
        health += amount;
    }

    public float getHealth()
    {
        return health;
    }
    
    
}
