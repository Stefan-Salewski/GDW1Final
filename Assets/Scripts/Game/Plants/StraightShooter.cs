using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum ShooterState
{
    Idle,
    Shooting
}

public class StraightShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Plant plantScript;

    [Header("Attack Speed Stats")]
    [Tooltip("Attacks per second at 0% bonus AS. (e.g., 0.667 = 1.5s cooldown)")]
    [SerializeField] private float baseAttackSpeed = 0.667f;
    [SerializeField] private float attackSpeedRatio = 0.667f;
    
    [Header("Burst Settings")]
    [SerializeField] private int shotsPerBurst = 2;
    [SerializeField] private float baseTimeBetweenShots = 0.15f;
    [SerializeField] private bool scaleBurstDelayWithAS = true;

    private ShooterState state = ShooterState.Idle;
    private float currentCooldown;
    private bool isFiring;

    private readonly Dictionary<string, float> bonusAttackSpeedSources = new();

    private void Start()
    {
        currentCooldown = GetCurrentAttackPeriod();
    }

    private void Update()
    {
        if (currentCooldown > 0f)
            currentCooldown -= Time.deltaTime;

        if (currentCooldown <= 0f && !isFiring && LaneManager.Instance.HasZombieAhead(plantScript.getRow(), transform.position.x))
        {
            float attackPeriod = GetCurrentAttackPeriod();

            // +/- 5% variance for organic feel
            currentCooldown = Random.Range(attackPeriod * 0.95f, attackPeriod * 1.05f);
            StartCoroutine(FireBurst());
        }
    }

    private IEnumerator FireBurst()
    {
        isFiring = true;
        state = ShooterState.Shooting;

        //calculate speed multiplier relative to base speed to scale animations & burst timing
        float speedMultiplier = GetTotalAttackSpeed() / baseAttackSpeed;

        if (animator != null)
            animator.speed = speedMultiplier;

        //scale the delay between burst shots so high attack speeds don't overlap bursts
        float scaledShotDelay = scaleBurstDelayWithAS ? baseTimeBetweenShots / speedMultiplier : baseTimeBetweenShots;

        for (int i = 0; i < shotsPerBurst; i++)
        {
            if (animator != null)
                animator.Play("Attack", -1, 0f);

            Instantiate(projectilePrefab, startPoint.position, Quaternion.identity);

            if (i < shotsPerBurst - 1)
                yield return new WaitForSeconds(scaledShotDelay);
        }

        if (animator != null)
            animator.speed = 1f;

        state = ShooterState.Idle;
        isFiring = false;
    }

    //attack speed calculation

    public float GetTotalAttackSpeed()
    {
        float totalBonus = PowerUpManager.Instance.AttackSpeedBonus;
        float totalAS = baseAttackSpeed + (attackSpeedRatio * totalBonus);

        return totalAS;
    }

    public float GetCurrentAttackPeriod()
    {
        return 1f / GetTotalAttackSpeed();
    }
}
