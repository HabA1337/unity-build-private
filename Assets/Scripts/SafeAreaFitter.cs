using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    private RectTransform rectTransform;
    private Rect lastSafeArea;
    private ScreenOrientation lastOrientation;
    
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    
    private void Start()
    {
        ApplySafeArea();
        Debug.Log($"Screen.safeArea: {Screen.safeArea}");
    }
    
    private void Update()
    {
        // Проверяем изменения safe area и ориентации в динамике
        if (Screen.safeArea != lastSafeArea || Screen.orientation != lastOrientation)
        {
            ApplySafeArea();
            lastSafeArea = Screen.safeArea;
            lastOrientation = Screen.orientation;
        }
    }
    
    private void ApplySafeArea()
    {
        Rect safeArea = Screen.safeArea;
        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;
        
        // Конвертируем из пикселей в нормализованные координаты
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;
        
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        
        // Логируем только при изменении, чтобы не засорять консоль
        if (lastSafeArea != safeArea || lastOrientation != Screen.orientation)
            Debug.Log($"SafeArea applied. Min: {anchorMin}, Max: {anchorMax}, Orientation: {Screen.orientation}");
    }
    
    private void OnRectTransformDimensionsChange()
    {
        ApplySafeArea();
    }
}
