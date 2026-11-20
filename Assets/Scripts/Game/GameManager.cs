using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //there should only ever be 1
    public static GameManager Instance { get; private set; }
    [SerializeField]
    private TextMeshProUGUI sunText;

    public Transform sunDestination;

    [SerializeField]
    private int sun;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
        sun = 300;
        sunText.text = sun.ToString();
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
    
}
