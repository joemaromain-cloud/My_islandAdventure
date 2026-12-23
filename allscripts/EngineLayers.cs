using UnityEngine;
namespace MaroontecH
{
    public class Enginelayers : MonoBehaviour
    {
        [SerializeField] private AudioClip idle;
        [SerializeField] private AudioClip lowAcc;
        [SerializeField] private AudioClip midAcc;
        [SerializeField] private AudioClip highAcc;
        [SerializeField] private AudioClip limiter;
        [SerializeField] private wheels carWheels;
        [SerializeField] private raceWheels carwheels;
        [SerializeField] private Rigidbody rb;
        [SerializeField] private AudioSource[] source = new AudioSource[5];
        [SerializeField] private float maxSpeed = 56f;
        [SerializeField] private float masterVolume = 1.0f;
        [SerializeField] private float minPitch = 0.85f;
        [SerializeField] private float maxPitch = 1.25f;
        [SerializeField] private float RPMRise = 5.6f;
        [SerializeField]private float RPMLow = 2.5f;
        [SerializeField] private int totalGear = 5;
        private float currentRPM = 0f;
        private float smoothedThrottle = 0f;
        private float rawThrottle = 0f;
        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            AudioClip[] clips = {idle, lowAcc, midAcc, highAcc, limiter};

            for(int i = 0; i < 5;  i++)
            {
                source[i] = gameObject.AddComponent<AudioSource>();
                source[i].clip = clips[i];
                source[i].loop = true;
                source[i].playOnAwake = false;
                source[i].volume = 0f;
                source[i].spatialBlend = 1f;
                source[i].minDistance = 5f;
                source[i].maxDistance = 30f;
                source[i].dopplerLevel = 0.3f;
            }
        }
        void Start()
        {
            double audSet = AudioSettings.dspTime + 0.5;
            foreach(AudioSource n in source)
            {
                if(n != null && n.clip != null)
                n.PlayScheduled(audSet);
            }
        }
        void Update()
        {
            if(carwheels != null)
            {
                rawThrottle = Mathf.Abs(carwheels.vertical);
                smoothedThrottle = Mathf.MoveTowards(smoothedThrottle, rawThrottle, Time.deltaTime * 4);
            }
            if(carWheels != null)
            {
                rawThrottle = Mathf.Abs(carWheels.vertical);
                smoothedThrottle = Mathf.MoveTowards(smoothedThrottle, rawThrottle, Time.deltaTime * 4);
            }
            float speed = rb.linearVelocity.magnitude;
            float gearLength = maxSpeed / totalGear;
            int gear = Mathf.Clamp(Mathf.FloorToInt(speed / gearLength), 0, totalGear - 1);
            float inGear = Mathf.Clamp01((speed - gear * gearLength)/ gearLength);
            float targetRPM = Mathf.Lerp(0.25f, 1f, inGear);
            if (speed < 1f)
            {
                targetRPM = Mathf.Lerp(0.05f, 0.45f, smoothedThrottle);
            }
            else
                targetRPM = Mathf.Max(targetRPM * Mathf.Lerp(0.8f, 1f, smoothedThrottle), 0.12f);
            currentRPM = Mathf.MoveTowards(currentRPM, targetRPM, (targetRPM > currentRPM ? RPMRise: RPMLow) * Time.deltaTime);
            float wIdle = GetBellWeight(currentRPM, 0f, 0.20f);
            float wLow = GetBellWeight(currentRPM, 0.30f, 0.20f);
            float wMid= GetBellWeight(currentRPM, 0.50f, 0.30f);
            float wHigh = currentRPM > 0.9f ? 1f : GetBellWeight(currentRPM, 1f, 0.30f);
            float wLimiter= Mathf.SmoothStep(0f, 0.88f, Mathf.InverseLerp(0.88f, 1.0f, currentRPM)) * smoothedThrottle;
            if (gear < totalGear - 1)
            {
                wLimiter = 0;
            }

            wHigh *= (1.4f - wLimiter);
            float onThrottle = Mathf.Lerp(0.45f, 1f, smoothedThrottle);
            ApplyLayer(0, wIdle, 0f, 0.3f);
            ApplyLayer(1, wLow * onThrottle, 0f, 0.6f);
            ApplyLayer(2, wMid * onThrottle, 0.3f, 0.9f);
            ApplyLayer(3, wHigh * onThrottle, 0.6f, 1.0f);
            ApplyLayer(4, wLimiter, 0.9f, 1.0f);
        }
        private float GetBellWeight(float rpm, float center, float width)
        {
            return Mathf.Clamp01(1f - Mathf.Abs(rpm - center) / width);  
        }
        private void ApplyLayer(int index, float weight, float minRPM, float maxRPM)
        {
            source[index].volume = Mathf.Lerp(source[index].volume, weight * masterVolume, Time.deltaTime * 15);
            source[index].pitch = Mathf.Lerp(minPitch, maxPitch, Mathf.InverseLerp(minRPM, maxRPM, currentRPM));
        }
    }
}