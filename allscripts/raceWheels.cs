using UnityEngine;
using UnityEngine.InputSystem;
    public class raceWheels: MonoBehaviour
    {
        [SerializeField] private WheelCollider[] front;
        [SerializeField] private float currentSpeed;
        public float arc;
        public float rampDur = 5f;
        public float steerSpeed = 3.5f;
        [SerializeField] private WheelCollider[] rare;
        [SerializeField] private Transform[] fMesh;
        [SerializeField] private Transform[] rMesh;
        public float motorTorque = 1000f;
        public float brakeForce = 900f;
        public float maxSteeringAngle = 7f;
        public float minSteeringAngle = 2f;
        public float maxSpeed = 56f;
        private float smoothedHorizontal;
        public float vertical;
        private Rigidbody rb;
        private float horizontal;
        public bool isBraking;
        float appliedTorque;

        private void Start()
        {
            Debug.Log("Keith");
            vertical = 0;
            horizontal = 0;
            isBraking = true;
            rb = GetComponent<Rigidbody>();

        }
        void Update()
        {
            vertical = 0;
            horizontal = 0;
            isBraking = false;

            if (Keyboard.current.wKey.isPressed)
                vertical = 1f;
            if (Keyboard.current.sKey.isPressed)
                vertical = -1f;
            if (Keyboard.current.aKey.isPressed)
                horizontal = -1f;
            if (Keyboard.current.dKey.isPressed)
                horizontal = 1f;
            if (Keyboard.current.spaceKey.isPressed)
                isBraking = true;

        }
        private void FixedUpdate()
        {
            currentSpeed = rb.linearVelocity.magnitude;

            if (horizontal != 0)
            {
                arc += Time.fixedDeltaTime / rampDur;
            }
            else
            {
                arc = 0.2f;
            }

            float steerLimit = Mathf.Lerp(minSteeringAngle, maxSteeringAngle, arc);
            smoothedHorizontal = Mathf.MoveTowards(smoothedHorizontal, horizontal, steerSpeed * Time.fixedDeltaTime);
            foreach (WheelCollider f in front)
            {
                f.steerAngle = steerLimit * smoothedHorizontal;
            }
           
            appliedTorque = (currentSpeed < maxSpeed) ? motorTorque * vertical : 0f;
            
            rb.linearDamping = currentSpeed / (maxSpeed * 4);
            foreach (WheelCollider f in front)
            {
                f.motorTorque = appliedTorque;
            }

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }

            float currentBrake = isBraking ? brakeForce : 0f;
            foreach (WheelCollider f in front)
            {
                f.brakeTorque = currentBrake;
            }

            foreach (WheelCollider w in rare)
            {
                w.brakeTorque = currentBrake;
                w.motorTorque = appliedTorque;

            }
            for (int i = 0; i < front.Length; i++)

                UpdateWheel(front[i], fMesh[i]);


            for (int i = 0; i < rare.Length; i++)
            {
                UpdateWheel(rare[i], rMesh[i]);
            }
        }

        void UpdateWheel(WheelCollider col, Transform mesh)
        {
            col.GetWorldPose(out Vector3 position, out Quaternion rotation);

            mesh.position = position;
            mesh.rotation = rotation;
        }
    }
