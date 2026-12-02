using System.Collections;
using UnityEngine;

public class StraightShooter : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform startPoint;
    [SerializeField] private float cooldown = 1.5f, currentCooldown;

    [Header("Burst")]
    [SerializeField] private int shotsPerBurst = 2;
    [SerializeField] private float timeBetweenShots = 0.15f;
    
    private bool isFiring;
    private WaitForSeconds shotDelay;
    [SerializeField]
    private Plant plantScript;

    private void Start()
    {
        currentCooldown = cooldown;
        shotDelay = new WaitForSeconds(timeBetweenShots);
    }

    private void Update()
    {
        if (currentCooldown > 0f)
            currentCooldown -= Time.deltaTime;

        if (currentCooldown <= 0f && !isFiring && LaneManager.Instance.HasZombieAhead(plantScript.getRow(), transform.position.x))
        {
            //the cooldown gets between +/- 5%, makes the attacking plants more interesting to watch
            currentCooldown = Random.Range(cooldown * 0.95f,cooldown * 1.05f);
            StartCoroutine(FireBurst());
        }
    }

    private IEnumerator FireBurst()
    {
        isFiring = true;

        for (int i = 0; i < shotsPerBurst; i++)
        {
            Instantiate(projectilePrefab, startPoint.position, Quaternion.identity);

            if (i < shotsPerBurst - 1)
                yield return shotDelay;
        }

        isFiring = false;
    }
}