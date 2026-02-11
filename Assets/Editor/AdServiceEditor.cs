using UnityEngine;
using UnityEditor;

#if UNITY_ADS

[CustomEditor(typeof(AdService))]
public class AdServiceEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        AdService adService = (AdService)target;
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Test Ads in Editor", EditorStyles.boldLabel);
        
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Load Banner"))
        {
            adService.LoadBanner();
        }
        
        if (GUILayout.Button("Show Banner"))
        {
            adService.ShowBanner();
        }
        
        if (GUILayout.Button("Hide Banner"))
        {
            adService.HideBanner();
        }
        
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Load Rewarded Ad"))
        {
            adService.LoadRewardedAd();
        }
        
        if (GUILayout.Button("Show Rewarded Ad"))
        {
            adService.ShowRewardedAd();
        }
        
        EditorGUILayout.EndHorizontal();
    }
}

#endif
