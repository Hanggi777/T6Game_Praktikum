using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Ambil input
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // Biar gerakan diagonal gak lebih cepat
        moveInput = moveInput.normalized;
    }

    void FixedUpdate()
{
    if (moveInput == Vector2.zero)
    {
        rb.velocity = Vector2.zero;
    }
    else
    {
        rb.velocity = moveInput * speed;
    }
}
}