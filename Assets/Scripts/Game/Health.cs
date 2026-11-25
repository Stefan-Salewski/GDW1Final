using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField]
    private float health;
    public UnityEvent onDeath;
    
    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0)
        {
            onDeath?.Invoke();
            Destroy(gameObject);
        }
    }

    public void Heal(float amount)
    {
        health += amount;
    }
    
}
