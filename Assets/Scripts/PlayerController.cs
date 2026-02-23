using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 25f;
    public float minY = -7.5f;
    public float maxY = 0f;
    public float minX = -4.5f;
    public float maxX = 4.5f;

    private Rigidbody2D rb2d;
    private Vector3 targetPos;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        targetPos = transform.position;
    }

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        targetPos = new Vector3(mousePos.x, mousePos.y, 0);
    }

    void FixedUpdate()
    {
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null && gm.IsFrozen())
        {
            rb2d.linearVelocity = Vector2.zero;
            return;
        }

        Vector3 dir = targetPos - transform.position;

        if (dir.magnitude < 0.1f)
        {
            rb2d.linearVelocity = Vector2.zero;
            return;
        }

        dir.Normalize();
        rb2d.linearVelocity = dir * speed;

        // Clamp position to own half (bottom)
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }
}
