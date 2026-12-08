using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class HW7SceneBuilder
{
    private const string MaterialsDir = "Assets/Materials";
    private const string PrefabsDir = "Assets/Prefabs";
    private const string ScenesDir = "Assets/Scenes";
    private const string ScenePath = "Assets/Scenes/GameScene.unity";

    [MenuItem("HW7/Rebuild Game Scene")]
    public static void BuildAll()
    {
        EnsureFolder(MaterialsDir);
        EnsureFolder(PrefabsDir);
        EnsureFolder(ScenesDir);

        // 1. 建立材質
        Material goldMat = CreateStandardMaterial($"{MaterialsDir}/GoldCoinMat.mat", new Color(1.0f, 0.84f, 0.0f), 0.9f, 0.85f);
        Material silverMat = CreateStandardMaterial($"{MaterialsDir}/SilverCoinMat.mat", new Color(0.82f, 0.85f, 0.90f), 0.85f, 0.85f);
        Material bronzeMat = CreateStandardMaterial($"{MaterialsDir}/BronzeCoinMat.mat", new Color(0.80f, 0.45f, 0.20f), 0.75f, 0.7f);

        Material playerBodyMat = CreateStandardMaterial($"{MaterialsDir}/PlayerBodyMat.mat", new Color(0.20f, 0.60f, 0.95f), 0.1f, 0.4f);
        Material playerHeadMat = CreateStandardMaterial($"{MaterialsDir}/PlayerHeadMat.mat", new Color(1.0f, 0.92f, 0.82f), 0.0f, 0.3f);
        Material playerEyeMat = CreateStandardMaterial($"{MaterialsDir}/PlayerEyeMat.mat", new Color(0.08f, 0.08f, 0.08f), 0.1f, 0.8f);
        Material playerBasketMat = CreateStandardMaterial($"{MaterialsDir}/PlayerBasketMat.mat", new Color(0.62f, 0.38f, 0.18f), 0.05f, 0.25f);
        Material groundMat = CreateStandardMaterial($"{MaterialsDir}/GroundMat.mat", new Color(0.18f, 0.22f, 0.28f), 0.05f, 0.2f);

        // 2. 建立硬幣 Prefab（金幣 1000、銀幣 100、銅幣 10）
        GameObject goldPrefab = CreateCoinPrefab("GoldCoin", 1000, 1.15f, goldMat);
        GameObject silverPrefab = CreateCoinPrefab("SilverCoin", 100, 0.98f, silverMat);
        GameObject bronzePrefab = CreateCoinPrefab("BronzeCoin", 10, 0.82f, bronzeMat);

        // 3. 建立全新 3D 場景
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 相機
        GameObject cameraObj = new GameObject("Main Camera");
        cameraObj.tag = "MainCamera";
        Camera cam = cameraObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.11f, 0.16f, 0.26f);
        cam.fieldOfView = 55f;
        cameraObj.AddComponent<AudioListener>();
        cameraObj.transform.position = new Vector3(0f, 4.5f, -13f);
        cameraObj.transform.rotation = Quaternion.Euler(8f, 0f, 0f);

        // 燈光
        GameObject lightObj = new GameObject("Directional Light");
        Light dirLight = lightObj.AddComponent<Light>();
        dirLight.type = LightType.Directional;
        dirLight.intensity = 1.2f;
        dirLight.shadows = LightShadows.Soft;
        lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // 地板
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0f, 0f, 0f);
        ground.transform.localScale = new Vector3(3.0f, 1f, 2.0f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        // 3D 角色 Player
        GameObject player = CreatePlayer3D(playerBodyMat, playerHeadMat, playerEyeMat, playerBasketMat);
        player.transform.position = new Vector3(0f, 1.0f, 0f);

        // 產生器 CoinFactory
        GameObject factoryObj = new GameObject("CoinFactory");
        CoinFactory factory = factoryObj.AddComponent<CoinFactory>();
        factory.goldCoinPrefab = goldPrefab;
        factory.silverCoinPrefab = silverPrefab;
        factory.bronzeCoinPrefab = bronzePrefab;
        factory.spawnInterval = 0.8f;
        factory.fallSpeed = 5.0f;
        factory.goldRate = 10f;
        factory.silverRate = 30f;
        factory.bronzeRate = 60f;
        factory.minX = -7.0f;
        factory.maxX = 7.0f;
        factory.spawnY = 9.5f;
        factory.spawnZ = 0f;

        // 導演 GameDirector
        GameObject directorObj = new GameObject("GameDirector");
        GameDirector director = directorObj.AddComponent<GameDirector>();
        director.gameDuration = 60f;

        // UI（Money、Timer、GameOverPanel）
        CreateUI(director);

        // 4. 儲存場景並加入 Build Settings
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[HW7SceneBuilder] BuildAll completed successfully.");
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string name = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    private static Material CreateStandardMaterial(string assetPath, Color color, float metallic, float smoothness)
    {
        Shader shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.color = color;
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Glossiness", smoothness);

        AssetDatabase.CreateAsset(mat, assetPath);
        return AssetDatabase.LoadAssetAtPath<Material>(assetPath);
    }

    private static GameObject CreateCoinPrefab(string name, int value, float diameter, Material mat)
    {
        GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = name;
        coin.transform.localScale = new Vector3(diameter, 0.12f, diameter);
        coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        coin.GetComponent<Renderer>().sharedMaterial = mat;

        // 移除物理 Collider（使用距離碰撞偵測）
        Collider col = coin.GetComponent<Collider>();
        if (col != null)
        {
            Object.DestroyImmediate(col);
        }

        CoinController controller = coin.AddComponent<CoinController>();
        controller.coinName = name;
        controller.value = value;
        controller.fallSpeed = 5.0f;
        controller.rotateSpeed = 140f;
        controller.destroyY = -2.0f;
        controller.coinRadius = diameter * 0.5f;

        string prefabPath = $"{PrefabsDir}/{name}.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(coin, prefabPath);
        Object.DestroyImmediate(coin);
        return prefab;
    }

    private static GameObject CreatePlayer3D(Material bodyMat, Material headMat, Material eyeMat, Material basketMat)
    {
        GameObject root = new GameObject("Player");
        PlayerController controller = root.AddComponent<PlayerController>();
        controller.moveSpeed = 10f;
        controller.minX = -7.5f;
        controller.maxX = 7.5f;
        controller.catchRadius = 1.15f;

        // 身體
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.SetParent(root.transform, false);
        body.transform.localPosition = new Vector3(0f, 0f, 0f);
        body.transform.localScale = new Vector3(0.9f, 0.85f, 0.9f);
        body.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // 頭
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(root.transform, false);
        head.transform.localPosition = new Vector3(0f, 1.05f, 0f);
        head.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
        head.GetComponent<Renderer>().sharedMaterial = headMat;

        // 左眼、右眼
        GameObject leftEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leftEye.name = "LeftEye";
        leftEye.transform.SetParent(head.transform, false);
        leftEye.transform.localPosition = new Vector3(-0.22f, 0.1f, -0.42f);
        leftEye.transform.localScale = new Vector3(0.16f, 0.16f, 0.16f);
        leftEye.GetComponent<Renderer>().sharedMaterial = eyeMat;

        GameObject rightEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rightEye.name = "RightEye";
        rightEye.transform.SetParent(head.transform, false);
        rightEye.transform.localPosition = new Vector3(0.22f, 0.1f, -0.42f);
        rightEye.transform.localScale = new Vector3(0.16f, 0.16f, 0.16f);
        rightEye.GetComponent<Renderer>().sharedMaterial = eyeMat;

        // 頭頂接金幣托盤
        GameObject basket = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        basket.name = "CatchBasket";
        basket.transform.SetParent(root.transform, false);
        basket.transform.localPosition = new Vector3(0f, 1.55f, 0f);
        basket.transform.localScale = new Vector3(1.5f, 0.12f, 1.0f);
        basket.GetComponent<Renderer>().sharedMaterial = basketMat;

        return root;
    }

    private static void CreateUI(GameDirector director)
    {
        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // EventSystem
        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<StandaloneInputModule>();

        // Money Text（左上角）
        Text moneyText = CreateText(
            "MoneyText",
            canvasObj.transform,
            defaultFont,
            "Money: $0",
            52,
            TextAnchor.UpperLeft,
            Color.white,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(40f, -35f),
            new Vector2(600f, 80f)
        );

        // Timer Text（右上角）
        Text timerText = CreateText(
            "TimerText",
            canvasObj.transform,
            defaultFont,
            "Time: 60.0s",
            52,
            TextAnchor.UpperRight,
            new Color(1.0f, 0.90f, 0.35f),
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-40f, -35f),
            new Vector2(500f, 80f)
        );

        // GameOver Panel（預設隱藏）
        GameObject panelObj = new GameObject("GameOverPanel");
        panelObj.transform.SetParent(canvasObj.transform, false);
        RectTransform panelRect = panelObj.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        Image panelImg = panelObj.AddComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.72f);

        CreateText(
            "GameOverTitle",
            panelObj.transform,
            defaultFont,
            "TIME UP!",
            96,
            TextAnchor.MiddleCenter,
            new Color(1.0f, 0.85f, 0.25f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 120f),
            new Vector2(800f, 140f)
        );

        Text finalMoneyText = CreateText(
            "FinalMoneyText",
            panelObj.transform,
            defaultFont,
            "Final Money: $0",
            64,
            TextAnchor.MiddleCenter,
            Color.white,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 10f),
            new Vector2(900f, 100f)
        );

        // Restart Button
        GameObject btnObj = new GameObject("RestartButton");
        btnObj.transform.SetParent(panelObj.transform, false);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.pivot = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = new Vector2(0f, -130f);
        btnRect.sizeDelta = new Vector2(320f, 90f);
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.20f, 0.65f, 0.35f, 1f);
        Button restartBtn = btnObj.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(restartBtn.onClick, director.RestartGame);

        CreateText(
            "RestartButtonText",
            btnObj.transform,
            defaultFont,
            "Restart",
            44,
            TextAnchor.MiddleCenter,
            Color.white,
            Vector2.zero,
            Vector2.one,
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            Vector2.zero
        );

        panelObj.SetActive(false);

        // 連結到 GameDirector
        director.moneyText = moneyText;
        director.timerText = timerText;
        director.gameOverPanel = panelObj;
        director.finalMoneyText = finalMoneyText;
    }

    private static Text CreateText(
        string name,
        Transform parent,
        Font font,
        string content,
        int fontSize,
        TextAnchor alignment,
        Color color,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPos,
        Vector2 sizeDelta)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        Text txt = obj.AddComponent<Text>();
        txt.font = font;
        txt.text = content;
        txt.fontSize = fontSize;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = alignment;
        txt.color = color;

        Shadow shadow = obj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
        shadow.effectDistance = new Vector2(2f, -2f);

        return txt;
    }
}
