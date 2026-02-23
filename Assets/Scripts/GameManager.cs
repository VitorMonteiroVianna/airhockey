using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform puck;
    public Transform playerBottom;
    public Transform playerTop;

    public int scoreBottom = 0; // Human player (blue)
    public int scoreTop = 0;    // AI player (red)

    private Vector3 puckStartPos = Vector3.zero;
    private Vector3 playerBottomStartPos = new Vector3(0, -5f, 0);
    private Vector3 playerTopStartPos = new Vector3(0, 5f, 0);

    private bool frozen = false;
    private float freezeTimer = 0f;
    private float freezeDuration = 1f;

    void Update()
    {
        if (frozen)
        {
            freezeTimer -= Time.deltaTime;
            if (freezeTimer <= 0f)
            {
                frozen = false;
                // Unfreeze puck
                Rigidbody2D puckRb = puck.GetComponent<Rigidbody2D>();
                puckRb.bodyType = RigidbodyType2D.Dynamic;
            }
        }
    }

    public bool IsFrozen() { return frozen; }

    public void Goal(bool isTopGoal)
    {
        if (frozen) return; // Ignore goals during freeze

        if (isTopGoal)
            scoreBottom++; // Human scored (puck entered top goal)
        else
            scoreTop++;    // AI scored (puck entered bottom goal)

        ResetPositions();
    }

    void ResetPositions()
    {
        // Reset puck
        Rigidbody2D puckRb = puck.GetComponent<Rigidbody2D>();
        puckRb.linearVelocity = Vector2.zero;
        puckRb.angularVelocity = 0f;
        puckRb.bodyType = RigidbodyType2D.Kinematic; // Freeze puck during cooldown
        puck.position = puckStartPos;

        // Reset players
        Rigidbody2D bottomRb = playerBottom.GetComponent<Rigidbody2D>();
        bottomRb.linearVelocity = Vector2.zero;
        bottomRb.position = playerBottomStartPos;

        Rigidbody2D topRb = playerTop.GetComponent<Rigidbody2D>();
        topRb.linearVelocity = Vector2.zero;
        topRb.position = playerTopStartPos;

        // Start freeze cooldown
        frozen = true;
        freezeTimer = freezeDuration;
    }

    void OnGUI()
    {
        // Score display style
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 40;
        style.alignment = TextAnchor.MiddleCenter;
        style.fontStyle = FontStyle.Bold;

        // AI score (red - displayed at top of screen)
        style.normal.textColor = new Color(1f, 0.3f, 0.3f);
        GUI.Label(new Rect(Screen.width / 2 - 50, 20, 100, 50), scoreTop.ToString(), style);

        // Human score (blue - displayed at bottom of screen)
        style.normal.textColor = new Color(0.3f, 0.5f, 1f);
        GUI.Label(new Rect(Screen.width / 2 - 50, Screen.height - 70, 100, 50), scoreBottom.ToString(), style);
    }
}
