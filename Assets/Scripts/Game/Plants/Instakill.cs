using UnityEngine;

public class Instakill : MonoBehaviour
{
    [SerializeField]
    private BoxCollider2D collider;
    [SerializeField]
    private float damage;
    public void Setup(float x, float y, float _damage)
    {
        collider.size = new Vector2(x, y);
        damage = _damage;
    }
    void Start()
    {
        Destroy(gameObject, 0.1f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //stops the same projectile from hitting multiple zombies

        if (other.tag == "Zombie")
        {
            Health otherHealth = other.GetComponentInParent<Health>();
            if (otherHealth == null) return;

            otherHealth.TakeDamage(damage);
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        //stops the same projectile from hitting multiple zombies

        if (other.tag == "Zombie")
        {
            Health otherHealth = other.GetComponentInParent<Health>();
            if (otherHealth == null) return;

            otherHealth.TakeDamage(damage);
        }
    }
}
