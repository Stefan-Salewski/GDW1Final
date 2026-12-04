using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using Debug = UnityEngine.Debug;

public enum ZombieState
{
    Walking, //default state
    Eating
}

public class Zombie : MonoBehaviour
{
    [SerializeField]
    Animator animator;
    [SerializeField] 
    SpriteRenderer spriteRenderer;
    [SerializeField] 
    private bool chilled;
    [SerializeField]
    private float moveSpeed, direction, biteCooldown, currentCooldown, chilledTimer, chillMultiplier, chirpCooldown = 3f, currentChirpCooldown;
    public int Lane { get; private set; }
    ZombieState state = ZombieState.Walking;
    private ZombieWave myWave;
    
    [SerializeField] private AudioSource _source;
    [SerializeField] private AudioClip[] sounds;

    private Health eatingPlantHealth;
    
    public void Setup(int lane, ZombieWave wave)
    {
        Lane = lane;
        LaneManager.Instance.Register(this);
        myWave = wave;
    }

    void Update()
    {
        if (chilled)
        {
            chilledTimer -= Time.deltaTime;
            if (chilledTimer <= 0f)
            {
                spriteRenderer.color = Color.white;
                chilled = false;
            }
        }
        
        switch(state)
        {
            case ZombieState.Walking:
                animator.SetInteger("State", (int)state);
                if (chilled)
                {
                    transform.Translate(new Vector3(((moveSpeed * chillMultiplier) * Time.deltaTime) * direction, 0f, 0f));
                }
                else
                {
                    transform.Translate(new Vector3((moveSpeed * Time.deltaTime) * direction, 0f, 0f));    
                }
                currentChirpCooldown -= Time.deltaTime;
                if (currentChirpCooldown <= 0f)
                {
                    int num = Random.Range(0, 100);
                    if (num < 2)
                    {
                        _source.PlayOneShot(sounds[0]);
                    }
                    currentChirpCooldown = chirpCooldown;
                }
                
                return;
            case ZombieState.Eating:
                animator.SetInteger("State", (int)state);
                if (chilled)
                {
                    currentCooldown -= Time.deltaTime * chillMultiplier;
                }
                else
                {
                    currentCooldown -= Time.deltaTime;
                }
                
                if (currentCooldown <= 0f)
                {
                    eatingPlantHealth.TakeDamage(50f);
                    _source.PlayOneShot(sounds[1]);
                    currentCooldown = biteCooldown;
                }
                //TODO
                return;
        }
    }

    public void Chill()
    {
        Debug.Log("Chilled");
        chilled = true;
        spriteRenderer.color = Color.dodgerBlue;
        chilledTimer = 10f;
    }
    
    [SerializeField] private LayerMask plantLayer;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Plant"))
        {
            eatingPlantHealth = other.GetComponent<Health>();
            state = ZombieState.Eating;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Plant"))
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
        if (other.CompareTag("Plant"))
        {
            if (eatingPlantHealth != null && other.gameObject == eatingPlantHealth.gameObject)
            {
                eatingPlantHealth = null;
                currentCooldown = biteCooldown;
                state = ZombieState.Walking;
            }
        }
    }

    
    private void OnDisable()
    {
        if (LaneManager.Instance != null)
            LaneManager.Instance.Unregister(this);
    }

    public void HealthChanged(float Health)
    {
        myWave.waveHealth -=  Health;
    }
}
