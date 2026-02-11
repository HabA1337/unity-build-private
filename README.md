# Unity Project - Контрольные задания

Этот проект содержит реализацию всех контрольных заданий по Unity разработке.

## Структура проекта

### КТ 1: Скрипты автоматической сборки
- **Assets/Editor/BuildScript.cs** - Скрипты для автоматической сборки проекта под PC, Android и WebGL
- Использование: Меню Unity -> Build -> Build All / Build PC / Build Android / Build WebGL

### КТ 2: GitHub Actions пайплайн
- **.github/workflows/buildPipeline.yaml** - Пайплайн для автоматической сборки и деплоя WebGL билда на GitHub Pages

### RemoteConfigLoader
- **Assets/Scripts/RemoteConfigLoader.cs** - Система загрузки удаленной конфигурации с валидацией и кешированием
- **Assets/Scripts/Weapon.cs** - Класс оружия, который использует конфигурацию

### КТ4: Unity Ads Monetization
- **Assets/Scripts/AdService.cs** — универсальный сервис (баннеры, rewarded, авто-платформа)
- **Assets/Editor/AdServiceEditor.cs** — тестовые кнопки в редакторе, баннер внизу по центру
- **Assets/Scripts/AdsIntegrationPoints.cs** — точки вызова рекламы в приложении (п.7)

### КТ5: SafeArea и адаптивный UI
- **Assets/Scripts/SafeAreaFitter.cs** — адаптация UI под SafeArea
- **Assets/Scripts/SafeAreaDemo.cs** — вывод Screen.safeArea в консоль при запуске
- **Assets/Editor/CreateKT5DemoScene.cs** — создание демо-сцены: **Tools → Create KT5 Demo Scene**

### КТ6: GameAnalytics
- **Assets/Scripts/GameAnalyticsService.cs** - Сервис для отправки аналитических событий

### КТ7: GamePush SDK
- **Assets/Scripts/GamePushService.cs** - Сервис для работы с GamePush (авторизация, облачное сохранение)

## Настройка

### Для КТ 1:
1. Откройте проект в Unity
2. Используйте меню Build для сборки проекта

### Для КТ 2:
1. Создайте приватный репозиторий с веткой `build`
2. Добавьте секреты в GitHub:
   - `UNITY_LICENSE` - содержимое файла .ulf
   - `UNITY_EMAIL` - ваша почта Unity
   - `UNITY_PASSWORD` - ваш пароль Unity
   - `SSH_PRIVATE_KEY` - приватный SSH ключ
   - `PUBLIC_REPO` - имя публичного репозитория (формат: username/repo)
3. Создайте публичный репозиторий для GitHub Pages
4. Настройте GitHub Pages в публичном репозитории

### Для RemoteConfigLoader:
1. Создайте CSV файл с конфигурацией оружия (id, damage, cooldown)
2. Загрузите его на GitHub Pages или Google Sheets
3. Укажите URL в компоненте RemoteConfigLoader

### Для КТ4:
1. Подключите проект к Unity Cloud
2. Настройте Unity Ads в Unity Dashboard
3. Установите пакет Advertisement Legacy через Package Manager
4. Укажите Game ID в компоненте AdService

### Для КТ5:
1. Создайте сцену с Canvas и CanvasScaler
2. Добавьте SafeAreaPanel с компонентом SafeAreaFitter
3. Настройте HUD элементы внутри SafeAreaPanel

### Для КТ6:
1. Зарегистрируйтесь в GameAnalytics
2. Создайте проект и получите gameKey/secretKey
3. Установите GameAnalytics SDK через Package Manager
4. Настройте ключи в GameAnalytics настройках

### Для КТ7:
1. Зарегистрируйтесь в GamePush
2. Установите GamePush SDK
3. Настройте проект в GamePush Dashboard
4. Укажите настройки в GamePushService

## Требования (без заглушек)

- Unity 2022.3.0f1 или новее
- **КТ4:** пакет [Advertisement (Legacy)](https://docs.unity3d.com/Packages/com.unity.ads@latest) из Package Manager
- **КТ6:** [GameAnalytics SDK](https://gameanalytics.com/docs/sdk/unity/) — установить по инструкции
- **КТ7:** [GamePush Unity Plugin](https://github.com/GamePushService/GamePush-Unity-plugin) — скачать .unitypackage из Releases и импортировать в проект

После установки этих пакетов проект собирается без заглушек. В GamePushService используется API плагина (GP_Init, GP_Player); если в вашей версии облачное сохранение реализовано через **GP_Storage**, замените вызовы Set/Get/Sync на соответствующие методы GP_Storage.

## Лицензия

Этот проект создан для образовательных целей.
