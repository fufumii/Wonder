using UnityEngine;
using System.Collections;

public class PlayerDash : MonoBehaviour
{
    [Header("Dash Settings")]
    public float dashForce = 15f;
    public float dashTime = 0.2f;
    public float dashCooldown = 1f;

    private Rigidbody2D rb;
    private PlayerController controller;

    public bool isDashing;
    private bool canDash = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            TryDash();
        }
    }

    void TryDash()
    {
        if (!GameManager.instance.canDash) return;
        if (!canDash) return;
        if (isDashing) return;

        StartCoroutine(Dash());
    }

    IEnumerator Dash()
    {
        isDashing = true;
        canDash = false;

        float gravity = rb.gravityScale;
        rb.gravityScale = 0;

        float direction = Input.GetAxisRaw("Horizontal");

        if (direction == 0)
            direction = controller.facingDirection;

        rb.velocity = new Vector2(direction * dashForce, 0);

        yield return new WaitForSeconds(dashTime);

        rb.velocity = new Vector2(rb.velocity.x, 0);

        rb.gravityScale = gravity;
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}