using UnityEngine;
using UnityEngine.SceneManagement;

public class panelcontroller : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PlayGame()
    {
        SceneManager.LoadScene("Island");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}