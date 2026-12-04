using UnityEngine;
public enum PotatoMineState
{
    unarmed,
    armed // 1
}
public class PotatoMine : MonoBehaviour
{
    [SerializeField]
    Animator animator;
    [SerializeField]
    private float armingTime;
    PotatoMineState state = PotatoMineState.unarmed;
    [SerializeField]
    private GameObject explosion;
    [SerializeField]
    private float explosionSizeX, explosionSizeY, damage;

    [SerializeField] private AudioSource _source;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator.SetInteger("State", (int)state);
    }

    // Update is called once per frame
    void Update()
    {
        if (state == PotatoMineState.unarmed)
        {
            armingTime -= Time.deltaTime;
            if (armingTime <= 0)
            {
                state = PotatoMineState.armed;
                animator.SetInteger("State", (int)state);
                
            }
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (state == PotatoMineState.armed)
        {
            if (other.tag == "Zombie")
            {
                Instakill instakill = Instantiate(explosion, transform.position, transform.rotation).GetComponent<Instakill>();
                instakill.Setup(explosionSizeX,explosionSizeY, damage, null, false);
                state = PotatoMineState.unarmed;
                animator.SetInteger("State", (int)state);
                _source.PlayOneShot(_source.clip);
                //play sound here
                Destroy(gameObject, 0.2f);
            }
        }
    }
    
}
