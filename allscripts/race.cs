using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class race : MonoBehaviour
{
    [SerializeField] private GameObject payButtonPanel;
    [SerializeField] private GameObject ticket;
    [SerializeField] private childNpc active;
    [SerializeField] private TextMeshProUGUI ntext;
    [SerializeField] private TextMeshProUGUI ltext;
    [SerializeField] private int quantity;
    private bool isRaceActive;
   
    void Start()
    {
        quantity = 100;
        payButtonPanel.SetActive(false);
        isRaceActive = false;
        ntext.enabled = false;
        ltext.enabled = false;
        ntext.text = "Finish the mission first";
        ltext.text = "Insufficient coins you can loan instead";
    }

    
    void Update()
    {
        if (isRaceActive == true)
        {
            ticket.SetActive (true);
        }
        else
        {
            ticket.SetActive(false);
        }
    }
    private void raceTicketPayment()
    {
        persistobj.Instance.totalCoins -= quantity;
        isRaceActive = true;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("player"))
        {
            if (active.isMissionActive == false)
            {
                payButtonPanel.SetActive(true);
            }
            else
            {
                ntext.enabled=true;
                Invoke("notext", 1.5f);
                
            }
        }
    }
    public void payButton()
    {
        if (persistobj.Instance.totalCoins >= quantity)
        {
            raceTicketPayment();
            payButtonPanel.SetActive(false);
            SceneManager.LoadScene("race");
        }
        else
        {
            ltext.enabled =true;
            Invoke("notext", 1.5f);
        }
    }
    public void loan()
    {
        persistobj.Instance.activeLoan += quantity;
        isRaceActive = true;
        SceneManager.LoadScene("race");
    }
    public void noDeal()
    {
        payButtonPanel.SetActive(false);
    }
    private void notext()
    {
        ntext.enabled = false;
        ltext.enabled = false;
    }
}
