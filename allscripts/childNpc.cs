
using TMPro;
using UnityEngine;

public class childNpc : MonoBehaviour
{
    int i = 1;   
    [SerializeField] private int panelNo = 0;
    [SerializeField] private GameObject[] beaconators;
    [SerializeField] private GameObject currentBeacon;
    [SerializeField] private GameObject child;
    [SerializeField] private GameObject holder;
    [SerializeField] private GameObject speechBubblePanel;
    [SerializeField] private GameObject hurrayPanel;
    [SerializeField] private GameObject[] guidePanels;
    [SerializeField] private GameObject toyObj;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI loanText;
    [SerializeField] private float missionTimer;
    [SerializeField] private float playersCoins = 100f;
    [SerializeField] private float earned;
    public bool isMissionActive;
    [SerializeField] private bool isCounterActive;
    
    private void commandChild()
    {
        
        speechBubblePanel.SetActive(true);
        Time.timeScale = 0f;
    }
    private void recieveToyMethod(GameObject toy)
    {
        persistobj.Instance.currentLevel += 1;
        hurrayPanel.SetActive(true);
        recieveToy();
        awardPoints();
        tierUpdate();
        Invoke("hideHurray", 1.5f);
        updateCoinsUi();
        timerText.enabled = false;
        currentBeacon.SetActive(false);
        persistobj.Instance.beaconNo += 1;
        if (persistobj.Instance.beaconNo >= beaconators.Length)
        {
            foreach (GameObject be in beaconators)
            {
                Destroy(be);
            }
            Destroy(toy, 0.3f);
        }
        else
        {
            currentBeacon = beaconators[persistobj.Instance.beaconNo];
            Transform bank = currentBeacon.transform.Find("bank");
            if (bank != null && bank.childCount == 0)
            {
                toy.transform.SetParent(bank);
                toy.transform.localPosition = new Vector3(0f, 1f, 0f);
                toy.transform.localRotation = Quaternion.identity;

            }
        }
    }
    public void acceptMission()
    {
        setMissionActive(true);
        holder.SetActive(true);
        speechBubblePanel.SetActive(false);
        playersCoins = 100 * persistobj.Instance.currentTier;
        earned = playersCoins;
        missionTimer = 15f * (2f + persistobj.Instance.currentLevel);
        Time.timeScale = 1f;
        timerText.enabled = true;
        currentBeacon.SetActive(true);
    }
    public void rejectMission()
    {
        setMissionActive(false);
        speechBubblePanel.SetActive(false);
        Time.timeScale = 1f;
    }
    void Start()
    {
        if (persistobj.Instance.beaconNo < beaconators.Length)
        { 
            teletoy(toyObj);
            currentBeacon = beaconators[persistobj.Instance.beaconNo]; 
        }
        isCounterActive = false;
        isMissionActive = false;
        if(!persistobj.Instance.isGuideRead)
        {
            guideOne();
            persistobj.Instance.isGuideRead = true;
        }
        speechBubblePanel.SetActive(false);
        hurrayPanel.SetActive(false);
        setCounterActive(false);
        holder.SetActive(false);
        coinsText.text = "Coins: " + Mathf.FloorToInt(persistobj.Instance.totalCoins);
        loanText.text = "Loan: " + Mathf.FloorToInt(persistobj.Instance.activeLoan);
        timerText.enabled = false;
        currentBeacon = beaconators[persistobj.Instance.beaconNo];
        foreach(GameObject beacon in beaconators)
        {
            beacon.SetActive(false);
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (isMissionActive)
        {
            timerText.text = Mathf.CeilToInt(missionTimer).ToString() + "s";
            missionTimer -= Time.deltaTime;
            if (missionTimer < 0)
            {
                setCounterActive(true);
                missionTimer = 0;
            }
            if (isCounterActive)
            {
                earned -= (playersCoins * 0.1f / 30f) * Time.deltaTime;
                earned = Mathf.Max(0.10f * playersCoins, earned);
                if (earned <= 0.10f * playersCoins)
                {
                    setCounterActive(false);
                }
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("player") && !isMissionActive)
        {
            commandChild();
        }
        if(other.CompareTag("Toy_1") &&  isMissionActive)
        {
            recieveToyMethod(other.gameObject);
        }
    }
  
    public void setCounterActive(bool active)
    {
        isCounterActive=active;
    }
    public void setMissionActive(bool  active)
    {
        isMissionActive = active;
    }
    public void recieveToy()
    {
        setMissionActive(false);
    }
    public void awardPoints()
    {
        persistobj.Instance.totalCoins += earned;
        
        setCounterActive(false);
        if (persistobj.Instance.totalCoins > 1000 && persistobj.Instance.activeLoan > 0)
        {
            persistobj.Instance.totalCoins -= persistobj.Instance.activeLoan;
            persistobj.Instance.activeLoan = 0f;
            Debug.Log("Your recieved funds has been partially used to pay your current loan");
        }
    }
    private void hideHurray()
    {
        hurrayPanel.SetActive(false);
        holder.SetActive(false);
    }
    private void tierUpdate()
    {
       
        if(persistobj.Instance.currentLevel - i == 5)
        {
            persistobj.Instance.currentTier += 1;
            i = persistobj.Instance.currentLevel;
        }
    }
    private void guideOne()
    {
        foreach(GameObject pan in guidePanels)
        {
            pan.SetActive(false);
        }
        guidePanels[0].SetActive(true);
        Time.timeScale = 0;
    }
    public void nextButton()
    {
        guidePanels[panelNo].SetActive(false);
        panelNo += 1;
        if (panelNo >= guidePanels.Length)
        {
            Time.timeScale = 1;
            foreach (GameObject guide in guidePanels)
            {
                Destroy(guide);
            }
        }
        else
        guidePanels[panelNo].SetActive(true);
    }
    public void previousButton()
    {
        guidePanels[panelNo].SetActive(false);
        panelNo -= 1;
        guidePanels[panelNo].SetActive(true);
    }
    public void updateCoinsUi()
    {
        coinsText.text = "Coins: " + Mathf.FloorToInt(persistobj.Instance.totalCoins);
        loanText.text = "Loan: " + Mathf.FloorToInt(persistobj.Instance.activeLoan);
    }
    private void teletoy(GameObject toy)
    {
        
         currentBeacon = beaconators[persistobj.Instance.beaconNo];
            Transform bank = currentBeacon.transform.Find("bank");
            if (bank != null && bank.childCount == 0)
            {
                toy.transform.SetParent(bank);
                toy.transform.localPosition = new Vector3(0f, 1f, 0f);
                toy.transform.localRotation = Quaternion.identity;

            }
    }
}