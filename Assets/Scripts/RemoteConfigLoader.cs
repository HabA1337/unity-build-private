using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class WeaponConfig
{
    public int id;
    public float damage;
    public float cooldown;
}

[System.Serializable]
public class WeaponConfigData
{
    public WeaponConfig[] weapons;
}

public class RemoteConfigLoader : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private string configURL = "https://raw.githubusercontent.com/yourusername/config/main/weapons.csv";
    [SerializeField] private bool useJSON = false;
    
    [Header("Default Values")]
    [SerializeField] private float defaultDamage = 10f;
    [SerializeField] private float defaultCooldown = 1f;
    
    private string localConfigPath;
    private WeaponConfig[] loadedConfigs;
    
    public event Action<WeaponConfig[]> OnConfigLoaded;
    public event Action<string> OnConfigError;
    
    private void Awake()
    {
        localConfigPath = Path.Combine(Application.persistentDataPath, "weapon_config.json");
    }
    
    public void LoadConfig()
    {
        StartCoroutine(LoadConfigCoroutine());
    }
    
    private IEnumerator LoadConfigCoroutine()
    {
        Debug.Log($"Loading config from: {configURL}");
        
        using (UnityWebRequest request = UnityWebRequest.Get(configURL))
        {
            yield return request.SendWebRequest();
            
            if (request.result == UnityWebRequest.Result.Success)
            {
                string data = request.downloadHandler.text;
                Debug.Log("Config loaded successfully from remote source");
                
                if (ParseAndValidateConfig(data))
                {
                    // Сохраняем локальную копию
                    SaveLocalConfig(data);
                    OnConfigLoaded?.Invoke(loadedConfigs);
                }
            }
            else
            {
                // П.3 Поведение при ошибках: при неудаче загрузки по URL — пробуем локальную копию
                Debug.LogWarning($"Failed to load remote config: {request.error}. Trying local copy...");
                LoadLocalConfig();
            }
        }
    }
    
    private bool ParseAndValidateConfig(string data)
    {
        try
        {
            if (useJSON)
            {
                ParseJSON(data);
            }
            else
            {
                ParseCSV(data);
            }
            
            // Валидация
            if (loadedConfigs == null || loadedConfigs.Length == 0)
            {
                throw new Exception("No config data found");
            }
            
            foreach (var config in loadedConfigs)
            {
                if (config.damage < 0)
                {
                    throw new Exception($"Invalid damage value: {config.damage}. Must be >= 0");
                }
                
                if (config.cooldown <= 0)
                {
                    throw new Exception($"Invalid cooldown value: {config.cooldown}. Must be > 0");
                }
            }
            
            Debug.Log($"Config validated successfully. Loaded {loadedConfigs.Length} weapons");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Config parsing/validation failed: {e.Message}");
            OnConfigError?.Invoke(e.Message);
            UseDefaultValues();
            return false;
        }
    }
    
    private void ParseCSV(string csvData)
    {
        string[] lines = csvData.Split('\n');
        System.Collections.Generic.List<WeaponConfig> configs = new System.Collections.Generic.List<WeaponConfig>();
        
        // Пропускаем заголовок
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;
            
            string[] values = line.Split(',');
            if (values.Length >= 3)
            {
                WeaponConfig config = new WeaponConfig
                {
                    id = int.Parse(values[0].Trim()),
                    damage = float.Parse(values[1].Trim()),
                    cooldown = float.Parse(values[2].Trim())
                };
                configs.Add(config);
            }
        }
        
        loadedConfigs = configs.ToArray();
    }
    
    private void ParseJSON(string jsonData)
    {
        WeaponConfigData data = JsonUtility.FromJson<WeaponConfigData>(jsonData);
        loadedConfigs = data.weapons;
    }
    
    private void SaveLocalConfig(string data)
    {
        try
        {
            File.WriteAllText(localConfigPath, data);
            Debug.Log($"Config saved locally to: {localConfigPath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save local config: {e.Message}");
        }
    }
    
    /// <summary>
    /// П.3 Поведение при ошибках: загрузка локальной копии. Если локальной копии нет или она не читается — UseDefaultValues + лог ошибки.
    /// </summary>
    private void LoadLocalConfig()
    {
        if (File.Exists(localConfigPath))
        {
            try
            {
                string data = File.ReadAllText(localConfigPath);
                Debug.Log("Loading config from local copy");
                
                if (ParseAndValidateConfig(data))
                {
                    OnConfigLoaded?.Invoke(loadedConfigs);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load local config: {e.Message}");
                UseDefaultValues();
            }
        }
        else
        {
            // П.3 Нет локальной копии — значения по умолчанию и лог ошибки
            Debug.LogWarning("No local config found. Using default values");
            UseDefaultValues();
        }
    }
    
    /// <summary>
    /// Пункт 3. Поведение при ошибках: если нет локальной копии — используем значения по умолчанию и логируем ошибку.
    /// </summary>
    private void UseDefaultValues()
    {
        string errorMessage = "RemoteConfigLoader: не удалось загрузить конфиг (удалённо и локально). Используются значения по умолчанию.";
        Debug.LogError(errorMessage);
        
        loadedConfigs = new WeaponConfig[]
        {
            new WeaponConfig
            {
                id = 0,
                damage = defaultDamage,
                cooldown = defaultCooldown
            }
        };
        
        OnConfigLoaded?.Invoke(loadedConfigs);
        OnConfigError?.Invoke(errorMessage);
    }
    
    public WeaponConfig[] GetConfigs()
    {
        return loadedConfigs;
    }
    
    public WeaponConfig GetConfigById(int id)
    {
        if (loadedConfigs == null) return null;
        
        foreach (var config in loadedConfigs)
        {
            if (config.id == id)
                return config;
        }
        
        return null;
    }
}
