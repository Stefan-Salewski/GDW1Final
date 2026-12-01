using UnityEngine;
using UnityEngine.Events;

public class Armor : MonoBehaviour
{
    [SerializeField]
    private float health;
    public UnityEvent onDeath;
    
    public float TakeDamage(float amount)
    {
        float overflow = Mathf.Max(0f, amount - health);
        health -= amount;
        if (health <= 0)
        {
            health = 0f;
            onDeath?.Invoke();
            Destroy(gameObject);
        }
        return overflow;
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
