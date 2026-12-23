using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class gamePanel : MonoBehaviour
{
    [SerializeField] private GameObject gamePausePanel;
    [SerializeField] private leaverace panel;
    [SerializeField]private bool isPausePanelActive;
    void Start()
    {
        gamePausePanel.SetActive(false);
        isPausePanelActive = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
           
            if (isPausePanelActive == false)
            {
                isPausePanelActive=true;
                gamePausePanel.SetActive(true);
                Time.timeScale = 0;
            }
            else
            {
                gamePausePanel.SetActive(false);
                isPausePanelActive = false;
                Time.timeScale = 1;
            }
        }
    }
    public void replay()
    {
        SceneManager.LoadScene("race");
        Time.timeScale = 1;
    }
    public void resume()
    {
        gamePausePanel.SetActive(false);
        Time.timeScale = 1;
    }
    
    public void teleport()
    {
        panel.leavePanel.SetActive(true);
    }
}
