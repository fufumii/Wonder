using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private bool startFacingRight = true;

    [Header("Detection Settings")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float groundCheckDistance = 0.5f;
    [SerializeField] private float wallCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer; // CHỈ chọn Layer Ground ở đây

    private Rigidbody2D rb;
    private int direction = 1;
    private bool isFacingRight;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        isFacingRight = startFacingRight;
        direction = isFacingRight ? 1 : -1;

        if (!isFacingRight)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(direction * speed, rb.velocity.y);
        CheckObstacles();
    }

    private void CheckObstacles()
    {
        bool isGroundedAhead = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, groundLayer);

        RaycastHit2D wallHit = Physics2D.Raycast(wallCheck.position, transform.right * direction, wallCheckDistance, groundLayer);

        if (!isGroundedAhead || wallHit.collider != null)
        {
            Flip();
        }
    }

    private void Flip()
    {
        direction *= -1;
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * groundCheckDistance);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + transform.right * direction * wallCheckDistance);
        }
    }
}