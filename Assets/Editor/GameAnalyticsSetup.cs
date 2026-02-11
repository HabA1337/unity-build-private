using UnityEngine;
using UnityEditor;

/// <summary>
/// Утилита для настройки GameAnalytics
/// </summary>
public class GameAnalyticsSetup : EditorWindow
{
    private string gameKey = "";
    private string secretKey = "";
    
    [MenuItem("Tools/GameAnalytics Setup")]
    public static void ShowWindow()
    {
        GetWindow<GameAnalyticsSetup>("GameAnalytics Setup");
    }
    
    private void OnGUI()
    {
        GUILayout.Label("GameAnalytics Configuration", EditorStyles.boldLabel);
        
        EditorGUILayout.Space();
        
        gameKey = EditorGUILayout.TextField("Game Key:", gameKey);
        secretKey = EditorGUILayout.PasswordField("Secret Key:", secretKey);
        
        EditorGUILayout.Space();
        
        EditorGUILayout.HelpBox("После установки SDK, настройте ключи в GameAnalytics настройках проекта", MessageType.Info);
        
        if (GUILayout.Button("Open GameAnalytics Settings"))
        {
            // Открываем настройки GameAnalytics если они доступны
            var settings = Resources.FindObjectsOfTypeAll<ScriptableObject>();
            foreach (var setting in settings)
            {
                if (setting.name.Contains("GameAnalytics"))
                {
                    Selection.activeObject = setting;
                    EditorUtility.FocusProjectWindow();
                    break;
                }
            }
        }
    }
}
