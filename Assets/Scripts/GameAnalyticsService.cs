using UnityEngine;
using GameAnalyticsSDK;

public class GameAnalyticsService : MonoBehaviour
{
    private void Start()
    {
        // Инициализация GameAnalytics
        GameAnalytics.Initialize();
        Debug.Log("GameAnalytics initialized");
    }
    
    // Progression Events
    public void ProgressionStart(int level)
    {
        GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, $"Level_{level}");
        Debug.Log($"Progression Start: Level {level}");
    }
    
    public void ProgressionComplete(int level, int score = 0)
    {
        // В версии SDK 7.x перегрузка с числовым score заменена на словарь полей.
        // Для КТ достаточно события завершения без дополнительного поля score.
        GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, $"Level_{level}");
        Debug.Log($"Progression Complete: Level {level}, Score (logged only): {score}");
    }
    
    public void ProgressionFail(int level, string reason = "")
    {
        // Аналогично: отправляем событие Fail без дополнительных полей.
        GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, $"Level_{level}");
        Debug.Log($"Progression Fail: Level {level}, Reason: {reason}");
    }
    
    // Design Events
    public void DesignEvent(string eventName, float value = 0f)
    {
        GameAnalytics.NewDesignEvent(eventName, value);
        Debug.Log($"Design Event: {eventName}, Value: {value}");
    }
    
    // Resource Events
    public void ResourceEvent(GAResourceFlowType flowType, string currency, float amount, string itemType, string itemId)
    {
        GameAnalytics.NewResourceEvent(flowType, currency, amount, itemType, itemId);
        Debug.Log($"Resource Event: {flowType}, {currency}, {amount}, {itemType}, {itemId}");
    }
    
    // Business Events
    public void BusinessEvent(string currency, int amount, string itemType, string itemId, string cartType)
    {
        GameAnalytics.NewBusinessEvent(currency, amount, itemType, itemId, cartType);
        Debug.Log($"Business Event: {currency}, {amount}, {itemType}, {itemId}, {cartType}");
    }
    
    // Error Events
    public void ErrorEvent(GAErrorSeverity severity, string message)
    {
        GameAnalytics.NewErrorEvent(severity, message);
        Debug.Log($"Error Event: {severity}, {message}");
    }
}
