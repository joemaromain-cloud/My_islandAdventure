using UnityEngine;
using System.IO;

public class persistobj : MonoBehaviour
{
    public static persistobj Instance;
    public Transform car;
    public float totalCoins = 240f;
    public float activeLoan;
    public int currentTier = 1;
    public int currentLevel = 1;
    public int beaconNo = 0;
    public float currentFuelLevel = 20f;
    public bool isGuideRead;
    public int terrIndex = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private string GetSavePath()
    {
        return Path.Combine(Application.persistentDataPath, "save.json");
    }
    public void SaveGame()
    {
        saveData data = new saveData();
        data.totalCoins = totalCoins;
        data.activeLoan = activeLoan;
        data.currentTier = currentTier; 
        data.currentLevel = currentLevel;
        data.beaconNo = beaconNo;
        data.isGuideRead = isGuideRead;
        data.currentFuelLevel = currentFuelLevel;
        data.terrIndex = terrIndex;
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(GetSavePath(), json);
    }
    
    private void LoadGame()
    {
        string path = GetSavePath();
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            saveData data = JsonUtility.FromJson<saveData>(json);
            totalCoins = data.totalCoins;
            activeLoan = data.activeLoan;
            currentTier = data.currentTier;
            currentLevel = data.currentLevel;
            beaconNo = data.beaconNo;
            isGuideRead = data.isGuideRead;
            currentFuelLevel = data.currentFuelLevel;
            terrIndex = data.terrIndex;
        }
        
        else
        {
            SaveGame();
        }
    }
    void OnApplicationQuit()
    {
        SaveGame();
    }
}
[System.Serializable]class saveData
{
    public float totalCoins;
    public float activeLoan;
    public int currentTier;
    public int currentLevel;
    public int beaconNo;
    public float currentFuelLevel;
    public bool isGuideRead;
    public int terrIndex;
}
