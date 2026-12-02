using System.Collections.Generic;
using UnityEngine;

public class LaneManager : MonoBehaviour
{
    public static LaneManager Instance { get; private set; }

    [SerializeField] 
    private int laneCount = 5;
    [SerializeField]
    private List<Zombie>[] lanes;

    //keep track of all the lanes here
    //zombies will register themselves on creation to a lane
    //they deregister when they die
    //plants pass in their lane and x value to check if they should shoot
    //x value is to not make a plant shoot if the zombie is behind them in the same lane
    
    private void Awake()
    {
        Instance = this;
        lanes = new List<Zombie>[laneCount];
        for (int i = 0; i < laneCount; i++)
        {
            lanes[i] = new List<Zombie>();
        }
    }

    public void Register(Zombie z)
    {
        Debug.Log("Registering" + z.Lane);
        lanes[z.Lane].Add(z);
    } 
    public void Unregister(Zombie z)
    { 
        lanes[z.Lane].Remove(z);
    }

    public bool HasZombieAhead(int lane, float x)
    {
        List<Zombie> list = lanes[lane];
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].transform.position.x > x)
                return true;
        }
        return false;
    }

    //return the number of alive zombies
    public int ZombiesAlive()
    {
        int zombies = 0;
        for (int i = 0; i < laneCount; i++)
        {
            foreach (Zombie zombie in lanes[i])
            {
                zombies++;
            }
        }
        return zombies;
    }
}