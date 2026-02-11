using UnityEngine;

/// <summary>
/// Демо-скрипт для КТ5: демонстрация работы SafeArea
/// </summary>
public class SafeAreaDemo : MonoBehaviour
{
    private void Start()
    {
        // Выводим Screen.safeArea в консоль при запуске сцены
        Debug.Log($"Screen.safeArea: {Screen.safeArea}");
        Debug.Log($"Screen.width: {Screen.width}, Screen.height: {Screen.height}");
        Debug.Log($"Screen.orientation: {Screen.orientation}");
    }
    
    private void Update()
    {
        // Можно добавить логирование при изменении ориентации
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log($"Current SafeArea: {Screen.safeArea}");
            Debug.Log($"Current Orientation: {Screen.orientation}");
        }
    }
}
