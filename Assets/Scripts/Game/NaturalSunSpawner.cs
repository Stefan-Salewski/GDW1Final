using UnityEngine;

public class NaturalSunSpawner : MonoBehaviour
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
            SunCollect _instance = Instantiate(sunPrefab, new Vector3(Random.Range(-5f,5f),3f,0f), transform.rotation).GetComponent<SunCollect>();
            _instance.Setup(0, -2f, Random.Range(-3.5f,2.5f), sunValue, useGravity);
            currentCooldown = Random.Range(cooldown-1, cooldown+1);
        }
    }
}
