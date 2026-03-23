using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float defaultGravity = 1.8f; 
    [SerializeField] private float fallMultiplier = 2.2f; 

    [Header("Jump")]
    [SerializeField] private float jumpForce = 15f; 
    [SerializeField] private int maxAirJumps = 1;
    private int airJumpCount;

    [Header("Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.3f;

    public int facingDirection => (int)Mathf.Sign(transform.localScale.x);
    public bool isKnockback { get; private set; }

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private Animator animator;
    private PlayerDash playerDash;
    private MovingPlatform currentPlatform;

    private float horizontalInput;
    private bool grounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        playerDash = GetComponent<PlayerDash>();

        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    private void Update()
    {
        bool isDashing = (playerDash != null && playerDash.isDashing);
        if (isKnockback || isDashing) return;

        horizontalInput = Input.GetAxisRaw("Horizontal");
        grounded = IsGrounded();

        if (grounded) airJumpCount = 0;

        HandleJump();
        AdjustGravity();
        UpdateAnimator();
        HandleDirection();
    }

    private void FixedUpdate()
    {
        bool isDashing = (playerDash != null && playerDash.isDashing);
        if (isKnockback || isDashing) return;

        float targetVelocityX = horizontalInput * speed;
        float targetVelocityY = rb.velocity.y;

        // Dính sàn mượt mà
        if (currentPlatform != null && grounded)
        {
            if (currentPlatform.Velocity.y < 0.1f && targetVelocityY <= 0.1f)
            {
                targetVelocityY = currentPlatform.Velocity.y - 0.2f; 
            }
            targetVelocityX += currentPlatform.Velocity.x;
        }

        rb.velocity = new Vector2(targetVelocityX, targetVelocityY);
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (grounded || airJumpCount < maxAirJumps)
            {
                if (!grounded) airJumpCount++;
                
                // Nhảy bổng và dứt khoát
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                DetachFromPlatform();
            }
        }
    }

    private void AdjustGravity()
    {
        // Nếu đang bay lên (velocity.y > 0) thì dùng trọng lực nhẹ
        // Nếu bắt đầu rơi xuống (velocity.y < 0) thì dùng trọng lực nặng hơn chút xíu
        if (rb.velocity.y < -0.1f)
            rb.gravityScale = fallMultiplier;
        else
            rb.gravityScale = defaultGravity;
    }

    // --- CÁC HÀM HỖ TRỢ GIỮ NGUYÊN ---
    public void Knockback(float direction, float force) => StartCoroutine(KnockbackRoutine(direction, force));
    private IEnumerator KnockbackRoutine(float direction, float force)
    {
        isKnockback = true;
        DetachFromPlatform();
        rb.velocity = Vector2.zero;
        rb.AddForce(new Vector2(direction * force, force * 0.6f), ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.2f);
        isKnockback = false;
    }

    private bool IsGrounded() => Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.size, 0f, Vector2.down, groundCheckDistance, groundLayer);

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<MovingPlatform>(out var plat))
        {
            if (collision.contacts[0].normal.y > 0.5f)
            {
                currentPlatform = plat;
                transform.SetParent(collision.transform);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<MovingPlatform>()) DetachFromPlatform();
    }

    private void DetachFromPlatform()
    {
        currentPlatform = null;
        transform.SetParent(null);
    }

    private void HandleDirection()
    {
        if (Mathf.Abs(horizontalInput) > 0.01f)
            transform.localScale = new Vector3(Mathf.Sign(horizontalInput), 1, 1);
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;
        animator.SetBool("grounded", grounded);
        animator.SetFloat("yVelocity", rb.velocity.y);
        animator.SetBool("run", horizontalInput != 0 && grounded);
    }
}