using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Editor script tự động cấu hình Sprites, Prefab Coin, Scene Menu, Scene Level1 và Player Settings.
/// Có thể chạy lại từ menu: Tools > Setup Cube Runner Project.
/// </summary>
public static class CubeRunnerProjectSetup
{
    [MenuItem("Tools/Setup Cube Runner Project")]
    public static void SetupAll()
    {
        ConfigureSprites();
        GameObject coinPrefab = CreateCoinPrefab();
        CreateMenuScene();
        CreateLevel1Scene(coinPrefab);
        ConfigureBuildAndPlayerSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[CubeRunnerSetup] Hoan tat thiet lap project CubeRunner_BIT230197!");
    }

    private static void ConfigureSprites()
    {
        string[] spritePaths =
        {
            "Assets/Sprites/GroundSquare.png",
            "Assets/Sprites/WallSquare.png",
            "Assets/Sprites/PlayerSquare.png",
            "Assets/Sprites/CoinCircle.png"
        };

        foreach (string path in spritePaths)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 128f;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }
        }
    }

    private static GameObject CreateCoinPrefab()
    {
        Sprite coinSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/CoinCircle.png");

        GameObject coinGo = new GameObject("Coin");
        coinGo.transform.localScale = new Vector3(0.75f, 0.75f, 1f);

        SpriteRenderer sr = coinGo.AddComponent<SpriteRenderer>();
        sr.sprite = coinSprite;
        sr.sortingOrder = 5;

        CircleCollider2D col = coinGo.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        coinGo.AddComponent<Rotator>();
        coinGo.AddComponent<Coin>();

        string prefabPath = "Assets/Prefabs/Coin.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(coinGo, prefabPath);
        Object.DestroyImmediate(coinGo);
        return prefab;
    }

    private static void CreateMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Main Camera
        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        Camera cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.09f, 0.16f, 1f);
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0f, 0f, -10f);

        // MenuManager
        GameObject menuMgrGo = new GameObject("MenuManager");
        MenuManager menuMgr = menuMgrGo.AddComponent<MenuManager>();

        // Canvas
        GameObject canvasGo = CreateCanvas("Canvas");

        // Title
        Text titleText = CreateUIText(canvasGo.transform, "TitleText", "CUBE RUNNER", 72, FontStyle.Bold,
            new Color(0.13f, 0.83f, 0.93f, 1f), new Vector2(0f, 140f), new Vector2(800f, 120f));
        titleText.alignment = TextAnchor.MiddleCenter;

        // Subtitle
        Text subText = CreateUIText(canvasGo.transform, "SubtitleText", "Nguyen Quang Huy - BIT230197", 32, FontStyle.Normal,
            new Color(0.8f, 0.85f, 0.92f, 1f), new Vector2(0f, 55f), new Vector2(800f, 60f));
        subText.alignment = TextAnchor.MiddleCenter;

        // Play Button
        Button playBtn = CreateUIButton(canvasGo.transform, "PlayButton", "PLAY",
            new Vector2(0f, -70f), new Vector2(280f, 80f), new Color(0.13f, 0.77f, 0.37f, 1f));
        UnityEventTools.AddPersistentListener(playBtn.onClick, menuMgr.PlayGame);

        // EventSystem
        CreateEventSystem();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Menu.unity");
    }

    private static void CreateLevel1Scene(GameObject coinPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Sprite groundSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/GroundSquare.png");
        Sprite wallSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/WallSquare.png");
        Sprite playerSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/PlayerSquare.png");

        // Main Camera
        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        Camera cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.09f, 0.16f, 1f);
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0f, 0f, -10f);
        CameraFollow camFollow = camGo.AddComponent<CameraFollow>();

        // Global Light 2D (required by URP 2D so lit sprites are visible)
        GameObject lightGo = new GameObject("Global Light 2D");
        Light2D globalLight = lightGo.AddComponent<Light2D>();
        globalLight.lightType = Light2D.LightType.Global;
        globalLight.intensity = 1f;

        // Background
        GameObject bgGo = new GameObject("Background");
        bgGo.transform.position = new Vector3(0f, 0f, 1f);
        bgGo.transform.localScale = new Vector3(18f, 12f, 1f);
        SpriteRenderer bgSr = bgGo.AddComponent<SpriteRenderer>();
        bgSr.sprite = groundSprite;
        bgSr.sortingOrder = -10;

        // 4 Walls with BoxCollider2D
        CreateWall("Wall_Top", wallSprite, new Vector3(0f, 5.5f, 0f), new Vector3(18f, 1f, 1f));
        CreateWall("Wall_Bottom", wallSprite, new Vector3(0f, -5.5f, 0f), new Vector3(18f, 1f, 1f));
        CreateWall("Wall_Left", wallSprite, new Vector3(-8.5f, 0f, 0f), new Vector3(1f, 12f, 1f));
        CreateWall("Wall_Right", wallSprite, new Vector3(8.5f, 0f, 0f), new Vector3(1f, 12f, 1f));

        // Player
        GameObject playerGo = new GameObject("Player");
        playerGo.tag = "Player";
        playerGo.transform.position = Vector3.zero;
        SpriteRenderer playerSr = playerGo.AddComponent<SpriteRenderer>();
        playerSr.sprite = playerSprite;
        playerSr.sortingOrder = 10;

        Rigidbody2D rb = playerGo.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        playerGo.AddComponent<BoxCollider2D>();
        playerGo.AddComponent<PlayerMovement>();

        // Wire CameraFollow target via SerializedObject
        SerializedObject camFollowSo = new SerializedObject(camFollow);
        camFollowSo.FindProperty("target").objectReferenceValue = playerGo.transform;
        camFollowSo.ApplyModifiedPropertiesWithoutUndo();

        // Spawn 6 Coins from Prefab
        Vector3[] coinPositions =
        {
            new Vector3(-5f, 3f, 0f),
            new Vector3(5f, 3f, 0f),
            new Vector3(-5f, -3f, 0f),
            new Vector3(5f, -3f, 0f),
            new Vector3(0f, 3.5f, 0f),
            new Vector3(0f, -3.5f, 0f)
        };

        for (int i = 0; i < coinPositions.Length; i++)
        {
            GameObject coinInstance = (GameObject)PrefabUtility.InstantiatePrefab(coinPrefab);
            coinInstance.name = $"Coin_{i + 1}";
            coinInstance.transform.position = coinPositions[i];
        }

        // UI Canvas
        GameObject canvasGo = CreateCanvas("Canvas");

        // Score Text (Top-Left)
        Text scoreText = CreateUIText(canvasGo.transform, "ScoreText", "Score: 0 / 6", 36, FontStyle.Bold,
            Color.white, Vector2.zero, new Vector2(360f, 60f));
        RectTransform scoreRt = scoreText.GetComponent<RectTransform>();
        scoreRt.anchorMin = new Vector2(0f, 1f);
        scoreRt.anchorMax = new Vector2(0f, 1f);
        scoreRt.pivot = new Vector2(0f, 1f);
        scoreRt.anchoredPosition = new Vector2(30f, -25f);
        scoreText.alignment = TextAnchor.MiddleLeft;

        // Win Panel (Hidden initially)
        GameObject winPanel = new GameObject("WinPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        winPanel.transform.SetParent(canvasGo.transform, false);
        RectTransform panelRt = winPanel.GetComponent<RectTransform>();
        panelRt.anchorMin = Vector2.zero;
        panelRt.anchorMax = Vector2.one;
        panelRt.offsetMin = Vector2.zero;
        panelRt.offsetMax = Vector2.zero;
        winPanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);

        Text winText = CreateUIText(winPanel.transform, "WinText", "YOU WIN!", 72, FontStyle.Bold,
            new Color(0.98f, 0.8f, 0.08f, 1f), new Vector2(0f, 70f), new Vector2(600f, 100f));
        winText.alignment = TextAnchor.MiddleCenter;

        // GameManager
        GameObject gmGo = new GameObject("GameManager");
        GameManager gm = gmGo.AddComponent<GameManager>();
        SerializedObject gmSo = new SerializedObject(gm);
        gmSo.FindProperty("scoreText").objectReferenceValue = scoreText;
        gmSo.FindProperty("winPanel").objectReferenceValue = winPanel;
        gmSo.ApplyModifiedPropertiesWithoutUndo();

        Button backBtn = CreateUIButton(winPanel.transform, "BackToMenuButton", "Back to Menu",
            new Vector2(0f, -60f), new Vector2(320f, 75f), new Color(0.13f, 0.83f, 0.93f, 1f));
        UnityEventTools.AddPersistentListener(backBtn.onClick, gm.BackToMenu);

        winPanel.SetActive(false);

        // EventSystem
        CreateEventSystem();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level1.unity");
    }

    private static void CreateWall(string name, Sprite sprite, Vector3 pos, Vector3 scale)
    {
        GameObject wall = new GameObject(name);
        wall.transform.position = pos;
        wall.transform.localScale = scale;
        SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 0;
        wall.AddComponent<BoxCollider2D>();
    }

    private static GameObject CreateCanvas(string name)
    {
        GameObject canvasGo = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        return canvasGo;
    }

    private static Text CreateUIText(Transform parent, string name, string content, int fontSize, FontStyle style, Color color, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Text txt = go.GetComponent<Text>();
        txt.text = content;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.fontStyle = style;
        txt.color = color;
        return txt;
    }

    private static Button CreateUIButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size, Color bgColor)
    {
        GameObject btnGo = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnGo.transform.SetParent(parent, false);
        RectTransform rt = btnGo.GetComponent<RectTransform>();
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image img = btnGo.GetComponent<Image>();
        img.color = bgColor;

        Button btn = btnGo.GetComponent<Button>();

        Text btnText = CreateUIText(btnGo.transform, "Text", label, 36, FontStyle.Bold, Color.black, Vector2.zero, size);
        btnText.alignment = TextAnchor.MiddleCenter;

        return btn;
    }

    private static void CreateEventSystem()
    {
        GameObject esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private static void ConfigureBuildAndPlayerSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Menu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level1.unity", true)
        };

        PlayerSettings.companyName = "NguyenQuangHuy";
        PlayerSettings.productName = "CubeRunner_BIT230197";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.git.nguyenquanghuy");
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.git.nguyenquanghuy");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
    }
}
