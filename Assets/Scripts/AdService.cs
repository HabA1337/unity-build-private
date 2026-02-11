#if UNITY_ADS
using UnityEngine;
using UnityEngine.Advertisements;
using System;

/// <summary>
/// КТ4: сервис работы с Unity Ads.
/// Компилируется только когда подключён пакет Ads (символ UNITY_ADS).
/// </summary>
public class AdService : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [Header("Platform Settings")]
    [SerializeField] private string androidGameId = "YourAndroidGameID";
    [SerializeField] private string iosGameId = "YourIOSGameID";
    
    [Header("Placement IDs")]
    [SerializeField] private string bannerPlacementId = "Banner_Android";
    [SerializeField] private string rewardedPlacementId = "Rewarded_Android";
    
    [Header("Banner Settings")]
    [SerializeField] private BannerPosition bannerPosition = BannerPosition.BOTTOM_CENTER;
    
    private string currentGameId;
    private string currentBannerPlacementId;
    private string currentRewardedPlacementId;
    
    public event Action OnAdsInitialized;
    public event Action<bool> OnRewardedAdCompleted;
    public event Action<string> OnAdError;
    
    private void Awake()
    {
        DetectPlatform();
        InitializeAds();
    }
    
    private void DetectPlatform()
    {
#if UNITY_ANDROID
        currentGameId = androidGameId;
        currentBannerPlacementId = "Banner_Android";
        currentRewardedPlacementId = "Rewarded_Android";
        Debug.Log("Platform detected: Android");
#elif UNITY_IOS
        currentGameId = iosGameId;
        currentBannerPlacementId = "Banner_iOS";
        currentRewardedPlacementId = "Rewarded_iOS";
        Debug.Log("Platform detected: iOS");
#else
        // Для редактора используем тестовый режим
        currentGameId = androidGameId;
        currentBannerPlacementId = "Banner_Android";
        currentRewardedPlacementId = "Rewarded_Android";
        Debug.Log("Platform detected: Editor (using Android test mode)");
#endif
    }
    
    private void InitializeAds()
    {
        Advertisement.Initialize(currentGameId, false, this);
    }
    
    public void LoadBanner()
    {
        if (!Advertisement.isInitialized)
        {
            Debug.LogWarning("Ads not initialized yet");
            return;
        }
        
        Advertisement.Banner.SetPosition(bannerPosition);
        Advertisement.Banner.Load(currentBannerPlacementId, new BannerLoadOptions
        {
            loadCallback = OnBannerLoaded,
            errorCallback = OnBannerError
        });
    }
    
    public void ShowBanner()
    {
        if (Advertisement.Banner.isLoaded)
        {
            Advertisement.Banner.Show(currentBannerPlacementId);
            Debug.Log("Banner shown");
        }
        else
        {
            Debug.LogWarning("Banner not loaded. Loading...");
            LoadBanner();
        }
    }
    
    public void HideBanner()
    {
        if (Advertisement.Banner.isLoaded)
        {
            Advertisement.Banner.Hide();
            Debug.Log("Banner hidden");
        }
    }
    
    public void LoadRewardedAd()
    {
        if (!Advertisement.isInitialized)
        {
            Debug.LogWarning("Ads not initialized yet");
            return;
        }
        
        Advertisement.Load(currentRewardedPlacementId, this);
    }
    
    public void ShowRewardedAd()
    {
        if (Advertisement.isInitialized)
        {
            Advertisement.Show(currentRewardedPlacementId, this);
        }
        else
        {
            Debug.LogWarning("Ads not initialized");
        }
    }
    
    // IUnityAdsInitializationListener
    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialization complete");
        OnAdsInitialized?.Invoke();
    }
    
    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.LogError($"Unity Ads initialization failed: {error} - {message}");
        OnAdError?.Invoke($"Initialization failed: {message}");
    }
    
    // IUnityAdsLoadListener
    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log($"Ad loaded: {placementId}");
    }
    
    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.LogError($"Failed to load ad {placementId}: {error} - {message}");
        OnAdError?.Invoke($"Load failed: {message}");
    }
    
    // IUnityAdsShowListener
    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.LogError($"Failed to show ad {placementId}: {error} - {message}");
        OnAdError?.Invoke($"Show failed: {message}");
    }
    
    public void OnUnityAdsShowStart(string placementId)
    {
        Debug.Log($"Ad show started: {placementId}");
    }
    
    public void OnUnityAdsShowClick(string placementId)
    {
        Debug.Log($"Ad clicked: {placementId}");
    }
    
    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        if (placementId == currentRewardedPlacementId && showCompletionState == UnityAdsShowCompletionState.COMPLETED)
        {
            Debug.Log("Rewarded ad completed. Reward user!");
            OnRewardedAdCompleted?.Invoke(true);
        }
        else
        {
            OnRewardedAdCompleted?.Invoke(false);
        }
    }
    
    private void OnBannerLoaded()
    {
        Debug.Log("Banner loaded successfully");
    }
    
    private void OnBannerError(string message)
    {
        Debug.LogError($"Banner error: {message}");
        OnAdError?.Invoke($"Banner error: {message}");
    }
}

#endif
