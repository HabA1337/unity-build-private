using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// КТ5: Создание демо-сцены с Canvas, SafeAreaPanel, HUD (LeftAction, RightAction, TopBar), фоном и выводом Screen.safeArea.
/// Меню: Tools → Create KT5 Demo Scene
/// </summary>
public static class CreateKT5DemoScene
{
    private const string ScenePath = "Assets/Scenes/KT5_DemoScene.unity";

    [MenuItem("Tools/Create KT5 Demo Scene")]
    public static void Create()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // EventSystem
        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // Canvas
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // Background (вне SafeAreaPanel — на весь экран, может заходить под вырезы)
        var bgGO = new GameObject("Background");
        bgGO.transform.SetParent(canvasGO.transform, false);
        var bgRect = bgGO.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        var bgImage = bgGO.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.25f, 0.35f);

        // SafeAreaPanel с SafeAreaFitter
        var safeAreaGO = new GameObject("SafeAreaPanel");
        safeAreaGO.transform.SetParent(canvasGO.transform, false);
        var safeRect = safeAreaGO.AddComponent<RectTransform>();
        safeRect.anchorMin = Vector2.zero;
        safeRect.anchorMax = Vector2.one;
        safeRect.offsetMin = Vector2.zero;
        safeRect.offsetMax = Vector2.zero;
        safeAreaGO.AddComponent<SafeAreaFitter>();

        // TopBar (вверху, лого/текст)
        var topBarGO = new GameObject("TopBar");
        topBarGO.transform.SetParent(safeAreaGO.transform, false);
        var topRect = topBarGO.AddComponent<RectTransform>();
        topRect.anchorMin = new Vector2(0, 1);
        topRect.anchorMax = new Vector2(1, 1);
        topRect.pivot = new Vector2(0.5f, 1);
        topRect.offsetMin = new Vector2(20, -120);
        topRect.offsetMax = new Vector2(-20, -20);
        var topImg = topBarGO.AddComponent<Image>();
        topImg.color = new Color(0.15f, 0.15f, 0.2f);
        var topTextGO = new GameObject("Text");
        topTextGO.transform.SetParent(topBarGO.transform, false);
        var topText = topTextGO.AddComponent<Text>();
        topText.text = "KT5 Demo";
        topText.fontSize = 36;
        topText.alignment = TextAnchor.MiddleCenter;
        topText.color = Color.white;
        var textRect = topTextGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // LeftAction (кнопка внизу слева)
        var leftBtnGO = new GameObject("LeftAction");
        leftBtnGO.transform.SetParent(safeAreaGO.transform, false);
        var leftRect = leftBtnGO.AddComponent<RectTransform>();
        leftRect.anchorMin = new Vector2(0, 0);
        leftRect.anchorMax = new Vector2(0, 0);
        leftRect.pivot = new Vector2(0, 0);
        leftRect.anchoredPosition = new Vector2(40, 40);
        leftRect.sizeDelta = new Vector2(160, 80);
        var leftImg = leftBtnGO.AddComponent<Image>();
        leftImg.color = new Color(0.2f, 0.5f, 0.3f);
        var leftBtn = leftBtnGO.AddComponent<Button>();
        var leftTextGO = new GameObject("Text");
        leftTextGO.transform.SetParent(leftBtnGO.transform, false);
        var leftText = leftTextGO.AddComponent<Text>();
        leftText.text = "Left";
        leftText.fontSize = 24;
        leftText.alignment = TextAnchor.MiddleCenter;
        leftText.color = Color.white;
        var leftTextRect = leftTextGO.GetComponent<RectTransform>();
        leftTextRect.anchorMin = Vector2.zero;
        leftTextRect.anchorMax = Vector2.one;
        leftTextRect.offsetMin = Vector2.zero;
        leftTextRect.offsetMax = Vector2.zero;

        // RightAction (кнопка внизу справа)
        var rightBtnGO = new GameObject("RightAction");
        rightBtnGO.transform.SetParent(safeAreaGO.transform, false);
        var rightRect = rightBtnGO.AddComponent<RectTransform>();
        rightRect.anchorMin = new Vector2(1, 0);
        rightRect.anchorMax = new Vector2(1, 0);
        rightRect.pivot = new Vector2(1, 0);
        rightRect.anchoredPosition = new Vector2(-40, 40);
        rightRect.sizeDelta = new Vector2(160, 80);
        var rightImg = rightBtnGO.AddComponent<Image>();
        rightImg.color = new Color(0.5f, 0.2f, 0.4f);
        rightBtnGO.AddComponent<Button>();
        var rightTextGO = new GameObject("Text");
        rightTextGO.transform.SetParent(rightBtnGO.transform, false);
        var rightText = rightTextGO.AddComponent<Text>();
        rightText.text = "Right";
        rightText.fontSize = 24;
        rightText.alignment = TextAnchor.MiddleCenter;
        rightText.color = Color.white;
        var rightTextRect = rightTextGO.GetComponent<RectTransform>();
        rightTextRect.anchorMin = Vector2.zero;
        rightTextRect.anchorMax = Vector2.one;
        rightTextRect.offsetMin = Vector2.zero;
        rightTextRect.offsetMax = Vector2.zero;

        // Объект для вывода Screen.safeArea в консоль при запуске
        var loggerGO = new GameObject("SafeAreaLogger");
        loggerGO.AddComponent<SafeAreaDemo>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.Refresh();
        Debug.Log($"KT5 Demo Scene saved: {ScenePath}. Add it to Build Settings and test with Device Simulator.");
    }
}
