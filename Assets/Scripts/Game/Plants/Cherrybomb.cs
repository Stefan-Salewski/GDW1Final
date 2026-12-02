using UnityEngine;

public class Cherrybomb : MonoBehaviour
{
    [SerializeField]
    private GameObject explosion;
    [SerializeField]
    private float explosionSizeX, explosionSizeY, damage;
    

    public void Explode()
    {
        Instakill instakill = Instantiate(explosion, transform.position, transform.rotation).GetComponent<Instakill>();
        instakill.Setup(explosionSizeX,explosionSizeY, damage);
        Destroy(gameObject);
    }
}


