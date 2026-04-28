using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;   // target player
    public float speed = 5f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (player == null) return;

        // arah ke player
        Vector2 direction = (player.position - transform.position).normalized;

        // gerak ke player
        rb.velocity = direction * speed;
    }
}