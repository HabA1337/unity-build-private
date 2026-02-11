using UnityEngine;

#if UNITY_ADS

/// <summary>
/// КТ4 п.7: Точки вызова рекламы в приложении.
/// Скрипт активен только при наличии Unity Ads (символ UNITY_ADS).
/// </summary>
[RequireComponent(typeof(AdService))]
public class AdsIntegrationPoints : MonoBehaviour
{
    private AdService _adService;
    
    private void Awake()
    {
        _adService = GetComponent<AdService>();
    }
    
    private void Start()
    {
        _adService.OnAdsInitialized += OnAdsReady;
    }
    
    private void OnDestroy()
    {
        if (_adService != null)
            _adService.OnAdsInitialized -= OnAdsReady;
    }
    
    private void OnAdsReady()
    {
        _adService.LoadBanner();
        _adService.LoadRewardedAd();
    }
    
    public void ShowBannerAtMenuOrLevel()
    {
        if (_adService != null)
            _adService.ShowBanner();
    }
    
    public void HideBannerWhenLeaving()
    {
        if (_adService != null)
            _adService.HideBanner();
    }
    
    public void ShowRewardedForExtraLifeOrReward()
    {
        if (_adService != null)
            _adService.ShowRewardedAd();
    }
    
    public void OnGameOverOfferRewarded()
    {
        ShowRewardedForExtraLifeOrReward();
    }
    
    public void OnLevelCompleteShowBanner()
    {
        if (_adService != null)
            _adService.ShowBanner();
    }
}

#endif
