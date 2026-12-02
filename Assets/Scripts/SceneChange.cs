using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChange : MonoBehaviour
{
    [SerializeField] private string sceneName;
    public float delayInSeconds = 3f;


    void Start()
    {
        
    }

    public void StartGame(string sceneName)
    {
        StartCoroutine(SceneWait(sceneName));  
    }

    private IEnumerator SceneWait(string sceneName)
    {
        // Raymond you can put Sound here if you have any

        //

        yield return new WaitForSeconds(delayInSeconds);

        SceneManager.LoadScene(sceneName);
    }

    public void BackButton(string name)
    {
        SceneManager.LoadScene(name);
    }

    public void CloseGame()
    {
        Debug.Log("Exited Game");
        Application.Quit();
    }
}
