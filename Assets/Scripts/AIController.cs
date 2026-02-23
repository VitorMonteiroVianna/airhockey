using UnityEngine;

public class AIController : MonoBehaviour
{
    public float speed = 10f;
    public float minY = 0f;
    public float maxY = 7.5f;
    public float minX = -4.5f;
    public float maxX = 4.5f;
    public Transform puck;

    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null && gm.IsFrozen())
        {
            rb2d.linearVelocity = Vector2.zero;
            return;
        }

        if (puck == null) return;

        Vector3 targetPos = puck.position;
        // Stay in own half (top)
        targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);

        Vector3 dir = targetPos - transform.position;

        if (dir.magnitude < 0.1f)
        {
            rb2d.linearVelocity = Vector2.zero;
            return;
        }

        dir.Normalize();

        var vel = rb2d.linearVelocity;
        vel.x = dir.x * speed;
        vel.y = dir.y * speed;
        rb2d.linearVelocity = vel;

        // Clamp position to own half (top)
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }
}
