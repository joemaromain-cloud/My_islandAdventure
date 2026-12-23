using Unity.VisualScripting;
using UnityEngine;

public class gameOverTrigger : MonoBehaviour
{
    [SerializeField] private raceWheels wheel;
    [SerializeField] private GameObject gameOPanel;
  
    void Start()
    {
        gameOPanel.SetActive(false);
    }

   
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("car"))
        {
            wheel.motorTorque = 0;
            gameOPanel.SetActive(true);

        }
    }
}
