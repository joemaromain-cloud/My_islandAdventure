using UnityEngine;

public class toy : MonoBehaviour
{ 
    private void OnTriggerEnter(Collider other)
    {
       if(other.CompareTag("player"))
        {
            Transform holder = other.transform.Find("ToyHolder");
            if (holder != null && holder.gameObject.activeInHierarchy && holder.childCount==0)
            {
                transform.SetParent(holder);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
                
            }

        }
    }
}