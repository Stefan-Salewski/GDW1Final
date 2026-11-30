using System.Collections.Generic;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    [SerializeField] private List<ZombieData> zombies, testList;

    [SerializeField] private Transform[] spawnPoints;
    
    [ContextMenu("Test Random Zombie")]
    void TestRandomZombie()
    {
        List<ZombieData> zombiesToSpawn = new List<ZombieData>();
        zombiesToSpawn = CreateZombieWave(new List<ZombieData>(zombies), zombiesToSpawn, Random.Range(1, 21));

        for (int i = 0; i < zombiesToSpawn.Count; i++)
        {
            int randomNumber = Random.Range(0, 5);
            GameObject zombie = Instantiate(zombiesToSpawn[i].prefab, spawnPoints[randomNumber].position, spawnPoints[randomNumber].rotation);
            zombie.GetComponent<Zombie>().Setup(randomNumber);
        }
    }

    //recursion time
    //take in a zombie bag, an empty list and the total points the wave can have
    //exit condition 1 if points are less than/equal to zero return _zombies (the list of zombies to spawn)
    //we loop through the zombie bag(our list of all the zombies that can spawn) and take them out of the bag is their cost is greater than the remaining point allocation
    //exit condition 2, exit if the bag is empty, nothing left to pick
    //using our weighted pick function, pick one zombie from our bag and ass it to the list
    //exit condition 3, if we somehow end up with no zombie from that function, return what ever we have
    //add the selected zombie to the list
    //subtract the points it costed from the remaining allocated points
    //recursivly call this function until we have a full wave of zombies
    public List<ZombieData> CreateZombieWave(List<ZombieData> zombieBag, List<ZombieData> _zombies, int _pointAllocation)
    {
        if (_pointAllocation <= 0)
            return _zombies;

        for (int i = zombieBag.Count - 1; i >= 0; i--)
        {
            if (zombieBag[i].points > _pointAllocation)
            {
                zombieBag.RemoveAt(i);
            }
        }

        if (zombieBag.Count == 0)
            return _zombies;

        ZombieData selectedZombie = getRandomZombie(zombieBag);

        if (selectedZombie == null)
            return _zombies;

        _zombies.Add(selectedZombie);

        _pointAllocation -= selectedZombie.points;

        return CreateZombieWave(zombieBag, _zombies, _pointAllocation);
    }
    
    //weighted random selection
    //take in a list of zombie data, which has each zombies weight
    //sum the weights, then get a random number 0-sum
    //subtract each zombies weight from the random number until it falls within that zombies range
    //return that zombie
    ZombieData getRandomZombie(List<ZombieData> _zombies)
    {
        int totalWeight = 0;
        for (int i = 0; i < _zombies.Count; i++)
        {
            totalWeight += _zombies[i].weight;
        }
        int randomNumber = Random.Range(0, totalWeight);

        foreach (ZombieData zombie in _zombies)
        {
            if (randomNumber < zombie.weight)
            {
                return zombie;
            }
            randomNumber -= zombie.weight;
        }
        //shouldnt happen
        return null;
    }
}
