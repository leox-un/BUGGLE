using UnityEngine;
using static UnityEngine.SceneManagement.SceneManager;

public class SceneManager : MonoBehaviour
{

    public string nextLevel;

    public void RestartLevel()
    {
        LoadScene(GetActiveScene().name);
    }

    public void SwitchMainMenu()
    {
        LoadScene("MainMenu");
    }

     public void SwitchGameScene()
    {
        LoadScene("SampleScene");
    }

    public void NextLevel()
    {
         LoadScene(nextLevel);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
