using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(GameAnalyticsService))]
public class GameAnalyticsServiceEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        GameAnalyticsService service = (GameAnalyticsService)target;
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Test Analytics Events", EditorStyles.boldLabel);
        
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Progression Start"))
        {
            service.ProgressionStart(1);
        }
        
        if (GUILayout.Button("Progression Complete"))
        {
            service.ProgressionComplete(1, 100);
        }
        
        if (GUILayout.Button("Progression Fail"))
        {
            service.ProgressionFail(1, "Test failure");
        }
        
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Design Event"))
        {
            service.DesignEvent("test:event", 1f);
        }
        
        if (GUILayout.Button("Resource Event"))
        {
            service.ResourceEvent(GameAnalyticsSDK.GAResourceFlowType.Source, "gold", 10, "currency", "test");
        }
        
        if (GUILayout.Button("Error Event"))
        {
            service.ErrorEvent(GameAnalyticsSDK.GAErrorSeverity.Error, "Test error");
        }
        
        EditorGUILayout.EndHorizontal();
    }
}
