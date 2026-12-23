using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class leaverace : MonoBehaviour
{
    public GameObject leavePanel;
    void Start()
    {
        leavePanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            leavePanel?.SetActive(true);
        }
    }
    public void leaveButton()
    {
        SceneManager.LoadScene("island");
    }
    public void mainMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
