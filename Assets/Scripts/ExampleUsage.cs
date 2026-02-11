using UnityEngine;

/// <summary>
/// Пример использования различных сервисов в проекте
/// </summary>
public class ExampleUsage : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RemoteConfigLoader configLoader;
#if UNITY_ADS
    [SerializeField] private AdService adService;
#endif
    [SerializeField] private GameAnalyticsService analyticsService;
#if GAMEPUSH_SDK
    [SerializeField] private GamePushService gamePushService;
#endif
    [SerializeField] private Weapon weapon;
    
    private int currentLevel = 1;
    private int gold = 100;
    
    private void Start()
    {
        // Подписка на события
        if (configLoader != null)
        {
            configLoader.OnConfigLoaded += OnConfigLoaded;
            configLoader.LoadConfig();
        }

#if UNITY_ADS        
        if (adService != null)
        {
            adService.OnAdsInitialized += OnAdsInitialized;
            adService.OnRewardedAdCompleted += OnRewardedAdCompleted;
        }
#endif
        
#if GAMEPUSH_SDK
        if (gamePushService != null)
        {
            gamePushService.OnAuthorized += OnPlayerAuthorized;
            gamePushService.OnCloudSaveComplete += OnCloudSaveComplete;
        }
#endif
    }
    
    private void OnConfigLoaded(WeaponConfig[] configs)
    {
        Debug.Log($"Config loaded: {configs.Length} weapons");
    }

#if UNITY_ADS
    private void OnAdsInitialized()
    {
        Debug.Log("Ads initialized. Loading banner...");
        if (adService != null)
        {
            adService.LoadBanner();
        }
    }
    
    private void OnRewardedAdCompleted(bool success)
    {
        if (success)
        {
            Debug.Log("Rewarded ad completed! Giving reward...");
            gold += 50;
            if (analyticsService != null)
            {
                analyticsService.ResourceEvent(GameAnalyticsSDK.GAResourceFlowType.Source, "gold", 50, "reward", "ad_reward");
            }
        }
    }
#endif
    
    #if GAMEPUSH_SDK
    private void OnPlayerAuthorized(string playerId)
    {
        Debug.Log($"Player authorized: {playerId}");
        if (gamePushService != null)
        {
            gamePushService.LoadFromCloud();
        }
    }
    
    private void OnCloudSaveComplete(bool success)
    {
        Debug.Log($"Cloud save complete: {success}");
    }
    #endif
    
    // Примеры использования аналитики
    public void StartLevel()
    {
        if (analyticsService != null)
        {
            analyticsService.ProgressionStart(currentLevel);
        }
    }
    
    public void CompleteLevel(int score)
    {
        if (analyticsService != null)
        {
            analyticsService.ProgressionComplete(currentLevel, score);
        }
        currentLevel++;
    }
    
    public void FailLevel(string reason)
    {
        if (analyticsService != null)
        {
            analyticsService.ProgressionFail(currentLevel, reason);
        }
    }
    
    public void OpenShop()
    {
        if (analyticsService != null)
        {
            analyticsService.DesignEvent("shop:open");
        }
    }
    
    public void KillEnemy(string enemyType)
    {
        if (analyticsService != null)
        {
            analyticsService.DesignEvent($"enemy:kill:{enemyType}");
        }
    }
    
    public void SpendGold(int amount)
    {
        gold -= amount;
        if (analyticsService != null)
        {
            analyticsService.ResourceEvent(GameAnalyticsSDK.GAResourceFlowType.Sink, "gold", amount, "currency", "purchase");
        }
    }
    
    public void TriggerError()
    {
        if (analyticsService != null)
        {
            analyticsService.ErrorEvent(GameAnalyticsSDK.GAErrorSeverity.Error, "Test error event");
        }
    }
}
