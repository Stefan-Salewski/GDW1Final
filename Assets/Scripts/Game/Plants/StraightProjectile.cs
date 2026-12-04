using UnityEngine;

public class StraightProjectile : MonoBehaviour
{
    [SerializeField] private float damage = 20f;
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float lifetime = 5f; // safety net so missed shots don't live forever

    //splash damage
    [SerializeField] private GameObject explosion;
    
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
        if (lifetime <= 0f || GameManager.Instance.Intermission || GameManager.Instance.gameOver)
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
            otherHealth.TakeDamage(damage * (1 + PowerUpManager.Instance.DamageBonus));
            if (chill)
            {
                Zombie zombie = other.GetComponentInParent<Zombie>();
                Debug.Log(zombie);
                zombie.Chill();
            }

            if (PowerUpManager.Instance.Splash)
            {
                Debug.Log("Splash");
                Instakill splash = Instantiate(explosion, transform.position, transform.rotation).GetComponent<Instakill>();
                splash.Setup(1f, 0.2f, damage * 0.25f, otherHealth, chill);            
            }
            Destroy(gameObject);
        }
    }
}