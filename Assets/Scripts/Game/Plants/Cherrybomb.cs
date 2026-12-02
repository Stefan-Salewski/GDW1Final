using UnityEngine;

public class Cherrybomb : MonoBehaviour
{
    [SerializeField]
    private float armingTime;
    [SerializeField]
    private GameObject explosion;
    [SerializeField]
    private float explosionSizeX, explosionSizeY, damage;

    void Update()
    {
        armingTime -= Time.deltaTime;
        if (armingTime <= 0)
        {
            Instakill instakill = Instantiate(explosion, transform.position, transform.rotation).GetComponent<Instakill>();
            instakill.Setup(explosionSizeX,explosionSizeY, damage);
            Destroy(gameObject);
        }
        
    }
}


