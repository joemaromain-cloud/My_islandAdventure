using UnityEngine;

public class nextLevel : MonoBehaviour
{
    public GameObject compPanel;
    public GameObject[] maps;
    [SerializeField] private leaverace left;
    private Rigidbody rb;
    
    public GameObject car;
    void Start()
    {
        
        rb = car.GetComponent<Rigidbody>();
        persistobj.Instance.terrIndex = Mathf.Clamp(persistobj.Instance.terrIndex, 0, maps.Length);
        compPanel.SetActive(false);
        foreach(GameObject go in maps)
        {
            go.SetActive(false);
        }
        maps[persistobj.Instance.terrIndex].SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void next()
    {
        persistobj.Instance.terrIndex += 1;
        if (persistobj.Instance.terrIndex < maps.Length)
        {
            maps[persistobj.Instance.terrIndex].SetActive(true);
            compPanel.SetActive(false);
            Time.timeScale = 1;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        else 
        {
            persistobj.Instance.terrIndex = 0;
            persistobj.Instance.SaveGame();
        }
    }
    public void replay()
    {
        maps[persistobj.Instance.terrIndex].SetActive(true);
        compPanel.SetActive(false);
        Time.timeScale = 1;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
    public void leave()
    {
        left.leavePanel.SetActive(true);
        compPanel.SetActive(false);
    }
   
}
