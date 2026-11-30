using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public enum ZombieState
{
    Walking, //default state
    Eating
}

public class Zombie : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed, direction, biteCooldown, currentCooldown;
    public int Lane { get; private set; }
    ZombieState state = ZombieState.Walking;
    
    
    Health eatingPlantHealth;
    
    public void Setup(int lane)
    {
        Lane = lane;
        LaneManager.Instance.Register(this);
    }

    void Update()
    {
        switch(state)
        {
            case ZombieState.Walking:
                transform.Translate(new Vector3((moveSpeed * Time.deltaTime) * direction, 0f, 0f));
                return;
            case ZombieState.Eating:
                currentCooldown -= Time.deltaTime;
                if (currentCooldown <= 0f)
                {
                    eatingPlantHealth.TakeDamage(50f);
                    currentCooldown = biteCooldown;
                }
                 
                //TODO
                return;
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        //stops the same projectile from hitting multiple zombies
        if (other.tag == "Plant")
        {
            eatingPlantHealth = other.GetComponent<Health>();
            state = ZombieState.Eating;
        }
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        //stops the same projectile from hitting multiple zombies
        if (other.tag == "Plant")
        {
            if (eatingPlantHealth == null)
            {
                eatingPlantHealth = other.GetComponent<Health>();
            }
            state = ZombieState.Eating;
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        eatingPlantHealth = null;
        currentCooldown = biteCooldown;
        state = ZombieState.Walking;
    }

    
    private void OnDisable()
    {
        if (LaneManager.Instance != null)
            LaneManager.Instance.Unregister(this);
    }
}
