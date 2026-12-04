using UnityEngine;
using UnityEngine.Events;

public class Armor : MonoBehaviour
{
    [SerializeField]
    private float health;

    private float maxHealth;
    public UnityEvent onDeath;

    [SerializeField]
    private Sprite[] degradationStages;
    [SerializeField]
    private SpriteRenderer spriteRenderer;
    
    void Awake()
    {
        maxHealth = health;
    }
    
    public float TakeDamage(float amount)
    {
        float overflow = Mathf.Max(0f, amount - health);
        health -= amount;
        if (health <= 0)
        {
            health = 0f;
            onDeath?.Invoke();
            Destroy(gameObject,0.1f);

        }
        
        float healthPercentage = health / maxHealth;

        if (healthPercentage > 2f / 3f)
            spriteRenderer.sprite = degradationStages[0];
        else if (healthPercentage > 1f / 3f)
            spriteRenderer.sprite = degradationStages[1];
        else
            spriteRenderer.sprite = degradationStages[2];
        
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
