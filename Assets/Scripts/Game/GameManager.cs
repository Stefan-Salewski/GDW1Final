using UnityEngine;

public class GameManager : MonoBehaviour
{
    //there should only ever be 1
    public static GameManager Instance { get; private set; }

    private int sun;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
        sun = 999;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int getSun()
    {
        return sun;
    }

    public void changeSun(int sun)
    {
        this.sun += sun;
    }
    
}
