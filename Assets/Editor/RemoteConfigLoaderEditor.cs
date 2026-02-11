using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(RemoteConfigLoader))]
public class RemoteConfigLoaderEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        RemoteConfigLoader loader = (RemoteConfigLoader)target;
        
        EditorGUILayout.Space();
        
        if (GUILayout.Button("Load Config"))
        {
            loader.LoadConfig();
        }
        
        if (GUILayout.Button("Get Configs"))
        {
            var configs = loader.GetConfigs();
            if (configs != null)
            {
                Debug.Log($"Loaded {configs.Length} configs");
                foreach (var config in configs)
                {
                    Debug.Log($"ID: {config.id}, Damage: {config.damage}, Cooldown: {config.cooldown}");
                }
            }
        }
    }
}
