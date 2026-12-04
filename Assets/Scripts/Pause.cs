using UnityEngine;

public class Pause : MonoBehaviour
{    
    public static Pause Instance { get; private set; }

    public bool paused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PauseGame()
    {
        paused = true;
        Time.timeScale = 0f;
    }

    public void UnPauseGame()
    {
        paused = false;
        if (GameManager.Instance.speedup)
        {
            Time.timeScale = 2f;
        }
        else
        {
            Time.timeScale = 1f;
        }
        
    }
    
}
