using MaroontecH;
using UnityEngine;

public class refuel : MonoBehaviour
{
    [SerializeField] private childNpc upd;
    private float charged;
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("player"))
        {
            refuelling();
            upd.updateCoinsUi();
        }
    }
    private void refuelling()
    {  
        float bought = Time.fixedDeltaTime;
        charged = bought * 80;
        if (persistobj.Instance.currentFuelLevel>= 20f || persistobj.Instance.totalCoins <= 80)
        {
            bought = 0f;
            charged = 0f;
        }
        else
        {
            persistobj.Instance.totalCoins -= charged;
            persistobj.Instance.currentFuelLevel += bought;
        }
        
    }
}