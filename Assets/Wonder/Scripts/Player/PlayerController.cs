using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed;

    [Header("Crawl Collider")]
    [SerializeField] private Vector2 standingSize;
    [SerializeField] private Vector2 standingOffset;

    [SerializeField] private Vector2 crawlingSize;
    [SerializeField] private Vector2 crawlingOffset;

    [Header("Jump")]
    [SerializeField] private float jumpForce;
    [SerializeField] private int maxAirJumps;

    [Header("Wall Jump")]
    [SerializeField] private float wallJumpForce;
    [SerializeField] private float wallJumpCooldown;

    [Header("Layers")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;

    private Rigidbody2D body;
    private Animator animator;
    private BoxCollider2D boxCollider;

    private float wallJumpTimer;
    private bool isCrawling;
    private int airJumpCount;
    private PlayerDash playerDash;
    public int facingDirection = 1;

    private bool grounded;
    private Rigidbody2D rb;
    private bool isKnockback;


    void Start() {
    rb = GetComponent<Rigidbody2D>();
}

public void Knockback(float direction, float force)
{
    if (!isKnockback) 
    {
        StartCoroutine(KnockbackRoutine(direction, force));
    }
}

IEnumerator KnockbackRoutine(float direction, float force)
{
    isKnockback = true;

    // Reset vận tốc hiện tại để lực đẩy chuẩn hơn
   rb.velocity = Vector2.zero;

    // Đẩy ngược lại theo hướng X và hơi nảy lên theo hướng Y
    rb.AddForce(new Vector2(direction * force, force * 0.5f), ForceMode2D.Impulse);

    // Đợi một khoảng thời gian ngắn (ví dụ 0.2s) rồi mới cho Player điều khiển lại
    yield return new WaitForSeconds(0.2f);

    isKnockback = false;
}
    
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        playerDash = GetComponent<PlayerDash>();

        standingSize = boxCollider.size;
        standingOffset = boxCollider.offset;
    }

    private void Update()
    {
        if (isKnockback) return;
        if (playerDash != null && playerDash.isDashing)
            return;

        float horizontalInput = Input.GetAxisRaw("Horizontal");

        grounded = IsGrounded();

        HandleCrawl();
        HandleMovement(horizontalInput);
        HandleJump();
        HandleDirection(horizontalInput);
        UpdateAnimator(horizontalInput);

        wallJumpTimer -= Time.deltaTime;
    }

    #region Movement

    private void HandleMovement(float horizontalInput)
    {
        if (wallJumpTimer > 0)
            return;

        if (isCrawling)
        {
            body.velocity = new Vector2(0f, body.velocity.y);
        }
        else
        {
            body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);
        }
    }

    private void HandleCrawl()
    {
        bool crawlInput = Input.GetKey(KeyCode.DownArrow) && IsGrounded();

        if (crawlInput && !isCrawling)
        {
            isCrawling = true;

            boxCollider.size = crawlingSize;
            boxCollider.offset = crawlingOffset;
        }
        else if (!crawlInput && isCrawling)
        {
            isCrawling = false;

            boxCollider.size = standingSize;
            boxCollider.offset = standingOffset;
        }

        if (isCrawling)
        {
            body.velocity = new Vector2(0f, body.velocity.y);
        }
    }

    private void HandleDirection(float horizontalInput)
    {
        if (isCrawling)
            return;

        if (horizontalInput > 0.01f)
            transform.localScale = Vector3.one;

        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    #endregion

    #region Jump

    private void HandleJump()
    {
        if (grounded)
            airJumpCount = 0;

        if (!Input.GetKeyDown(KeyCode.UpArrow))
            return;

        if (grounded && !isCrawling)
        {
            Jump();
        }
        else if (OnWall() && !grounded)
        {
            WallJump();
        }
        else if (airJumpCount < maxAirJumps)
        {
            DoubleJump();
        }
    }

    private void Jump()
    {
        body.velocity = new Vector2(body.velocity.x, jumpForce);
    }

    private void WallJump()
    {
        wallJumpTimer = wallJumpCooldown;

        body.velocity = new Vector2(
            -transform.localScale.x * wallJumpForce,
            jumpForce
        );
    }

    private void DoubleJump()
    {
        body.velocity = new Vector2(body.velocity.x, 0f);
        body.velocity = new Vector2(body.velocity.x, jumpForce);

        airJumpCount++;
    }

    #endregion

    #region Checks

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.size,
            0f,
            Vector2.down,
            0.1f,
            groundLayer
        );

        return hit.collider != null;
    }

    private bool OnWall()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.size,
            0f,
            new Vector2(transform.localScale.x, 0f),
            0.1f,
            wallLayer
        );

        return hit.collider != null;
    }

    #endregion

    #region Animator


    private void UpdateAnimator(float horizontalInput)
    {
        animator.SetBool("grounded", grounded);
        animator.SetBool("crawl", isCrawling);

        animator.SetBool("run", horizontalInput != 0 && grounded && !isCrawling);

        animator.SetFloat("yVelocity", body.velocity.y);
    }

    #endregion
}