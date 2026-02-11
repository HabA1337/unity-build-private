using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Утилита для установки кастомного WebGL шаблона
/// </summary>
public class WebGLTemplateInstaller : EditorWindow
{
    private string templatePath = "";
    
    [MenuItem("Tools/Install WebGL Template")]
    public static void ShowWindow()
    {
        GetWindow<WebGLTemplateInstaller>("WebGL Template Installer");
    }
    
    private void OnGUI()
    {
        GUILayout.Label("Install Custom WebGL Template", EditorStyles.boldLabel);
        
        EditorGUILayout.Space();
        
        EditorGUILayout.LabelField("Template Path:", templatePath);
        
        if (GUILayout.Button("Select Template Folder"))
        {
            string path = EditorUtility.OpenFolderPanel("Select WebGL Template Folder", "", "");
            if (!string.IsNullOrEmpty(path))
            {
                templatePath = path;
            }
        }
        
        EditorGUILayout.Space();
        
        if (GUILayout.Button("Install Template"))
        {
            if (string.IsNullOrEmpty(templatePath))
            {
                EditorUtility.DisplayDialog("Error", "Please select a template folder first", "OK");
                return;
            }
            
            InstallTemplate();
        }
    }
    
    private void InstallTemplate()
    {
        string targetPath = Path.Combine(Application.dataPath, "WebGLTemplates", Path.GetFileName(templatePath));
        
        if (!Directory.Exists(Path.GetDirectoryName(targetPath)))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath));
        }
        
        if (Directory.Exists(targetPath))
        {
            if (!EditorUtility.DisplayDialog("Template Exists", 
                "Template folder already exists. Overwrite?", "Yes", "No"))
            {
                return;
            }
            Directory.Delete(targetPath, true);
        }
        
        FileUtil.CopyFileOrDirectory(templatePath, targetPath);
        
        AssetDatabase.Refresh();
        
        EditorUtility.DisplayDialog("Success", "Template installed successfully!", "OK");
    }
}
