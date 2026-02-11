using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Properties")]
    [SerializeField] private int weaponId = 0;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float cooldown = 1f;
    
    private float lastFireTime = 0f;
    private RemoteConfigLoader configLoader;
    
    public float Damage => damage;
    public float Cooldown => cooldown;
    public bool CanFire => Time.time >= lastFireTime + cooldown;
    
    private void Start()
    {
        configLoader = FindObjectOfType<RemoteConfigLoader>();
        
        if (configLoader != null)
        {
            configLoader.OnConfigLoaded += ApplyConfig;
            configLoader.LoadConfig();
        }
        else
        {
            Debug.LogWarning("RemoteConfigLoader not found. Using default values");
        }
    }
    
    private void OnDestroy()
    {
        if (configLoader != null)
        {
            configLoader.OnConfigLoaded -= ApplyConfig;
        }
    }
    
    private void ApplyConfig(WeaponConfig[] configs)
    {
        WeaponConfig config = configLoader.GetConfigById(weaponId);
        
        if (config != null)
        {
            damage = config.damage;
            cooldown = config.cooldown;
            
            Debug.Log($"Weapon {weaponId} configured: Damage={damage}, Cooldown={cooldown}");
        }
        else
        {
            Debug.LogWarning($"Config for weapon ID {weaponId} not found");
        }
    }
    
    public void Fire()
    {
        if (!CanFire)
        {
            Debug.Log("Weapon is on cooldown");
            return;
        }
        
        lastFireTime = Time.time;
        Debug.Log($"Weapon fired! Damage: {damage}");
        // Здесь можно добавить логику выстрела
    }
    
    private void OnValidate()
    {
        if (damage < 0) damage = 0;
        if (cooldown <= 0) cooldown = 0.1f;
    }
}
