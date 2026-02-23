using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class SceneSetupTool
{
    [MenuItem("Air Hockey/Configurar Cena")]
    static void SetupScene()
    {
        // Remove existing game objects (safe to re-run)
        string[] objectNames = {
            "Background", "Puck", "PlayerBottom", "PlayerTop",
            "WallLeft", "WallRight", "WallTopLeft", "WallTopRight",
            "WallBottomLeft", "WallBottomRight",
            "GoalTop", "GoalBottom", "GoalLineTop", "GoalLineBottom",
            "GameManager", "GameSetup"
        };
        foreach (string name in objectNames)
        {
            GameObject existing = GameObject.Find(name);
            if (existing != null)
                Object.DestroyImmediate(existing);
        }

        // Create bouncy physics material
        PhysicsMaterial2D bouncyMat = CreateBouncyMaterial();

        // Load sprites (Multiple mode - load sub-sprites)
        Sprite bgSprite = LoadSprite("Assets/background.png", "background_0");
        Sprite malletBlueSprite = LoadSprite("Assets/mallet_blue.png", "mallet_blue_0");
        Sprite malletRedSprite = LoadSprite("Assets/mallet_red.png", "mallet_red_0");
        Sprite puckSprite = LoadSprite("Assets/puck.png", "puck_0");

        // Create white sprite for goal lines
        Sprite whiteSprite = CreateWhiteSprite();

        // --- Camera setup ---
        Camera.main.orthographicSize = 8f;
        Camera.main.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 1f);

        // --- Background ---
        GameObject bg = new GameObject("Background");
        SpriteRenderer bgSR = bg.AddComponent<SpriteRenderer>();
        bgSR.sprite = bgSprite;
        bgSR.sortingOrder = -10;

        // --- Puck ---
        GameObject puck = new GameObject("Puck");
        puck.transform.position = Vector3.zero;
        SpriteRenderer puckSR = puck.AddComponent<SpriteRenderer>();
        puckSR.sprite = puckSprite;
        puckSR.sortingOrder = 2;

        Rigidbody2D puckRB = puck.AddComponent<Rigidbody2D>();
        puckRB.gravityScale = 0f;
        puckRB.mass = 0.1f;
        puckRB.linearDamping = 0.5f;
        puckRB.angularDamping = 0f;
        puckRB.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CircleCollider2D puckCol = puck.AddComponent<CircleCollider2D>();
        puckCol.sharedMaterial = bouncyMat;

        AudioSource puckAudio = puck.AddComponent<AudioSource>();
        puckAudio.playOnAwake = false;
        puck.AddComponent<CollisionSound>();

        // --- Player Bottom (Human - Blue) ---
        GameObject playerBottom = new GameObject("PlayerBottom");
        playerBottom.transform.position = new Vector3(0, -5f, 0);
        SpriteRenderer pbSR = playerBottom.AddComponent<SpriteRenderer>();
        pbSR.sprite = malletBlueSprite;
        pbSR.sortingOrder = 3;

        Rigidbody2D pbRB = playerBottom.AddComponent<Rigidbody2D>();
        pbRB.gravityScale = 0f;
        pbRB.mass = 100f;
        pbRB.linearDamping = 5f;
        pbRB.angularDamping = 0f;
        pbRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        pbRB.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CircleCollider2D pbCol = playerBottom.AddComponent<CircleCollider2D>();
        pbCol.sharedMaterial = bouncyMat;

        PlayerController pc = playerBottom.AddComponent<PlayerController>();
        pc.speed = 25f;
        pc.minY = -7.5f;
        pc.maxY = -0.2f;
        pc.minX = -4.5f;
        pc.maxX = 4.5f;

        AudioSource pbAudio = playerBottom.AddComponent<AudioSource>();
        pbAudio.playOnAwake = false;
        playerBottom.AddComponent<CollisionSound>();

        // --- Player Top (AI - Red) ---
        GameObject playerTop = new GameObject("PlayerTop");
        playerTop.transform.position = new Vector3(0, 5f, 0);
        SpriteRenderer ptSR = playerTop.AddComponent<SpriteRenderer>();
        ptSR.sprite = malletRedSprite;
        ptSR.sortingOrder = 3;

        Rigidbody2D ptRB = playerTop.AddComponent<Rigidbody2D>();
        ptRB.gravityScale = 0f;
        ptRB.mass = 100f;
        ptRB.linearDamping = 5f;
        ptRB.angularDamping = 0f;
        ptRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        ptRB.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CircleCollider2D ptCol = playerTop.AddComponent<CircleCollider2D>();
        ptCol.sharedMaterial = bouncyMat;

        AIController ai = playerTop.AddComponent<AIController>();
        ai.speed = 10f;
        ai.minY = 0.2f;
        ai.maxY = 7.5f;
        ai.minX = -4.5f;
        ai.maxX = 4.5f;
        ai.puck = puck.transform;

        AudioSource ptAudio = playerTop.AddComponent<AudioSource>();
        ptAudio.playOnAwake = false;
        playerTop.AddComponent<CollisionSound>();

        // --- Walls ---
        CreateWall("WallLeft", new Vector3(-5.3f, 0, 0), new Vector2(0.5f, 17f), bouncyMat);
        CreateWall("WallRight", new Vector3(5.3f, 0, 0), new Vector2(0.5f, 17f), bouncyMat);
        CreateWall("WallTopLeft", new Vector3(-3.5f, 8.2f, 0), new Vector2(3.5f, 0.5f), bouncyMat);
        CreateWall("WallTopRight", new Vector3(3.5f, 8.2f, 0), new Vector2(3.5f, 0.5f), bouncyMat);
        CreateWall("WallBottomLeft", new Vector3(-3.5f, -8.2f, 0), new Vector2(3.5f, 0.5f), bouncyMat);
        CreateWall("WallBottomRight", new Vector3(3.5f, -8.2f, 0), new Vector2(3.5f, 0.5f), bouncyMat);

        // --- Goals (trigger zones) ---
        CreateGoal("GoalTop", new Vector3(0, 9f, 0), new Vector2(3.5f, 2f), true);
        CreateGoal("GoalBottom", new Vector3(0, -9f, 0), new Vector2(3.5f, 2f), false);

        // --- Goal line visuals (colored bars) ---
        CreateGoalLine("GoalLineTop", new Vector3(0, 8.15f, 0),
            new Color(1f, 0.2f, 0.2f, 0.8f), whiteSprite);
        CreateGoalLine("GoalLineBottom", new Vector3(0, -8.15f, 0),
            new Color(0.2f, 0.4f, 1f, 0.8f), whiteSprite);

        // --- Game Manager ---
        GameObject gm = new GameObject("GameManager");
        GameManager gmComp = gm.AddComponent<GameManager>();
        gmComp.puck = puck.transform;
        gmComp.playerBottom = playerBottom.transform;
        gmComp.playerTop = playerTop.transform;

        // Mark scene dirty so user is prompted to save
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        Debug.Log("Air Hockey: Cena configurada com sucesso! Salve a cena (Ctrl+S).");
    }

    static void CreateWall(string name, Vector3 position, Vector2 size, PhysicsMaterial2D mat)
    {
        GameObject wall = new GameObject(name);
        wall.transform.position = position;
        BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
        col.size = size;
        col.sharedMaterial = mat;
    }

    static void CreateGoal(string name, Vector3 position, Vector2 size, bool isTop)
    {
        GameObject goal = new GameObject(name);
        goal.transform.position = position;
        BoxCollider2D col = goal.AddComponent<BoxCollider2D>();
        col.size = size;
        col.isTrigger = true;
        GoalDetector gd = goal.AddComponent<GoalDetector>();
        gd.isTopGoal = isTop;
    }

    static void CreateGoalLine(string name, Vector3 position, Color color, Sprite sprite)
    {
        GameObject line = new GameObject(name);
        line.transform.position = position;
        line.transform.localScale = new Vector3(3.5f, 0.15f, 1f);
        SpriteRenderer sr = line.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = 1;
    }

    static Sprite LoadSprite(string path, string spriteName)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach (Object asset in assets)
        {
            if (asset is Sprite sprite && sprite.name == spriteName)
                return sprite;
        }
        Debug.LogError("Sprite nao encontrada: " + spriteName + " em " + path);
        return null;
    }

    static PhysicsMaterial2D CreateBouncyMaterial()
    {
        string dir = "Assets/PhysicsMaterials";
        string path = dir + "/Bouncy.physicsMaterial2D";

        PhysicsMaterial2D mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (mat != null) return mat;

        if (!AssetDatabase.IsValidFolder(dir))
            AssetDatabase.CreateFolder("Assets", "PhysicsMaterials");

        mat = new PhysicsMaterial2D("Bouncy");
        mat.bounciness = 1f;
        mat.friction = 0f;
        AssetDatabase.CreateAsset(mat, path);
        AssetDatabase.SaveAssets();
        return mat;
    }

    static Sprite CreateWhiteSprite()
    {
        string dir = "Assets/Textures";
        string path = dir + "/white_square.png";

        // Check if already exists
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;

        if (!AssetDatabase.IsValidFolder(dir))
            AssetDatabase.CreateFolder("Assets", "Textures");

        // Create a 4x4 white texture
        Texture2D tex = new Texture2D(4, 4);
        Color[] colors = new Color[16];
        for (int i = 0; i < 16; i++) colors[i] = Color.white;
        tex.SetPixels(colors);
        tex.Apply();

        byte[] pngData = tex.EncodeToPNG();
        System.IO.File.WriteAllBytes(path, pngData);
        AssetDatabase.ImportAsset(path);

        // Configure as sprite
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
