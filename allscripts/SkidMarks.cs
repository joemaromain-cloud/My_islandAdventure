using UnityEngine;
namespace MaroontecH
{

    public class SkidMarks : MonoBehaviour
    {
        public WheelCollider wheel;
        public TrailRenderer trailPrefab;
        public float slipLimit = 0.5f;
        public float lifetime = 12f;
        TrailRenderer current;

        void Update()
        {
            bool skid = false;
            if (wheel.GetGroundHit(out WheelHit hit))
            {
                skid = Mathf.Abs(hit.sidewaysSlip) + Mathf.Abs(hit.forwardSlip) > slipLimit;
                if (skid)
                {
                    if (current == null)
                    {
                        current = Instantiate(trailPrefab);
                        Destroy(current.gameObject, lifetime + 2f);
                    }
                    current.transform.position = hit.point + Vector3.up * 0.02f;
                    current.transform.rotation = Quaternion.LookRotation(Vector3.up, transform.forward);
                }
            }
            if (!skid) current = null;   // leaves the old mark to fade, starts a fresh one next skid
        }
    }
}