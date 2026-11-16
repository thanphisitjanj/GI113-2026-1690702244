using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rb;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        if (x != 0)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * (x < 0 ? -1 : 1);
            transform.localScale = s;
        }
        anim.Play(Mathf.Abs(rb.linearVelocity.x) > 0.1f ? "Walk" : "Idle");
    }
}