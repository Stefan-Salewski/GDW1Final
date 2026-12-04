using System.Collections.Generic;
using UnityEngine;

public class Instakill : MonoBehaviour
{
    [SerializeField] private BoxCollider2D collider;
    [SerializeField] private float damage;

    private Health directHitZombie;
    private HashSet<Health> hitZombies = new HashSet<Health>();
    private bool chill = false;

    public void Setup(float x, float y, float _damage, Health _directHitZombie, bool _chill)
    {
        collider.size = new Vector2(x, y);
        damage = _damage + (1 + PowerUpManager.Instance.DamageBonus);
        directHitZombie = _directHitZombie;
        chill = _chill;
        //we dont want to be able to hit the zombie the projectile already hit
        //null check for potato mine and cherry bomb they dont matter
        if (directHitZombie != null)
        {
            hitZombies.Add(directHitZombie);
        }
    }

    private void Start()
    {
        Destroy(gameObject, 0.1f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHitZombie(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryHitZombie(other);
    }

    private void TryHitZombie(Collider2D other)
    {
        if (!other.CompareTag("Zombie"))
            return;

        Health otherHealth = other.GetComponentInParent<Health>();

        if (otherHealth == null || hitZombies.Contains(otherHealth))
            return;

        hitZombies.Add(otherHealth);
        otherHealth.TakeDamage(damage);
        if (chill)
        {
            other.GetComponent<Zombie>().Chill();
        }
    }
}