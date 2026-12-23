using UnityEngine;
namespace MaroontecH
{

    public class CameraFollow : MonoBehaviour
    {
        public Transform target;

        public Vector3 offset = new Vector3(0, 5, -8);

        public float smoothSpeed = 5f;

        public Vector3 lookOffset = new Vector3(0, 1, 0);

        void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = target.TransformPoint(offset);

            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                smoothSpeed * Time.deltaTime
            );

            transform.LookAt(target.position + lookOffset);
        }
    }
}