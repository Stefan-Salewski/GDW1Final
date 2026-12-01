using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class ZombieWave
{
    public float waveHealth;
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
    
    
    
    void Awake()
    {
        Instance = this;
        sunText.text = sun.ToString();
        zombieWaves = Create20Waves(totalWaveCount);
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
           newWave.waveHealth += _zombie.prefab.GetComponent<Health>().getHealth();
           if (_zombie.prefab.TryGetComponent(out Armor armor))
           {
               newWave.waveHealth += armor.getHealth();
           }
        }
        _zombieWave.Add(newWave);
    }

    return _zombieWave;
}


    void Update()
    {
        currentCooldown -= Time.deltaTime;
        if (currentCooldown <= 0)
        {
            currentCooldown = waveCooldown;
            for (int i = 0; i < zombieWaves[wave].zombies.Count; i++)
            {
                int randomNumber = Random.Range(0, 5);
                GameObject zombie = Instantiate(zombieWaves[wave].zombies[i].prefab, spawnPoints[randomNumber].position, spawnPoints[randomNumber].rotation);
                zombie.GetComponent<Zombie>().Setup(randomNumber);
            }

            totalWaveCount++;
            wave++;
            if (wave > 19)
            {
                wave = 0;
                zombieWaves = Create20Waves(totalWaveCount);
            }
        }
    }
    
}
