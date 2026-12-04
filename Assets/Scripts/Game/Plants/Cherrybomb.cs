using UnityEngine;

public class Cherrybomb : MonoBehaviour
{
    [SerializeField]
    private GameObject explosion, vfx;
    [SerializeField]
    private float explosionSizeX, explosionSizeY, damage;
    

    public void Explode()
    {
        Instakill instakill = Instantiate(explosion, transform.position, transform.rotation).GetComponent<Instakill>();
        instakill.Setup(explosionSizeX,explosionSizeY, damage, null, false);
        GameObject _vfx = Instantiate(vfx, transform.position, transform.rotation);
        Destroy(_vfx, 1f);
        Destroy(gameObject);
    }
}


