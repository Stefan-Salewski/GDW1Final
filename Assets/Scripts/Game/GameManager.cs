using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ZombieWave
{
    public float waveHealth, maxWaveHealth;
    public bool bigWave = false;
    public List<ZombieData> zombies;
}

public class GameManager : MonoBehaviour
{
    //there should only ever be 1
    public static GameManager Instance { get; private set; }
    
    [Header("Sun")]
    [SerializeField]
    private TextMeshProUGUI sunText;

    public Transform sunDestination;

    [Header("GameOver")] 
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI flagText;
    
    [SerializeField]
    private int sun;
    [Header("Big Wave")]
    [SerializeField] private GameObject bigWaveText;
    [SerializeField] private Animator bigWaveAnimator;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip bigWaveSoundIncoming,bigWaveSendSound;
    [SerializeField] private float bigWaveDelay = 3f;

    private bool isSpawningWave;
    [Header("Zombie Spawning")] 
    [SerializeField]
    private List<ZombieData> zombieBag;
    [SerializeField]
    private List<ZombieWave> zombieWaves;

    [SerializeField] 
    private Transform[] spawnPoints;
    [SerializeField]
    ZombieSpawner zombieSpawner;
    [SerializeField] 
    private int wave = 0, totalWaveCount, totalFlags;
    [SerializeField] 
    private float currentCooldown = 15f, waveCooldown = 28f;

    [SerializeField] private Slider waveProgressSlider;
    public bool Intermission = false, gameOver = false, speedup = false;
    
    
    void Awake()
    {
        Instance = this;
        sunText.text = sun.ToString();
        zombieWaves = Create20Waves(totalWaveCount);
        waveProgressSlider.maxValue = 19;
    }

    public int getSun()
    {
        return sun;
    }

    public void addSun(int _sun)
    {
        sun += _sun;
        sunText.text = sun.ToString();
    }

    public void removeSun(int _sun)
    {
        sun -= _sun;
        sunText.text = sun.ToString();
    }

    private List<ZombieWave> Create20Waves(int startingWaveNumber)
{
    List<ZombieWave> _zombieWave = new List<ZombieWave>();

    for (int i = 0; i < 20; i++)
    {
        int currentWaveNumber = 1 + startingWaveNumber + i;
        int currentBudget = (currentWaveNumber / 3) + 1;
        
        ZombieWave newWave = new ZombieWave();
        List<ZombieData> _zombieData = new List<ZombieData>();

        if (i == 9 || i == 19)
        {
            newWave.bigWave = true;
            int bigWaveBudget = Mathf.FloorToInt(currentBudget * 2.5f);
            newWave.zombies = zombieSpawner.CreateZombieWave(new List<ZombieData>(zombieBag), _zombieData, bigWaveBudget);
        }
        else
        {
            newWave.zombies = zombieSpawner.CreateZombieWave(new List<ZombieData>(zombieBag), _zombieData, currentBudget);
        }

        foreach (ZombieData _zombie in newWave.zombies)
        {
           newWave.maxWaveHealth += _zombie.prefab.GetComponent<Health>().getHealth();
           if (_zombie.prefab.TryGetComponent(out Armor armor))
           {
               newWave.maxWaveHealth += armor.getHealth();
           }
           newWave.waveHealth = newWave.maxWaveHealth;
        }
        _zombieWave.Add(newWave);
    }

    return _zombieWave;
}


    void Update()
    {
        if (!Intermission)
        {
            if (wave <= 19)
            {
                currentCooldown -= Time.deltaTime;
            }
            //send in the next wave
            //PVZ has 2 conditions to send in the next wave, one being a timer, currentCooldown
            //The other is known as the 50% rule
            //The wave keeps track of how much health it has, the zomibes health + their armor health
            //If the player does 50% of the waves health or more, the next wave is immediatly sent
            if (currentCooldown <= 0 || zombieWaves[wave-1].waveHealth <= zombieWaves[wave-1].maxWaveHealth * 0.5f && wave <= 19)
            {
                /*
                if (zombieWaves[wave - 1].bigWave)
                {
                    
                }
                
                currentCooldown = waveCooldown;
                for (int i = 0; i < zombieWaves[wave].zombies.Count; i++)
                {
                    int randomNumber = Random.Range(0, 5);
                    GameObject zombie = Instantiate(zombieWaves[wave].zombies[i].prefab, spawnPoints[randomNumber].position, spawnPoints[randomNumber].rotation);
                    zombie.GetComponent<Zombie>().Setup(randomNumber, zombieWaves[wave]);
                }
                waveProgressSlider.value = wave;
                totalWaveCount++;
                wave++;
                */
                if (!isSpawningWave)
                {
                    StartCoroutine(SendNextWave());    
                }
            }
            else if (wave > 19)
            {
                if (LaneManager.Instance.ZombiesAlive() <= 0)
                {
                    totalFlags++;
                    Intermission = true;
                    PowerUpManager.Instance.StartPowerUpSelection(OnPowerUpSelected);
                    Time.timeScale = 0f;
                }
            }
        }
    }

    //had to make a coroutine just to get the big wave announcement to delay the wave being sent
    private IEnumerator SendNextWave()
    {
        isSpawningWave = true;
        if(wave == 0)  audioSource.PlayOneShot(bigWaveSendSound);
        if (zombieWaves[wave].bigWave)
        {
            bigWaveAnimator.Play("waveTextAnim");
            bigWaveText.SetActive(true);
            audioSource.PlayOneShot(bigWaveSoundIncoming);
            
            yield return new WaitForSeconds(bigWaveDelay);

            bigWaveText.SetActive(false);
            audioSource.PlayOneShot(bigWaveSendSound);
        }

        currentCooldown = waveCooldown;

        for (int i = 0; i < zombieWaves[wave].zombies.Count; i++)
        {
            int randomNumber = Random.Range(0, 5);

            GameObject zombie = Instantiate(zombieWaves[wave].zombies[i].prefab, new Vector3(Random.Range(spawnPoints[randomNumber].position.x -0.1f, spawnPoints[randomNumber].position.x + 0.1f), spawnPoints[randomNumber].position.y, 0), spawnPoints[randomNumber].rotation);

            zombie.GetComponent<Zombie>().Setup(randomNumber, zombieWaves[wave]);
        }

        waveProgressSlider.value = wave;
        totalWaveCount++;
        wave++;

        isSpawningWave = false;
    }


    public void GameOver()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        flagText.text = "You survived " + totalFlags + " flags!";
    }

    private void OnPowerUpSelected()
    {
        if (speedup)
        {
            Time.timeScale = 2f;
        }
        else
        {
            Time.timeScale = 1f;    
        }
        
        wave = 0;

        waveProgressSlider.value = wave;
        zombieWaves = Create20Waves(totalWaveCount);
        Intermission = false;
        currentCooldown = 5f;
    }

    public void SpeedUp()
    {
        speedup = true;
        if(!Intermission || !gameOver) Time.timeScale = 2f;
    }

    public void NormalSpeed()
    {
        speedup = false;
        if(!Intermission || !gameOver) Time.timeScale = 1f;
    }
}
