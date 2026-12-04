using System;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]

public class Health : MonoBehaviour
{
    [SerializeField]
    private float health, maxHealth;
    public UnityEvent onDeath;
    private Armor armor;
    private Zombie zombie;

    [SerializeField] private GameObject healingParticles;
    private void Awake()
    {
        maxHealth = health;
        if (armor == null)
        {
            armor = GetComponentInChildren<Armor>();
        }
        if (zombie == null)
        {
            zombie = GetComponentInChildren<Zombie>();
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

        if (zombie != null)
        {
            zombie.HealthChanged(amount);
        }
    }

    public void Heal(float amount)
    {
        if (health < maxHealth)
        {
            Destroy(Instantiate(healingParticles, transform.position, transform.rotation), 0.5f);
        }
        health += amount;
        if (health > maxHealth)
        {
            health = maxHealth;
        }
    }

    public float getHealth()
    {
        return health;
    }
    
    public float getMaxHealth()
    {
        return maxHealth;
    }
}
