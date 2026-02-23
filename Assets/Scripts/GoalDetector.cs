using UnityEngine;

public class GoalDetector : MonoBehaviour
{
    public bool isTopGoal = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Puck")
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
                gm.Goal(isTopGoal);
        }
    }
}
