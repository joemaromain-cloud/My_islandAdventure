using UnityEngine;
using System.Collections;

public class nextTrigger : MonoBehaviour
{
    [SerializeField] private nextLevel comp;
    private bool isTriggered = false;

    void Start()
    {
        comp.car.transform.position = new Vector3(128.089996f, 3, 67.3799973f);
        comp.car.transform.rotation = Quaternion.Euler(0, 290.5f, 0);
    }

    
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("car")&& !isTriggered)
        {
            isTriggered = true;
            StartCoroutine(FinishSequence());
            
        }
    }
    private IEnumerator FinishSequence()
    {
       yield return
        new WaitForSeconds(1.2f);
        comp.compPanel.SetActive(true);
        Time.timeScale = 0;
        comp.maps[persistobj.Instance.terrIndex].SetActive(false);
        comp.car.transform.position = new Vector3(128.089996f, 3, 67.3799973f);
        comp.car.transform.rotation = Quaternion.Euler(0, 290.5f, 0);
    }
    private void OnEnable()
    {
        isTriggered = false;
    }
}
