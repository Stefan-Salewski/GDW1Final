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
        Time.timeScale = 1f;
    }

    private IEnumerator SceneWait(string sceneName)
    {
        // Raymond you can put Sound here if you have any

        //

        yield return new WaitForSeconds(delayInSeconds);
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void BackButton(string name)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(name);
    }

    public void CloseGame()
    {
        Debug.Log("Exited Game");
        Application.Quit();
    }
}
