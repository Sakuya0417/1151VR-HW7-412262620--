using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// 一鍵建立 HW7 場景：選單 HW7 → Build Scene
/// 會建立：Tag(Gold/Silver/Copper)、材質、金/銀/銅幣 Prefab、地面與背景、側視相機、
/// Directional Light(陰影)、3D 角色、CoinFactory、Canvas UI（Money / Time / GameOver）、GameDirector，
/// 並存成 Assets/Scenes/Main.unity。
/// </summary>
public static class HW7SceneBuilder
{
    [MenuItem("HW7/Build Scene")]
    public static void Build()
    {
        UnityEditorInternal.InternalEditorUtility.AddTag("Gold");
        UnityEditorInternal.InternalEditorUtility.AddTag("Silver");
        UnityEditorInternal.InternalEditorUtility.AddTag("Copper");

        EnsureFolder("Assets/Materials");
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // ---------- 材質 ----------
        Material matGround = MakeMat("Ground", new Color(0.45f, 0.65f, 0.35f), 0f, 0.1f);
        Material matWall = MakeMat("Wall", new Color(0.82f, 0.9f, 0.96f), 0f, 0.1f);
        Material matShirt = MakeMat("Shirt", new Color(0.2f, 0.45f, 0.85f), 0f, 0.3f);
        Material matPants = MakeMat("Pants", new Color(0.2f, 0.2f, 0.3f), 0f, 0.2f);
        Material matSkin = MakeMat("Skin", new Color(1f, 0.82f, 0.68f), 0f, 0.3f);
        Material matHair = MakeMat("Hair", new Color(0.25f, 0.15f, 0.1f), 0f, 0.35f);
        Material matWhite = MakeMat("White", new Color(1f, 1f, 1f), 0f, 0.4f);
        Material matRed = MakeMat("Red", new Color(0.85f, 0.2f, 0.2f), 0f, 0.3f);
        Material matShoe = MakeMat("Shoe", new Color(0.95f, 0.95f, 0.95f), 0f, 0.4f);
        Material matBelt = MakeMat("Belt", new Color(0.35f, 0.22f, 0.12f), 0f, 0.3f);
        Material matCheek = MakeMat("Cheek", new Color(1f, 0.55f, 0.55f), 0f, 0.2f);
        Material matMouth = MakeMat("Mouth", new Color(0.6f, 0.15f, 0.15f), 0f, 0.3f);
        Material matEye = MakeMat("Eye", new Color(0.05f, 0.05f, 0.05f), 0f, 0.5f);
        Material matGold = MakeMat("Gold", new Color(1f, 0.8f, 0.1f), 0.15f, 0.55f);
        Material matSilver = MakeMat("Silver", new Color(0.88f, 0.9f, 0.95f), 0.15f, 0.55f);
        Material matCopper = MakeMat("Copper", new Color(0.85f, 0.45f, 0.2f), 0.15f, 0.5f);

        // ---------- 相機（側視：角色站在畫面下方，錢幣由上往下掉）----------
        Camera cam = Camera.main;
        cam.transform.position = new Vector3(0f, 4.5f, -13f);
        cam.transform.LookAt(new Vector3(0f, 4f, 0f));
        cam.fieldOfView = 50f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.72f, 0.86f, 0.97f);

        // ---------- Directional Light（有陰影）----------
        GameObject lightGo = GameObject.Find("Directional Light");
        if (lightGo != null)
        {
            lightGo.transform.rotation = Quaternion.Euler(35f, -25f, 0f);
            Light l = lightGo.GetComponent<Light>();
            l.type = LightType.Directional;
            l.shadows = LightShadows.Soft;
            l.shadowStrength = 1f;
        }

        // ---------- 地面與背景牆 ----------
        // 地面頂面在 y = 0；錢幣掉進地面後被地面遮住，再於 y < -1.5 自動銷毀
        Prim(PrimitiveType.Cube, "Ground", null, new Vector3(0f, -1.5f, 0f), new Vector3(60f, 3f, 4f), matGround);
        Prim(PrimitiveType.Cube, "Wall", null, new Vector3(0f, 6f, 3f), new Vector3(80f, 30f, 0.5f), matWall);

        // ---------- 3D 角色 ----------
        var player = new GameObject("Player");
        player.transform.position = Vector3.zero;
        var prb = player.AddComponent<Rigidbody>();
        prb.isKinematic = true;
        prb.useGravity = false;
        var pc = player.AddComponent<BoxCollider>();
        pc.isTrigger = true;
        pc.center = new Vector3(0f, 1.35f, 0f);
        pc.size = new Vector3(2.2f, 2.8f, 1.4f);
        player.AddComponent<PlayerController>();

        Transform pt = player.transform;
        // 鞋子、腿
        Prim(PrimitiveType.Sphere, "ShoeL", pt, new Vector3(-0.25f, 0.1f, -0.1f), new Vector3(0.42f, 0.24f, 0.6f), matShoe);
        Prim(PrimitiveType.Sphere, "ShoeR", pt, new Vector3(0.25f, 0.1f, -0.1f), new Vector3(0.42f, 0.24f, 0.6f), matShoe);
        Prim(PrimitiveType.Cylinder, "LegL", pt, new Vector3(-0.25f, 0.38f, 0f), new Vector3(0.3f, 0.28f, 0.3f), matPants);
        Prim(PrimitiveType.Cylinder, "LegR", pt, new Vector3(0.25f, 0.38f, 0f), new Vector3(0.3f, 0.28f, 0.3f), matPants);
        // 身體、腰帶、圍巾、背包
        Prim(PrimitiveType.Capsule, "Body", pt, new Vector3(0f, 1.15f, 0f), new Vector3(0.9f, 0.55f, 0.7f), matShirt);
        Prim(PrimitiveType.Cylinder, "Belt", pt, new Vector3(0f, 0.78f, 0f), new Vector3(0.84f, 0.05f, 0.66f), matBelt);
        Prim(PrimitiveType.Sphere, "Scarf", pt, new Vector3(0f, 1.68f, 0f), new Vector3(0.78f, 0.24f, 0.62f), matRed);
        Prim(PrimitiveType.Capsule, "Backpack", pt, new Vector3(0f, 1.15f, 0.38f), new Vector3(0.6f, 0.4f, 0.3f), matRed);
        // 頭、頭髮
        Prim(PrimitiveType.Sphere, "Head", pt, new Vector3(0f, 2.1f, 0f), Vector3.one * 0.8f, matSkin);
        Prim(PrimitiveType.Sphere, "HairTop", pt, new Vector3(0f, 2.3f, 0.04f), new Vector3(0.86f, 0.55f, 0.86f), matHair);
        Prim(PrimitiveType.Sphere, "HairBack", pt, new Vector3(0f, 2.12f, 0.17f), new Vector3(0.84f, 0.8f, 0.55f), matHair);
        Prim(PrimitiveType.Sphere, "Fringe", pt, new Vector3(-0.1f, 2.38f, -0.22f), new Vector3(0.5f, 0.2f, 0.3f), matHair);
        // 五官：眼白、瞳孔、腮紅、鼻子、微笑
        Prim(PrimitiveType.Sphere, "EyeWhiteL", pt, new Vector3(-0.15f, 2.14f, -0.33f), new Vector3(0.17f, 0.2f, 0.08f), matWhite);
        Prim(PrimitiveType.Sphere, "EyeWhiteR", pt, new Vector3(0.15f, 2.14f, -0.33f), new Vector3(0.17f, 0.2f, 0.08f), matWhite);
        Prim(PrimitiveType.Sphere, "PupilL", pt, new Vector3(-0.15f, 2.14f, -0.375f), Vector3.one * 0.09f, matEye);
        Prim(PrimitiveType.Sphere, "PupilR", pt, new Vector3(0.15f, 2.14f, -0.375f), Vector3.one * 0.09f, matEye);
        Prim(PrimitiveType.Sphere, "CheekL", pt, new Vector3(-0.25f, 2.0f, -0.28f), new Vector3(0.13f, 0.08f, 0.05f), matCheek);
        Prim(PrimitiveType.Sphere, "CheekR", pt, new Vector3(0.25f, 2.0f, -0.28f), new Vector3(0.13f, 0.08f, 0.05f), matCheek);
        Prim(PrimitiveType.Sphere, "Nose", pt, new Vector3(0f, 2.06f, -0.4f), Vector3.one * 0.07f, matSkin);
        Prim(PrimitiveType.Sphere, "Mouth", pt, new Vector3(0f, 1.93f, -0.35f), new Vector3(0.17f, 0.06f, 0.04f), matMouth);
        // 雙手舉高準備接錢（V 字）：袖子 + 手
        var armL = Prim(PrimitiveType.Cylinder, "ArmL", pt, new Vector3(-0.73f, 1.83f, 0f), new Vector3(0.2f, 0.4f, 0.2f), matShirt);
        armL.transform.localRotation = Quaternion.Euler(0f, 0f, 35f);
        var armR = Prim(PrimitiveType.Cylinder, "ArmR", pt, new Vector3(0.73f, 1.83f, 0f), new Vector3(0.2f, 0.4f, 0.2f), matShirt);
        armR.transform.localRotation = Quaternion.Euler(0f, 0f, -35f);
        Prim(PrimitiveType.Sphere, "HandL", pt, new Vector3(-0.97f, 2.17f, 0f), Vector3.one * 0.25f, matSkin);
        Prim(PrimitiveType.Sphere, "HandR", pt, new Vector3(0.97f, 2.17f, 0f), Vector3.one * 0.25f, matSkin);

        // ---------- Prefab：金幣 / 銀幣 / 銅幣 ----------
        GameObject goldPrefab = MakeCoinPrefab("GoldCoin", "Gold", 1000, 0.9f, matGold);
        GameObject silverPrefab = MakeCoinPrefab("SilverCoin", "Silver", 100, 0.75f, matSilver);
        GameObject copperPrefab = MakeCoinPrefab("CopperCoin", "Copper", 10, 0.6f, matCopper);

        // ---------- Factory ----------
        var factoryGo = new GameObject("CoinFactory");
        var factory = factoryGo.AddComponent<CoinFactory>();
        factory.goldPrefab = goldPrefab;
        factory.silverPrefab = silverPrefab;
        factory.copperPrefab = copperPrefab;

        // ---------- UI ----------
        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Text money = MakeText(canvasGo.transform, "MoneyText", "Money: $0", 64, TextAnchor.UpperLeft,
            new Vector2(0, 1), new Vector2(40, -30), new Vector2(900, 110), new Color(1f, 0.9f, 0.3f));
        Text timer = MakeText(canvasGo.transform, "TimerText", "Time: 60", 64, TextAnchor.UpperRight,
            new Vector2(1, 1), new Vector2(-40, -30), new Vector2(700, 110), Color.white);
        Text over = MakeText(canvasGo.transform, "GameOverText", "", 90, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1500, 700), Color.white);
        over.gameObject.SetActive(false);

        // ---------- Director ----------
        var directorGo = new GameObject("GameDirector");
        var director = directorGo.AddComponent<GameDirector>();
        director.moneyText = money;
        director.timerText = timer;
        director.gameOverText = over;
        director.factory = factory;
        var audio = directorGo.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.spatialBlend = 0f;
        director.sfx = audio;

        // ---------- 存檔 ----------
        const string scenePath = "Assets/Scenes/Main.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[HW7] 場景建立完成：" + scenePath + "。按 Play 開始遊玩。");
    }

    // ---------- helpers ----------

    static GameObject MakeCoinPrefab(string name, string tag, int value, float diameter, Material mat)
    {
        var root = new GameObject(name);
        root.tag = tag;

        var col = root.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = diameter * 0.55f;

        var rb = root.AddComponent<Rigidbody>();
        rb.useGravity = false;      // 由 CoinItem 控制下落速度
        rb.isKinematic = false;

        var coin = root.AddComponent<CoinItem>();
        coin.value = value;

        // 圓柱預設軸向是 Y，轉 90 度讓硬幣正面朝向相機
        var mesh = Prim(PrimitiveType.Cylinder, "Mesh", root.transform, Vector3.zero,
            new Vector3(diameter, 0.06f, diameter), mat);
        mesh.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        string prefabPath = "Assets/Prefabs/" + name + ".prefab";
        AssetDatabase.DeleteAsset(prefabPath);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
        return prefab;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    static Material MakeMat(string name, Color c, float metallic, float smoothness)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Shader sh = GraphicsSettings.currentRenderPipeline != null
            ? Shader.Find("Universal Render Pipeline/Lit")
            : Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Standard");
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        bool isNew = m == null;
        if (isNew) m = new Material(sh);
        m.shader = sh;
        m.color = c;
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
        if (isNew) AssetDatabase.CreateAsset(m, path);
        else EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
    {
        var g = GameObject.CreatePrimitive(type);
        g.name = name;
        if (parent != null) g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        g.transform.localScale = localScale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(g.GetComponent<Collider>()); // 僅作視覺，不參與碰撞
        return g;
    }

    static Font GetFont()
    {
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 32);
        return f;
    }

    static Text MakeText(Transform parent, string name, string content, int size, TextAnchor align,
        Vector2 anchor, Vector2 pos, Vector2 sizeDelta, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Shadow));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = sizeDelta;
        var t = go.GetComponent<Text>();
        t.font = GetFont();
        t.text = content;
        t.fontSize = size;
        t.alignment = align;
        t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }
}
