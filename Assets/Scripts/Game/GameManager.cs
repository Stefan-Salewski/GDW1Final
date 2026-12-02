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

    [SerializeField]
    private int sun;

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
    private int wave = 0, totalWaveCount;
    [SerializeField] 
    private float currentCooldown = 15f, waveCooldown = 28f;

    [SerializeField] private Slider waveProgressSlider;
    public bool Intermission = false;
    
    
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
            Debug.Log($"Wave: {wave} Health: {zombieWaves[wave].waveHealth}/{zombieWaves[wave].maxWaveHealth}");
            currentCooldown -= Time.deltaTime;
            //send in the next wave
            //PVZ has 2 conditions to send in the next wave, one being a timer, currentCooldown
            //The other is known as the 50% rule
            //The wave keeps track of how much health it has, the zomibes health + their armor health
            //If the player does 50% of the waves health or more, the next wave is immediatly sent
            if (currentCooldown <= 0|| zombieWaves[wave-1].waveHealth <= zombieWaves[wave-1].maxWaveHealth * 0.5f)
            {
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
                if (wave > 19)
                {
                    //TODO add powerup selection
                    wave = 0;
                    waveProgressSlider.value = wave;
                    zombieWaves = Create20Waves(totalWaveCount);
                    Intermission = true;
                }
            }
        }
    }
    
}
