using UnityEngine;

public class SunProduce : MonoBehaviour
{
    [SerializeField] private GameObject sunPrefab;
    [SerializeField] float currentCooldown, initialCooldown, cooldown;
    [SerializeField] private int sunValue;
    [SerializeField] private bool useGravity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentCooldown = initialCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        currentCooldown -= Time.deltaTime;
        if (currentCooldown <= 0)
        {
            SunCollect _instance = Instantiate(sunPrefab, transform.position, transform.rotation).GetComponent<SunCollect>();
            _instance.Setup(Random.Range(-0.5f, 0.5f), 5, transform.position.y - 0.4f, sunValue, useGravity);
            currentCooldown = cooldown;
        }
    }
}
