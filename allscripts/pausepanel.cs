using MaroontecH;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class pausepanel : MonoBehaviour
{
    public GameObject PausePanel;
    public Enginelayers engineLayer_cs;
    private bool isPaused;
    void Start()
    {
        PausePanel.SetActive(false);
    }

    // Update is called once per frame
    public void Pause()
    {
        PausePanel.SetActive(true);
        engineLayer_cs.enabled = false;
        Time.timeScale = 0f;
        isPaused = true;
    }
    public void Resume()
    {
        PausePanel.SetActive(false);
        engineLayer_cs.enabled=true;
        Time.timeScale = 1f;
        isPaused = false;
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        engineLayer_cs.enabled = true;

        SceneManager.LoadScene("Island");
    }
    public void loadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
    void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if(isPaused )
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
}
