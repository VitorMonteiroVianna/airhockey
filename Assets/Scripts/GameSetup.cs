using UnityEngine;

public class GameSetup : MonoBehaviour
{
    void Awake()
    {
        // Load sprites from Resources folder (no Inspector needed)
        Sprite backgroundSprite = Resources.Load<Sprite>("background");
        Sprite malletBlueSprite = Resources.Load<Sprite>("mallet_blue");
        Sprite malletRedSprite = Resources.Load<Sprite>("mallet_red");
        Sprite puckSprite = Resources.Load<Sprite>("puck");

        // Camera setup
        Camera.main.orthographicSize = 8f;
        Camera.main.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 1f);

        // Bouncy physics material
        PhysicsMaterial2D bouncyMat = new PhysicsMaterial2D("Bouncy");
        bouncyMat.bounciness = 1f;
        bouncyMat.friction = 0f;

        // Audio clip for collisions (generated procedurally)
        AudioClip collisionClip = CreateCollisionClip();

        // Background
        GameObject bg = new GameObject("Background");
        SpriteRenderer bgSR = bg.AddComponent<SpriteRenderer>();
        bgSR.sprite = backgroundSprite;
        bgSR.sortingOrder = -10;
        bg.transform.position = Vector3.zero;

        // Puck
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
        puckAudio.clip = collisionClip;
        puck.AddComponent<CollisionSound>();

        // Player Bottom (Human - Blue)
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

        playerBottom.AddComponent<CircleCollider2D>();

        PlayerController pc = playerBottom.AddComponent<PlayerController>();
        pc.speed = 25f;
        pc.minY = -7.5f;
        pc.maxY = 0f;
        pc.minX = -4.5f;
        pc.maxX = 4.5f;

        AudioSource pbAudio = playerBottom.AddComponent<AudioSource>();
        pbAudio.playOnAwake = false;
        pbAudio.clip = collisionClip;
        playerBottom.AddComponent<CollisionSound>();

        // Player Top (AI - Red)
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

        playerTop.AddComponent<CircleCollider2D>();

        AIController ai = playerTop.AddComponent<AIController>();
        ai.speed = 10f;
        ai.minY = 0f;
        ai.maxY = 7.5f;
        ai.minX = -4.5f;
        ai.maxX = 4.5f;
        ai.puck = puck.transform;

        AudioSource ptAudio = playerTop.AddComponent<AudioSource>();
        ptAudio.playOnAwake = false;
        ptAudio.clip = collisionClip;
        playerTop.AddComponent<CollisionSound>();

        // Walls
        CreateWall("WallLeft", new Vector3(-5.3f, 0, 0), new Vector2(0.5f, 17f), bouncyMat);
        CreateWall("WallRight", new Vector3(5.3f, 0, 0), new Vector2(0.5f, 17f), bouncyMat);
        CreateWall("WallTopLeft", new Vector3(-3.5f, 8.2f, 0), new Vector2(3.5f, 0.5f), bouncyMat);
        CreateWall("WallTopRight", new Vector3(3.5f, 8.2f, 0), new Vector2(3.5f, 0.5f), bouncyMat);
        CreateWall("WallBottomLeft", new Vector3(-3.5f, -8.2f, 0), new Vector2(3.5f, 0.5f), bouncyMat);
        CreateWall("WallBottomRight", new Vector3(3.5f, -8.2f, 0), new Vector2(3.5f, 0.5f), bouncyMat);

        // Goals (trigger zones)
        CreateGoalZone("GoalTop", new Vector3(0, 9f, 0), true);
        CreateGoalZone("GoalBottom", new Vector3(0, -9f, 0), false);

        // Goal line visuals (colored bars)
        CreateGoalLine("GoalLineTop", new Vector3(0, 8.15f, 0), new Color(1f, 0.2f, 0.2f, 0.8f));
        CreateGoalLine("GoalLineBottom", new Vector3(0, -8.15f, 0), new Color(0.2f, 0.4f, 1f, 0.8f));

        // Game Manager
        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        gm.puck = puck.transform;
        gm.playerBottom = playerBottom.transform;
        gm.playerTop = playerTop.transform;
    }

    void CreateWall(string name, Vector3 position, Vector2 size, PhysicsMaterial2D mat)
    {
        GameObject wall = new GameObject(name);
        wall.transform.position = position;
        BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
        col.size = size;
        col.sharedMaterial = mat;
    }

    void CreateGoalZone(string name, Vector3 position, bool isTopGoal)
    {
        GameObject goal = new GameObject(name);
        goal.transform.position = position;
        BoxCollider2D col = goal.AddComponent<BoxCollider2D>();
        col.size = new Vector2(3.5f, 2f);
        col.isTrigger = true;
        GoalDetector gd = goal.AddComponent<GoalDetector>();
        gd.isTopGoal = isTopGoal;
    }

    void CreateGoalLine(string name, Vector3 position, Color color)
    {
        GameObject line = new GameObject(name);
        line.transform.position = position;
        line.transform.localScale = new Vector3(3.5f, 0.15f, 1f);

        SpriteRenderer sr = line.AddComponent<SpriteRenderer>();
        Texture2D tex = new Texture2D(4, 4);
        Color[] colors = new Color[16];
        for (int i = 0; i < 16; i++) colors[i] = Color.white;
        tex.SetPixels(colors);
        tex.Apply();
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        sr.color = color;
        sr.sortingOrder = 1;
    }

    AudioClip CreateCollisionClip()
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * 0.1f);
        AudioClip clip = AudioClip.Create("HitSound", samples, 1, sampleRate, false);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (float)i / samples;
            data[i] = Mathf.Sin(2f * Mathf.PI * 800f * t) * envelope * 0.5f;
        }
        clip.SetData(data, 0);
        return clip;
    }
}
