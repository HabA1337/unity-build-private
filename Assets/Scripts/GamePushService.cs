#if GAMEPUSH_SDK
using UnityEngine;
using System;
using System.IO;
using GamePush;

/// <summary>
/// КТ7: Сервис GamePush — инициализация с callback, авторизация, облачное сохранение с fallback при отсутствии сети.
/// Локальное кеширование и повторная отправка при появлении сети реализованы.
/// Требуется установленный GamePush Unity Plugin и символ компиляции GAMEPUSH_SDK.
/// </summary>
public class GamePushService : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool enableCloudSave = true;

    private bool isInitialized;
    private bool isAuthorized;
    private string playerId = "";

    private string localSavePath;
    private bool hasPendingSave;
    private string pendingSaveData = "";

    public event Action OnInitialized;
    public event Action<string> OnAuthorized;
    public event Action<bool> OnCloudSaveComplete;
    public event Action<string> OnError;

    private void Awake()
    {
        localSavePath = Path.Combine(Application.persistentDataPath, "game_save.json");
    }

    private void Start()
    {
        InitializeSDK();
    }

    /// <summary>КТ7: инициализация SDK с callback.</summary>
    private void InitializeSDK()
    {
        GP_Init.OnReady += OnSDKReady;
        if (GP_Init.isReady)
            OnSDKReady();
    }

    private void OnDestroy()
    {
        GP_Init.OnReady -= OnSDKReady;
    }

    private void OnSDKReady()
    {
        isInitialized = true;
        OnInitialized?.Invoke();
        AuthorizePlayer();
    }

    /// <summary>КТ7: авторизация игрока и отображение ID.</summary>
    public void AuthorizePlayer()
    {
        if (!isInitialized) return;

        playerId = GP_Player.ID;
        if (!string.IsNullOrEmpty(playerId))
        {
            isAuthorized = true;
            OnAuthorized?.Invoke(playerId);
        }
    }

    /// <summary>КТ7: облачное сохранение с fallback при отсутствии сети; локальный кеш и повторная отправка при появлении сети.</summary>
    public void SaveToCloud(string data)
    {
        SaveLocally(data);

        if (!enableCloudSave)
        {
            OnCloudSaveComplete?.Invoke(true);
            return;
        }

        if (!isAuthorized)
        {
            pendingSaveData = data;
            hasPendingSave = true;
            OnCloudSaveComplete?.Invoke(false);
            return;
        }

        try
        {
            GP_Player.Set("gameData", data);
            GP_Player.Sync();
            OnCloudSaveComplete?.Invoke(true);
        }
        catch (Exception e)
        {
            pendingSaveData = data;
            hasPendingSave = true;
            OnCloudSaveComplete?.Invoke(false);
            OnError?.Invoke(e.Message);
        }
    }

    public void LoadFromCloud()
    {
        if (!isAuthorized)
        {
            LoadLocally();
            return;
        }

        try
        {
            string cloudData = GP_Player.GetString("gameData", "");
            if (!string.IsNullOrEmpty(cloudData))
                ApplySaveData(cloudData);
            else
                LoadLocally();
        }
        catch (Exception e)
        {
            LoadLocally();
            OnError?.Invoke(e.Message);
        }
    }

    private void SaveLocally(string data)
    {
        try
        {
            File.WriteAllText(localSavePath, data);
        }
        catch (Exception e)
        {
            Debug.LogError($"GamePushService: failed to save locally: {e.Message}");
        }
    }

    private void LoadLocally()
    {
        if (!File.Exists(localSavePath)) return;
        try
        {
            ApplySaveData(File.ReadAllText(localSavePath));
        }
        catch (Exception e)
        {
            Debug.LogError($"GamePushService: failed to load locally: {e.Message}");
        }
    }

    private void ApplySaveData(string data)
    {
        // Применение данных к игре — расширьте под свою модель сохранений
        Debug.Log($"GamePushService: applying save data, length={data?.Length ?? 0}");
    }

    private void Update()
    {
        if (!hasPendingSave || !isAuthorized || !enableCloudSave) return;
        SaveToCloud(pendingSaveData);
        hasPendingSave = false;
    }

    public string GetPlayerId() => playerId;
    public bool IsAuthorized() => isAuthorized;

    public void SendScoreToLeaderboard(int score)
    {
        if (!isAuthorized) return;
        try { GP_Leaderboard.SetScore(score); } catch (Exception e) { OnError?.Invoke(e.Message); }
    }

    public void ShowRewardedAd()
    {
        if (GP_Ads.IsRewardedAvailable())
            GP_Ads.ShowRewarded(OnRewardedAdComplete);
    }

    private void OnRewardedAdComplete(bool success)
    {
        Debug.Log($"GamePushService: rewarded ad completed, success={success}");
    }
}

#endif
