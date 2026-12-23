using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MaroontecH;

public class FuelBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private wheels vehicleWheels;
    [SerializeField] private Image fuelFillImage;        
    [SerializeField] private TextMeshProUGUI fuelText;  
    [SerializeField] private TextMeshProUGUI statusText; 
    [Header("Fuel Settings")]
    [SerializeField] private float maxFuel = 20f;
    [SerializeField] private float smoothSpeed = 8f;

    [Header("Colors")]
    [SerializeField] private Color fullColor = new Color(0.18f, 0.85f, 0.45f);  
    [SerializeField] private Color midColor = new Color(0.96f, 0.72f, 0.15f);  
    [SerializeField] private Color lowColor = new Color(0.92f, 0.22f, 0.25f);   

    private float displayedFill = 1f;

    private void Start()
    {
        if (persistobj.Instance != null)
        {
            displayedFill = Mathf.Clamp01(persistobj.Instance.currentFuelLevel / maxFuel);
        }
    }

    private void Update()
    {
        if (persistobj.Instance == null || fuelFillImage == null) return;

        float currentFuel = Mathf.Clamp(persistobj.Instance.currentFuelLevel, 0f, maxFuel);
        float targetFill = currentFuel / maxFuel;

        // Smooth bar animation during driving and refuelling
        displayedFill = Mathf.Lerp(displayedFill, targetFill, Time.deltaTime * smoothSpeed);
        fuelFillImage.fillAmount = displayedFill;

        // Color & status feedback
        if (targetFill <= 0.01f)
        {
            fuelFillImage.color = lowColor;
            if (statusText != null)
            {
                statusText.text = "EMPTY - LIMP MODE";
                statusText.color = lowColor;
            }
        }
        else if (targetFill <= 0.25f)
        {
            // Gentle pulse when below 25% (5L)
            float pulse = Mathf.PingPong(Time.time * 4f, 1f);
            fuelFillImage.color = Color.Lerp(lowColor, Color.white, pulse * 0.35f);
            if (statusText != null)
            {
                statusText.text = "LOW FUEL";
                statusText.color = lowColor;
            }
        }
        else if (targetFill <= 0.55f)
        {
            fuelFillImage.color = midColor;
            if (statusText != null)
            {
                statusText.text = "MODERATE";
                statusText.color = midColor;
            }
        }
        else
        {
            fuelFillImage.color = fullColor;
            if (statusText != null)
            {
                statusText.text = "FUEL OK";
                statusText.color = fullColor;
            }
        }

        // Numeric readout
        if (fuelText != null)
        {
            int percent = Mathf.RoundToInt(targetFill * 100f);
            fuelText.text = $"{currentFuel:F1} / {maxFuel:F0} L ({percent}%)";
        }
    }
}
