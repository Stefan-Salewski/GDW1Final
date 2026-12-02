using UnityEngine;

public class StraightProjectile : MonoBehaviour
{
    [SerializeField] private float damage = 20f;
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float lifetime = 5f; // safety net so missed shots don't live forever
    
    [SerializeField]
    private bool hasHit, chill;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.right * (moveSpeed * Time.deltaTime), Space.World);
        lifetime -= Time.deltaTime;
        if (lifetime <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //stops the same projectile from hitting multiple zombies
        if (hasHit) return;

        if (other.tag == "Zombie")
        {
            Health otherHealth = other.GetComponentInParent<Health>();
            

            if (otherHealth == null) return;
            hasHit = true;
            otherHealth.TakeDamage(damage);
            if (chill)
            {
                Zombie zombie = other.GetComponentInParent<Zombie>();
                Debug.Log(zombie);
                zombie.Chill();
            }
            Destroy(gameObject);
        }
    }
}