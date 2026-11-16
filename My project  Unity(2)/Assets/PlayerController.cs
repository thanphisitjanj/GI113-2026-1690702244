using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 6f;
    public float jumpForce = 12f;
    Rigidbody2D rb;
    int groundCount;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(x * speed, rb.linearVelocity.y);

        if (Input.GetButtonDown("Jump") && groundCount > 0)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    void OnCollisionEnter2D(Collision2D c)
    { if (c.gameObject.CompareTag("Ground")) groundCount++; }

    void OnCollisionExit2D(Collision2D c)
    { if (c.gameObject.CompareTag("Ground")) groundCount--; }
}